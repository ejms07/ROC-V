using ROC.Helpers;
using System;
using System.Windows.Forms;

namespace ROC.Forms
{
    public partial class AdminMenuForm : Form
    {
        public AdminMenuForm()
        {
            InitializeComponent();
            IconHelper.SetFormIcon(this);
        }

        private void btnManageVehicles_Click(object sender, EventArgs e)
        {
            using (var vehicleManagementForm = new VehicleManagementForm())
            {
                vehicleManagementForm.ShowDialog();
            }
        }

        private void btnViewReports_Click(object sender, EventArgs e)
        {
            using (var reportsForm = new AdminReportsForm())
            {
                reportsForm.ShowDialog();
            }
        }

        private void btnManageStudents_Click(object sender, EventArgs e)
        {
            using (var studentsForm = new StudentManagementForm())
            {
                studentsForm.ShowDialog();
            }
        }

        private void btnManageUnits_Click(object sender, EventArgs e)
        {
            using (var unitsForm = new UnitManagementForm())
            {
                unitsForm.ShowDialog();
            }
        }

        private void btnChangePassword_Click(object sender, EventArgs e)
        {
            using (var changePasswordForm = new ChangePasswordForm())
            {
                changePasswordForm.ShowDialog();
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

        private void btnBack_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
