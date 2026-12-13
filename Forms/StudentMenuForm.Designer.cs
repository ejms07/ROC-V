namespace ROC.Forms
{
    partial class StudentMenuForm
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
            btnLogin = new System.Windows.Forms.Button();
            btnPreTest = new System.Windows.Forms.Button();
            btnTraining = new System.Windows.Forms.Button();
            btnPostTest = new System.Windows.Forms.Button();
            btnProgress = new System.Windows.Forms.Button();
            btnBack = new System.Windows.Forms.Button();
            lblCurrentStudent = new System.Windows.Forms.Label();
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
            lblTitle.ForeColor = System.Drawing.Color.DarkGreen;
            lblTitle.Location = new System.Drawing.Point(292, 23);
            lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(232, 26);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "STUDENT SECTION";
            // 
            // btnLogin
            // 
            btnLogin.BackColor = System.Drawing.Color.LightSkyBlue;
            btnLogin.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            btnLogin.Location = new System.Drawing.Point(23, 23);
            btnLogin.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new System.Drawing.Size(292, 58);
            btnLogin.TabIndex = 1;
            btnLogin.Text = "Student Login / Register";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // btnPreTest
            // 
            btnPreTest.Enabled = false;
            btnPreTest.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            btnPreTest.Location = new System.Drawing.Point(23, 104);
            btnPreTest.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnPreTest.Name = "btnPreTest";
            btnPreTest.Size = new System.Drawing.Size(292, 58);
            btnPreTest.TabIndex = 2;
            btnPreTest.Text = "Pre-Test (20 Questions)";
            btnPreTest.UseVisualStyleBackColor = true;
            btnPreTest.Click += btnPreTest_Click;
            // 
            // btnTraining
            // 
            btnTraining.Enabled = false;
            btnTraining.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            btnTraining.Location = new System.Drawing.Point(23, 179);
            btnTraining.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnTraining.Name = "btnTraining";
            btnTraining.Size = new System.Drawing.Size(292, 58);
            btnTraining.TabIndex = 3;
            btnTraining.Text = "Training Exercise";
            btnTraining.UseVisualStyleBackColor = true;
            btnTraining.Click += btnTraining_Click;
            // 
            // btnPostTest
            // 
            btnPostTest.Enabled = false;
            btnPostTest.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            btnPostTest.Location = new System.Drawing.Point(23, 254);
            btnPostTest.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnPostTest.Name = "btnPostTest";
            btnPostTest.Size = new System.Drawing.Size(292, 58);
            btnPostTest.TabIndex = 4;
            btnPostTest.Text = "Post-Test (20 Questions)";
            btnPostTest.UseVisualStyleBackColor = true;
            btnPostTest.Click += btnPostTest_Click;
            // 
            // btnProgress
            // 
            btnProgress.Enabled = false;
            btnProgress.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F);
            btnProgress.Location = new System.Drawing.Point(23, 329);
            btnProgress.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnProgress.Name = "btnProgress";
            btnProgress.Size = new System.Drawing.Size(292, 58);
            btnProgress.TabIndex = 5;
            btnProgress.Text = "View Progress";
            btnProgress.UseVisualStyleBackColor = true;
            btnProgress.Click += btnProgress_Click;
            // 
            // btnBack
            // 
            btnBack.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            btnBack.Location = new System.Drawing.Point(101, 410);
            btnBack.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnBack.Name = "btnBack";
            btnBack.Size = new System.Drawing.Size(146, 52);
            btnBack.TabIndex = 6;
            btnBack.Text = "Back to Main Menu";
            btnBack.UseVisualStyleBackColor = true;
            btnBack.Click += btnBack_Click;
            // 
            // lblCurrentStudent
            // 
            lblCurrentStudent.AutoSize = true;
            lblCurrentStudent.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            lblCurrentStudent.Location = new System.Drawing.Point(292, 81);
            lblCurrentStudent.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblCurrentStudent.Name = "lblCurrentStudent";
            lblCurrentStudent.Size = new System.Drawing.Size(202, 17);
            lblCurrentStudent.TabIndex = 7;
            lblCurrentStudent.Text = "No student currently logged in.";
            // 
            // pnlMenu
            // 
            pnlMenu.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            pnlMenu.Controls.Add(btnAbout);
            pnlMenu.Controls.Add(btnHelp);
            pnlMenu.Controls.Add(btnLogin);
            pnlMenu.Controls.Add(btnPreTest);
            pnlMenu.Controls.Add(btnTraining);
            pnlMenu.Controls.Add(btnPostTest);
            pnlMenu.Controls.Add(btnProgress);
            pnlMenu.Controls.Add(btnBack);
            pnlMenu.Location = new System.Drawing.Point(292, 127);
            pnlMenu.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            pnlMenu.Name = "pnlMenu";
            pnlMenu.Size = new System.Drawing.Size(350, 484);
            pnlMenu.TabIndex = 8;
            // 
            // btnAbout
            // 
            btnAbout.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            btnAbout.Location = new System.Drawing.Point(23, 410);
            btnAbout.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new System.Drawing.Size(70, 52);
            btnAbout.TabIndex = 7;
            btnAbout.Text = "About";
            btnAbout.UseVisualStyleBackColor = true;
            btnAbout.Click += btnAbout_Click;
            // 
            // btnHelp
            // 
            btnHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            btnHelp.Location = new System.Drawing.Point(253, 410);
            btnHelp.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnHelp.Name = "btnHelp";
            btnHelp.Size = new System.Drawing.Size(62, 52);
            btnHelp.TabIndex = 8;
            btnHelp.Text = "Help";
            btnHelp.UseVisualStyleBackColor = true;
            btnHelp.Click += btnHelp_Click;
            // 
            // lblInstructions
            // 
            lblInstructions.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            lblInstructions.Location = new System.Drawing.Point(117, 635);
            lblInstructions.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblInstructions.Name = "lblInstructions";
            lblInstructions.Size = new System.Drawing.Size(700, 46);
            lblInstructions.TabIndex = 9;
            lblInstructions.Text = "Log in, take the Pre-Test to establish your baseline,\r\npractice with Training Exercises, then take the Post-Test to measure improvement.";
            lblInstructions.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // StudentMenuForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(933, 692);
            Controls.Add(lblInstructions);
            Controls.Add(pnlMenu);
            Controls.Add(lblCurrentStudent);
            Controls.Add(lblTitle);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "StudentMenuForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Student Section";
            Load += StudentMenuForm_Load;
            pnlMenu.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Button btnLogin;
        private System.Windows.Forms.Button btnPreTest;
        private System.Windows.Forms.Button btnTraining;
        private System.Windows.Forms.Button btnPostTest;
        private System.Windows.Forms.Button btnProgress;
        private System.Windows.Forms.Button btnBack;
        private System.Windows.Forms.Label lblCurrentStudent;
        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.Button btnAbout;
        private System.Windows.Forms.Button btnHelp;
    }
}
