namespace Mimir
{
    partial class Form1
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
            tabControl1 = new TabControl();
            tabMain = new TabPage();
            tabSettings = new TabPage();
            inputBox = new TextBox();
            outputBox = new TextBox();
            lstStatus = new ListBox();
            btnStart = new Button();
            chkConvertWebP = new CheckBox();
            chkUnlimited = new CheckBox();
            numCap = new NumericUpDown();
            numDelay = new NumericUpDown();
            cmbFormat = new ComboBox();
            txtUrls = new TextBox();
            lblDownloadPath = new Label();
            txtDownloadPath = new TextBox();
            btnBrowsePath = new Button();
            chkUseSubFolders = new CheckBox();
            grpSubfolders = new GroupBox();
            lblYouTubePath = new Label();
            lblTwitterPath = new Label();
            lblRedditPath = new Label();
            lblTikTokPath = new Label();
            lblInstagramPath = new Label();
            lblRedGifPath = new Label();
            chkUseSensitiveSubFolders = new CheckBox();
            grpSensitiveSubFolders = new GroupBox();
            llblR34VideoPath = new Label();
            lblPHubPath = new Label();
            textBox1 = new TextBox();
            textBox2 = new TextBox();
            textBox3 = new TextBox();
            textBox4 = new TextBox();
            textBox5 = new TextBox();
            textBox6 = new TextBox();
            textBox7 = new TextBox();
            textBox8 = new TextBox();
            cmbCookieBrowser = new ComboBox();
            tabControl1.SuspendLayout();
            tabMain.SuspendLayout();
            tabSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numCap).BeginInit();
            ((System.ComponentModel.ISupportInitialize)numDelay).BeginInit();
            grpSubfolders.SuspendLayout();
            grpSensitiveSubFolders.SuspendLayout();
            SuspendLayout();
            // 
            // tabControl1
            // 
            tabControl1.Controls.Add(tabMain);
            tabControl1.Controls.Add(tabSettings);
            tabControl1.Location = new Point(0, 1);
            tabControl1.Name = "tabControl1";
            tabControl1.SelectedIndex = 0;
            tabControl1.Size = new Size(1043, 670);
            tabControl1.TabIndex = 10;
            // 
            // tabMain
            // 
            tabMain.Controls.Add(inputBox);
            tabMain.Controls.Add(outputBox);
            tabMain.Controls.Add(lstStatus);
            tabMain.Controls.Add(btnStart);
            tabMain.Controls.Add(chkConvertWebP);
            tabMain.Controls.Add(chkUnlimited);
            tabMain.Controls.Add(numCap);
            tabMain.Controls.Add(numDelay);
            tabMain.Controls.Add(cmbFormat);
            tabMain.Controls.Add(txtUrls);
            tabMain.Location = new Point(4, 24);
            tabMain.Name = "tabMain";
            tabMain.Padding = new Padding(3);
            tabMain.Size = new Size(1035, 642);
            tabMain.TabIndex = 0;
            tabMain.Text = "Downloader";
            tabMain.UseVisualStyleBackColor = true;
            // 
            // tabSettings
            // 
            tabSettings.Controls.Add(cmbCookieBrowser);
            tabSettings.Controls.Add(grpSensitiveSubFolders);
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
            // lstStatus
            // 
            lstStatus.FormattingEnabled = true;
            lstStatus.Location = new Point(72, 389);
            lstStatus.Name = "lstStatus";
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
            cmbFormat.Items.AddRange(new object[] { "MP4 (Video+Audio)", "MP3 (Audio Only)", "GIF (Animated)", "JPG (Thumbnail)", "PNG (Thumbnail)" });
            cmbFormat.Location = new Point(628, 28);
            cmbFormat.Name = "cmbFormat";
            cmbFormat.Size = new Size(171, 23);
            cmbFormat.TabIndex = 11;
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
            // lblDownloadPath
            // 
            lblDownloadPath.AutoSize = true;
            lblDownloadPath.Location = new Point(42, 64);
            lblDownloadPath.Name = "lblDownloadPath";
            lblDownloadPath.Size = new Size(151, 15);
            lblDownloadPath.TabIndex = 0;
            lblDownloadPath.Text = "Default Download Location";
            // 
            // txtDownloadPath
            // 
            txtDownloadPath.Location = new Point(199, 61);
            txtDownloadPath.Name = "txtDownloadPath";
            txtDownloadPath.Size = new Size(220, 23);
            txtDownloadPath.TabIndex = 1;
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
            // grpSubfolders
            // 
            grpSubfolders.Controls.Add(textBox5);
            grpSubfolders.Controls.Add(textBox4);
            grpSubfolders.Controls.Add(textBox3);
            grpSubfolders.Controls.Add(textBox2);
            grpSubfolders.Controls.Add(textBox1);
            grpSubfolders.Controls.Add(chkUseSensitiveSubFolders);
            grpSubfolders.Controls.Add(lblInstagramPath);
            grpSubfolders.Controls.Add(lblTikTokPath);
            grpSubfolders.Controls.Add(lblRedditPath);
            grpSubfolders.Controls.Add(lblTwitterPath);
            grpSubfolders.Controls.Add(lblYouTubePath);
            grpSubfolders.Location = new Point(42, 90);
            grpSubfolders.Name = "grpSubfolders";
            grpSubfolders.Size = new Size(458, 190);
            grpSubfolders.TabIndex = 4;
            grpSubfolders.TabStop = false;
            grpSubfolders.Text = "Social Media Specific Dowload Locations";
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
            // lblTwitterPath
            // 
            lblTwitterPath.AutoSize = true;
            lblTwitterPath.Location = new Point(10, 51);
            lblTwitterPath.Name = "lblTwitterPath";
            lblTwitterPath.Size = new Size(43, 15);
            lblTwitterPath.TabIndex = 1;
            lblTwitterPath.Text = "Twitter";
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
            // lblTikTokPath
            // 
            lblTikTokPath.AutoSize = true;
            lblTikTokPath.Location = new Point(10, 104);
            lblTikTokPath.Name = "lblTikTokPath";
            lblTikTokPath.Size = new Size(42, 15);
            lblTikTokPath.TabIndex = 3;
            lblTikTokPath.Text = "TikTok";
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
            // lblRedGifPath
            // 
            lblRedGifPath.AutoSize = true;
            lblRedGifPath.Location = new Point(17, 33);
            lblRedGifPath.Name = "lblRedGifPath";
            lblRedGifPath.Size = new Size(42, 15);
            lblRedGifPath.TabIndex = 5;
            lblRedGifPath.Text = "RedGif";
            lblRedGifPath.Click += label6_Click;
            // 
            // chkUseSensitiveSubFolders
            // 
            chkUseSensitiveSubFolders.AutoSize = true;
            chkUseSensitiveSubFolders.Location = new Point(10, 156);
            chkUseSensitiveSubFolders.Name = "chkUseSensitiveSubFolders";
            chkUseSensitiveSubFolders.Size = new Size(229, 19);
            chkUseSensitiveSubFolders.TabIndex = 5;
            chkUseSensitiveSubFolders.Text = "Sensitive Content Download Locations";
            chkUseSensitiveSubFolders.UseVisualStyleBackColor = true;
            // 
            // grpSensitiveSubFolders
            // 
            grpSensitiveSubFolders.Controls.Add(textBox8);
            grpSensitiveSubFolders.Controls.Add(textBox7);
            grpSensitiveSubFolders.Controls.Add(textBox6);
            grpSensitiveSubFolders.Controls.Add(lblPHubPath);
            grpSensitiveSubFolders.Controls.Add(llblR34VideoPath);
            grpSensitiveSubFolders.Controls.Add(lblRedGifPath);
            grpSensitiveSubFolders.Location = new Point(535, 83);
            grpSensitiveSubFolders.Name = "grpSensitiveSubFolders";
            grpSensitiveSubFolders.Size = new Size(458, 197);
            grpSensitiveSubFolders.TabIndex = 6;
            grpSensitiveSubFolders.TabStop = false;
            // 
            // llblR34VideoPath
            // 
            llblR34VideoPath.AutoSize = true;
            llblR34VideoPath.Location = new Point(17, 58);
            llblR34VideoPath.Name = "llblR34VideoPath";
            llblR34VideoPath.Size = new Size(72, 15);
            llblR34VideoPath.TabIndex = 6;
            llblR34VideoPath.Text = "Rule34Video";
            // 
            // lblPHubPath
            // 
            lblPHubPath.AutoSize = true;
            lblPHubPath.Location = new Point(17, 84);
            lblPHubPath.Name = "lblPHubPath";
            lblPHubPath.Size = new Size(55, 15);
            lblPHubPath.TabIndex = 7;
            lblPHubPath.Text = "PornHub";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(81, 18);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(205, 23);
            textBox1.TabIndex = 6;
            textBox1.TextChanged += textBox1_TextChanged_1;
            // 
            // textBox2
            // 
            textBox2.Location = new Point(81, 43);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(205, 23);
            textBox2.TabIndex = 7;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(81, 69);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(205, 23);
            textBox3.TabIndex = 8;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(81, 96);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(205, 23);
            textBox4.TabIndex = 9;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(81, 121);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(205, 23);
            textBox5.TabIndex = 10;
            textBox5.TextChanged += textBox5_TextChanged;
            // 
            // textBox6
            // 
            textBox6.Location = new Point(94, 25);
            textBox6.Name = "textBox6";
            textBox6.Size = new Size(205, 23);
            textBox6.TabIndex = 8;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(95, 50);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(204, 23);
            textBox7.TabIndex = 9;
            // 
            // textBox8
            // 
            textBox8.Location = new Point(95, 76);
            textBox8.Name = "textBox8";
            textBox8.Size = new Size(204, 23);
            textBox8.TabIndex = 10;
            // 
            // cmbCookieBrowser
            // 
            cmbCookieBrowser.FormattingEnabled = true;
            cmbCookieBrowser.Items.AddRange(new object[] { "Brave", "Chrome", "Edge", "Firefox", "LibreWolf", "MullvadBrowser", "Opera", "OperaGX" });
            cmbCookieBrowser.Location = new Point(42, 298);
            cmbCookieBrowser.Name = "cmbCookieBrowser";
            cmbCookieBrowser.Size = new Size(121, 23);
            cmbCookieBrowser.TabIndex = 7;
            cmbCookieBrowser.Text = "Browser";
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1040, 669);
            Controls.Add(tabControl1);
            Name = "Form1";
            Text = "Form1";
            tabControl1.ResumeLayout(false);
            tabMain.ResumeLayout(false);
            tabMain.PerformLayout();
            tabSettings.ResumeLayout(false);
            tabSettings.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)numCap).EndInit();
            ((System.ComponentModel.ISupportInitialize)numDelay).EndInit();
            grpSubfolders.ResumeLayout(false);
            grpSubfolders.PerformLayout();
            grpSensitiveSubFolders.ResumeLayout(false);
            grpSensitiveSubFolders.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabControl1;
        private TabPage tabMain;
        private TextBox inputBox;
        private TextBox outputBox;
        private ListBox lstStatus;
        private Button btnStart;
        private CheckBox chkConvertWebP;
        private CheckBox chkUnlimited;
        private NumericUpDown numCap;
        private NumericUpDown numDelay;
        private ComboBox cmbFormat;
        private TextBox txtUrls;
        private TabPage tabSettings;
        private Label lblDownloadPath;
        private TextBox txtDownloadPath;
        private CheckBox chkUseSubFolders;
        private Button btnBrowsePath;
        private GroupBox grpSubfolders;
        private Label lblInstagramPath;
        private Label lblTikTokPath;
        private Label lblRedditPath;
        private Label lblTwitterPath;
        private Label lblYouTubePath;
        private Label lblRedGifPath;
        private GroupBox grpSensitiveSubFolders;
        private Label llblR34VideoPath;
        private CheckBox chkUseSensitiveSubFolders;
        private Label lblPHubPath;
        private TextBox textBox1;
        private TextBox textBox8;
        private TextBox textBox7;
        private TextBox textBox6;
        private TextBox textBox5;
        private TextBox textBox4;
        private TextBox textBox3;
        private TextBox textBox2;
        private ComboBox cmbCookieBrowser;
    }
}
