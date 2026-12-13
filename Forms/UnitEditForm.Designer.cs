namespace ROC.Forms
{
    partial class UnitEditForm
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
            lblTitle = new System.Windows.Forms.Label();
            lblName = new System.Windows.Forms.Label();
            txtName = new System.Windows.Forms.TextBox();
            lblDescription = new System.Windows.Forms.Label();
            txtDescription = new System.Windows.Forms.TextBox();
            lblVehicles = new System.Windows.Forms.Label();
            lstAvailableVehicles = new System.Windows.Forms.CheckedListBox();
            btnSelectAll = new System.Windows.Forms.Button();
            btnSelectNone = new System.Windows.Forms.Button();
            btnSave = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            lblTitle.Location = new System.Drawing.Point(20, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(120, 24);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Unit Details";
            // 
            // lblName
            // 
            lblName.AutoSize = true;
            lblName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            lblName.Location = new System.Drawing.Point(20, 70);
            lblName.Name = "lblName";
            lblName.Size = new System.Drawing.Size(53, 17);
            lblName.TabIndex = 1;
            lblName.Text = "Name:";
            // 
            // txtName
            // 
            txtName.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            txtName.Location = new System.Drawing.Point(120, 67);
            txtName.Name = "txtName";
            txtName.Size = new System.Drawing.Size(350, 23);
            txtName.TabIndex = 2;
            // 
            // lblDescription
            // 
            lblDescription.AutoSize = true;
            lblDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            lblDescription.Location = new System.Drawing.Point(20, 110);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new System.Drawing.Size(83, 17);
            lblDescription.TabIndex = 3;
            lblDescription.Text = "Description:";
            // 
            // txtDescription
            // 
            txtDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            txtDescription.Location = new System.Drawing.Point(120, 107);
            txtDescription.Multiline = true;
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new System.Drawing.Size(350, 60);
            txtDescription.TabIndex = 4;
            // 
            // lblVehicles
            // 
            lblVehicles.AutoSize = true;
            lblVehicles.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            lblVehicles.Location = new System.Drawing.Point(20, 185);
            lblVehicles.Name = "lblVehicles";
            lblVehicles.Size = new System.Drawing.Size(202, 17);
            lblVehicles.TabIndex = 5;
            lblVehicles.Text = "Assign Vehicles to this Unit:";
            // 
            // lstAvailableVehicles
            // 
            lstAvailableVehicles.CheckOnClick = true;
            lstAvailableVehicles.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            lstAvailableVehicles.FormattingEnabled = true;
            lstAvailableVehicles.Location = new System.Drawing.Point(20, 210);
            lstAvailableVehicles.Name = "lstAvailableVehicles";
            lstAvailableVehicles.Size = new System.Drawing.Size(450, 200);
            lstAvailableVehicles.TabIndex = 6;
            // 
            // btnSelectAll
            // 
            btnSelectAll.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            btnSelectAll.Location = new System.Drawing.Point(20, 420);
            btnSelectAll.Name = "btnSelectAll";
            btnSelectAll.Size = new System.Drawing.Size(100, 30);
            btnSelectAll.TabIndex = 7;
            btnSelectAll.Text = "Select All";
            btnSelectAll.UseVisualStyleBackColor = true;
            btnSelectAll.Click += new System.EventHandler(btnSelectAll_Click);
            // 
            // btnSelectNone
            // 
            btnSelectNone.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            btnSelectNone.Location = new System.Drawing.Point(135, 420);
            btnSelectNone.Name = "btnSelectNone";
            btnSelectNone.Size = new System.Drawing.Size(100, 30);
            btnSelectNone.TabIndex = 8;
            btnSelectNone.Text = "Select None";
            btnSelectNone.UseVisualStyleBackColor = true;
            btnSelectNone.Click += new System.EventHandler(btnSelectNone_Click);
            // 
            // btnSave
            // 
            btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            btnSave.Location = new System.Drawing.Point(220, 470);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(120, 35);
            btnSave.TabIndex = 9;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += new System.EventHandler(btnSave_Click);
            // 
            // btnCancel
            // 
            btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            btnCancel.Location = new System.Drawing.Point(360, 470);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(120, 35);
            btnCancel.TabIndex = 10;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += new System.EventHandler(btnCancel_Click);
            // 
            // UnitEditForm
            // 
            AcceptButton = btnSave;
            CancelButton = btnCancel;
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(500, 530);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(btnSelectNone);
            Controls.Add(btnSelectAll);
            Controls.Add(lstAvailableVehicles);
            Controls.Add(lblVehicles);
            Controls.Add(txtDescription);
            Controls.Add(lblDescription);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(lblTitle);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "UnitEditForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Unit Details";
            Load += new System.EventHandler(UnitEditForm_Load);
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblDescription;
        private System.Windows.Forms.TextBox txtDescription;
        private System.Windows.Forms.Label lblVehicles;
        private System.Windows.Forms.CheckedListBox lstAvailableVehicles;
        private System.Windows.Forms.Button btnSelectAll;
        private System.Windows.Forms.Button btnSelectNone;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
