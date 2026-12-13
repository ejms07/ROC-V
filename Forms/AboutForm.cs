using System;
using System.Diagnostics;
using System.Drawing;
using System.Net.Http;
using System.Text.Json;
using System.Threading;
using System.Windows.Forms;
using ROC.Helpers;

namespace ROC.Forms
{
    public partial class AboutForm : Form
    {
        private readonly CancellationTokenSource updateCancellation = new CancellationTokenSource();

        public AboutForm()
        {
            InitializeComponent();
        }

        private void AboutForm_Load(object sender, EventArgs e)
        {
            lblVersion.Text = $"Version {UpdateChecker.InstalledVersion?.Split('+')[0] ?? "unknown"}";

            try
            {
                IconHelper.SetFormIcon(this);
                picIcon.Image = IconHelper.GetApplicationIcon().ToBitmap();
            }
            catch
            {
                picIcon.Image = SystemIcons.Application.ToBitmap();
            }
        }

        private void btnOK_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void lblAuthor_Click(object sender, EventArgs e)
        {

        }

        private void txtTechnology_TextChanged(object sender, EventArgs e)
        {

        }

        private void lnkWebsite_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                // Open the GitHub URL in the default browser
                Process.Start(new ProcessStartInfo
                {
                    FileName = "https://github.com/ejms07",
                    UseShellExecute = true
                });
                lnkWebsite.LinkVisited = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to open website: {ex.Message}", "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lnkDonate_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
        {
            try
            {
                // Show donation form with PayPal QR code
                using (var donationForm = new DonationForm())
                {
                    donationForm.ShowDialog();
                }
                
                lnkDonate.LinkVisited = true;
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to open donation dialog: {ex.Message}\n\n" +
                    "You can manually donate via PayPal at:\n" +
                    "https://www.paypal.com/paypalme/ejms07", 
                    "Error", 
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            IconHelper.ShowUserGuide();
        }

        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            updateCancellation.Cancel();
            base.OnFormClosed(e);
        }

        private async void btnCheckUpdates_Click(object sender, EventArgs e)
        {
            btnCheckUpdates.Enabled = false;
            btnCheckUpdates.Text = "Checking...";
            try
            {
                string installed = UpdateChecker.InstalledVersion;
                string latest = await UpdateChecker.GetLatestVersionAsync(updateCancellation.Token);
                if (IsDisposed || updateCancellation.IsCancellationRequested) return;

                int comparison = UpdateChecker.CompareVersions(latest, installed);
                if (comparison > 0)
                {
                    if (MessageBox.Show(this, $"Version {latest} is available (installed: {installed}).\n\nOpen the GitHub release page?",
                        "Update available", MessageBoxButtons.YesNo, MessageBoxIcon.Information) == DialogResult.Yes)
                    {
                        try
                        {
                            Process.Start(new ProcessStartInfo { FileName = UpdateChecker.ReleasesUrl, UseShellExecute = true });
                        }
                        catch (Exception ex) when (ex is System.ComponentModel.Win32Exception || ex is InvalidOperationException)
                        {
                            MessageBox.Show(this, $"Unable to open the release page: {ex.Message}\n\n{UpdateChecker.ReleasesUrl}",
                                "Update available", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                }
                else
                {
                    string status = comparison == 0 ? "You have the latest release." :
                        "Your installed version is newer than the latest release.";
                    MessageBox.Show(this, $"{status}\n\nInstalled: {installed}\nLatest release: {latest}",
                        "Check for updates", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
            }
            catch (OperationCanceledException) when (updateCancellation.IsCancellationRequested) { }
            catch (OperationCanceledException)
            {
                if (!IsDisposed)
                    MessageBox.Show(this, "The update check timed out. Please try again.", "Check for updates",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            catch (Exception ex) when (ex is HttpRequestException ||
                ex is JsonException || ex is InvalidOperationException)
            {
                if (!IsDisposed && !updateCancellation.IsCancellationRequested)
                    MessageBox.Show(this, $"Unable to check for updates: {ex.Message}", "Check for updates",
                        MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            finally
            {
                if (!IsDisposed && !updateCancellation.IsCancellationRequested)
                {
                    btnCheckUpdates.Enabled = true;
                    btnCheckUpdates.Text = "Check for updates";
                }
            }
        }
    }
}
