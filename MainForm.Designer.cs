namespace Wavicler
{
    partial class MainForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            MenuStrip = new System.Windows.Forms.MenuStrip();
            FileMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            OpenMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            RecentMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator3 = new System.Windows.Forms.ToolStripSeparator();
            SaveAsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator2 = new System.Windows.Forms.ToolStripSeparator();
            CloseMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            CloseAllMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator1 = new System.Windows.Forms.ToolStripSeparator();
            ExitMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ToolsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ResampleMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            SplitStereoMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ToMonoMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            toolStripSeparator8 = new System.Windows.Forms.ToolStripSeparator();
            SettingsMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            AboutMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            ToolStrip = new System.Windows.Forms.ToolStrip();
            btnAutoplay = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator5 = new System.Windows.Forms.ToolStripSeparator();
            btnLoop = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator6 = new System.Windows.Forms.ToolStripSeparator();
            sldVolume = new Ephemera.NBagOfUis.ToolStripSlider();
            toolStripSeparator7 = new System.Windows.Forms.ToolStripSeparator();
            btnPlay = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator9 = new System.Windows.Forms.ToolStripSeparator();
            btnRewind = new System.Windows.Forms.ToolStripButton();
            toolStripSeparator11 = new System.Windows.Forms.ToolStripSeparator();
            toolStripLabel1 = new System.Windows.Forms.ToolStripLabel();
            txtBPM = new System.Windows.Forms.ToolStripTextBox();
            toolStripSeparator12 = new System.Windows.Forms.ToolStripSeparator();
            toolStripLabel2 = new System.Windows.Forms.ToolStripLabel();
            cmbSelMode = new System.Windows.Forms.ToolStripComboBox();
            toolStripSeparator4 = new System.Windows.Forms.ToolStripSeparator();
            toolStripLabel3 = new System.Windows.Forms.ToolStripLabel();
            cmbSnap = new System.Windows.Forms.ToolStripComboBox();
            toolStripSeparator10 = new System.Windows.Forms.ToolStripSeparator();
            toolTip = new System.Windows.Forms.ToolTip(components);
            ftree = new Ephemera.NBagOfUis.FilTree();
            statusStrip = new System.Windows.Forms.StatusStrip();
            statusInfo = new System.Windows.Forms.ToolStripStatusLabel();
            tvInfo = new Ephemera.NBagOfUis.TextViewer();
            timer = new System.Windows.Forms.Timer(components);
            timeBar = new Ephemera.AudioLib.TimeBar();
            wvData = new Ephemera.AudioLib.WaveViewer();
            MenuStrip.SuspendLayout();
            ToolStrip.SuspendLayout();
            statusStrip.SuspendLayout();
            SuspendLayout();
            // 
            // MenuStrip
            // 
            MenuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            MenuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { FileMenuItem, ToolsMenuItem });
            MenuStrip.Location = new System.Drawing.Point(0, 0);
            MenuStrip.MdiWindowListItem = FileMenuItem;
            MenuStrip.Name = "MenuStrip";
            MenuStrip.Size = new System.Drawing.Size(1242, 28);
            MenuStrip.TabIndex = 0;
            MenuStrip.Text = "menuStrip";
            // 
            // FileMenuItem
            // 
            FileMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { OpenMenuItem, RecentMenuItem, toolStripSeparator3, SaveAsMenuItem, toolStripSeparator2, CloseMenuItem, CloseAllMenuItem, toolStripSeparator1, ExitMenuItem });
            FileMenuItem.Name = "FileMenuItem";
            FileMenuItem.Size = new System.Drawing.Size(46, 24);
            FileMenuItem.Text = "File";
            // 
            // OpenMenuItem
            // 
            OpenMenuItem.Name = "OpenMenuItem";
            OpenMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.O;
            OpenMenuItem.Size = new System.Drawing.Size(246, 26);
            OpenMenuItem.Text = "Open";
            // 
            // RecentMenuItem
            // 
            RecentMenuItem.Name = "RecentMenuItem";
            RecentMenuItem.Size = new System.Drawing.Size(246, 26);
            RecentMenuItem.Text = "Recent";
            // 
            // toolStripSeparator3
            // 
            toolStripSeparator3.Name = "toolStripSeparator3";
            toolStripSeparator3.Size = new System.Drawing.Size(243, 6);
            // 
            // SaveAsMenuItem
            // 
            SaveAsMenuItem.Name = "SaveAsMenuItem";
            SaveAsMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.S;
            SaveAsMenuItem.Size = new System.Drawing.Size(246, 26);
            SaveAsMenuItem.Text = "Save As";
            // 
            // toolStripSeparator2
            // 
            toolStripSeparator2.Name = "toolStripSeparator2";
            toolStripSeparator2.Size = new System.Drawing.Size(243, 6);
            // 
            // CloseMenuItem
            // 
            CloseMenuItem.Name = "CloseMenuItem";
            CloseMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.W;
            CloseMenuItem.Size = new System.Drawing.Size(246, 26);
            CloseMenuItem.Text = "Close";
            // 
            // CloseAllMenuItem
            // 
            CloseAllMenuItem.Name = "CloseAllMenuItem";
            CloseAllMenuItem.ShortcutKeys = System.Windows.Forms.Keys.Control | System.Windows.Forms.Keys.Shift | System.Windows.Forms.Keys.W;
            CloseAllMenuItem.Size = new System.Drawing.Size(246, 26);
            CloseAllMenuItem.Text = "Close All";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new System.Drawing.Size(243, 6);
            // 
            // ExitMenuItem
            // 
            ExitMenuItem.Name = "ExitMenuItem";
            ExitMenuItem.Size = new System.Drawing.Size(246, 26);
            ExitMenuItem.Text = "Exit";
            // 
            // ToolsMenuItem
            // 
            ToolsMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] { ResampleMenuItem, SplitStereoMenuItem, ToMonoMenuItem, toolStripSeparator8, SettingsMenuItem, AboutMenuItem });
            ToolsMenuItem.Name = "ToolsMenuItem";
            ToolsMenuItem.Size = new System.Drawing.Size(58, 24);
            ToolsMenuItem.Text = "Tools";
            // 
            // ResampleMenuItem
            // 
            ResampleMenuItem.Name = "ResampleMenuItem";
            ResampleMenuItem.Size = new System.Drawing.Size(231, 26);
            ResampleMenuItem.Text = "Resample File";
            // 
            // SplitStereoMenuItem
            // 
            SplitStereoMenuItem.Name = "SplitStereoMenuItem";
            SplitStereoMenuItem.Size = new System.Drawing.Size(231, 26);
            SplitStereoMenuItem.Text = "Split Stereo File";
            // 
            // ToMonoMenuItem
            // 
            ToMonoMenuItem.Name = "ToMonoMenuItem";
            ToMonoMenuItem.Size = new System.Drawing.Size(231, 26);
            ToMonoMenuItem.Text = "Convert File to Mono";
            // 
            // toolStripSeparator8
            // 
            toolStripSeparator8.Name = "toolStripSeparator8";
            toolStripSeparator8.Size = new System.Drawing.Size(228, 6);
            // 
            // SettingsMenuItem
            // 
            SettingsMenuItem.Name = "SettingsMenuItem";
            SettingsMenuItem.Size = new System.Drawing.Size(231, 26);
            SettingsMenuItem.Text = "Settings";
            // 
            // AboutMenuItem
            // 
            AboutMenuItem.Name = "AboutMenuItem";
            AboutMenuItem.Size = new System.Drawing.Size(231, 26);
            AboutMenuItem.Text = "About";
            // 
            // ToolStrip
            // 
            ToolStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            ToolStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { btnAutoplay, toolStripSeparator5, btnLoop, toolStripSeparator6, sldVolume, toolStripSeparator7, btnPlay, toolStripSeparator9, btnRewind, toolStripSeparator11, toolStripLabel1, txtBPM, toolStripSeparator12, toolStripLabel2, cmbSelMode, toolStripSeparator4, toolStripLabel3, cmbSnap, toolStripSeparator10 });
            ToolStrip.Location = new System.Drawing.Point(0, 28);
            ToolStrip.Name = "ToolStrip";
            ToolStrip.Size = new System.Drawing.Size(1242, 43);
            ToolStrip.TabIndex = 1;
            ToolStrip.Text = "toolStrip";
            // 
            // btnAutoplay
            // 
            btnAutoplay.AutoSize = false;
            btnAutoplay.CheckOnClick = true;
            btnAutoplay.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            btnAutoplay.Image = Properties.Resources.glyphicons_221_play_button;
            btnAutoplay.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            btnAutoplay.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnAutoplay.Name = "btnAutoplay";
            btnAutoplay.Size = new System.Drawing.Size(40, 40);
            btnAutoplay.Text = "toolStripButton1";
            btnAutoplay.ToolTipText = "Autoplay the selection";
            // 
            // toolStripSeparator5
            // 
            toolStripSeparator5.Name = "toolStripSeparator5";
            toolStripSeparator5.Size = new System.Drawing.Size(6, 43);
            // 
            // btnLoop
            // 
            btnLoop.AutoSize = false;
            btnLoop.CheckOnClick = true;
            btnLoop.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            btnLoop.Image = Properties.Resources.glyphicons_82_refresh;
            btnLoop.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            btnLoop.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnLoop.Name = "btnLoop";
            btnLoop.Size = new System.Drawing.Size(40, 40);
            btnLoop.Text = "toolStripButton1";
            btnLoop.ToolTipText = "Loop forever";
            // 
            // toolStripSeparator6
            // 
            toolStripSeparator6.Name = "toolStripSeparator6";
            toolStripSeparator6.Size = new System.Drawing.Size(6, 43);
            // 
            // sldVolume
            // 
            sldVolume.AccessibleName = "sldVolume";
            sldVolume.AutoSize = false;
            sldVolume.BorderStyle = System.Windows.Forms.BorderStyle.None;
            sldVolume.DrawColor = System.Drawing.Color.White;
            sldVolume.Label = "Volume";
            sldVolume.Maximum = 2D;
            sldVolume.Minimum = 0D;
            sldVolume.Name = "sldVolume";
            sldVolume.Resolution = 0.05D;
            sldVolume.Size = new System.Drawing.Size(120, 40);
            sldVolume.Text = "vol";
            sldVolume.ToolTipText = "Master volume";
            // 
            // toolStripSeparator7
            // 
            toolStripSeparator7.Name = "toolStripSeparator7";
            toolStripSeparator7.Size = new System.Drawing.Size(6, 43);
            // 
            // btnPlay
            // 
            btnPlay.AutoSize = false;
            btnPlay.CheckOnClick = true;
            btnPlay.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            btnPlay.Image = Properties.Resources.glyphicons_174_play;
            btnPlay.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            btnPlay.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnPlay.Name = "btnPlay";
            btnPlay.Size = new System.Drawing.Size(40, 40);
            btnPlay.Text = "toolStripButton1";
            btnPlay.ToolTipText = "Play or stop";
            // 
            // toolStripSeparator9
            // 
            toolStripSeparator9.Name = "toolStripSeparator9";
            toolStripSeparator9.Size = new System.Drawing.Size(6, 43);
            // 
            // btnRewind
            // 
            btnRewind.AutoSize = false;
            btnRewind.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Image;
            btnRewind.Image = Properties.Resources.glyphicons_173_rewind;
            btnRewind.ImageScaling = System.Windows.Forms.ToolStripItemImageScaling.None;
            btnRewind.ImageTransparentColor = System.Drawing.Color.Magenta;
            btnRewind.Name = "btnRewind";
            btnRewind.Size = new System.Drawing.Size(40, 40);
            btnRewind.Text = "toolStripButton1";
            btnRewind.ToolTipText = "Rewind";
            // 
            // toolStripSeparator11
            // 
            toolStripSeparator11.Name = "toolStripSeparator11";
            toolStripSeparator11.Size = new System.Drawing.Size(6, 43);
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new System.Drawing.Size(42, 40);
            toolStripLabel1.Text = "BPM:";
            // 
            // txtBPM
            // 
            txtBPM.AutoSize = false;
            txtBPM.Name = "txtBPM";
            txtBPM.Size = new System.Drawing.Size(70, 43);
            txtBPM.ToolTipText = "BPM for beat mode";
            // 
            // toolStripSeparator12
            // 
            toolStripSeparator12.Name = "toolStripSeparator12";
            toolStripSeparator12.Size = new System.Drawing.Size(6, 43);
            // 
            // toolStripLabel2
            // 
            toolStripLabel2.Name = "toolStripLabel2";
            toolStripLabel2.Size = new System.Drawing.Size(52, 40);
            toolStripLabel2.Text = "Select:";
            // 
            // cmbSelMode
            // 
            cmbSelMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbSelMode.Name = "cmbSelMode";
            cmbSelMode.Size = new System.Drawing.Size(90, 43);
            cmbSelMode.ToolTipText = "Selection mode";
            // 
            // toolStripSeparator4
            // 
            toolStripSeparator4.Name = "toolStripSeparator4";
            toolStripSeparator4.Size = new System.Drawing.Size(6, 43);
            // 
            // toolStripLabel3
            // 
            toolStripLabel3.Name = "toolStripLabel3";
            toolStripLabel3.Size = new System.Drawing.Size(45, 40);
            toolStripLabel3.Text = "Snap:";
            // 
            // cmbSnap
            // 
            cmbSnap.Name = "cmbSnap";
            cmbSnap.Size = new System.Drawing.Size(80, 43);
            // 
            // toolStripSeparator10
            // 
            toolStripSeparator10.Name = "toolStripSeparator10";
            toolStripSeparator10.Size = new System.Drawing.Size(6, 43);
            // 
            // ftree
            // 
            ftree.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left;
            ftree.Location = new System.Drawing.Point(8, 80);
            ftree.Margin = new System.Windows.Forms.Padding(3, 5, 3, 5);
            ftree.Name = "ftree";
            ftree.Size = new System.Drawing.Size(435, 379);
            ftree.TabIndex = 89;
            toolTip.SetToolTip(ftree, "File selection");
            ftree.FileSelected += Navigator_FileSelected;
            // 
            // statusStrip
            // 
            statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] { statusInfo });
            statusStrip.Location = new System.Drawing.Point(0, 550);
            statusStrip.Name = "statusStrip";
            statusStrip.Size = new System.Drawing.Size(1242, 26);
            statusStrip.TabIndex = 91;
            statusStrip.Text = "statusStrip1";
            // 
            // statusInfo
            // 
            statusInfo.Name = "statusInfo";
            statusInfo.Size = new System.Drawing.Size(151, 20);
            statusInfo.Text = "toolStripStatusLabel1";
            // 
            // tvInfo
            // 
            tvInfo.Anchor = System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            tvInfo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            tvInfo.Location = new System.Drawing.Point(8, 467);
            tvInfo.MatchUseBackground = true;
            tvInfo.MaxText = 5000;
            tvInfo.Name = "tvInfo";
            tvInfo.Prompt = "> ";
            tvInfo.Size = new System.Drawing.Size(1230, 80);
            tvInfo.TabIndex = 92;
            tvInfo.TabStop = false;
            tvInfo.WordWrap = true;
            // 
            // timeBar
            // 
            timeBar.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            timeBar.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            timeBar.Location = new System.Drawing.Point(449, 80);
            timeBar.Name = "timeBar";
            timeBar.Size = new System.Drawing.Size(789, 49);
            timeBar.TabIndex = 93;
            toolTip.SetToolTip(timeBar, "Zoom zoom");
            // 
            // wvData
            // 
            wvData.Anchor = System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom | System.Windows.Forms.AnchorStyles.Left | System.Windows.Forms.AnchorStyles.Right;
            wvData.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            wvData.Location = new System.Drawing.Point(449, 136);
            wvData.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            wvData.Name = "wvData";
            wvData.Size = new System.Drawing.Size(789, 323);
            wvData.TabIndex = 94;
            // 
            // MainForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1242, 576);
            Controls.Add(wvData);
            Controls.Add(timeBar);
            Controls.Add(statusStrip);
            Controls.Add(ToolStrip);
            Controls.Add(MenuStrip);
            Controls.Add(tvInfo);
            Controls.Add(ftree);
            MainMenuStrip = MenuStrip;
            Name = "MainForm";
            Text = "MainForm";
            MenuStrip.ResumeLayout(false);
            MenuStrip.PerformLayout();
            ToolStrip.ResumeLayout(false);
            ToolStrip.PerformLayout();
            statusStrip.ResumeLayout(false);
            statusStrip.PerformLayout();
            ResumeLayout(false);
            PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ToolStrip ToolStrip;
        private System.Windows.Forms.MenuStrip MenuStrip;
        //private System.Windows.Forms.TabControl TabControl;
        //private System.Windows.Forms.TabPage tabPage1;
        private System.Windows.Forms.ToolStripStatusLabel statusInfo;
        private System.Windows.Forms.StatusStrip statusStrip;

        private Ephemera.NBagOfUis.FilTree ftree;
        private Ephemera.NBagOfUis.TextViewer tvInfo;
        private Ephemera.NBagOfUis.ToolStripSlider sldVolume;

        private System.Windows.Forms.ToolStripMenuItem FileMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ToolsMenuItem;
        private System.Windows.Forms.ToolStripMenuItem AboutMenuItem;
        private System.Windows.Forms.ToolStripMenuItem SettingsMenuItem;
        private System.Windows.Forms.ToolStripMenuItem OpenMenuItem;
        private System.Windows.Forms.ToolStripMenuItem RecentMenuItem;
        private System.Windows.Forms.ToolStripMenuItem CloseMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ExitMenuItem;
        private System.Windows.Forms.ToolStripMenuItem CloseAllMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ResampleMenuItem;
        private System.Windows.Forms.ToolStripMenuItem SplitStereoMenuItem;
        private System.Windows.Forms.ToolStripMenuItem ToMonoMenuItem;
        private System.Windows.Forms.ToolStripMenuItem SaveAsMenuItem;

        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator3;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator2;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator4;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator5;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator6;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator7;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator8;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator9;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator11;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator12;

        private System.Windows.Forms.ToolStripLabel toolStripLabel1;
        private System.Windows.Forms.ToolStripLabel toolStripLabel2;

        private System.Windows.Forms.ToolStripTextBox txtBPM;
        private System.Windows.Forms.ToolStripButton btnPlay;
        private System.Windows.Forms.ToolStripComboBox cmbSelMode;
        private System.Windows.Forms.ToolStripButton btnAutoplay;
        private System.Windows.Forms.ToolStripButton btnLoop;
        private System.Windows.Forms.ToolStripButton btnRewind;
        private System.Windows.Forms.Timer timer;
        private System.Windows.Forms.ToolStripLabel toolStripLabel3;
        private System.Windows.Forms.ToolStripComboBox cmbSnap;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator10;
        private Ephemera.AudioLib.TimeBar timeBar;
        private Ephemera.AudioLib.WaveViewer wvData;
    }
}