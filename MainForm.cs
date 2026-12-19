using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using System.Diagnostics;
using System.Reflection;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using NAudio.CoreAudioApi;
using Ephemera.NBagOfTricks;
using Ephemera.NBagOfUis;
using Ephemera.AudioLib;

namespace Wavicler;

public partial class MainForm : Form
{
    #region Types
    /// <summary>What are we doing.</summary>
    public enum AppEvent { Stop, Play, Rewind, Complete, Error }
    #endregion

    #region Fields
    /// <summary>My logger.</summary>
    readonly Logger _logger = LogManager.CreateLogger("Main");

    /// <summary>The settings.</summary>
    readonly UserSettings _settings;

    /// <summary>Wave output play device.</summary>
    readonly MMDevice? _dev = null;

    /// <summary>Wave output device.</summary>
    readonly WasapiPlayer _player;

    /// <summary>Input device for audio player - swappable input.</summary>
    readonly SwappableSampleProvider _provSwap = new(1);

    /// <summary>The source input sample provider.</summary>
    ClipSampleProvider? _provSrc = null;

    /// <summary>Current file name, if available.</summary>
    string _fileName = "";
    #endregion

    #region Lifecycle
    public MainForm()
    {
        // Must do this first before initializing.
        string appDir = MiscUtils.GetAppDataDir("Wavicler", "Ephemera");
        _settings = (UserSettings)SettingsCore.Load(appDir, typeof(UserSettings));

        InitializeComponent();
        Icon = Icon.ExtractAssociatedIcon(Assembly.GetExecutingAssembly().Location);

        // Init logging.
        LogManager.MinLevelFile = _settings.FileLogLevel;
        LogManager.MinLevelNotif = _settings.NotifLogLevel;
        LogManager.LogMessage += (sender, e) => { this.InvokeIfRequired(_ => { tvInfo.Append($"{e.Message}"); }); };
        LogManager.Run(Path.Join(appDir, "log.txt"), 100000);

        // Log display.
        tvInfo.Font = Font;
        tvInfo.Matchers =
        [
            new("ERR", Color.Red),
            new("WRN", Color.Green),
        ];

        // Init main form from settings.
        WindowState = FormWindowState.Normal;
        StartPosition = FormStartPosition.Manual;
        Location = new Point(_settings.FormGeometry.X, _settings.FormGeometry.Y);
        Size = new Size(_settings.FormGeometry.Width, _settings.FormGeometry.Height);
        KeyPreview = true; // for routing kbd strokes through OnKeyDown first.

        // Global UI stuff.
        ToolStrip.Renderer = new ToolStripCheckBoxRenderer() { SelectedColor = _settings.DrawColor };
        statusInfo.Text = "";
        Text = $"Wavicler {MiscUtils.GetVersionString()}";

        // Create output device.
        try
        {
            _dev = AudioUtils.OpenDevice(_settings.WavOutDevice); // throws if invalid

            // Good to go. Init wasapi. https://naudio.github.io/NAudio/docs/WasapiPlayer.html
            _player = new WasapiPlayerBuilder()
                .WithDevice(_dev!)               // default: system default render device
                .WithLatency(_settings.Latency) // default: 200ms
                .WithRawMode()                  // bypass system audio enhancements
                .Build();

            //.WithExclusiveMode()          // default: shared mode
            //.WithEventSync()              // default: event sync (vs WithPollingSync)
            //.WithLowLatency()             // try IAudioClient3 shared-mode low latency
            //.WithMmcssThreadPriority("Pro Audio")
            //.WithCategory(AudioStreamCategory.Media)

            _player.Init(_provSwap);
            _player.Volume = (float)_settings.Volume;
            _player.PlaybackStopped += Player_PlaybackStopped;
        }
        catch (Exception)
        {
            MessageBox.Show($"Invalid audio output device: {_settings.WavOutDevice}");
            EditSettings();
            Environment.Exit(1);
        }

        // OK so configure UI.
        btnAutoplay.Checked = _settings.Autoplay;
        btnAutoplay.Click += (_, __) => _settings.Autoplay = btnAutoplay.Checked;

        btnLoop.Checked = _settings.Loop;
        btnLoop.Click += (_, __) => _settings.Loop = btnLoop.Checked;

        sldVolume.DrawColor = _settings.DrawColor;
        sldVolume.Value = _settings.Volume;
        sldVolume.ValueChanged += (_, __) => _player.Volume = (float)sldVolume.Value;

        txtTempo.Text = _settings.Tempo.ToString();
        txtTempo.KeyPress += (sender, e) => TestForNumber_KeyPress(sender!, e);
        txtTempo.LostFocus += (_, __) => _settings.Tempo = double.Parse(txtTempo.Text);

        // FilTree settings. Collections are ref-bound and don't need updating.
        ftree.RootDirs = _settings.RootDirs;
        ftree.FilterExts = AudioLibConfig.AudioFileTypes.SplitByTokens("|;*");
        ftree.IgnoreDirs = _settings.IgnoreDirs;
        //TODO this doesn't update in the ftree UI ftree.RecentFiles = _settings.RecentFiles;
        InitTree();

        cmbSelMode.Items.Add(WaveSelectionMode.Time);
        cmbSelMode.Items.Add(WaveSelectionMode.Bar);
        cmbSelMode.Items.Add(WaveSelectionMode.Sample);
        cmbSelMode.SelectedIndexChanged += CmbSelMode_SelectedIndexChanged;
        cmbSelMode.SelectedItem = _settings.DefaultSelectionMode;

        cmbSnap.Items.Add(SnapType.None);
        cmbSnap.Items.Add(SnapType.Coarse);
        cmbSnap.Items.Add(SnapType.Fine);
        cmbSnap.SelectedIndexChanged += (_, __) =>
        {
            if (cmbSnap.SelectedItem is not null)
            {
                SnapType snap = (SnapType)cmbSnap.SelectedItem;
                wvData.Snap = snap;
            }
            wvData.Invalidate();
        };
        cmbSnap.SelectedItem = _settings.DefaultSnap;

        // State.
        btnRewind.Click += (_, __) => UpdateState(AppEvent.Rewind);
        btnPlay.Click += (_, __) => UpdateState(btnPlay.Checked ? AppEvent.Play : AppEvent.Stop);

        // File handling.
        OpenMenuItem.Click += (_, __) => Open_Click();
        SaveSelAsMenuItem.Click += (_, __) => SaveSelAs();
        CopySelectionMenuItem.Click += (_, __) => SaveSelAs(true);
        PasteMenuItem.Click += (_, __) => Paste();
        MenuStrip.MenuActivate += (_, __) => UpdateUi();
        FileMenuItem.DropDownOpening += File_DropDownOpening;

        // Tools.
        AboutMenuItem.Click += (_, __) => Tools.ShowReadme("Wavicler");
        SettingsMenuItem.Click += (_, __) => EditSettings();
        ResampleMenuItem.Click += (_, __) => Resample();
        SplitStereoMenuItem.Click += (_, __) => SplitStereo();
        ToMonoMenuItem.Click += (_, __) => ToMono();

        // Viewer events.
        wvData.StateChange += ViewerStateChange;

        // Progress bar.
        timeBar.CurrentChanged += (_, __) => { _provSrc?.Position = timeBar.Current; };

        wvData.WaveColor = _settings.WaveColor;
        wvData.GridColor = _settings.GridColor;
        wvData.MarkColor = _settings.MarkColor;
        wvData.TextColor = _settings.TextColor;
        timeBar.ProgressColor = _settings.DrawColor;
        wvData.SelectionMode = _settings.DefaultSelectionMode;
        timeBar.SelectionMode = _settings.DefaultSelectionMode;

        UpdateUi();
    }

