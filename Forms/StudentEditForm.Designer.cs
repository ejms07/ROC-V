namespace ROC.Forms
{
    partial class StudentEditForm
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
            lblRank = new System.Windows.Forms.Label();
            txtRank = new System.Windows.Forms.TextBox();
            lblUnit = new System.Windows.Forms.Label();
            cmbUnit = new System.Windows.Forms.ComboBox();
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
            lblTitle.Size = new System.Drawing.Size(158, 24);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Student Details";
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
            txtName.Size = new System.Drawing.Size(300, 23);
            txtName.TabIndex = 2;
            // 
            // lblRank
            // 
            lblRank.AutoSize = true;
            lblRank.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            lblRank.Location = new System.Drawing.Point(20, 110);
            lblRank.Name = "lblRank";
            lblRank.Size = new System.Drawing.Size(47, 17);
            lblRank.TabIndex = 3;
            lblRank.Text = "Rank:";
            // 
            // txtRank
            // 
            txtRank.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            txtRank.Location = new System.Drawing.Point(120, 107);
            txtRank.Name = "txtRank";
            txtRank.Size = new System.Drawing.Size(300, 23);
            txtRank.TabIndex = 4;
            // 
            // lblUnit
            // 
            lblUnit.AutoSize = true;
            lblUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            lblUnit.Location = new System.Drawing.Point(20, 150);
            lblUnit.Name = "lblUnit";
            lblUnit.Size = new System.Drawing.Size(38, 17);
            lblUnit.TabIndex = 5;
            lblUnit.Text = "Unit:";
            // 
            // cmbUnit
            // 
            cmbUnit.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbUnit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            cmbUnit.FormattingEnabled = true;
            cmbUnit.Location = new System.Drawing.Point(120, 147);
            cmbUnit.Name = "cmbUnit";
            cmbUnit.Size = new System.Drawing.Size(300, 24);
            cmbUnit.TabIndex = 6;
            // 
            // btnSave
            // 
            btnSave.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            btnSave.Location = new System.Drawing.Point(120, 200);
            btnSave.Name = "btnSave";
            btnSave.Size = new System.Drawing.Size(120, 35);
            btnSave.TabIndex = 7;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            btnSave.Click += new System.EventHandler(btnSave_Click);
            // 
            // btnCancel
            // 
            btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            btnCancel.Location = new System.Drawing.Point(260, 200);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(120, 35);
            btnCancel.TabIndex = 8;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += new System.EventHandler(btnCancel_Click);
            // 
            // StudentEditForm
            // 
            AcceptButton = btnSave;
            CancelButton = btnCancel;
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(450, 260);
            Controls.Add(btnCancel);
            Controls.Add(btnSave);
            Controls.Add(cmbUnit);
            Controls.Add(lblUnit);
            Controls.Add(txtRank);
            Controls.Add(lblRank);
            Controls.Add(txtName);
            Controls.Add(lblName);
            Controls.Add(lblTitle);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "StudentEditForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Student Details";
            Load += new System.EventHandler(StudentEditForm_Load);
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.Label lblRank;
        private System.Windows.Forms.TextBox txtRank;
        private System.Windows.Forms.Label lblUnit;
        private System.Windows.Forms.ComboBox cmbUnit;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;
    }
}
