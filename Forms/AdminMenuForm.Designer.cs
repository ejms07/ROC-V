namespace ROC.Forms
{
    partial class AdminMenuForm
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
            btnManageVehicles = new System.Windows.Forms.Button();
            btnViewReports = new System.Windows.Forms.Button();
            btnManageStudents = new System.Windows.Forms.Button();
            btnManageUnits = new System.Windows.Forms.Button();
            btnChangePassword = new System.Windows.Forms.Button();
            btnBack = new System.Windows.Forms.Button();
            pnlMenu = new System.Windows.Forms.Panel();
            btnAbout = new System.Windows.Forms.Button();
            btnHelp = new System.Windows.Forms.Button();
            lblInstructions = new System.Windows.Forms.Label();
            pnlMenu.SuspendLayout();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            lblTitle.Location = new System.Drawing.Point(327, 35);
            lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(199, 26);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "ADMIN SECTION";
            // 
            // btnManageVehicles
            // 
            btnManageVehicles.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            btnManageVehicles.Location = new System.Drawing.Point(23, 23);
            btnManageVehicles.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnManageVehicles.Name = "btnManageVehicles";
            btnManageVehicles.Size = new System.Drawing.Size(350, 69);
            btnManageVehicles.TabIndex = 1;
            btnManageVehicles.Text = "Manage Vehicles && Images";
            btnManageVehicles.UseVisualStyleBackColor = true;
            btnManageVehicles.Click += btnManageVehicles_Click;
            // 
            // btnViewReports
            // 
            btnViewReports.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            btnViewReports.Location = new System.Drawing.Point(23, 104);
            btnViewReports.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnViewReports.Name = "btnViewReports";
            btnViewReports.Size = new System.Drawing.Size(350, 69);
            btnViewReports.TabIndex = 2;
            btnViewReports.Text = "View Reports && Statistics";
            btnViewReports.UseVisualStyleBackColor = true;
            btnViewReports.Click += btnViewReports_Click;
            // 
            // btnManageStudents
            // 
            btnManageStudents.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            btnManageStudents.Location = new System.Drawing.Point(23, 185);
            btnManageStudents.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnManageStudents.Name = "btnManageStudents";
            btnManageStudents.Size = new System.Drawing.Size(350, 69);
            btnManageStudents.TabIndex = 3;
            btnManageStudents.Text = "Manage Students";
            btnManageStudents.UseVisualStyleBackColor = true;
            btnManageStudents.Click += btnManageStudents_Click;
            // 
            // btnManageUnits
            // 
            btnManageUnits.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            btnManageUnits.Location = new System.Drawing.Point(23, 265);
            btnManageUnits.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnManageUnits.Name = "btnManageUnits";
            btnManageUnits.Size = new System.Drawing.Size(350, 69);
            btnManageUnits.TabIndex = 4;
            btnManageUnits.Text = "Manage Units";
            btnManageUnits.UseVisualStyleBackColor = true;
            btnManageUnits.Click += btnManageUnits_Click;
            // 
            // btnChangePassword
            // 
            btnChangePassword.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            btnChangePassword.Location = new System.Drawing.Point(23, 346);
            btnChangePassword.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnChangePassword.Name = "btnChangePassword";
            btnChangePassword.Size = new System.Drawing.Size(350, 58);
            btnChangePassword.TabIndex = 5;
            btnChangePassword.Text = "Change Admin Password";
            btnChangePassword.UseVisualStyleBackColor = true;
            btnChangePassword.Click += btnChangePassword_Click;
            // 
            // btnBack
            // 
            btnBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            btnBack.Location = new System.Drawing.Point(119, 427);
            btnBack.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnBack.Name = "btnBack";
            btnBack.Size = new System.Drawing.Size(162, 52);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back to Main Menu";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // pnlMenu
            // 
            pnlMenu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlMenu.Controls.Add(btnAbout);
            pnlMenu.Controls.Add(btnHelp);
            pnlMenu.Controls.Add(btnManageVehicles);
            pnlMenu.Controls.Add(btnViewReports);
            pnlMenu.Controls.Add(btnManageStudents);
            pnlMenu.Controls.Add(btnManageUnits);
            pnlMenu.Controls.Add(btnChangePassword);
            pnlMenu.Controls.Add(btnBack);
            pnlMenu.Location = new System.Drawing.Point(280, 92);
            pnlMenu.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new System.Drawing.Size(408, 507);
            pnlMenu.TabIndex = 7;
            // 
            // btnAbout
            // 
            btnAbout.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            btnAbout.Location = new System.Drawing.Point(23, 427);
            btnAbout.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new System.Drawing.Size(88, 52);
            btnAbout.TabIndex = 7;
            btnAbout.Text = "About";
            btnAbout.UseVisualStyleBackColor = true;
            btnAbout.Click += btnAbout_Click;
            // 
            // btnHelp
            // 
            btnHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            btnHelp.Location = new System.Drawing.Point(289, 427);
            btnHelp.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnHelp.Name = "btnHelp";
            btnHelp.Size = new System.Drawing.Size(84, 52);
            btnHelp.TabIndex = 8;
            btnHelp.Text = "Help";
            btnHelp.UseVisualStyleBackColor = true;
            btnHelp.Click += btnHelp_Click;
            // 
            // lblInstructions
            // 
            lblInstructions.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            lblInstructions.Location = new System.Drawing.Point(175, 623);
            lblInstructions.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblInstructions.Name = "lblInstructions";
            lblInstructions.Size = new System.Drawing.Size(583, 46);
            lblInstructions.TabIndex = 8;
            lblInstructions.Text = "Configure vehicles and images, view detailed reports,\r\nmanage students and units, and customize the training system.";
            lblInstructions.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // AdminMenuForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(933, 692);
            Controls.Add(lblInstructions);
            Controls.Add(pnlMenu);
            Controls.Add(lblTitle);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "AdminMenuForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Admin Section";
            pnlMenu.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnManageVehicles;
        private System.Windows.Forms.Button btnViewReports;
        private System.Windows.Forms.Button btnManageStudents;
        private System.Windows.Forms.Button btnManageUnits;
        private System.Windows.Forms.Button btnChangePassword;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.Button btnAbout;
        private System.Windows.Forms.Button btnHelp;
    }
}
