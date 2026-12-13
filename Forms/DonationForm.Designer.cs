namespace ROC.Forms
{
    partial class DonationForm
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
            lblInstructions = new System.Windows.Forms.Label();
            picQRCode = new System.Windows.Forms.PictureBox();
            btnClose = new System.Windows.Forms.Button();
            btnOpenPayPal = new System.Windows.Forms.Button();
            lblThankYou = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)picQRCode).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            lblTitle.Location = new System.Drawing.Point(103, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(227, 24);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Support ROC-V Trainer";
            lblTitle.Click += lblTitle_Click;
            // 
            // lblInstructions
            // 
            lblInstructions.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            lblInstructions.Location = new System.Drawing.Point(30, 60);
            lblInstructions.Name = "lblInstructions";
            lblInstructions.Size = new System.Drawing.Size(380, 80);
            lblInstructions.TabIndex = 1;
            lblInstructions.Text = "Scan the QR code below with your PayPal app\r\nto support the development of this training application.\r\n\r\nYour donation helps maintain and improve ROC-V Trainer!";
            lblInstructions.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            // 
            // picQRCode
            // 
            picQRCode.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            picQRCode.Location = new System.Drawing.Point(110, 150);
            picQRCode.Name = "picQRCode";
            picQRCode.Size = new System.Drawing.Size(220, 220);
            picQRCode.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            picQRCode.TabIndex = 2;
            picQRCode.TabStop = false;
            // 
            // btnClose
            // 
            btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            btnClose.Location = new System.Drawing.Point(250, 430);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(120, 35);
            btnClose.TabIndex = 3;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += btnClose_Click;
            // 
            // btnOpenPayPal
            // 
            btnOpenPayPal.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            btnOpenPayPal.Location = new System.Drawing.Point(70, 430);
            btnOpenPayPal.Name = "btnOpenPayPal";
            btnOpenPayPal.Size = new System.Drawing.Size(160, 35);
            btnOpenPayPal.TabIndex = 4;
            btnOpenPayPal.Text = "Open PayPal.me";
            btnOpenPayPal.UseVisualStyleBackColor = true;
            btnOpenPayPal.Click += btnOpenPayPal_Click;
            // 
            // lblThankYou
            // 
            lblThankYou.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Italic);
            lblThankYou.ForeColor = System.Drawing.Color.DarkGreen;
            lblThankYou.Location = new System.Drawing.Point(30, 385);
            lblThankYou.Name = "lblThankYou";
            lblThankYou.Size = new System.Drawing.Size(380, 30);
            lblThankYou.TabIndex = 5;
            lblThankYou.Text = "Thank you for your support! ??";
            lblThankYou.TextAlign = System.Drawing.ContentAlignment.TopCenter;
            lblThankYou.Click += lblThankYou_Click;
            // 
            // DonationForm
            // 
            AcceptButton = btnClose;
            AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(440, 485);
            Controls.Add(lblThankYou);
            Controls.Add(btnOpenPayPal);
            Controls.Add(btnClose);
            Controls.Add(picQRCode);
            Controls.Add(lblInstructions);
            Controls.Add(lblTitle);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DonationForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Support This Project";
            Load += DonationForm_Load;
            ((System.ComponentModel.ISupportInitialize)picQRCode).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblInstructions;
        private System.Windows.Forms.PictureBox picQRCode;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Button btnOpenPayPal;
        private System.Windows.Forms.Label lblThankYou;
    }
}
