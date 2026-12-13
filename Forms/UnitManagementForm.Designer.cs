namespace ROC.Forms
{
    partial class UnitManagementForm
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
            dgvUnits = new System.Windows.Forms.DataGridView();
            btnAdd = new System.Windows.Forms.Button();
            btnEdit = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            btnClose = new System.Windows.Forms.Button();
            lblInstructions = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)dgvUnits).BeginInit();
            SuspendLayout();
            // 
            // lblTitle
            // 
            lblTitle.AutoSize = true;
            lblTitle.Font = new System.Drawing.Font("Microsoft Sans Serif", 14F, System.Drawing.FontStyle.Bold);
            lblTitle.ForeColor = System.Drawing.Color.DarkBlue;
            lblTitle.Location = new System.Drawing.Point(280, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Size = new System.Drawing.Size(180, 24);
            lblTitle.TabIndex = 0;
            lblTitle.Text = "Unit Management";
            // 
            // dgvUnits
            // 
            dgvUnits.AllowUserToAddRows = false;
            dgvUnits.AllowUserToDeleteRows = false;
            dgvUnits.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dgvUnits.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvUnits.Location = new System.Drawing.Point(20, 80);
            dgvUnits.MultiSelect = false;
            dgvUnits.Name = "dgvUnits";
            dgvUnits.ReadOnly = true;
            dgvUnits.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            dgvUnits.Size = new System.Drawing.Size(760, 350);
            dgvUnits.TabIndex = 1;
            // 
            // btnAdd
            // 
            btnAdd.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            btnAdd.Location = new System.Drawing.Point(180, 450);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new System.Drawing.Size(120, 40);
            btnAdd.TabIndex = 2;
            btnAdd.Text = "Add Unit";
            btnAdd.UseVisualStyleBackColor = true;
            btnAdd.Click += new System.EventHandler(btnAdd_Click);
            // 
            // btnEdit
            // 
            btnEdit.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            btnEdit.Location = new System.Drawing.Point(320, 450);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new System.Drawing.Size(120, 40);
            btnEdit.TabIndex = 3;
            btnEdit.Text = "Edit Unit";
            btnEdit.UseVisualStyleBackColor = true;
            btnEdit.Click += new System.EventHandler(btnEdit_Click);
            // 
            // btnDelete
            // 
            btnDelete.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            btnDelete.Location = new System.Drawing.Point(460, 450);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new System.Drawing.Size(120, 40);
            btnDelete.TabIndex = 4;
            btnDelete.Text = "Delete Unit";
            btnDelete.UseVisualStyleBackColor = true;
            btnDelete.Click += new System.EventHandler(btnDelete_Click);
            // 
            // btnClose
            // 
            btnClose.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            btnClose.Location = new System.Drawing.Point(600, 450);
            btnClose.Name = "btnClose";
            btnClose.Size = new System.Drawing.Size(120, 40);
            btnClose.TabIndex = 5;
            btnClose.Text = "Close";
            btnClose.UseVisualStyleBackColor = true;
            btnClose.Click += new System.EventHandler(btnClose_Click);
            // 
            // lblInstructions
            // 
            lblInstructions.AutoSize = true;
            lblInstructions.Location = new System.Drawing.Point(20, 55);
            lblInstructions.Name = "lblInstructions";
            lblInstructions.Size = new System.Drawing.Size(450, 13);
            lblInstructions.TabIndex = 6;
            lblInstructions.Text = "Manage training units and assign vehicles to each unit for training purposes.";
            // 
            // UnitManagementForm
            // 
            AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(800, 520);
            Controls.Add(lblInstructions);
            Controls.Add(btnClose);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnAdd);
            Controls.Add(dgvUnits);
            Controls.Add(lblTitle);
            FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            Name = "UnitManagementForm";
            StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            Text = "Unit Management";
            Load += new System.EventHandler(UnitManagementForm_Load);
            ((System.ComponentModel.ISupportInitialize)dgvUnits).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.DataGridView dgvUnits;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClose;
        private System.Windows.Forms.Label lblInstructions;
    }
}