    /// <summary>
    /// Form is legal now. Init things that want to log.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnLoad(EventArgs e)
    {
        // Initialize tree from user settings.
        InitTree();

        // Go-go-go.
        timer.Interval = 50;
        timer.Tick += (sender, args) =>
        {
            if (_provSrc is not null)
            {
                timeBar.Current = _provSrc.Position;
            }
            // TODO file reader is ahead of the UI but shouldn't exceed 100%.
            //if (prog <= 100) { progress.Value = prog; }
        };
        timer.Enabled = true;

        base.OnLoad(e);
    }

    /// <summary>
    /// Bye-bye.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        UpdateState(AppEvent.Stop);
        _player.Stop();
        LogManager.Stop();
        SaveSettings();

        base.OnFormClosing(e);
    }

    /// <summary>
    /// Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            // Dispose our stuff.
            _player.Dispose();
            wvData.Dispose();
            components?.Dispose();
            components = null;
        }

        base.Dispose(disposing);
    }
    #endregion

    #region State management
    /// <summary>
    /// General state management. Everything goes through here.
    /// </summary>
    /// <param name="event"></param>
    /// <param name="info"></param>
    void UpdateState(AppEvent @event, string? info = null)
    {
        //tvInfo.Append($"ENTER {@event}  chk:{btnPlay.Checked}");

        switch (@event)
        {
            case AppEvent.Complete:
                _provSrc?.Rewind();
                if (_settings.Loop)
                {
                    _player.Play();
                    btnPlay.Checked = true;
                }
                else
                {
                    _player.Stop();
                    btnPlay.Checked = false;
                }
                break;

            case AppEvent.Play:
                _player.Play();
                btnPlay.Checked = true;
                break;

            case AppEvent.Stop:
                _player.Stop();
                btnPlay.Checked = false;
                break;

            case AppEvent.Rewind:
                _provSrc?.Rewind();
                break;

            case AppEvent.Error:
                _logger.Error($"Player error: {info}");
                _player.Stop();
                _provSrc?.Rewind();
                btnPlay.Checked = false;
                break;
        }

        //tvInfo.Append($"EXIT  {@event}  chk:{btnPlay.Checked}");
    }

    /// Happens at:
    ///   - end of file
    ///   - pause() or stop()
    ///   - playback error
    /// <param name="sender"></param>
    /// <param name="e"></param>
    void Player_PlaybackStopped(object? sender, StoppedEventArgs e)
    {
        if (e.Exception is not null)
        {
            UpdateState(AppEvent.Error, e.Exception.Message);
        }
        else if (_provSrc is null)
        {
            // Nothing, ignore.
        }
        else if (_provSrc.Position >= (_provSrc.Selection.Valid ? _provSrc.Selection.End - 1 : _provSrc.Length - 1))
        {
            // Done, notify
            UpdateState(AppEvent.Complete);
        }
        else
        {
            // Paused, don't notify.
        }
    }

    /// Process viewer UI changes. Update the bound sample provider.
    void ViewerStateChange(object? sender, WaveViewer.StateChangeEventArgs e)
    {
        switch (e.What)
        {
            case WaveViewer.WhatChange.Gain:
                _provSrc?.Gain = wvData.Gain;
                break;

            case WaveViewer.WhatChange.SelStart:
                _provSrc?.Selection = wvData.Selection;
                _provSrc?.Rewind();
                break;

            case WaveViewer.WhatChange.SelLength:
                _provSrc?.Selection = wvData.Selection;
                break;

            case WaveViewer.WhatChange.Marker:
                //timeBar.SelLength = wv1.SelLength;
                break;

            default:
                break;
        }
    }
    #endregion

    /// <summary>
    /// Do some global key handling. Space bar is used for stop/start playing.
    /// </summary>
    /// <param name="e"></param>
    protected override void OnKeyDown(KeyEventArgs e)
    {
        switch (e.KeyCode)
        {
            case Keys.Space:
                // Toggle.
                UpdateState(btnPlay.Checked ? AppEvent.Stop : AppEvent.Play);
                e.Handled = true;
                break;
        }

        base.OnKeyDown(e);
    }

    #region Menu management
    /// <summary>
    /// Show the recent files in the menu.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    void File_DropDownOpening(object? sender, EventArgs e)
    {
        var vv = FileMenuItem.DropDownItems;

        RecentMenuItem.DropDownItems.Clear();

        _settings.RecentFiles.ForEach(f =>
        {
            ToolStripMenuItem menuItem = new(f);
            menuItem.Click += (sender, e) =>
            {
                string fn = sender!.ToString()!;
                OpenFile(fn);
            };

            RecentMenuItem.DropDownItems.Add(menuItem);
        });
    }

    /// <summary>
    /// Set UI item enables according to state.
    /// </summary>
    void UpdateUi()
    {
        btnRewind.Enabled = _provSrc is not null;
        btnPlay.Enabled = _provSrc is not null;

        OpenMenuItem.Enabled = true;
        SaveSelAsMenuItem.Enabled = wvData.Selection.Valid;

        AboutMenuItem.Enabled = true;
        SettingsMenuItem.Enabled = true;

        ResampleMenuItem.Enabled = true;
        SplitStereoMenuItem.Enabled = true;
        ToMonoMenuItem.Enabled = true;
    }
    #endregion

    #region File I/O
    /// <summary>
    /// Allows the user to select from file system.
    /// </summary>
    void Open_Click()
    {
        var fn = GetUserFileName(false);
        if (fn != "")
        {
            OpenFile(fn);
        }
    }

    /// <summary>
    /// Common file opener.
    /// </summary>
    /// <param name="fn">The file to open.</param>
    /// <returns>Success.</returns>
    bool OpenFile(string fn)
    {
        bool ok = true;

        // Is it me?
        if (fn == _fileName) return true;

        UpdateState(AppEvent.Stop);

        // TODO For some reason opening flac in this app in VS the first time is slow... 10 seconds.
        _ = new WaitCursor();

        try
        {
            // Do validity checks.
            if (!File.Exists(fn)) { throw new InvalidOperationException($"Invalid file."); }

            var ext = Path.GetExtension(fn).ToLower();
            var baseFn = Path.GetFileName(fn);

            if (!AudioLibConfig.AudioFileTypes.Contains(ext)) { throw new InvalidOperationException($"Invalid file type."); }

            // OK so far.
            _logger.Info($"Opening file: {fn}");
            using var afr = new AudioFileReader(fn);

            // Make it mono.
            if (afr.WaveFormat.Channels != 1)
            {
                if (_settings.AutoConvert)
                {
                    _provSrc = new ClipSampleProvider(afr, StereoCoercion.Mono);
                }
                else
                {
                    throw new InvalidOperationException("Selected file is not mono and not configured to auto convert.");
                }
            }
            else // mono as is
            {
                _provSrc = new ClipSampleProvider(afr, StereoCoercion.None);
            }

            ///// If we got here - loaded ok. /////

            // Hook up provider and UI.
            _provSwap.SetInput(_provSrc);
            wvData.Init(_provSrc);
            // Note WaveViewer.Init() leaves position at end so reset it.
            _provSrc.Rewind();

            timeBar.Length = _provSrc.Length;
            timeBar.Current = 0;
            var thumb = wvData.RenderThumbnail(timeBar.Width, timeBar.Height, _settings.WaveColor, SystemColors.Control, true);
            timeBar.Thumbnail = thumb;

            _settings.UpdateMru(fn);

            if (_settings.Autoplay)
            {
                UpdateState(AppEvent.Rewind);
                UpdateState(AppEvent.Play);
            }

            _fileName = fn;
        }
        catch (Exception ex)
        {
            _logger.Error($"Couldn't open the file: {fn} because: {ex.Message}");
            ok = false;
        }

        UpdateUi();

        return ok;
    }

    /// <summary>
    /// Save the selection to file or clipboard.
    /// </summary>
    /// <param name="clipb">Use clipboard.</param>
    /// <returns>Status.</returns>
    bool SaveSelAs(bool clipb = false)
    {
        if (_provSrc is null) return false;

        bool ok = false;

        if (clipb)
        {
            try
            {
                _provSrc.Rewind();
                var wavprov = _provSrc.ToWaveProvider();

                using var stream = new MemoryStream();
                using (var writer = new WaveFileWriter(stream, wavprov.WaveFormat))
                {
                    byte[] buffer = new byte[4096];
                    int bytesRead;
                    while ((bytesRead = wavprov.Read(buffer.AsSpan(0, buffer.Length))) > 0)
                    {
                        writer.Write(buffer, 0, bytesRead);
                    }
                }
                stream.Position = 0;
                Clipboard.SetAudio(stream);

                ok = true;
            }
            catch (Exception e)
            {
                _logger.Error($"Couldn't save to clipboard: {e.Message}");
            }
        }
        else // file
        {
            using SaveFileDialog saveDlg = new()
            {
                Filter = $"Wave File|*.wav",
                Title = "Save selection to file"
            };
            if (saveDlg.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    var data = AudioUtils.ReadAll(_provSrc);
                    _provSrc.Rewind();
                    WaveFileWriter.CreateWaveFile16(saveDlg.FileName, _provSrc);
                    ok = true;
                }
                catch (Exception e)
                {
                    _logger.Error($"Couldn't save {saveDlg.FileName}: {e.Message}");
                }
            }
        }

        UpdateUi();

        return ok;
    }

    /// <summary>
    /// TODO1 paste from clipboard.
    /// </summary>
    /// <returns></returns>
    bool Paste()
    {

        return true;
    }
    #endregion

    #region Navigator
    /// <summary>
    /// Initialize tree from user settings.
    /// </summary>
    void InitTree()
    {
        try
        {
            // FilTree simple settings need updating.
            ftree.SplitterPosition = _settings.SplitterPosition;
            ftree.SingleClickSelect = _settings.SingleClickSelect;
            ftree.InitTree();
        }
        catch (DirectoryNotFoundException)
        {
            _logger.Warn("No tree directories");
        }
    }

    /// <summary>
    /// Tree has selected a file to play.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="fn"></param>
    void Navigator_FileSelected(object? sender, string fn)
    {
        OpenFile(fn);
    }
    #endregion

    #region Stuff
    /// <summary>
    /// Determine whether the keystroke is a number.
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    public void TestForNumber_KeyPress(object sender, KeyPressEventArgs e)
    {
        char c = e.KeyChar;
        e.Handled = !((c >= '0' && c <= '9') || (c == '.') || (c == '\b') || (c == '-'));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    /// <exception cref="NotImplementedException"></exception>
    void CmbSelMode_SelectedIndexChanged(object? sender, EventArgs e)
    {
        if (cmbSelMode.SelectedItem is not null)
        {
            wvData.SelectionMode = _settings.DefaultSelectionMode;
            timeBar.SelectionMode = _settings.DefaultSelectionMode;
        }
    }
    #endregion

    #region Settings
    /// <summary>
    /// Edit user settings.
    /// </summary>
    void EditSettings()
    {
        var changes = SettingsEditor.Edit(_settings, "User Settings", 500);

        // Detect changes of interest.
        bool treeChange = false;
        bool restart = false;

        foreach (var (name, cat) in changes)
        {
            switch(name)
            {
                case "WavOutDevice":
                case "Latency":
                case "DrawColor":
                case "WaveColor":
                case "FileLogLevel":
                case "NotifLogLevel":
                    restart = true;
                    break;
                case "SplitterPosition":
                case "SingleClickSelect":
                    treeChange = true;
                    break;
            }
        }

        if (restart)
        {
            MessageBox.Show("Restart required for device changes to take effect");
        }

        if (treeChange)
        {
            InitTree();
        }

        SaveSettings();
    }

    /// <summary>
    /// Collect and save user settings.
    /// </summary>
    void SaveSettings()
    {
        _settings.FormGeometry = new Rectangle(Location.X, Location.Y, Width, Height);
        _settings.Save();
    }
    #endregion

    #region Utilities
    /// <summary>
    /// 
    /// </summary>
    void Resample()
    {
        var fn = GetUserFileName(true);
        if (fn != "")
        {
            if (AudioUtils.Resample(fn))
            {
                _logger.Warn($"{fn} is already {AudioLibConfig.SampleRate}");
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    void SplitStereo()
    {
        var fn = GetUserFileName(false);
        if (fn != "")
        {
            if (AudioUtils.SplitStereo(fn))
            {
                _logger.Warn($"{fn} is a mono file");
            }
        }
    }

    /// <summary>
    /// 
    /// </summary>
    void ToMono()
    {
        var fn = GetUserFileName(false);
        if (fn != "")
        {
            if (!AudioUtils.ToMono(fn))
            {
                _logger.Warn($"{fn} is already mono");
            }
        }
    }
    #endregion

    #region Helpers
    /// <summary>
    /// Utility to get filename from the user.
    /// </summary>
    /// <param name="wavOnly">Output is only wav.</param>
    /// <returns>FileName or empty if cancelled.</returns>
    string GetUserFileName(bool wavOnly)
    {
        string fn = "";

        using OpenFileDialog openDlg = new();

        if (wavOnly)
        {
            openDlg.Filter = $"Wave Files|*.wav";
            openDlg.Title = "Select a wave file";
        }
        else
        {
            // Output is only wav.
            openDlg.Filter = $"Audio Files|{AudioLibConfig.AudioFileTypes}";
            openDlg.Title = "Select an audio file";
        }

        if (openDlg.ShowDialog() == DialogResult.OK)
        {
            fn = openDlg.FileName;
        }

        return fn;
    }
    #endregion
}
