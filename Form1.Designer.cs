namespace ROC
{
    partial class Form1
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

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTitle = new System.Windows.Forms.Label();
            lblSubtitle = new System.Windows.Forms.Label();
            btnStudentSection = new System.Windows.Forms.Button();
            btnAdminSection = new System.Windows.Forms.Button();
            btnExit = new System.Windows.Forms.Button();
            lblInstructions = new System.Windows.Forms.Label();
            pictureBox1 = new System.Windows.Forms.PictureBox();
            btnAbout = new System.Windows.Forms.Button();
            btnHelp = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 20F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            lblTitle.Location = new System.Drawing.Point(155, 35);
            lblTitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(625, 31);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Recognition of Combatants - Vehicles (ROC-V)";
            // 
            // lblSubtitle
            // 
            lblSubtitle.AutoSize = true;
            lblSubtitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            lblSubtitle.Location = new System.Drawing.Point(365, 81);
            lblSubtitle.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Size = new System.Drawing.Size(209, 20);
            lblSubtitle.TabIndex = 1;
            lblSubtitle.Text = "Vehicle Identification Trainer";
            // 
            // btnStudentSection
            // 
            btnStudentSection.BackColor = System.Drawing.Color.LightGreen;
            btnStudentSection.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            btnStudentSection.Location = new System.Drawing.Point(233, 231);
            btnStudentSection.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnStudentSection.Name = "btnStudentSection";
            btnStudentSection.Size = new System.Drawing.Size(467, 92);
            btnStudentSection.TabIndex = 2;
            btnStudentSection.Text = "STUDENT SECTION";
            btnStudentSection.UseVisualStyleBackColor = false;
            btnStudentSection.Click += btnStudentSection_Click;
            // 
            // btnAdminSection
            // 
            btnAdminSection.BackColor = System.Drawing.Color.LightSkyBlue;
            btnAdminSection.Font = new System.Drawing.Font("Microsoft Sans Serif", 16F, System.Drawing.FontStyle.Bold);
            btnAdminSection.Location = new System.Drawing.Point(233, 346);
            btnAdminSection.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnAdminSection.Name = "btnAdminSection";
            btnAdminSection.Size = new System.Drawing.Size(467, 92);
            btnAdminSection.TabIndex = 3;
            btnAdminSection.Text = "ADMIN SECTION";
            btnAdminSection.UseVisualStyleBackColor = false;
            btnAdminSection.Click += btnAdminSection_Click;
            // 
            // btnExit
            // 
            btnExit.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            btnExit.Location = new System.Drawing.Point(567, 485);
            btnExit.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnExit.Name = "btnExit";
            btnExit.Size = new System.Drawing.Size(133, 52);
            btnExit.TabIndex = 4;
            btnExit.Text = "Exit";
            btnExit.UseVisualStyleBackColor = true;
            btnExit.Click += btnExit_Click;
            // 
            // lblInstructions
            // 
            lblInstructions.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            lblInstructions.Location = new System.Drawing.Point(117, 150);
            lblInstructions.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            lblInstructions.Name = "lblInstructions";
            lblInstructions.Size = new System.Drawing.Size(700, 58);
            lblInstructions.TabIndex = 5;
            lblInstructions.Text = "Welcome to the ROC-V Trainer\r\nStudents: Take tests and track progress\r\nAdmins: Configure tests, manage vehicles, and view reports";
            lblInstructions.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // pictureBox1
            // 
            pictureBox1.Location = new System.Drawing.Point(350, 565);
            pictureBox1.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new System.Drawing.Size(233, 115);
            pictureBox1.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 6;
            pictureBox1.TabStop = false;
            // 
            // btnAbout
            // 
            btnAbout.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            btnAbout.Location = new System.Drawing.Point(233, 485);
            btnAbout.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnAbout.Name = "btnAbout";
            btnAbout.Size = new System.Drawing.Size(148, 52);
            btnAbout.TabIndex = 7;
            btnAbout.Text = "About";
            btnAbout.UseVisualStyleBackColor = true;
            btnAbout.Click += btnAbout_Click;
            // 
            // btnHelp
            // 
            btnHelp.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F);
            btnHelp.Location = new System.Drawing.Point(407, 485);
            btnHelp.Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            btnHelp.Name = "btnHelp";
            btnHelp.Size = new System.Drawing.Size(136, 52);
            btnHelp.TabIndex = 8;
            btnHelp.Text = "Help";
            btnHelp.UseVisualStyleBackColor = true;
            btnHelp.Click += btnHelp_Click;
            // 
            // Form1
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(933, 577);
            Controls.Add(btnAbout);
            Controls.Add(btnHelp);
            Controls.Add(pictureBox1);
            Controls.Add(lblInstructions);
            Controls.Add(btnExit);
            Controls.Add(btnAdminSection);
            Controls.Add(btnStudentSection);
            Controls.Add(lblSubtitle);
            Controls.Add(lblTitle);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            Margin = new System.Windows.Forms.Padding(4, 3, 4, 3);
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "ROC-V Trainer - Main Menu";
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Button btnStudentSection;
        private System.Windows.Forms.Button btnAdminSection;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.PictureBox pictureBox1;
        private System.Windows.Forms.Button btnAbout;
        private System.Windows.Forms.Button btnHelp;
    }
}

