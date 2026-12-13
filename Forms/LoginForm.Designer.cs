namespace ROC.Forms
{
    partial class LoginForm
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
            lblSelectStudent = new System.Windows.Forms.Label();
            cmbStudents = new System.Windows.Forms.ComboBox();
            btnLogin = new System.Windows.Forms.Button();
            btnCancel = new System.Windows.Forms.Button();
            lblUnitInfo = new System.Windows.Forms.Label();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            lblTitle.Location = new System.Drawing.Point(80, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(290, 26);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Student Section Login";
            // 
            // lblSelectStudent
            // 
            lblSelectStudent.AutoSize = true;
            lblSelectStudent.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            lblSelectStudent.Location = new System.Drawing.Point(30, 80);
            lblSelectStudent.Name = "lblSelectStudent";
            lblSelectStudent.Size = new System.Drawing.Size(141, 17);
            lblSelectStudent.TabIndex = 1;
            lblSelectStudent.Text = "Select Your Name:";
            // 
            // cmbStudents
            // 
            cmbStudents.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            cmbStudents.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            cmbStudents.FormattingEnabled = true;
            cmbStudents.Location = new System.Drawing.Point(30, 110);
            cmbStudents.Name = "cmbStudents";
            cmbStudents.Size = new System.Drawing.Size(380, 24);
            cmbStudents.TabIndex = 2;
            cmbStudents.SelectedIndexChanged += new System.EventHandler(cmbStudents_SelectedIndexChanged);
            // 
            // btnLogin
            // 
            btnLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            btnLogin.Location = new System.Drawing.Point(110, 200);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new System.Drawing.Size(120, 35);
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Login";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += new System.EventHandler(btnLogin_Click);
            // 
            // btnCancel
            // 
            btnCancel.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            btnCancel.Location = new System.Drawing.Point(250, 200);
            btnCancel.Name = "btnCancel";
            btnCancel.Size = new System.Drawing.Size(120, 35);
            btnCancel.TabIndex = 4;
            btnCancel.Text = "Cancel";
            btnCancel.UseVisualStyleBackColor = true;
            btnCancel.Click += new System.EventHandler(btnCancel_Click);
            // 
            // lblUnitInfo
            // 
            lblUnitInfo.AutoSize = true;
            lblUnitInfo.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            lblUnitInfo.ForeColor = System.Drawing.Color.DarkGreen;
            lblUnitInfo.Location = new System.Drawing.Point(30, 150);
            lblUnitInfo.Name = "lblUnitInfo";
            lblUnitInfo.Size = new System.Drawing.Size(79, 15);
            lblUnitInfo.TabIndex = 5;
            lblUnitInfo.Text = "Unit: [Not Set]";
            lblUnitInfo.Visible = false;
            // 
            // LoginForm
            // 
            AcceptButton = btnLogin;
            CancelButton = btnCancel;
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(450, 260);
            Controls.Add(lblUnitInfo);
            Controls.Add(btnCancel);
            Controls.Add(btnLogin);
            Controls.Add(cmbStudents);
            Controls.Add(lblSelectStudent);
            Controls.Add(lblTitle);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "LoginForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Student Login";
            Load += new System.EventHandler(LoginForm_Load);
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSelectStudent;
        private System.Windows.Forms.ComboBox cmbStudents;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnCancel;
        private System.Windows.Forms.Label lblUnitInfo;
    }
}
