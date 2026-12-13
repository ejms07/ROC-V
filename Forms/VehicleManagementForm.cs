using ROC.Data;
using ROC.Helpers;
using ROC.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ROC.Forms
{
    public partial class VehicleManagementForm : Form
    {
        public VehicleManagementForm()
        {
            InitializeComponent();
            IconHelper.SetFormIcon(this);
        }

        private void VehicleManagementForm_Load(object sender, EventArgs e)
        {
            LoadVehicles();
        }

        private void LoadVehicles()
        {
            var vehicles = DataManager.Instance.GetAllVehicles();

            dgvVehicles.DataSource = vehicles.Select(v => new
            {
                v.Id,
                v.Name,
                Type = v.Type.ToString(),
                v.Description,
                HasDaylight = v.ImagePaths.ContainsKey(SightType.Daylight) && !string.IsNullOrEmpty(v.ImagePaths[SightType.Daylight]) ? "Yes" : "No",
                HasThermal = v.ImagePaths.ContainsKey(SightType.Thermal) && !string.IsNullOrEmpty(v.ImagePaths[SightType.Thermal]) ? "Yes" : "No",
                HasNightVision = v.ImagePaths.ContainsKey(SightType.NightVision) && !string.IsNullOrEmpty(v.ImagePaths[SightType.NightVision]) ? "Yes" : "No"
            }).ToList();
        }

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using (var editForm = new VehicleEditForm())
            {
                if (editForm.ShowDialog() == DialogResult.OK)
                {
                    LoadVehicles();
                }
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvVehicles.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a vehicle to edit.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int vehicleId = (int)dgvVehicles.SelectedRows[0].Cells["Id"].Value;
            var vehicle = DataManager.Instance.GetAllVehicles().FirstOrDefault(v => v.Id == vehicleId);

            if (vehicle != null)
            {
                using (var editForm = new VehicleEditForm(vehicle))
                {
                    if (editForm.ShowDialog() == DialogResult.OK)
                    {
                        LoadVehicles();
                    }
                }
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvVehicles.SelectedRows.Count == 0)
            {
                MessageBox.Show("Please select a vehicle to delete.", "No Selection", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            int vehicleId = (int)dgvVehicles.SelectedRows[0].Cells["Id"].Value;
            string vehicleName = dgvVehicles.SelectedRows[0].Cells["Name"].Value.ToString();

            var result = MessageBox.Show(
                $"Are you sure you want to delete '{vehicleName}'?",
                "Confirm Delete",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (result == DialogResult.Yes)
            {
                DataManager.Instance.DeleteVehicle(vehicleId);
                LoadVehicles();
                MessageBox.Show("Vehicle deleted successfully.", "Success", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
