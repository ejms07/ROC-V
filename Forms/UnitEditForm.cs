using ROC.Data;
using ROC.Helpers;
using ROC.Models;
using System;
using System.Linq;
using System.Windows.Forms;

namespace ROC.Forms
{
    public partial class UnitEditForm : Form
    {
        private Unit _unit;
        private bool _isNewUnit;

        public UnitEditForm()
        {
            InitializeComponent();
            IconHelper.SetFormIcon(this);
            _isNewUnit = true;
            _unit = new Unit();
        }

        public UnitEditForm(Unit unit)
        {
            InitializeComponent();
            IconHelper.SetFormIcon(this);
            _isNewUnit = false;
            _unit = unit;
        }

        private void UnitEditForm_Load(object sender, EventArgs e)
        {
            LoadVehicles();

            if (!_isNewUnit)
            {
                // Edit mode - populate fields
                this.Text = "Edit Unit";
                txtName.Text = _unit.Name;
                txtDescription.Text = _unit.Description;

                // Select assigned vehicles
                for (int i = 0; i < lstAvailableVehicles.Items.Count; i++)
                {
                    if (lstAvailableVehicles.Items[i] is Vehicle vehicle && _unit.VehicleIds.Contains(vehicle.Id))
                    {
                        lstAvailableVehicles.SetItemChecked(i, true);
                    }
                }
            }
            else
            {
                this.Text = "Add New Unit";
            }
        }

        private void LoadVehicles()
        {
            var vehicles = DataManager.Instance.GetAllVehicles();
            lstAvailableVehicles.Items.Clear();

            foreach (var vehicle in vehicles.OrderBy(v => v.Name))
            {
                lstAvailableVehicles.Items.Add(vehicle);
            }

            lstAvailableVehicles.DisplayMember = "Name";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            // Validation
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter unit name.", "Validation Error",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (lstAvailableVehicles.CheckedItems.Count == 0)
            {
                var result = MessageBox.Show(
                    "No vehicles are assigned to this unit.\n\nStudents in this unit will not be able to take tests.\n\nDo you want to continue?",
                    "No Vehicles Assigned",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Warning);

                if (result != DialogResult.Yes)
                {
                    return;
                }
            }

            // Update unit object
            _unit.Name = txtName.Text.Trim();
            _unit.Description = txtDescription.Text.Trim();
            _unit.VehicleIds.Clear();

            foreach (var item in lstAvailableVehicles.CheckedItems)
            {
                if (item is Vehicle vehicle)
                {
                    _unit.VehicleIds.Add(vehicle.Id);
                }
            }

            // Save to database
            if (_isNewUnit)
            {
                DataManager.Instance.AddUnit(_unit);
                MessageBox.Show("Unit added successfully!", "Success",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                DataManager.Instance.UpdateUnit(_unit);
                MessageBox.Show("Unit updated successfully!", "Success",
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

        private void btnSelectAll_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < lstAvailableVehicles.Items.Count; i++)
            {
                lstAvailableVehicles.SetItemChecked(i, true);
            }
        }

        private void btnSelectNone_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < lstAvailableVehicles.Items.Count; i++)
            {
                lstAvailableVehicles.SetItemChecked(i, false);
            }
        }
    }
}
