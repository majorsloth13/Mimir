namespace Mimir
{
    partial class progressBar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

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
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            progressBar1 = new ProgressBar();
            llblETA = new Label();
            lblStatus = new Label();
            btnCancel = new Button();
            SuspendLayout();
            // 
            // progressBar1
            // 
            progressBar1.Location = new Point(112, 124);
            progressBar1.Name = "progressBar1";
            progressBar1.Size = new Size(570, 67);
            progressBar1.TabIndex = 0;
            // 
            // llblETA
            // 
            llblETA.AutoSize = true;
            llblETA.Location = new Point(135, 106);
            llblETA.Name = "llblETA";
            llblETA.Size = new Size(69, 15);
            llblETA.TabIndex = 1;
            llblETA.Text = "ETA: --:--:--";
            llblETA.Click += llblETA_Click;
            // 
            // lblStatus
            // 
            lblStatus.AutoSize = true;
            lblStatus.Location = new Point(112, 91);
            lblStatus.Name = "lblStatus";
            lblStatus.Size = new Size(57, 15);
            lblStatus.TabIndex = 2;
            lblStatus.Text = "Waiting...";
            lblStatus.Click += lblStatus_Click;
            // 
            // btnCancel
            // 
            btnCancel.BackColor = Color.Firebrick;
            btnCancel.Location = new Point(677, 273);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new Size(75, 23);
            btnCancel.TabIndex = 3;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = false;
            // 
            // progressBar
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 324);
            Controls.Add(btnCancel);
            Controls.Add(lblStatus);
            Controls.Add(llblETA);
            Controls.Add(progressBar1);
            Name = "progressBar";
            Text = "Progress Bar";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private ProgressBar progressBar1;
        private Label llblETA;
        private Label lblStatus;
        private Button btnCancel;
    }
}