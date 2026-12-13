using ROC.Data;
using ROC.Helpers;
using ROC.Models;
using System;
using System.Collections.Generic;
using System.Windows.Forms;

namespace ROC.Forms
{
    public partial class VehicleEditForm : Form
    {
        private Vehicle _vehicle;
        private bool _isEdit;

        public VehicleEditForm()
        {
            InitializeComponent();
            IconHelper.SetFormIcon(this);
            _vehicle = new Vehicle();
            _isEdit = false;
        }

        public VehicleEditForm(Vehicle vehicle)
        {
            InitializeComponent();
            IconHelper.SetFormIcon(this);
            _vehicle = new Vehicle
            {
                Id = vehicle.Id,
                Name = vehicle.Name,
                Type = vehicle.Type,
                Description = vehicle.Description,
                ImagePaths = new Dictionary<SightType, string>(vehicle.ImagePaths)
            };
            _isEdit = true;
        }

        private void VehicleEditForm_Load(object sender, EventArgs e)
        {
            cmbType.Items.Clear();
            cmbType.Items.Add(VehicleType.Friendly);
            cmbType.Items.Add(VehicleType.Enemy);
            cmbType.SelectedIndex = 0;

            if (_isEdit)
            {
                lblTitle.Text = "Edit Vehicle";
                txtName.Text = _vehicle.Name;
                cmbType.SelectedItem = _vehicle.Type;
                txtDescription.Text = _vehicle.Description;

                if (_vehicle.ImagePaths.ContainsKey(SightType.Daylight))
                    txtDaylightPath.Text = _vehicle.ImagePaths[SightType.Daylight];
                if (_vehicle.ImagePaths.ContainsKey(SightType.Thermal))
                    txtThermalPath.Text = _vehicle.ImagePaths[SightType.Thermal];
                if (_vehicle.ImagePaths.ContainsKey(SightType.NightVision))
                    txtNightVisionPath.Text = _vehicle.ImagePaths[SightType.NightVision];
            }
            else
            {
                lblTitle.Text = "Add New Vehicle";
            }
        }

        private void btnBrowseDaylight_Click(object sender, EventArgs e)
        {
            BrowseForImage(txtDaylightPath);
        }

        private void btnBrowseThermal_Click(object sender, EventArgs e)
        {
            BrowseForImage(txtThermalPath);
        }

        private void btnBrowseNightVision_Click(object sender, EventArgs e)
        {
            BrowseForImage(txtNightVisionPath);
        }

        private void BrowseForImage(TextBox targetTextBox)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp;*.gif|All Files|*.*";
                ofd.Title = "Select Vehicle Image";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    targetTextBox.Text = ofd.FileName;
                }
            }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                MessageBox.Show("Please enter a vehicle name.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtName.Focus();
                return;
            }

            if (cmbType.SelectedItem == null)
            {
                MessageBox.Show("Please select a vehicle type.", "Validation Error", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbType.Focus();
                return;
            }

            _vehicle.Name = txtName.Text.Trim();
            _vehicle.Type = (VehicleType)cmbType.SelectedItem;
            _vehicle.Description = txtDescription.Text.Trim();

            _vehicle.ImagePaths.Clear();
            if (!string.IsNullOrWhiteSpace(txtDaylightPath.Text))
                _vehicle.ImagePaths[SightType.Daylight] = txtDaylightPath.Text.Trim();
            if (!string.IsNullOrWhiteSpace(txtThermalPath.Text))
                _vehicle.ImagePaths[SightType.Thermal] = txtThermalPath.Text.Trim();
            if (!string.IsNullOrWhiteSpace(txtNightVisionPath.Text))
                _vehicle.ImagePaths[SightType.NightVision] = txtNightVisionPath.Text.Trim();

            DataManager.Instance.AddOrUpdateVehicle(_vehicle);

            MessageBox.Show(
                _isEdit ? "Vehicle updated successfully." : "Vehicle added successfully.",
                "Success",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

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
