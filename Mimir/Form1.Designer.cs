namespace Mimir
{
    partial class Mimir
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            tabSettings = new TabPage();
            grpDisplay = new GroupBox();
            chkAutoClearLog = new CheckBox();
            chkShowTooltips = new CheckBox();
            grpBehavior = new GroupBox();
            chkContinueOnError = new CheckBox();
            chkPlaySound = new CheckBox();
            chkOpenFolder = new CheckBox();
            cmbCookieBrowser = new ComboBox();
            grpSubfolders = new GroupBox();
            btnInstagramBrowsePath = new Button();
            btnTikTokBrowsePath = new Button();
            btnRedditBrowsePath = new Button();
            btnTwitterBrowsePath = new Button();
            btnYouTubeBrowsePath = new Button();
            txtInstagramPath = new TextBox();
            txtTikTokPath = new TextBox();
            txtRedditPath = new TextBox();
            txtTwitterPath = new TextBox();
            txtYouTubePath = new TextBox();
            lblInstagramPath = new Label();
            lblTikTokPath = new Label();
            lblRedditPath = new Label();
            lblTwitterPath = new Label();
            lblYouTubePath = new Label();
            chkUseSubFolders = new CheckBox();
            btnBrowsePath = new Button();
            txtDownloadPath = new TextBox();
            lblDownloadPath = new Label();
            tabMain = new TabPage();
            inputBox = new TextBox();
            outputBox = new TextBox();
            txtUrls = new TextBox();
            lstStatus = new ListBox();
            btnStart = new Button();
            chkConvertWebP = new CheckBox();
            chkUnlimited = new CheckBox();
            numCap = new NumericUpDown();
            numDelay = new NumericUpDown();
            cmbFormat = new ComboBox();
            tabControl1 = new TabControl();
            tabConverters = new TabPage();
            tabSettings.SuspendLayout();
            grpDisplay.SuspendLayout();
            grpBehavior.SuspendLayout();
            grpSubfolders.SuspendLayout();
            tabMain.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDelay).BeginInit();
            tabControl1.SuspendLayout();
            SuspendLayout();
            // 
            // tabSettings
            // 
            tabSettings.Controls.Add(grpDisplay);
            tabSettings.Controls.Add(grpBehavior);
            tabSettings.Controls.Add(cmbCookieBrowser);
            tabSettings.Controls.Add(grpSubfolders);
            tabSettings.Controls.Add(chkUseSubFolders);
            tabSettings.Controls.Add(btnBrowsePath);
            tabSettings.Controls.Add(txtDownloadPath);
            tabSettings.Controls.Add(lblDownloadPath);
            tabSettings.Location = new Point(4, 24);
            tabSettings.Name = "tabSettings";
            tabSettings.Padding = new Padding(3);
            tabSettings.Size = new Size(1035, 642);
            tabSettings.TabIndex = 1;
            tabSettings.Text = "Settings";
            tabSettings.UseVisualStyleBackColor = true;
            tabSettings.Click += tabSettings_Click;
            // 
            // grpDisplay
            // 
            grpDisplay.Controls.Add(chkAutoClearLog);
            grpDisplay.Controls.Add(chkShowTooltips);
            grpDisplay.Location = new Point(535, 200);
            grpDisplay.Name = "grpDisplay";
            grpDisplay.Size = new Size(458, 100);
            grpDisplay.TabIndex = 9;
            grpDisplay.TabStop = false;
            grpDisplay.Text = "Display";
            // 
            // chkAutoClearLog
            // 
            chkAutoClearLog.AutoSize = true;
            chkAutoClearLog.Checked = true;
            chkAutoClearLog.CheckState = CheckState.Checked;
            chkAutoClearLog.Location = new Point(10, 49);
            chkAutoClearLog.Name = "chkAutoClearLog";
            chkAutoClearLog.Size = new Size(200, 19);
            chkAutoClearLog.TabIndex = 1;
            chkAutoClearLog.Text = "Auto-clear log before each batch";
            chkAutoClearLog.UseVisualStyleBackColor = true;
            // 
            // chkShowTooltips
            // 
            chkShowTooltips.AutoSize = true;
            chkShowTooltips.Checked = true;
            chkShowTooltips.CheckState = CheckState.Checked;
            chkShowTooltips.Location = new Point(9, 24);
            chkShowTooltips.Name = "chkShowTooltips";
            chkShowTooltips.Size = new Size(160, 19);
            chkShowTooltips.TabIndex = 0;
            chkShowTooltips.Text = "Show tooltips for settings";
            chkShowTooltips.UseVisualStyleBackColor = true;
            // 
            // grpBehavior
            // 
            grpBehavior.Controls.Add(chkContinueOnError);
            grpBehavior.Controls.Add(chkPlaySound);
            grpBehavior.Controls.Add(chkOpenFolder);
            grpBehavior.Location = new Point(535, 90);
            grpBehavior.Name = "grpBehavior";
            grpBehavior.Size = new Size(458, 100);
            grpBehavior.TabIndex = 8;
            grpBehavior.TabStop = false;
            grpBehavior.Text = "Behavior";
            // 
            // chkContinueOnError
            // 
            chkContinueOnError.AutoSize = true;
            chkContinueOnError.Location = new Point(10, 74);
            chkContinueOnError.Name = "chkContinueOnError";
            chkContinueOnError.Size = new Size(253, 19);
            chkContinueOnError.TabIndex = 2;
            chkContinueOnError.Text = "Continue downloading even if an item fails";
            chkContinueOnError.UseVisualStyleBackColor = true;
            // 
            // chkPlaySound
            // 
            chkPlaySound.AutoSize = true;
            chkPlaySound.Checked = true;
            chkPlaySound.CheckState = CheckState.Checked;
            chkPlaySound.Location = new Point(10, 49);
            chkPlaySound.Name = "chkPlaySound";
            chkPlaySound.Size = new Size(207, 19);
            chkPlaySound.TabIndex = 1;
            chkPlaySound.Text = "Play sound when batch completes";
            chkPlaySound.UseVisualStyleBackColor = true;
            // 
            // chkOpenFolder
            // 
            chkOpenFolder.AutoSize = true;
            chkOpenFolder.Checked = true;
            chkOpenFolder.CheckState = CheckState.Checked;
            chkOpenFolder.Location = new Point(9, 24);
            chkOpenFolder.Name = "chkOpenFolder";
            chkOpenFolder.Size = new Size(237, 19);
            chkOpenFolder.TabIndex = 0;
            chkOpenFolder.Text = "Open Folder After Download Completes";
            chkOpenFolder.UseVisualStyleBackColor = true;
            chkOpenFolder.CheckedChanged += chkOpenFolder_CheckedChanged;
            // 
            // cmbCookieBrowser
            // 
            cmbCookieBrowser.FormattingEnabled = true;
            cmbCookieBrowser.Items.AddRange(new object[] { "Brave", "Chrome", "Edge", "Firefox", "LibreWolf", "MullvadBrowser", "Opera", "OperaGX" });
            cmbCookieBrowser.Location = new Point(42, 277);
            cmbCookieBrowser.Name = "cmbCookieBrowser";
            cmbCookieBrowser.Size = new Size(121, 23);
            cmbCookieBrowser.TabIndex = 7;
            cmbCookieBrowser.Text = "Browser";
            // 
            // grpSubfolders
            // 
            grpSubfolders.Controls.Add(btnInstagramBrowsePath);
            grpSubfolders.Controls.Add(btnTikTokBrowsePath);
            grpSubfolders.Controls.Add(btnRedditBrowsePath);
            grpSubfolders.Controls.Add(btnTwitterBrowsePath);
            grpSubfolders.Controls.Add(btnYouTubeBrowsePath);
            grpSubfolders.Controls.Add(txtInstagramPath);
            grpSubfolders.Controls.Add(txtTikTokPath);
            grpSubfolders.Controls.Add(txtRedditPath);
            grpSubfolders.Controls.Add(txtTwitterPath);
            grpSubfolders.Controls.Add(txtYouTubePath);
            grpSubfolders.Controls.Add(lblInstagramPath);
            grpSubfolders.Controls.Add(lblTikTokPath);
            grpSubfolders.Controls.Add(lblRedditPath);
            grpSubfolders.Controls.Add(lblTwitterPath);
            grpSubfolders.Controls.Add(lblYouTubePath);
            grpSubfolders.Location = new Point(42, 90);
            grpSubfolders.Name = "grpSubfolders";
            grpSubfolders.Size = new Size(458, 169);
            grpSubfolders.TabIndex = 4;
            grpSubfolders.TabStop = false;
            grpSubfolders.Text = "Social Media Specific Dowload Locations";
            // 
            // btnInstagramBrowsePath
            // 
            btnInstagramBrowsePath.Location = new Point(302, 121);
            btnInstagramBrowsePath.Name = "btnInstagramBrowsePath";
            btnInstagramBrowsePath.Size = new Size(75, 23);
            btnInstagramBrowsePath.TabIndex = 17;
            btnInstagramBrowsePath.Text = "Browse...";
            btnInstagramBrowsePath.UseVisualStyleBackColor = true;
            // 
            // btnTikTokBrowsePath
            // 
            btnTikTokBrowsePath.Location = new Point(302, 96);
            btnTikTokBrowsePath.Name = "btnTikTokBrowsePath";
            btnTikTokBrowsePath.Size = new Size(75, 23);
            btnTikTokBrowsePath.TabIndex = 16;
            btnTikTokBrowsePath.Text = "Browse...";
            btnTikTokBrowsePath.UseVisualStyleBackColor = true;
            // 
            // btnRedditBrowsePath
            // 
            btnRedditBrowsePath.Location = new Point(302, 69);
            btnRedditBrowsePath.Name = "btnRedditBrowsePath";
            btnRedditBrowsePath.Size = new Size(75, 23);
            btnRedditBrowsePath.TabIndex = 15;
            btnRedditBrowsePath.Text = "Browse...";
            btnRedditBrowsePath.UseVisualStyleBackColor = true;
            // 
            // btnTwitterBrowsePath
            // 
            btnTwitterBrowsePath.Location = new Point(302, 43);
            btnTwitterBrowsePath.Name = "btnTwitterBrowsePath";
            btnTwitterBrowsePath.Size = new Size(75, 23);
            btnTwitterBrowsePath.TabIndex = 14;
            btnTwitterBrowsePath.Text = "Browse...";
            btnTwitterBrowsePath.UseVisualStyleBackColor = true;
            // 
            // btnYouTubeBrowsePath
            // 
            btnYouTubeBrowsePath.Location = new Point(302, 17);
            btnYouTubeBrowsePath.Name = "btnYouTubeBrowsePath";
            btnYouTubeBrowsePath.Size = new Size(75, 23);
            btnYouTubeBrowsePath.TabIndex = 11;
            btnYouTubeBrowsePath.Text = "Browse...";
            btnYouTubeBrowsePath.UseVisualStyleBackColor = true;
            // 
            // txtInstagramPath
            // 
            txtInstagramPath.Location = new Point(81, 121);
            txtInstagramPath.Name = "txtInstagramPath";
            txtInstagramPath.Size = new Size(205, 23);
            txtInstagramPath.TabIndex = 10;
            txtInstagramPath.TextChanged += textBox5_TextChanged;
            // 
            // txtTikTokPath
            // 
            txtTikTokPath.Location = new Point(81, 96);
            txtTikTokPath.Name = "txtTikTokPath";
            txtTikTokPath.Size = new Size(205, 23);
            txtTikTokPath.TabIndex = 9;
            // 
            // txtRedditPath
            // 
            txtRedditPath.Location = new Point(81, 69);
            txtRedditPath.Name = "txtRedditPath";
            txtRedditPath.Size = new Size(205, 23);
            txtRedditPath.TabIndex = 8;
            // 
            // txtTwitterPath
            // 
            txtTwitterPath.Location = new Point(81, 43);
            txtTwitterPath.Name = "txtTwitterPath";
            txtTwitterPath.Size = new Size(205, 23);
            txtTwitterPath.TabIndex = 7;
            // 
            // txtYouTubePath
            // 
            txtYouTubePath.Location = new Point(81, 18);
            txtYouTubePath.Name = "txtYouTubePath";
            txtYouTubePath.Size = new Size(205, 23);
            txtYouTubePath.TabIndex = 6;
            txtYouTubePath.TextChanged += textBox1_TextChanged_1;
            // 
            // lblInstagramPath
            // 
            lblInstagramPath.AutoSize = true;
            lblInstagramPath.Location = new Point(10, 129);
            lblInstagramPath.Name = "lblInstagramPath";
            lblInstagramPath.Size = new Size(60, 15);
            lblInstagramPath.TabIndex = 4;
            lblInstagramPath.Text = "Instagram";
            lblInstagramPath.Click += label5_Click;
            // 
            // lblTikTokPath
            // 
            lblTikTokPath.AutoSize = true;
            lblTikTokPath.Location = new Point(10, 104);
            lblTikTokPath.Name = "lblTikTokPath";
            lblTikTokPath.Size = new Size(42, 15);
            lblTikTokPath.TabIndex = 3;
            lblTikTokPath.Text = "TikTok";
            // 
            // lblRedditPath
            // 
            lblRedditPath.AutoSize = true;
            lblRedditPath.Location = new Point(10, 77);
            lblRedditPath.Name = "lblRedditPath";
            lblRedditPath.Size = new Size(41, 15);
            lblRedditPath.TabIndex = 2;
            lblRedditPath.Text = "Reddit";
            // 
            // lblTwitterPath
            // 
            lblTwitterPath.AutoSize = true;
            lblTwitterPath.Location = new Point(10, 51);
            lblTwitterPath.Name = "lblTwitterPath";
            lblTwitterPath.Size = new Size(43, 15);
            lblTwitterPath.TabIndex = 1;
            lblTwitterPath.Text = "Twitter";
            // 
            // lblYouTubePath
            // 
            lblYouTubePath.AutoSize = true;
            lblYouTubePath.Location = new Point(10, 26);
            lblYouTubePath.Name = "lblYouTubePath";
            lblYouTubePath.Size = new Size(54, 15);
            lblYouTubePath.TabIndex = 0;
            lblYouTubePath.Text = "YouTube";
            // 
            // chkUseSubFolders
            // 
            chkUseSubFolders.AutoSize = true;
            chkUseSubFolders.Location = new Point(517, 63);
            chkUseSubFolders.Name = "chkUseSubFolders";
            chkUseSubFolders.Size = new Size(218, 19);
            chkUseSubFolders.TabIndex = 3;
            chkUseSubFolders.Text = "Save in Social Media Specific Folders";
            chkUseSubFolders.UseVisualStyleBackColor = true;
            // 
            // btnBrowsePath
            // 
            btnBrowsePath.Location = new Point(425, 60);
            btnBrowsePath.Name = "btnBrowsePath";
            btnBrowsePath.Size = new Size(75, 23);
            btnBrowsePath.TabIndex = 2;
            btnBrowsePath.Text = "Browse...";
            btnBrowsePath.UseVisualStyleBackColor = true;
            // 
            // txtDownloadPath
            // 
            txtDownloadPath.Location = new Point(199, 61);
            txtDownloadPath.Name = "txtDownloadPath";
            txtDownloadPath.Size = new Size(220, 23);
            txtDownloadPath.TabIndex = 1;
            // 
            // lblDownloadPath
            // 
            lblDownloadPath.AutoSize = true;
            lblDownloadPath.Location = new Point(42, 64);
            lblDownloadPath.Name = "lblDownloadPath";
            lblDownloadPath.Size = new Size(151, 15);
            lblDownloadPath.TabIndex = 0;
            lblDownloadPath.Text = "Default Download Location";
            // 
            // tabMain
            // 
            tabMain.Controls.Add(inputBox);
            tabMain.Controls.Add(outputBox);
            tabMain.Controls.Add(txtUrls);
            tabMain.Controls.Add(lstStatus);
            tabMain.Controls.Add(btnStart);
            tabMain.Controls.Add(chkConvertWebP);
            tabMain.Controls.Add(chkUnlimited);
            tabMain.Controls.Add(numCap);
            tabMain.Controls.Add(numDelay);
            tabMain.Controls.Add(cmbFormat);
            tabMain.Location = new Point(4, 24);
            tabMain.Name = "tabMain";
            tabMain.Padding = new Padding(3);
            tabMain.Size = new Size(1035, 642);
            tabMain.TabIndex = 0;
            tabMain.Text = "Downloader";
            tabMain.UseVisualStyleBackColor = true;
            // 
            // inputBox
            // 
            inputBox.Location = new Point(72, 61);
            inputBox.Name = "inputBox";
            inputBox.Size = new Size(100, 23);
            inputBox.TabIndex = 19;
            inputBox.Text = "Input";
            // 
            // outputBox
            // 
            outputBox.Location = new Point(72, 360);
            outputBox.Name = "outputBox";
            outputBox.Size = new Size(100, 23);
            outputBox.TabIndex = 18;
            outputBox.Text = "Output";
            // 
            // txtUrls
            // 
            txtUrls.Location = new Point(72, 90);
            txtUrls.Multiline = true;
            txtUrls.Name = "txtUrls";
            txtUrls.ScrollBars = ScrollBars.Vertical;
            txtUrls.Size = new Size(890, 230);
            txtUrls.TabIndex = 10;
            // 
            // lstStatus
            // 
            lstStatus.FormattingEnabled = true;
            lstStatus.Location = new Point(72, 389);
            lstStatus.Name = "lstStatus";
            lstStatus.ScrollAlwaysVisible = true;
            lstStatus.Size = new Size(890, 229);
            lstStatus.TabIndex = 17;
            // 
            // btnStart
            // 
            btnStart.Location = new Point(417, 343);
            btnStart.Name = "btnStart";
            btnStart.Size = new Size(144, 23);
            btnStart.TabIndex = 16;
            btnStart.Text = "Start Batch Download";
            btnStart.UseVisualStyleBackColor = true;
            btnStart.Click += btnStart_Click;
            // 
            // chkConvertWebP
            // 
            chkConvertWebP.AutoSize = true;
            chkConvertWebP.Location = new Point(824, 28);
            chkConvertWebP.Name = "chkConvertWebP";
            chkConvertWebP.Size = new Size(138, 19);
            chkConvertWebP.TabIndex = 15;
            chkConvertWebP.Text = "Convert WebP to JPG";
            chkConvertWebP.UseVisualStyleBackColor = true;
            // 
            // chkUnlimited
            // 
            chkUnlimited.AutoSize = true;
            chkUnlimited.Location = new Point(395, 28);
            chkUnlimited.Name = "chkUnlimited";
            chkUnlimited.Size = new Size(102, 19);
            chkUnlimited.TabIndex = 14;
            chkUnlimited.Text = "Unlimited Cap";
            chkUnlimited.UseVisualStyleBackColor = true;
            // 
            // numCap
            // 
            numCap.Location = new Point(265, 24);
            numCap.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numCap.Name = "numCap";
            numCap.Size = new Size(120, 23);
            numCap.TabIndex = 13;
            numCap.Value = new decimal(new int[] { 20, 0, 0, 0 });
            // 
            // numDelay
            // 
            numDelay.Location = new Point(108, 24);
            numDelay.Maximum = new decimal(new int[] { 30, 0, 0, 0 });
            numDelay.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            numDelay.Name = "numDelay";
            numDelay.Size = new Size(120, 23);
            numDelay.TabIndex = 12;
            numDelay.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // cmbFormat
            // 
            cmbFormat.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbFormat.FormattingEnabled = true;
            cmbFormat.Items.AddRange(new object[] { "MP4 (Video+Audio)", "WebM (Video+Audio)", "MKV (Video+Audio)", "", "MP3 (Audio Only)", "M4A (Audio Only)", "AAC (Audio Only)", "FLAC (Audio Only)", "WAV  (Audio Only)", "", "JPG (Thumbnail)", "PNG (Thumbnail)", "WebP (Thumbnail)" });
            cmbFormat.Location = new Point(628, 28);
            cmbFormat.Name = "cmbFormat";
            cmbFormat.Size = new Size(171, 23);
            cmbFormat.TabIndex = 11;
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabMain);
            tabControl1.Controls.Add(tabConverters);
            tabControl1.Controls.Add(tabSettings);
            tabControl1.Location = new Point(0, 1);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1043, 670);
            tabControl1.TabIndex = 10;
            // 
            // tabConverters
            // 
            tabConverters.Location = new Point(4, 24);
            tabConverters.Name = "tabConverters";
            tabConverters.Padding = new Padding(3);
            tabConverters.Size = new Size(1035, 642);
            tabConverters.TabIndex = 2;
            tabConverters.Text = "Converters";
            tabConverters.UseVisualStyleBackColor = true;
            // 
            // Mimir
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1040, 669);
            Controls.Add(tabControl1);
            Name = "Mimir";
            Text = "Mimir";
            Load += Form1_Load_1;
            tabSettings.ResumeLayout(false);
            tabSettings.PerformLayout();
            grpDisplay.ResumeLayout(false);
            grpDisplay.PerformLayout();
            grpBehavior.ResumeLayout(false);
            grpBehavior.PerformLayout();
            grpSubfolders.ResumeLayout(false);
            grpSubfolders.PerformLayout();
            tabMain.ResumeLayout(false);
            tabMain.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCap).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDelay).EndInit();
            tabControl1.ResumeLayout(false);
            ResumeLayout(false);
        }

        #endregion

        private TabPage tabSettings;
        private GroupBox grpDisplay;
        private CheckBox chkAutoClearLog;
        private CheckBox chkShowTooltips;
        private GroupBox grpBehavior;
        private CheckBox chkContinueOnError;
        private CheckBox chkPlaySound;
        private CheckBox chkOpenFolder;
        private ComboBox cmbCookieBrowser;
        private GroupBox grpSubfolders;
        private Button btnInstagramBrowsePath;
        private Button btnTikTokBrowsePath;
        private Button btnRedditBrowsePath;
        private Button btnTwitterBrowsePath;
        private Button btnYouTubeBrowsePath;
        private TextBox txtInstagramPath;
        private TextBox txtTikTokPath;
        private TextBox txtRedditPath;
        private TextBox txtTwitterPath;
        private TextBox txtYouTubePath;
        private Label lblInstagramPath;
        private Label lblTikTokPath;
        private Label lblRedditPath;
        private Label lblTwitterPath;
        private Label lblYouTubePath;
        private CheckBox chkUseSubFolders;
        private Button btnBrowsePath;
        private TextBox txtDownloadPath;
        private Label lblDownloadPath;
        private TabPage tabMain;
        private TextBox inputBox;
        private TextBox outputBox;
        private TextBox txtUrls;
        private ListBox lstStatus;
        private Button btnStart;
        private CheckBox chkConvertWebP;
        private CheckBox chkUnlimited;
        private NumericUpDown numCap;
        private NumericUpDown numDelay;
        private ComboBox cmbFormat;
        private TabControl tabControl1;
        private TabPage tabConverters;
    }
}
