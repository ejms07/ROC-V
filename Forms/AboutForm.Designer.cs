namespace ROC.Forms
{
    partial class AboutForm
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
            picIcon = new System.Windows.Forms.PictureBox();
            lblTitle = new System.Windows.Forms.Label();
            lblVersion = new System.Windows.Forms.Label();
            lblAuthor = new System.Windows.Forms.Label();
            lnkWebsite = new System.Windows.Forms.LinkLabel();
            lnkDonate = new System.Windows.Forms.LinkLabel();
            lblCopyright = new System.Windows.Forms.Label();
            lblLicense = new System.Windows.Forms.Label();
            lblTechnology = new System.Windows.Forms.Label();
            txtTechnology = new System.Windows.Forms.TextBox();
            btnOK = new System.Windows.Forms.Button();
            btnHelp = new System.Windows.Forms.Button();
            btnCheckUpdates = new System.Windows.Forms.Button();
            lblDescription = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)picIcon).BeginInit();
            SuspendLayout();
            // 
            // picIcon
            // 
            picIcon.Location = new System.Drawing.Point(23, 23);
            picIcon.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            picIcon.Name = "picIcon";
            picIcon.Size = new System.Drawing.Size(75, 74);
            picIcon.SizeMode = System.Windows.Forms.PictureBoxSizeMode.StretchImage;
            picIcon.TabIndex = 0;
            picIcon.TabStop = false;
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            lblTitle.Location = new System.Drawing.Point(117, 29);
            lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(169, 26);
            lblTitle.TabIndex = 1;
            lblTitle.Text = "ROC-V Trainer";
            // 
            // lblVersion
            // 
            lblVersion.AutoSize = true;
            lblVersion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            lblVersion.Location = new System.Drawing.Point(117, 63);
            lblVersion.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblVersion.Name = "lblVersion";
            lblVersion.Size = new System.Drawing.Size(80, 17);
            lblVersion.TabIndex = 2;
            lblVersion.Text = "Version";
            // 
            // lblAuthor
            // 
            lblAuthor.AutoSize = true;
            lblAuthor.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            lblAuthor.Location = new System.Drawing.Point(23, 150);
            lblAuthor.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblAuthor.Name = "lblAuthor";
            lblAuthor.Size = new System.Drawing.Size(206, 15);
            lblAuthor.TabIndex = 3;
            lblAuthor.Text = "Author: Ernesto J. Martinez-Santiago";
            lblAuthor.Click += lblAuthor_Click;
            // 
            // lnkWebsite
            // 
            lnkWebsite.AutoSize = true;
            lnkWebsite.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            lnkWebsite.Location = new System.Drawing.Point(23, 179);
            lnkWebsite.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lnkWebsite.Name = "lnkWebsite";
            lnkWebsite.Size = new System.Drawing.Size(197, 15);
            lnkWebsite.TabIndex = 10;
            lnkWebsite.TabStop = true;
            lnkWebsite.Text = "Website: https://github.com/ejms07";
            lnkWebsite.LinkClicked += lnkWebsite_LinkClicked;
            // 
            // lnkDonate
            // 
            lnkDonate.AutoSize = true;
            lnkDonate.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            lnkDonate.Location = new System.Drawing.Point(23, 194);
            lnkDonate.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lnkDonate.Name = "lnkDonate";
            lnkDonate.Size = new System.Drawing.Size(115, 15);
            lnkDonate.TabIndex = 11;
            lnkDonate.TabStop = true;
            lnkDonate.Text = "Support this project!";
            lnkDonate.LinkClicked += lnkDonate_LinkClicked;
            // 
            // lblCopyright
            // 
            lblCopyright.AutoSize = true;
            lblCopyright.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            lblCopyright.Location = new System.Drawing.Point(23, 223);
            lblCopyright.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblCopyright.Name = "lblCopyright";
            lblCopyright.Size = new System.Drawing.Size(206, 15);
            lblCopyright.TabIndex = 4;
            lblCopyright.Text = "Copyright © 2025. All rights reserved.";
            // 
            // lblLicense
            // 
            lblLicense.AutoSize = true;
            lblLicense.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            lblLicense.Location = new System.Drawing.Point(23, 252);
            lblLicense.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblLicense.Name = "lblLicense";
            lblLicense.Size = new System.Drawing.Size(123, 15);
            lblLicense.TabIndex = 5;
            lblLicense.Text = "License: MIT License";
            // 
            // lblTechnology
            // 
            lblTechnology.AutoSize = true;
            lblTechnology.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            lblTechnology.Location = new System.Drawing.Point(23, 286);
            lblTechnology.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblTechnology.Name = "lblTechnology";
            lblTechnology.Size = new System.Drawing.Size(84, 15);
            lblTechnology.TabIndex = 6;
            lblTechnology.Text = "Technology:";
            // 
            // txtTechnology
            // 
            txtTechnology.BackColor = System.Drawing.SystemColors.Window;
            txtTechnology.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            txtTechnology.Font = new System.Drawing.Font("Courier New", 8.25F);
            txtTechnology.Location = new System.Drawing.Point(23, 315);
            txtTechnology.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            txtTechnology.Multiline = true;
            txtTechnology.Name = "txtTechnology";
            txtTechnology.ReadOnly = true;
            txtTechnology.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            txtTechnology.Size = new System.Drawing.Size(513, 119);
            txtTechnology.TabIndex = 7;
            txtTechnology.Text = "• .NET 8.0 Windows\r\n• Windows Forms UI\r\n• SHA-256 Encryption\r\n• SQLite Database\r\n• Multi-Sight Image Display System\r\n• Real-time Score Tracking\r\n• Portable Deployment\r\n• Native ARM64 Support";
            txtTechnology.TextChanged += txtTechnology_TextChanged;
            // 
            // btnOK
            // 
            btnOK.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            btnOK.Location = new System.Drawing.Point(222, 459);
            btnOK.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnOK.Name = "btnOK";
            btnOK.Size = new System.Drawing.Size(117, 40);
            btnOK.TabIndex = 8;
            btnOK.Text = "OK";
            btnOK.UseVisualStyleBackColor = true;
            btnOK.Click += btnOK_Click;
            // 
            // btnHelp
            // 
            btnHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            btnHelp.Location = new System.Drawing.Point(347, 459);
            btnHelp.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnHelp.Name = "btnHelp";
            btnHelp.Size = new System.Drawing.Size(117, 40);
            btnHelp.TabIndex = 9;
            btnHelp.Text = "Help";
            btnHelp.UseVisualStyleBackColor = true;
            btnHelp.Click += btnHelp_Click;
            //
            // btnCheckUpdates
            //
            btnCheckUpdates.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            btnCheckUpdates.Location = new System.Drawing.Point(23, 459);
            btnCheckUpdates.Name = "btnCheckUpdates";
            btnCheckUpdates.Size = new System.Drawing.Size(180, 40);
            btnCheckUpdates.TabIndex = 12;
            btnCheckUpdates.Text = "Check for updates";
            btnCheckUpdates.UseVisualStyleBackColor = true;
            btnCheckUpdates.Click += btnCheckUpdates_Click;
            // 
            // lblDescription
            // 
            lblDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            lblDescription.Location = new System.Drawing.Point(23, 110);
            lblDescription.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblDescription.Name = "lblDescription";
            lblDescription.Size = new System.Drawing.Size(513, 35);
            lblDescription.TabIndex = 9;
            lblDescription.Text = "Recognition of Combatants - Vehicles\r\nVehicle Identification Training System";
            lblDescription.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // AboutForm
            // 
            AcceptButton = btnOK;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(560, 525);
            Controls.Add(lblDescription);
            Controls.Add(btnOK);
            Controls.Add(btnHelp);
            Controls.Add(btnCheckUpdates);
            Controls.Add(txtTechnology);
            Controls.Add(lblTechnology);
            Controls.Add(lblLicense);
            Controls.Add(lblCopyright);
            Controls.Add(lnkDonate);
            Controls.Add(lnkWebsite);
            Controls.Add(lblAuthor);
            Controls.Add(lblVersion);
            Controls.Add(lblTitle);
            Controls.Add(picIcon);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "AboutForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "About ROC-V Trainer";
            Load += AboutForm_Load;
            ((System.ComponentModel.ISupportInitialize)picIcon).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.PictureBox picIcon;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblVersion;
        private System.Windows.Forms.Label lblAuthor;
        private System.Windows.Forms.LinkLabel lnkWebsite;
        private System.Windows.Forms.LinkLabel lnkDonate;
        private System.Windows.Forms.Label lblCopyright;
        private System.Windows.Forms.Label lblLicense;
        private System.Windows.Forms.Label lblTechnology;
        private System.Windows.Forms.TextBox txtTechnology;
        private System.Windows.Forms.Button btnOK;
        private System.Windows.Forms.Button btnHelp;
        private System.Windows.Forms.Button btnCheckUpdates;
        private System.Windows.Forms.Label lblDescription;
    }
}
