using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;
using System.Diagnostics;
using System.Reflection;
using NAudio.Wave;
using NAudio.Wave.SampleProviders;
using NAudio.CoreAudioApi;
using Ephemera.NBagOfTricks;
using Ephemera.NBagOfUis;
using Ephemera.AudioLib;


namespace Wavicler
{
    public partial class MainForm : Form
    {
        #region Types
        /// <summary>What are we doing.</summary>
        public enum AppState { Stop, Play, Rewind, Complete, Dead }
        //public enum RunState { Stopped, Playing, Paused, Complete, Error }
        #endregion


        #region Fields
        /// <summary>My logger.</summary>
        readonly Logger _logger = LogManager.CreateLogger("Main");

        /// <summary>Wave output play device.</summary>
        readonly MMDevice? _dev = null;

        /// <summary>Wave output device.</summary>
        readonly WasapiPlayer _player;

        /// <summary>Input device for audio player.</summary>
        readonly SwappableSampleProvider _provSwap = new(1);

        ///// <summary>Wave input.</summary>
        //AudioFileReader? _afr = null;

        /// <summary>Where we be.</summary>
        AppState _currentState = AppState.Stop;

        /// <summary>The settings.</summary>
        readonly UserSettings _settings;

        ///// <summary>UI indicator.</summary>
        //const string DIRTY_FILE_IND = "*";
        #endregion


        /// <summary>The bound input sample provider.</summary>
        ClipSampleProvider? _prov = null;

        /// <summary>Current file name, if available.</summary>
        string? _fileName = null;

        /// <summary>Clip edited.</summary>
        bool _dirty = false;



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

            // Create output.
            try
            {
                _dev = AudioUtils.OpenDevice(_settings.WavOutDevice);

                // Good to go. Init wasapi. https://naudio.github.io/NAudio/docs/WasapiPlayer.html
                _player = new WasapiPlayerBuilder()
                    .WithDevice(_dev)               // default: system default render device
                    .WithLatency(_settings.Latency) // default: 200ms
                    .WithRawMode()                  // bypass system audio enhancements
                    .Build();

                //.WithExclusiveMode()          // default: shared mode
                //.WithEventSync()              // default: event sync (vs WithPollingSync)
                //.WithLowLatency()             // try IAudioClient3 shared-mode low latency
                //.WithMmcssThreadPriority("Pro Audio")
                //.WithCategory(AudioStreamCategory.Media)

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

            txtBPM.Text = _settings.BPM.ToString();
            txtBPM.KeyPress += (sender, e) => TestForNumber_KeyPress(sender!, e);
            txtBPM.LostFocus += (_, __) => _settings.BPM = double.Parse(txtBPM.Text);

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

            // Snap.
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

            btnRewind.Click += (_, __) => UpdateState(AppState.Rewind);
            btnPlay.Click += (_, __) => UpdateState(btnPlay.Checked ? AppState.Play : AppState.Stop); // TODO1 Pause()
//>            chkPlay.CheckedChanged += (_, __) => { if (chkPlay.Checked) _player.Play(); else _player.Pause(); };
//>            btnRewind.Click += (_, __) => { _player.Rewind(); };

            // File handling.
            OpenMenuItem.Click += (_, __) => Open_Click();
            //SaveAsMenuItem.Click += (_, __) => SaveClipAs(cled);// ActiveClipEditor());
            //CloseMenuItem.Click += (_, __) => Close(false);
            //CloseAllMenuItem.Click += (_, __) => Close(true);
            //ExitMenuItem.Click += (_, __) => Close(true);
            MenuStrip.MenuActivate += (_, __) => UpdateUi();
            FileMenuItem.DropDownOpening += File_DropDownOpening;

            // Tools.
            AboutMenuItem.Click += (_, __) => Tools.ShowReadme("Wavicler");
            SettingsMenuItem.Click += (_, __) => EditSettings();
            ResampleMenuItem.Click += (_, __) => Resample();
            SplitStereoMenuItem.Click += (_, __) => SplitStereo();
            ToMonoMenuItem.Click += (_, __) => ToMono();

            //// Tab control.
            //TabControl.TabPages.Clear();
            //TabControl.MouseDoubleClick += TabControl_MouseDoubleClick;

/////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////


            // Viewer events.
            wvData.StateChange += ProcessViewerStateChange;

            // Add some stuff to viewer context menu.
            //wvData.ExtraMenuItems.Add(new ToolStripSeparator());
            //wvData.ExtraMenuItems.Add(new ToolStripMenuItem(
            //    "Copy To New Clip",
            //    null,
            //    (_, __) =>
            //    {
            //        //            ClipSampleProvider clnew = new(cled!.SampleProvider, StereoCoercion.None);
            //        //            CreateTab(clnew, DIRTY_FILE_IND, DIRTY_FILE_IND);

            //        ServiceRequest?.Invoke(this, new() { Request = ServiceRequestType.CopySelectionToNewClip });
            //    }
            //));
            //wvData.ExtraMenuItems.Add(new ToolStripMenuItem(
            //    "Close",
            //    null,
            //    (_, __) => { ServiceRequest?.Invoke(this, new() { Request = ServiceRequestType.Close }); }
            //));

            // Progress bar.
            timeBar.CurrentChanged += (_, __) => { _prov?.SampleIndex = timeBar.Current; }; // TODO1 misaligned like lib tester


            wvData.WaveColor = _settings.WaveColor;
            wvData.GridColor = _settings.GridColor;
            wvData.MarkColor = _settings.MarkColor;
            wvData.TextColor = _settings.TextColor;
            timeBar.ProgressColor = _settings.DrawColor;
            wvData.SelectionMode = _settings.DefaultSelectionMode;
            timeBar.SelectionMode = _settings.DefaultSelectionMode;
/////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////


            UpdateUi();
        }


/////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////
        //public void Rewind()
        //{
        //    _prov.Rewind();
        //    timeBar.Current = _prov.Selection.Start;
        //}

