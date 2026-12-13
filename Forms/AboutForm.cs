using System;
using System.Diagnostics;
using System.Drawing;
using System.Windows.Forms;
using ROC.Helpers;

namespace ROC.Forms
{
    public partial class AboutForm : Form
    {
        public AboutForm()
        {
            InitializeComponent();
        }

        private void AboutForm_Load(object sender, EventArgs e)
        {
            var assemblyVersion = System.Reflection.Assembly.GetExecutingAssembly().GetName().Version;
            lblVersion.Text = $"Version {assemblyVersion?.ToString(3)}";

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
    }
}
