namespace ROC.Forms
{
    partial class VehicleEditForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblName = new System.Windows.Forms.Label();
            this.txtName = new System.Windows.Forms.TextBox();
            this.lblType = new System.Windows.Forms.Label();
            this.cmbType = new System.Windows.Forms.ComboBox();
            this.lblDescription = new System.Windows.Forms.Label();
            this.txtDescription = new System.Windows.Forms.TextBox();
            this.grpImages = new System.Windows.Forms.GroupBox();
            this.btnBrowseNightVision = new System.Windows.Forms.Button();
            this.btnBrowseThermal = new System.Windows.Forms.Button();
            this.btnBrowseDaylight = new System.Windows.Forms.Button();
            this.txtNightVisionPath = new System.Windows.Forms.TextBox();
            this.txtThermalPath = new System.Windows.Forms.TextBox();
            this.txtDaylightPath = new System.Windows.Forms.TextBox();
            this.lblNightVision = new System.Windows.Forms.Label();
            this.lblThermal = new System.Windows.Forms.Label();
            this.lblDaylight = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            this.grpImages.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(200, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(149, 20);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Add/Edit Vehicle";
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.Location = new System.Drawing.Point(30, 70);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(75, 13);
            this.lblName.TabIndex = 1;
            this.lblName.Text = "Vehicle Name:";
            // 
            // txtName
            // 
            this.txtName.Location = new System.Drawing.Point(120, 67);
            this.txtName.Name = "txtName";
            this.txtName.Size = new System.Drawing.Size(400, 20);
            this.txtName.TabIndex = 2;
            // 
            // lblType
            // 
            this.lblType.AutoSize = true;
            this.lblType.Location = new System.Drawing.Point(30, 105);
            this.lblType.Name = "lblType";
            this.lblType.Size = new System.Drawing.Size(34, 13);
            this.lblType.TabIndex = 3;
            this.lblType.Text = "Type:";
            // 
            // cmbType
            // 
            this.cmbType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbType.FormattingEnabled = true;
            this.cmbType.Location = new System.Drawing.Point(120, 102);
            this.cmbType.Name = "cmbType";
            this.cmbType.Size = new System.Drawing.Size(200, 21);
            this.cmbType.TabIndex = 4;
            // 
            // lblDescription
            // 
            this.lblDescription.AutoSize = true;
            this.lblDescription.Location = new System.Drawing.Point(30, 140);
            this.lblDescription.Name = "lblDescription";
            this.lblDescription.Size = new System.Drawing.Size(63, 13);
            this.lblDescription.TabIndex = 5;
            this.lblDescription.Text = "Description:";
            // 
            // txtDescription
            // 
            this.txtDescription.Location = new System.Drawing.Point(120, 137);
            this.txtDescription.Multiline = true;
            this.txtDescription.Name = "txtDescription";
            this.txtDescription.Size = new System.Drawing.Size(400, 60);
            this.txtDescription.TabIndex = 6;
            // 
            // grpImages
            // 
            this.grpImages.Controls.Add(this.btnBrowseNightVision);
            this.grpImages.Controls.Add(this.btnBrowseThermal);
            this.grpImages.Controls.Add(this.btnBrowseDaylight);
            this.grpImages.Controls.Add(this.txtNightVisionPath);
            this.grpImages.Controls.Add(this.txtThermalPath);
            this.grpImages.Controls.Add(this.txtDaylightPath);
            this.grpImages.Controls.Add(this.lblNightVision);
            this.grpImages.Controls.Add(this.lblThermal);
            this.grpImages.Controls.Add(this.lblDaylight);
            this.grpImages.Location = new System.Drawing.Point(30, 215);
            this.grpImages.Name = "grpImages";
            this.grpImages.Size = new System.Drawing.Size(490, 140);
            this.grpImages.TabIndex = 7;
            this.grpImages.TabStop = false;
            this.grpImages.Text = "Vehicle Images";
            // 
            // btnBrowseNightVision
            // 
            this.btnBrowseNightVision.Location = new System.Drawing.Point(390, 97);
            this.btnBrowseNightVision.Name = "btnBrowseNightVision";
            this.btnBrowseNightVision.Size = new System.Drawing.Size(80, 23);
            this.btnBrowseNightVision.TabIndex = 8;
            this.btnBrowseNightVision.Text = "Browse...";
            this.btnBrowseNightVision.UseVisualStyleBackColor = true;
            this.btnBrowseNightVision.Click += new System.EventHandler(this.btnBrowseNightVision_Click);
            // 
            // btnBrowseThermal
            // 
            this.btnBrowseThermal.Location = new System.Drawing.Point(390, 62);
            this.btnBrowseThermal.Name = "btnBrowseThermal";
            this.btnBrowseThermal.Size = new System.Drawing.Size(80, 23);
            this.btnBrowseThermal.TabIndex = 7;
            this.btnBrowseThermal.Text = "Browse...";
            this.btnBrowseThermal.UseVisualStyleBackColor = true;
            this.btnBrowseThermal.Click += new System.EventHandler(this.btnBrowseThermal_Click);
            // 
            // btnBrowseDaylight
            // 
            this.btnBrowseDaylight.Location = new System.Drawing.Point(390, 27);
            this.btnBrowseDaylight.Name = "btnBrowseDaylight";
            this.btnBrowseDaylight.Size = new System.Drawing.Size(80, 23);
            this.btnBrowseDaylight.TabIndex = 6;
            this.btnBrowseDaylight.Text = "Browse...";
            this.btnBrowseDaylight.UseVisualStyleBackColor = true;
            this.btnBrowseDaylight.Click += new System.EventHandler(this.btnBrowseDaylight_Click);
            // 
            // txtNightVisionPath
            // 
            this.txtNightVisionPath.Location = new System.Drawing.Point(100, 99);
            this.txtNightVisionPath.Name = "txtNightVisionPath";
            this.txtNightVisionPath.Size = new System.Drawing.Size(280, 20);
            this.txtNightVisionPath.TabIndex = 5;
            // 
            // txtThermalPath
            // 
            this.txtThermalPath.Location = new System.Drawing.Point(100, 64);
            this.txtThermalPath.Name = "txtThermalPath";
            this.txtThermalPath.Size = new System.Drawing.Size(280, 20);
            this.txtThermalPath.TabIndex = 4;
            // 
            // txtDaylightPath
            // 
            this.txtDaylightPath.Location = new System.Drawing.Point(100, 29);
            this.txtDaylightPath.Name = "txtDaylightPath";
            this.txtDaylightPath.Size = new System.Drawing.Size(280, 20);
            this.txtDaylightPath.TabIndex = 3;
            // 
            // lblNightVision
            // 
            this.lblNightVision.AutoSize = true;
            this.lblNightVision.Location = new System.Drawing.Point(15, 102);
            this.lblNightVision.Name = "lblNightVision";
            this.lblNightVision.Size = new System.Drawing.Size(69, 13);
            this.lblNightVision.TabIndex = 2;
            this.lblNightVision.Text = "Night Vision:";
            // 
            // lblThermal
            // 
            this.lblThermal.AutoSize = true;
            this.lblThermal.Location = new System.Drawing.Point(15, 67);
            this.lblThermal.Name = "lblThermal";
            this.lblThermal.Size = new System.Drawing.Size(49, 13);
            this.lblThermal.TabIndex = 1;
            this.lblThermal.Text = "Thermal:";
            // 
            // lblDaylight
            // 
            this.lblDaylight.AutoSize = true;
            this.lblDaylight.Location = new System.Drawing.Point(15, 32);
            this.lblDaylight.Name = "lblDaylight";
            this.lblDaylight.Size = new System.Drawing.Size(49, 13);
            this.lblDaylight.TabIndex = 0;
            this.lblDaylight.Text = "Daylight:";
            // 
            // btnSave
            // 
            this.btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnSave.Location = new System.Drawing.Point(150, 375);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(120, 35);
            this.btnSave.TabIndex = 8;
            this.btnSave.Text = "Save";
            this.btnSave.UseVisualStyleBackColor = true;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // btnCancel
            // 
            this.btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.btnCancel.Location = new System.Drawing.Point(290, 375);
            this.btnCancel.Name = "btnCancel";
            this.btnCancel.Size = new System.Drawing.Size(120, 35);
            this.btnCancel.TabIndex = 9;
            this.btnCancel.Text = "Cancel";
            this.btnCancel.UseVisualStyleBackColor = true;
            this.btnCancel.Click += new System.EventHandler(this.btnCancel_Click);
            // 
            // VehicleEditForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(550, 430);
            this.Controls.Add(this.btnCancel);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.grpImages);
            this.Controls.Add(this.txtDescription);
            this.Controls.Add(this.lblDescription);
            this.Controls.Add(this.cmbType);
            this.Controls.Add(this.lblType);
            this.Controls.Add(this.txtName);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.lblTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "VehicleEditForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Vehicle Editor";
            this.Load += new System.EventHandler(this.VehicleEditForm_Load);
            this.grpImages.ResumeLayout(false);
            this.grpImages.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblType;
        private System.Windows.Forms.ComboBox cmbType;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.GroupBox grpImages;
        private System.Windows.Forms.Button btnBrowseNightVision;
        private System.Windows.Forms.Button btnBrowseThermal;
        private System.Windows.Forms.Button btnBrowseDaylight;
        private System.Windows.Forms.TextBox txtNightVisionPath;
        private System.Windows.Forms.TextBox txtThermalPath;
        private System.Windows.Forms.TextBox txtDaylightPath;
        private System.Windows.Forms.Label lblNightVision;
        private System.Windows.Forms.Label lblThermal;
        private System.Windows.Forms.Label lblDaylight;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
