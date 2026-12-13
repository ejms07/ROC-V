using ROC.Data;
using ROC.Helpers;
using ROC.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ROC.Forms
{
    public partial class LoginForm : Form
    {
        public Student SelectedStudent { get; private set; }

        public LoginForm()
        {
            InitializeComponent();
            IconHelper.SetFormIcon(this);
        }

        private void LoginForm_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void LoadStudents()
        {
            var students = DataManager.Instance.GetAllStudents();
            cmbStudents.Items.Clear();

            if (students.Count == 0)
            {
                MessageBox.Show("No students found. Please contact your administrator to add students.",
                    "No Students", MessageBoxButtons.OK, MessageBoxIcon.Information);
                DialogResult = DialogResult.Cancel;
                Close();
                return;
            }

            foreach (var student in students.OrderBy(s => s.Name))
            {
                cmbStudents.Items.Add(student);
            }

            cmbStudents.DisplayMember = "Name";

            if (cmbStudents.Items.Count > 0)
            {
                cmbStudents.SelectedIndex = 0;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            if (cmbStudents.SelectedItem == null)
            {
                MessageBox.Show("Please select your name from the list.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbStudents.Focus();
                return;
            }

            SelectedStudent = (Student)cmbStudents.SelectedItem;
            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void cmbStudents_SelectedIndexChanged(object sender, EventArgs e)
        {
            // Show student's unit if selected
            if (cmbStudents.SelectedItem is Student student)
            {
                var unit = DataManager.Instance.GetUnitById(student.UnitId);
                if (unit != null)
                {
                    lblUnitInfo.Text = $"Unit: {unit.Name}";
                    lblUnitInfo.Visible = true;
                }
                else
                {
                    lblUnitInfo.Text = "Unit: Not assigned";
                    lblUnitInfo.Visible = true;
                }
            }
        }
    }
}
