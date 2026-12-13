using ROC.Data;
using ROC.Helpers;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ROC.Forms
{
    public partial class UnitManagementForm : Form
    {
        public UnitManagementForm()
        {
            InitializeComponent();
            IconHelper.SetFormIcon(this);
        }

        private void UnitManagementForm_Load(object sender, EventArgs e)
        {
            LoadUnits();
        }

        private void LoadUnits()
        {
            var units = DataManager.Instance.GetAllUnits();

            dgvUnits.DataSource = units.Select(u => new
            {
                u.Id,
                u.Name,
                u.Description,
                VehicleCount = u.VehicleIds.Count,
                StudentsAssigned = DataManager.Instance.GetAllStudents().Count(s => s.UnitId == u.Id)
            }).OrderBy(u => u.Name).ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var editForm = new UnitEditForm())
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadUnits();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvUnits.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a unit to edit.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int unitId = (int)dgvUnits.SelectedRows[0].Cells["Id"].Value;
            var unit = DataManager.Instance.GetUnitById(unitId);

            if (unit != null)
            {
                using (var editForm = new UnitEditForm(unit))
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadUnits();
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvUnits.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a unit to delete.", "No Selection",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int unitId = (int)dgvUnits.SelectedRows[0].Cells["Id"].Value;
            string unitName = dgvUnits.SelectedRows[0].Cells["Name"].Value.ToString();
            int studentsAssigned = (int)dgvUnits.SelectedRows[0].Cells["StudentsAssigned"].Value;

            if (studentsAssigned > 0)
            {
                MessageBox.Show(
                    $"Cannot delete unit '{unitName}' because {studentsAssigned} student(s) are assigned to it.\n\n" +
                    "Please reassign the students to other units first.",
                    "Cannot Delete",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            var result = MessageBox.Show(
                $"Are you sure you want to delete unit '{unitName}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                DataManager.Instance.DeleteUnit(unitId);
                LoadUnits();
                MessageBox.Show("Unit deleted successfully.", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
