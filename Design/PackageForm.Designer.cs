namespace PestControl.Design
{
    partial class PackageForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            dgvPackage = new DataGridView();
            panel1 = new Panel();
            txtPackageId = new TextBox();
            label2 = new Label();
            label3 = new Label();
            txtDescription = new TextBox();
            lblName = new Label();
            txtPrice = new TextBox();
            txtPackageName = new TextBox();
            label5 = new Label();
            btnDelete = new Button();
            btnEdit = new Button();
            btnSave = new Button();
            btnAdd = new Button();
            label1 = new Label();
            ((System.ComponentModel.ISupportInitialize)dgvPackage).BeginInit();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // dgvPackage
            // 
            dgvPackage.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPackage.Location = new Point(16, 381);
            dgvPackage.Name = "dgvPackage";
            dgvPackage.RowHeadersWidth = 51;
            dgvPackage.Size = new Size(443, 188);
            dgvPackage.TabIndex = 21;
            // 
            // panel1
            // 
            panel1.Controls.Add(txtPackageId);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtDescription);
            panel1.Controls.Add(lblName);
            panel1.Controls.Add(txtPrice);
            panel1.Controls.Add(txtPackageName);
            panel1.Controls.Add(label5);
            panel1.Location = new Point(25, 44);
            panel1.Name = "panel1";
            panel1.Size = new Size(427, 248);
            panel1.TabIndex = 20;
            // 
            // txtPackageId
            // 
            txtPackageId.Location = new Point(195, 30);
            txtPackageId.Name = "txtPackageId";
            txtPackageId.Size = new Size(184, 27);
            txtPackageId.TabIndex = 2;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(7, 33);
            label2.Name = "label2";
            label2.Size = new Size(80, 20);
            label2.TabIndex = 1;
            label2.Text = "Package Id";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(7, 138);
            label3.Name = "label3";
            label3.Size = new Size(85, 20);
            label3.TabIndex = 3;
            label3.Text = "Description";
            // 
            // txtDescription
            // 
            txtDescription.Location = new Point(195, 131);
            txtDescription.Name = "txtDescription";
            txtDescription.Size = new Size(184, 27);
            txtDescription.TabIndex = 4;
            // 
            // Name
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(7, 84);
            lblName.Name = "Name";
            lblName.Size = new Size(107, 20);
            lblName.TabIndex = 5;
            lblName.Text = "Package Name";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(195, 186);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(184, 27);
            txtPrice.TabIndex = 8;
            // 
            // txtPackageName
            // 
            txtPackageName.Location = new Point(195, 81);
            txtPackageName.Name = "txtPackageName";
            txtPackageName.Size = new Size(184, 27);
            txtPackageName.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(7, 189);
            label5.Name = "label5";
            label5.Size = new Size(41, 20);
            label5.TabIndex = 7;
            label5.Text = "Price";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(358, 318);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 28);
            btnDelete.TabIndex = 19;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(246, 318);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 28);
            btnEdit.TabIndex = 18;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(135, 318);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 28);
            btnSave.TabIndex = 17;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(25, 318);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 28);
            btnAdd.TabIndex = 16;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(159, 3);
            label1.Name = "label1";
            label1.Size = new Size(164, 28);
            label1.TabIndex = 15;
            label1.Text = "PACKAGE FORM";
            // 
            // PackageForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(480, 585);
            Controls.Add(dgvPackage);
            Controls.Add(panel1);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnSave);
            Controls.Add(btnAdd);
            Controls.Add(label1);
            this.Name = "PackageForm";
            this.Text = "PackageForm";
            ((System.ComponentModel.ISupportInitialize)dgvPackage).EndInit();
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private DataGridView dgvPackage;
        private Panel panel1;
        private TextBox txtPackageId;
        private Label label2;
        private Label label3;
        private TextBox txtDescription;
        private Label lblName;
        private TextBox txtPrice;
        private TextBox txtPackageName;
        private Label label5;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnSave;
        private Button btnAdd;
        private Label label1;
    }
}