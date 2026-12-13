namespace ROC.Forms
{
    partial class TestForm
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
            this.components = new System.ComponentModel.Container();
            this.lblTestTitle = new System.Windows.Forms.Label();
            this.lblStudent = new System.Windows.Forms.Label();
            this.lblProgress = new System.Windows.Forms.Label();
            this.lblQuestion = new System.Windows.Forms.Label();
            this.picVehicle = new System.Windows.Forms.PictureBox();
            this.lblSightType = new System.Windows.Forms.Label();
            this.btnFriendly = new System.Windows.Forms.Button();
            this.btnEnemy = new System.Windows.Forms.Button();
            this.lblTimer = new System.Windows.Forms.Label();
            this.timer1 = new System.Windows.Forms.Timer(this.components);
            this.pnlButtons = new System.Windows.Forms.Panel();
            this.lblVehicleName = new System.Windows.Forms.Label();
            this.lblVehicleDescription = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.picVehicle)).BeginInit();
            this.pnlButtons.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTestTitle
            // 
            this.lblTestTitle.AutoSize = true;
            this.lblTestTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.lblTestTitle.Location = new System.Drawing.Point(20, 20);
            this.lblTestTitle.Name = "lblTestTitle";
            this.lblTestTitle.Size = new System.Drawing.Size(119, 24);
            this.lblTestTitle.TabIndex = 0;
            this.lblTestTitle.Text = "ROC-V Test";
            // 
            // lblStudent
            // 
            this.lblStudent.AutoSize = true;
            this.lblStudent.Location = new System.Drawing.Point(20, 55);
            this.lblStudent.Name = "lblStudent";
            this.lblStudent.Size = new System.Drawing.Size(47, 13);
            this.lblStudent.TabIndex = 1;
            this.lblStudent.Text = "Student:";
            // 
            // lblProgress
            // 
            this.lblProgress.AutoSize = true;
            this.lblProgress.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblProgress.Location = new System.Drawing.Point(20, 85);
            this.lblProgress.Name = "lblProgress";
            this.lblProgress.Size = new System.Drawing.Size(98, 17);
            this.lblProgress.TabIndex = 2;
            this.lblProgress.Text = "Question 1/20";
            // 
            // lblQuestion
            // 
            this.lblQuestion.AutoSize = true;
            this.lblQuestion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblQuestion.Location = new System.Drawing.Point(20, 120);
            this.lblQuestion.Name = "lblQuestion";
            this.lblQuestion.Size = new System.Drawing.Size(348, 20);
            this.lblQuestion.TabIndex = 3;
            this.lblQuestion.Text = "Is this vehicle FRIENDLY or ENEMY?";
            // 
            // picVehicle
            // 
            this.picVehicle.BackColor = System.Drawing.Color.Black;
            this.picVehicle.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picVehicle.Location = new System.Drawing.Point(24, 170);
            this.picVehicle.Name = "picVehicle";
            this.picVehicle.Size = new System.Drawing.Size(750, 400);
            this.picVehicle.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picVehicle.TabIndex = 4;
            this.picVehicle.TabStop = false;
            // 
            // lblSightType
            // 
            this.lblSightType.AutoSize = true;
            this.lblSightType.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblSightType.Location = new System.Drawing.Point(20, 145);
            this.lblSightType.Name = "lblSightType";
            this.lblSightType.Size = new System.Drawing.Size(131, 17);
            this.lblSightType.TabIndex = 5;
            this.lblSightType.Text = "Sight: Daylight View";
            // 
            // btnFriendly
            // 
            this.btnFriendly.BackColor = System.Drawing.Color.LightGreen;
            this.btnFriendly.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.btnFriendly.Location = new System.Drawing.Point(50, 15);
            this.btnFriendly.Name = "btnFriendly";
            this.btnFriendly.Size = new System.Drawing.Size(200, 60);
            this.btnFriendly.TabIndex = 6;
            this.btnFriendly.Text = "FRIENDLY";
            this.btnFriendly.UseVisualStyleBackColor = false;
            this.btnFriendly.Click += new System.EventHandler(this.btnFriendly_Click);
            // 
            // btnEnemy
            // 
            this.btnEnemy.BackColor = System.Drawing.Color.LightCoral;
            this.btnEnemy.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            this.btnEnemy.Location = new System.Drawing.Point(280, 15);
            this.btnEnemy.Name = "btnEnemy";
            this.btnEnemy.Size = new System.Drawing.Size(200, 60);
            this.btnEnemy.TabIndex = 7;
            this.btnEnemy.Text = "ENEMY";
            this.btnEnemy.UseVisualStyleBackColor = false;
            this.btnEnemy.Click += new System.EventHandler(this.btnEnemy_Click);
            // 
            // lblTimer
            // 
            this.lblTimer.AutoSize = true;
            this.lblTimer.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblTimer.Location = new System.Drawing.Point(650, 55);
            this.lblTimer.Name = "lblTimer";
            this.lblTimer.Size = new System.Drawing.Size(97, 17);
            this.lblTimer.TabIndex = 8;
            this.lblTimer.Text = "Time: 00:00:00";
            // 
            // timer1
            // 
            this.timer1.Interval = 1000;
            this.timer1.Tick += new System.EventHandler(this.timer1_Tick);
            // 
            // pnlButtons
            // 
            this.pnlButtons.Controls.Add(this.btnFriendly);
            this.pnlButtons.Controls.Add(this.btnEnemy);
            this.pnlButtons.Location = new System.Drawing.Point(120, 640);
            this.pnlButtons.Name = "pnlButtons";
            this.pnlButtons.Size = new System.Drawing.Size(550, 90);
            this.pnlButtons.TabIndex = 9;
            // 
            // lblVehicleName
            // 
            this.lblVehicleName.AutoSize = true;
            this.lblVehicleName.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblVehicleName.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblVehicleName.Location = new System.Drawing.Point(24, 580);
            this.lblVehicleName.Name = "lblVehicleName";
            this.lblVehicleName.Size = new System.Drawing.Size(57, 20);
            this.lblVehicleName.TabIndex = 10;
            this.lblVehicleName.Text = "Name";
            this.lblVehicleName.Visible = false;
            // 
            // lblVehicleDescription
            // 
            this.lblVehicleDescription.AutoSize = true;
            this.lblVehicleDescription.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblVehicleDescription.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblVehicleDescription.Location = new System.Drawing.Point(24, 605);
            this.lblVehicleDescription.Name = "lblVehicleDescription";
            this.lblVehicleDescription.Size = new System.Drawing.Size(79, 17);
            this.lblVehicleDescription.TabIndex = 11;
            this.lblVehicleDescription.Text = "Description";
            this.lblVehicleDescription.Visible = false;
            // 
            // TestForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 750);
            this.Controls.Add(this.lblVehicleDescription);
            this.Controls.Add(this.lblVehicleName);
            this.Controls.Add(this.pnlButtons);
            this.Controls.Add(this.lblTimer);
            this.Controls.Add(this.lblSightType);
            this.Controls.Add(this.picVehicle);
            this.Controls.Add(this.lblQuestion);
            this.Controls.Add(this.lblProgress);
            this.Controls.Add(this.lblStudent);
            this.Controls.Add(this.lblTestTitle);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.Name = "TestForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ROC-V Test";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.TestForm_FormClosing);
            this.Load += new System.EventHandler(this.TestForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.picVehicle)).EndInit();
            this.pnlButtons.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTestTitle;
        private System.Windows.Forms.Label lblStudent;
        private System.Windows.Forms.Label lblProgress;
        private System.Windows.Forms.Label lblQuestion;
        private System.Windows.Forms.PictureBox picVehicle;
        private System.Windows.Forms.Label lblSightType;
        private System.Windows.Forms.Button btnFriendly;
        private System.Windows.Forms.Button btnEnemy;
        private System.Windows.Forms.Label lblTimer;
        private System.Windows.Forms.Timer timer1;
        private System.Windows.Forms.Panel pnlButtons;
        private System.Windows.Forms.Label lblVehicleName;
        private System.Windows.Forms.Label lblVehicleDescription;
    }
}
