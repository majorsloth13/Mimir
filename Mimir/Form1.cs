using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Mimir
{
    public partial class Mimir : Form
    {
        private System.Windows.Forms.ToolTip toolTip1;

        public Mimir()
        {
            InitializeComponent();
            toolTip1 = new System.Windows.Forms.ToolTip();
        }

        private void Form1_Load(object sender, EventArgs e)
        {
            // ---- Behavior Tooltips ----
            toolTip1.SetToolTip(chkOpenFolder, "When enabled, File Explorer will automatically open to the download folder after the batch finishes.");
            toolTip1.SetToolTip(chkPlaySound, "When enabled, a system sound will play to notify you when the entire batch is complete.");
            toolTip1.SetToolTip(chkContinueOnError, "When enabled, if one URL fails, the batch will continue with the next URL. When disabled, the entire batch stops on the first error.");

            // ---- Display Tooltips ----
            toolTip1.SetToolTip(chkShowTooltips, "Disable this to hide the hover tooltips if you find them distracting.");
            toolTip1.SetToolTip(chkAutoClearLog, "When enabled, the status log will be cleared automatically each time you start a new batch download.");

            // Set initial tooltip state based on the checkbox
            toolTip1.Active = chkShowTooltips.Checked;

            // ---- (Optional) Load saved settings here later ----
        }


        // Checkbox Event to toggle tooltips live
        private void chkShowTooltips_CheckedChanged(object sender, EventArgs e)
        {
            toolTip1.Active = chkShowTooltips.Checked;
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbFormat_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void numericUpDown1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void chkConvertWebP_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void textBox5_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox1_TextChanged_1(object sender, EventArgs e)
        {

        }

        private void tabSettings_Click(object sender, EventArgs e)
        {

        }

        //private void btnStart_Click(object sender, EventArgs e)
        //{

        //}
        private async void btnStart_Click(object sender, EventArgs e)
        {
            // Disable button to prevent double-clicks
            btnStart.Enabled = false;
            lstStatus.Items.Clear();

            // 1. Parse URLs from the textbox
            var rawUrls = txtUrls.Text.Split(new[] { '\r', '\n' }, StringSplitOptions.RemoveEmptyEntries);
            var urls = rawUrls.ToList();

            if (urls.Count == 0)
            {
                MessageBox.Show("Please paste at least one URL.", "No URLs", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                btnStart.Enabled = true;
                return;
            }

            // 2. Apply batch cap
            int cap = (int)numCap.Value;
            if (!chkUnlimited.Checked && urls.Count > cap)
            {
                urls = urls.Take(cap).ToList();
                lstStatus.Items.Add($"Limited to first {cap} URLs.");
            }

            // 3. Get delay and format
            int delay = (int)numDelay.Value;
            string format = cmbFormat.SelectedItem?.ToString() ?? "MP4 (Video+Audio)";

            // 4. Create the progress window
            var progressForm = new FormProgress(urls.Count);
            progressForm.Show(); // Non-modal so main form stays responsive

            // 5. Create the download service
            var service = new DownloadService();

            // 6. Loop through each URL
            for (int i = 0; i < urls.Count; i++)
            {
                string url = urls[i];

                // Check if user clicked Cancel
                if (progressForm.IsCancelled)
                {
                    lstStatus.Items.Add($"Cancelled by user at {i + 1}/{urls.Count}");
                    break;
                }

                // Update progress window
                progressForm.UpdateProgress(urls[i]);
                lstStatus.Items.Add($"[{i + 1}] Processing: {url}");

                try
                {
                    await service.DownloadMedia(url, format, chkConvertWebP.Checked);
                    lstStatus.Items.Add($"[{i + 1}] Success: {url}");
                }
                catch (Exception ex)
                {
                    lstStatus.Items.Add($"[{i + 1}] Error: {ex.Message}");
                }

                // Apply delay (except after the last one)
                if (i < urls.Count - 1)
                {
                    await Task.Delay(delay * 1000);
                }
            }

            // Mark progress complete and close after a moment
            progressForm.MarkComplete();
            await Task.Delay(1000);
            progressForm.Close();

            lstStatus.Items.Add("Batch processing finished.");
            btnStart.Enabled = true;
        }

        private void chkOpenFolder_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void Form1_Load_1(object sender, EventArgs e)
        {

        }
    }
}
