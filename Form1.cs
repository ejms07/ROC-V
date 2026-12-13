using ROC.Forms;
using ROC.Helpers;
using System;
using System.Windows.Forms;

namespace ROC
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            IconHelper.SetFormIcon(this);
        }

        private void btnStudentSection_Click(object sender, EventArgs e)
        {
            using (var studentMenu = new StudentMenuForm())
            {
                studentMenu.ShowDialog();
            }
        }

        private void btnAdminSection_Click(object sender, EventArgs e)
        {
            using (var adminLogin = new AdminLoginForm())
            {
                if (adminLogin.ShowDialog() == DialogResult.OK)
                {
                    using (var adminMenu = new AdminMenuForm())
                    {
                        adminMenu.ShowDialog();
                    }
                }
            }
        }

        private void btnAbout_Click(object sender, EventArgs e)
        {
            using (var aboutForm = new AboutForm())
            {
                aboutForm.ShowDialog();
            }
        }

        private void btnHelp_Click(object sender, EventArgs e)
        {
            IconHelper.ShowUserGuide();
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
