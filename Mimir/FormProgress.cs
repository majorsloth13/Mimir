using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Text;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Mimir
{
    public partial class FormProgress : Form
    {
        private DateTime startTime;
        private int totalItems;
        private int processedItems;
        private bool isCancelled = false;

        public FormProgress(int total)
        {
            InitializeComponent();
            this.StartPosition = FormStartPosition.CenterParent;
            totalItems = total;
            processedItems = 0;
            startTime = DateTime.Now;
            progressBar.Maximum = total;
            progressBar.Value = 0;
            lblStatus.Text = "Initializing...";
            lblETA.Text = "ETA: Calculating...";
        }

        public void UpdateProgress(string fileName)
        {
            if (isCancelled) return;

            processedItems++;
            progressBar.Value = Math.Min(processedItems, totalItems);

            lblStatus.Text = $"Processing: {fileName} ({processedItems}/{totalItems})";

            var elapsed = DateTime.Now - startTime;
            if (processedItems > 0 && processedItems < totalItems)
            {
                double avgTimePerItem = elapsed.TotalSeconds / processedItems;
                double remainingItems = totalItems - processedItems;
                double etaSeconds = avgTimePerItem * remainingItems;
                lblETA.Text = $"ETA: {TimeSpan.FromSeconds(etaSeconds):hh\\:mm\\:ss}";
            }
            else if (processedItems >= totalItems)
            {
                lblETA.Text = "Complete!";
            }

            Application.DoEvents();
        }

        public bool IsCancelled => isCancelled;

        private void btnCancel_Click(object sender, EventArgs e)
        {
            isCancelled = true;
            btnCancel.Enabled = false;
            lblStatus.Text = "Cancelling... (current download will finish)";
        }

        public void MarkComplete()
        {
            progressBar.Value = progressBar.Maximum;
            lblETA.Text = "Complete!";
            btnCancel.Enabled = false;
        }
    }
}