        /// Process viewer UI changes. Update the bound sample provider.
        void ProcessViewerStateChange(object? sender, WaveViewer.StateChangeEventArgs e)
        {
            switch (e.What)
            {
                case WaveViewer.WhatChange.Gain:
                    _prov?.Gain = wvData.Gain;
                    break;

                case WaveViewer.WhatChange.SelStart:
                    _prov?.Selection = wvData.Selection;
                    _prov?.Rewind();
                    break;

                case WaveViewer.WhatChange.SelLength:
                    _prov?.Selection = wvData.Selection;
                    break;

                case WaveViewer.WhatChange.Marker:
                    //timeBar.SelLength = wv1.SelLength;
                    break;

                default:
                    break;
            }
        }
/////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////
/////////////////////////////////////////////////////////////////////////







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
            
            //timer.Tick += (_, __) => { timeBar.Current = _prov.SampleIndex; };

            timer.Tick += (sender, args) =>
            {
                //int prog = 0;
                if (_prov is not null)
                {
                    timeBar.Current = _prov.SampleIndex;
                    //prog = (int)(_player.Current.TotalMilliseconds * progress.Maximum / _player.Length.TotalMilliseconds);
                }
                // TODO2?? file reader is ahead of the UI but shouldn't exceed 100%.
                //if (prog <= 100) { progress.Value = prog; }
            };
            //TimeSpan Length { get; set; } = TimeSpan.Zero;
            //
            //// Note that this is somewhat inaccurate...
            //TimeSpan Current
            //{
            //    get { return _afr is null ? new() : _afr.CurrentTime; }
            //    set { _afr?.CurrentTime = value < Length ? value : Length; }
            //}

            timer.Enabled = true;


            base.OnLoad(e);
        }

