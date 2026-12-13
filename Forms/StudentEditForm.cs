using ROC.Data;
using ROC.Helpers;
using ROC.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ROC.Forms
{
    public partial class StudentEditForm : Form
    {
        private Student _student;
        private bool _isNewStudent;

        public StudentEditForm()
        {
            InitializeComponent();
            IconHelper.SetFormIcon(this);
            _isNewStudent = true;
            _student = new Student();
        }

        public StudentEditForm(Student student)
        {
            InitializeComponent();
            IconHelper.SetFormIcon(this);
            _isNewStudent = false;
            _student = student;
        }

        private void StudentEditForm_Load(object sender, EventArgs e)
        {
            LoadUnits();

            if (!_isNewStudent)
            {
                // Edit mode - populate fields
                this.Text = "Edit Student";
                txtName.Text = _student.Name;
                txtRank.Text = _student.Rank;

                // Select the student's unit
                for (int i = 0; i < cmbUnit.Items.Count; i++)
                {
                    if (cmbUnit.Items[i] is Unit unit && unit.Id == _student.UnitId)
                    {
                        cmbUnit.SelectedIndex = i;
                        break;
                    }
                }
            }
            else
            {
                this.Text = "Add New Student";
            }
        }

        private void LoadUnits()
        {
            var units = DataManager.Instance.GetAllUnits();
            cmbUnit.Items.Clear();

            // Add "No Unit" option
            cmbUnit.Items.Add(new Unit { Id = 0, Name = "(No Unit Assigned)" });

            foreach (var unit in units.OrderBy(u => u.Name))
            {
                cmbUnit.Items.Add(unit);
            }

            cmbUnit.DisplayMember = "Name";

            if (cmbUnit.Items.Count > 0)
            {
                cmbUnit.SelectedIndex = 0;
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter student name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtRank.Text))
            {
                MessageBox.Show("Please enter student rank.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtRank.Focus();
                return;
            }

            if (cmbUnit.SelectedItem == null)
            {
                MessageBox.Show("Please select a unit.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbUnit.Focus();
                return;
            }

            // Get selected unit
            var selectedUnit = (Unit)cmbUnit.SelectedItem;

            // Update student object
            _student.Name = txtName.Text.Trim();
            _student.Rank = txtRank.Text.Trim();
            _student.UnitId = selectedUnit.Id;

            // Save to database
            if (_isNewStudent)
            {
                DataManager.Instance.AddStudent(_student.Name, _student.Rank, _student.UnitId);
                MessageBox.Show("Student added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                DataManager.Instance.UpdateStudent(_student);
                MessageBox.Show("Student updated successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            DialogResult = DialogResult.OK;
            Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }
}
