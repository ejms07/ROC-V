using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using ROC.Helpers;

namespace ROC.Forms
{
    public partial class DonationForm : Form
    {
        public DonationForm()
        {
            InitializeComponent();
        }

        private void DonationForm_Load(object sender, EventArgs e)
        {
            try
            {
                IconHelper.SetFormIcon(this);
                LoadQRCode();
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Error loading QR code: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void LoadQRCode()
        {
            try
            {
                // Try to load from Resources folder
                string appDirectory = Path.GetDirectoryName(Application.ExecutablePath);
                string qrCodePath = Path.Combine(appDirectory, "Resources", "paypal-qr.png");

                if (File.Exists(qrCodePath))
                {
                    picQRCode.Image = Image.FromFile(qrCodePath);
                }
                else
                {
                    // If not found, show message
                    lblInstructions.Text = "QR Code image not found.\n\n" +
                        "Please scan this PayPal.me link:\n" +
                        "https://www.paypal.com/paypalme/ejms07";
                }
            }
            catch (Exception ex)
            {
                lblInstructions.Text = $"Error loading QR code: {ex.Message}\n\n" +
                    "Please visit:\n" +
                    "https://www.paypal.com/paypalme/ejms07";
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void btnOpenPayPal_Click(object sender, EventArgs e)
        {
            try
            {
                System.Diagnostics.Process.Start(new System.Diagnostics.ProcessStartInfo
                {
                    FileName = "https://www.paypal.com/paypalme/ejms07",
                    UseShellExecute = true
                });
            }
            catch (Exception ex)
            {
                MessageBox.Show($"Unable to open PayPal: {ex.Message}", "Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void lblTitle_Click(object sender, EventArgs e)
        {

        }

        private void lblThankYou_Click(object sender, EventArgs e)
        {

        }
    }
}
