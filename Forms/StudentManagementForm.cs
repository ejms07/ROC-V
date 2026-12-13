using ROC.Data;
using ROC.Helpers;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ROC.Forms
{
    public partial class StudentManagementForm : Form
    {
        public StudentManagementForm()
        {
            InitializeComponent();
            IconHelper.SetFormIcon(this);
        }

        private void StudentManagementForm_Load(object sender, EventArgs e)
        {
            LoadStudents();
        }

        private void LoadStudents()
        {
            var students = DataManager.Instance.GetAllStudents();

            dgvStudents.DataSource = students.Select(s =>
            {
                var unit = DataManager.Instance.GetUnitById(s.UnitId);
                return new
                {
                    s.Id,
                    s.Name,
                    s.Rank,
                    Unit = unit != null ? unit.Name : "Not Assigned",
                    EnrollmentDate = s.EnrollmentDate.ToString("yyyy-MM-dd"),
                    PreTest = s.HasCompletedPreTest ? "?" : "?",
                    Training = s.HasCompletedTraining ? "?" : "?",
                    TestsTaken = DataManager.Instance.GetStudentResults(s.Id).Count
                };
            }).OrderBy(s => s.Name).ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var editForm = new StudentEditForm())
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadStudents();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int studentId = (int)dgvStudents.SelectedRows[0].Cells["Id"].Value;
            var student = DataManager.Instance.GetStudentById(studentId);

            if (student != null)
            {
                using (var editForm = new StudentEditForm(student))
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadStudents();
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int studentId = (int)dgvStudents.SelectedRows[0].Cells["Id"].Value;
            string studentName = dgvStudents.SelectedRows[0].Cells["Name"].Value.ToString();

            var result = MessageBox.Show(
                $"Are you sure you want to delete student '{studentName}'?\n\nThis will also delete all their test results.",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                DataManager.Instance.DeleteStudent(studentId);
                LoadStudents();
                MessageBox.Show("Student deleted successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnViewProgress_Click(object sender, EventArgs e)
        {
            if (dgvStudents.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a student.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int studentId = (int)dgvStudents.SelectedRows[0].Cells["Id"].Value;
            var student = DataManager.Instance.GetStudentById(studentId);

            if (student != null)
            {
                using (var progressForm = new ProgressForm(student))
                {
                    progressForm.ShowDialog();
                }
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