        /// <summary>
        /// Bye-bye.
        /// </summary>
        /// <param name="e"></param>
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
//>            Close(true);
            LogManager.Stop();
            UpdateState(AppState.Stop);
            SaveSettings();
            base.OnFormClosing(e);
        }

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            // My stuff here.
            _player.Stop();
            _player.Dispose();
//>            _afr?.Dispose();

            _player.Stop();
            _player.Dispose();

            wvData.Dispose();

            base.Dispose(disposing);
        }
        #endregion

        #region State management
        /// <summary>
        /// General state management. Everything goes through here.
        /// </summary>
        void UpdateState_fixme(AppState newState)
        {
            // Unhook temporarily.
            btnPlay.CheckedChanged -= ChkPlay_CheckedChanged;

            if (newState != _currentState)
            {
                _logger.Info($"State change:{newState}");
            }


            // Run >>>>>>>>>>>>>>>
            // Usage mirrors any other IWavePlayer: call Init with your source, Play to start, Stop to stop, and subscribe to PlaybackStopped to know when playback ends. If a SynchronizationContext is present when the player is constructed (e.g. on a UI thread), PlaybackStopped is raised on that context.
            // using var audioFile = new AudioFileReader(fn);
            // player.Init(audioFile);
            // player.Play();
            // while (player.PlaybackState == PlaybackState.Playing)
            // {
            //     System.Threading.Thread.Sleep(500);
            // }
            //
            //_player.Init(_afr);

            switch (newState)
            {
                case AppState.Complete:
                    Rewind();
                    if (_settings.Loop) { Play(); }
                    else { Stop(); }
                    break;

                case AppState.Play:
                    Play();
                    break;

                case AppState.Stop:
                    Stop();
                    break;

                case AppState.Rewind:
                    Rewind();
                    break;

                case AppState.Dead:
                    Stop();
                    break;
            }

            _currentState = newState;

            // Rehook.
            btnPlay.CheckedChanged += ChkPlay_CheckedChanged;

            // Local funcs
            void Play()
            {
                btnPlay.Checked = true;
                _player.Play();
                if(_player.PlaybackState != PlaybackState.Playing)
                {
                    _logger.Error($"Player won't run");
                    btnPlay.Checked = false;
                }
            }

            void Stop()
            {
                btnPlay.Checked = false;
                _player.Stop();
            }

            void Rewind()
            {
                //var cled = ActiveClipEditor();
                _prov?.Rewind();
            }
        }

        /// <summary>
        /// Play button handler.
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        void ChkPlay_CheckedChanged(object? sender, EventArgs e)
        {
            UpdateState(btnPlay.Checked ? AppState.Play : AppState.Stop);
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
                _logger.Error($"Other NAudio error: {e.Exception.Message}");
                UpdateState(AppState.Dead);
            }
            else
            {
                UpdateState(AppState.Complete);
            }
        }
        // from ClipPlayer >>>>>>>>>>>>>>>>>>>>>>>>>
        // void Player_PlaybackStopped(object? sender, StoppedEventArgs e)
        // {
        //     var evt = new StateChangeEventArgs();
        //     switch (State, e.Exception)
        //     {
        //         case (_, not null):
        //             State = RunState.Error;
        //             evt.Text = e.Exception.Message;
        //             StateChange?.Invoke(this, evt);
        //             break;
        //         case (RunState.Paused, null):
        //             // don't notify
        //             break;
        //         case (_, null):
        //             // _afr.Position = 0;
        //             // notify
        //             State = RunState.Complete;
        //             StateChange?.Invoke(this, evt);
        //         break;
        //     }
        // }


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
                    UpdateState(btnPlay.Checked ? AppState.Stop : AppState.Play);
                    e.Handled = true;
                    break;
            }

            base.OnKeyDown(e);
        }
        #endregion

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
        /// Set UI item enables according to system states.
        /// </summary>
        void UpdateUi()
        {
            //bool anyOpen = false;
            //bool anyDirty = false;
            //bool currentDirty = false;

            //var page = ActivePage();
            //var cled = ActiveClipEditor();

            //if (page is not null)
            //{
            //    currentDirty = page.Text.Contains(DIRTY_FILE_IND);
            //}

            //foreach (TabPage tab in TabControl.TabPages)
            //{
            //    anyOpen = true;
            //    anyDirty |= tab.Text.Contains(DIRTY_FILE_IND);
            //}

            btnRewind.Enabled = _prov is not null;
            btnPlay.Enabled = _prov is not null;

            OpenMenuItem.Enabled = true;
//>            SaveAsMenuItem.Enabled = currentDirty;
//>            CloseMenuItem.Enabled = anyOpen;
//>            CloseAllMenuItem.Enabled = anyOpen;
            ExitMenuItem.Enabled = true;

            AboutMenuItem.Enabled = true;
            SettingsMenuItem.Enabled = true;

            ResampleMenuItem.Enabled = true;
            SplitStereoMenuItem.Enabled = true;
            ToMonoMenuItem.Enabled = true;
        }
        #endregion



        #region File I/O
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

            UpdateState(AppState.Stop);

            try
            {
                // Do validity checks.
                if (!File.Exists(fn))
                {
                    throw new InvalidOperationException($"Invalid file.");
                }

                var ext = Path.GetExtension(fn).ToLower();
                var baseFn = Path.GetFileName(fn);

                if (!AudioLibConfig.AudioFileTypes.Contains(ext))
                {
                    throw new InvalidOperationException($"Invalid file type.");
                }

                // Valid file name.
                _logger.Info($"Opening file: {fn}");
                using var afr = new AudioFileReader(fn);


                //Length = _afr.TotalTime;

                // Create a tab page or select if it already exists.
                //var coerce = StereoCoercion.None;

                if (afr.WaveFormat.Channels != 1)
                {
                    if (_settings.AutoConvert)
                    {
                        var prov = new ClipSampleProvider(fn, StereoCoercion.Mono);

                        ///// If we got here - loaded ok. /////
                        _prov = prov;
                        // Hook up provider and UI.
                        wvData.Init(_prov);
                        timeBar.Length = _prov.Length;
                        timeBar.Current = 0;

                        var thumb = wvData.RenderThumbnail(timeBar.Width, timeBar.Height, _settings.WaveColor, SystemColors.Control, true);
                        timeBar.Thumbnail = thumb;

                        _dirty = false;
                        _settings.UpdateMru(fn);

                        if (_settings.Autoplay)
                        {
                            UpdateState(AppState.Rewind);
                            UpdateState(AppState.Play);
                        }
                    }
                    else
                    {
                        _logger.Warn("Selected file is not mono.");

                    }

                    ////if (!_settings.AutoConvert)
                    ////{
                    //// Ask user what to do with a stereo file.
                    //ChoiceSelector selector = new();
                    //selector.SetOptions(["Left", "Right", "Mono"]);

                    //using Form f = new()
                    //{
                    //    Text = "Convert stereo",
                    //    AutoScaleMode = AutoScaleMode.None,
                    //    Location = Cursor.Position,
                    //    StartPosition = FormStartPosition.Manual,
                    //    FormBorderStyle = FormBorderStyle.FixedToolWindow,
                    //    ShowIcon = false,
                    //    ShowInTaskbar = false
                    //};
                    //f.ClientSize = selector.Size; // do after construction
                    //selector.ChoiceChanged += (_, __) => f.Close();
                    //f.Controls.Add(selector);
                    //f.ShowDialog();

                    //coerce = selector.SelectedChoice switch
                    //{
                    //    "Left" => StereoCoercion.Left,
                    //    "Right" => StereoCoercion.Right,
                    //    "Mono" => StereoCoercion.Mono,
                    //    _ => StereoCoercion.None,
                    //};

                    //ok = coerce != StereoCoercion.None;
                    //}
                    //else
                    //{
                    //    coerce = StereoCoercion.Mono;
                    //    _logger.Info($"Autoconvert {baseFn} to mono");
                    //}
                }
                //else // mono
                //{
                //    coerce = StereoCoercion.None;
                //}

                //if(ok)
                //{
                //    var tmod = coerce switch
                //    {
                //        StereoCoercion.Right => " RIGHT",
                //        StereoCoercion.Left => " LEFT",
                //        StereoCoercion.Mono => " MONO",
                //        _ => "",
                //    };

                //    var prov = new ClipSampleProvider(fn, coerce);
                //    cled = new(prov, fn);

                //// Is this already open?
                //var tabName = baseFn + tmod;
                //TabPage? seltab = null;
                //foreach (TabPage tab in TabControl.TabPages)
                //{
                //    if (tab.Text == tabName)
                //    {
                //        seltab = tab;
                //        TabControl.SelectedTab = seltab;
                //        break;
                //    }
                //}

                //if (seltab is null) // new tab
                //{
                //    using (new WaitCursor())
                //    {
                //        var prov = new ClipSampleProvider(fn, coerce);
                //        CreateTab(prov, tabName, fn);
                //    }
                //}
                //}

                //if (ok)
                //{
                //    _settings.UpdateMru(fn);

                //    if (_settings.Autoplay)
                //    {
                //        UpdateState(AppState.Rewind);
                //        UpdateState(AppState.Play);
                //    }
                //}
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
        /// Save the clip to file.
        /// </summary>
        /// <param name="fn">The file to save to.</param>
        /// <returns>Status.</returns>
        //bool SaveClip(ClipEditor? cled, string fn)
        bool SaveClip(string fn)
        {
            bool ok = false;

            try
            {
                using SaveFileDialog saveDlg = new()
                {
                    Filter = $"Audio Files|{AudioLibConfig.AudioFileTypes}",
                    Title = "Save as file"
                };

                if (saveDlg.ShowDialog() == DialogResult.OK)
                {
                    //SaveClip(cled, saveDlg.FileName);
                }

                // WaveFileWriter.CreateWaveFile(fn, cled.SampleProvider.ToWaveProvider());
            }
            catch (Exception e)
            {
                _logger.Error($"Couldn't save {fn}: {e.Message}");
            }

            UpdateUi();

            return ok;
        }

        ///// <summary>
        ///// General closer/saver.
        ///// </summary>
        ///// <param name="all">Close all if true otherwise just the current selected.</param>
        //void Close(bool all)
        //{
        //    if (all)
        //    {
        //        while (TabControl.TabCount > 0)
        //        {
        //            CloseTab(TabControl.TabPages[0]);
        //        }
        //    }
        //    else if (TabControl.TabCount > 0)
        //    {
        //        CloseTab(TabControl.SelectedTab!);
        //    }

        //    // Local function.
        //    void CloseTab(TabPage page)
        //    {
        //        bool closeIt = true;

        //        if (page.Text.Contains(DIRTY_FILE_IND))
        //        {
        //            // Ask to save.
        //            var res = MessageBox.Show($"Clip {page.Text.Replace(DIRTY_FILE_IND, "")} has unsaved changes. Do you want to save it?",
        //                "Close Clip", MessageBoxButtons.YesNoCancel);

        //            switch(res)
        //            {
        //                case DialogResult.Yes:
        //                    SaveClipAs(ActiveClipEditor());
        //                    break;

        //                case DialogResult.No:
        //                    // Don't save file.
        //                    break;

        //                case DialogResult.Cancel:
        //                    closeIt = false;
        //                    break;
        //            }
        //        }

        //        if (closeIt)
        //        {
        //            ActiveClipEditor()?.Dispose();
        //            TabControl.TabPages.Remove(page);
        //            page.Dispose();
        //        }
        //    }

        //    UpdateUi();
        //}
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

        #region Tab management
        ///// <summary>
        ///// Function to open a new tab.
        ///// </summary>
        ///// <param name="prov"></param>
        ///// <param name="fn"></param>
        ///// <param name="tabName"></param>
        //void CreateTab(ClipSampleProvider prov, string fn, string tabName)
        //{
        //    ClipEditor cled = new(prov, fn) { Dock = DockStyle.Fill, SelectionMode = _settings.SelectionMode };
        //    cled.UpdateSettings(_settings);
        //    cled.ServiceRequest += ClipEditor_ServiceRequest;
        //    _provSwap.SetInput(cled.SampleProvider);
        //    statusInfo.Text = cled.SampleProvider.ToString();

        //    TabPage page = new() { Text = tabName };
        //    page.Controls.Add(cled);
        //    TabControl.TabPages.Add(page);
        //    TabControl.SelectedTab = page;
        //}

        ///// <summary>
        ///// User changes tab of interest.
        ///// </summary>
        ///// <param name="sender"></param>
        ///// <param name="e"></param>
        //void TabControl_SelectedIndexChanged(object? sender, EventArgs e)
        //{
        //    UpdateState(AppState.Stop);

        //    var cled = ActiveClipEditor();
        //    if (cled is not null)
        //    {
        //        _provSwap.SetInput(cled.SampleProvider);
        //        statusInfo.Text = cled.SampleProvider.ToString();
        //    }
        //    else
        //    {
        //        _provSwap.SetInput(null);
        //        statusInfo.Text = "";
        //    }
        //}

        ///// <summary>
        ///// User wants to close this tab.
        ///// </summary>
        ///// <param name="sender"></param>
        ///// <param name="e"></param>
        //void TabControl_MouseDoubleClick(object? sender, MouseEventArgs e)
        //{
        //    for (int i = 0; i < TabControl.TabCount; ++i)
        //    {
        //        if (TabControl.GetTabRect(i).Contains(e.Location))
        //        {
        //            // Found it.
        //            Close(false);
        //            break;
        //        }
        //    }
        //}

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

        ///// <summary>
        ///// Clip editor wants main to do something for it.
        ///// </summary>
        ///// <param name="sender"></param>
        ///// <param name="e"></param>
        //void ClipEditor_ServiceRequest(object? sender, ClipEditor.ServiceRequestEventArgs e)
        //{
        //    var cled = sender as ClipEditor;

        //    switch (e.Request)
        //    {
        //        case ClipEditor.ServiceRequestType.Close:
        //            Close(false);
        //            break;

        //        case ClipEditor.ServiceRequestType.CopySelectionToNewClip:
        //            ClipSampleProvider clnew = new(cled!.SampleProvider, StereoCoercion.None);
        //            CreateTab(clnew, DIRTY_FILE_IND, DIRTY_FILE_IND);
        //            break;
        //    }
        //}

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

                //cled!.SelectionMode = _settings.SelectionMode;

                //_settings.SelectionMode = (WaveSelectionMode)cmbSelMode.SelectedItem;
                //foreach (TabPage tab in TabControl.TabPages)
                //{
                //    if (tab.Controls.Count > 0)
                //    {
                //        var cled = tab.Controls[0] as ClipEditor;
                //        cled!.SelectionMode = _settings.SelectionMode;
                //    }
                //}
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

        ///// <summary>
        ///// Helper function.
        ///// </summary>
        ///// <returns></returns>
        //TabPage? ActivePage()
        //{
        //    TabPage? page = TabControl.TabPages.Count > 0 ? TabControl.SelectedTab : null;
        //    return page;
        //}

        ///// <summary>
        ///// Helper function.
        ///// </summary>
        ///// <returns></returns>
        //ClipEditor? ActiveClipEditor()
        //{
        //    ClipEditor? cled = 
        //        TabControl.TabPages.Count > 0 && TabControl.SelectedTab!.Controls.Count > 0 ?
        //        TabControl.SelectedTab.Controls[0] as ClipEditor :
        //        null;
        //    return cled;
        //}
        #endregion
    }
}
