namespace PestControl.Design
{
    partial class ClientForm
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
            label1 = new Label();
            label2 = new Label();
            txtClientId = new TextBox();
            txtAddress = new TextBox();
            label3 = new Label();
            txtClientName = new TextBox();
            lblName = new Label();
            txtPhone = new TextBox();
            label5 = new Label();
            btnAdd = new Button();
            btnSave = new Button();
            btnEdit = new Button();
            btnDelete = new Button();
            panel1 = new Panel();
            dgvClient = new DataGridView();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClient).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(160, 13);
            label1.Name = "label1";
            label1.Size = new Size(142, 28);
            label1.TabIndex = 0;
            label1.Text = "CLIENT FORM";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Location = new Point(7, 33);
            label2.Name = "label2";
            label2.Size = new Size(64, 20);
            label2.TabIndex = 1;
            label2.Text = "Client Id";
            // 
            // txtClientId
            // 
            txtClientId.Location = new Point(195, 30);
            txtClientId.Name = "txtClientId";
            txtClientId.Size = new Size(184, 27);
            txtClientId.TabIndex = 2;
            // 
            // txtAddress
            // 
            txtAddress.Location = new Point(195, 131);
            txtAddress.Name = "txtAddress";
            txtAddress.Size = new Size(184, 27);
            txtAddress.TabIndex = 4;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Location = new Point(7, 138);
            label3.Name = "label3";
            label3.Size = new Size(62, 20);
            label3.TabIndex = 3;
            label3.Text = "Address";
            // 
            // txtClientName
            // 
            txtClientName.Location = new Point(195, 81);
            txtClientName.Name = "txtClientName";
            txtClientName.Size = new Size(184, 27);
            txtClientName.TabIndex = 6;
            // 
            // Name
            // 
            lblName.AutoSize = true;
            lblName.Location = new Point(7, 84);
            lblName.Name = "Name";
            lblName.Size = new Size(91, 20);
            lblName.TabIndex = 5;
            lblName.Text = "Client Name";
            // 
            // txtPhone
            // 
            txtPhone.Location = new Point(195, 186);
            txtPhone.Name = "txtPhone";
            txtPhone.Size = new Size(184, 27);
            txtPhone.TabIndex = 8;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Location = new Point(7, 189);
            label5.Name = "label5";
            label5.Size = new Size(50, 20);
            label5.TabIndex = 7;
            label5.Text = "Phone";
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(26, 328);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 28);
            btnAdd.TabIndex = 9;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(136, 328);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 28);
            btnSave.TabIndex = 10;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(247, 328);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 28);
            btnEdit.TabIndex = 11;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(359, 328);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 28);
            btnDelete.TabIndex = 12;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // panel1
            // 
            panel1.Controls.Add(txtClientId);
            panel1.Controls.Add(label2);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(txtAddress);
            panel1.Controls.Add(lblName);
            panel1.Controls.Add(txtPhone);
            panel1.Controls.Add(txtClientName);
            panel1.Controls.Add(label5);
            panel1.Location = new Point(26, 54);
            panel1.Name = "panel1";
            panel1.Size = new Size(427, 248);
            panel1.TabIndex = 13;
            // 
            // dgvClient
            // 
            dgvClient.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvClient.Location = new Point(17, 391);
            dgvClient.Name = "dgvClient";
            dgvClient.RowHeadersWidth = 51;
            dgvClient.Size = new Size(443, 188);
            dgvClient.TabIndex = 14;
            // 
            // ClientForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(472, 595);
            Controls.Add(dgvClient);
            Controls.Add(panel1);
            Controls.Add(btnDelete);
            Controls.Add(btnEdit);
            Controls.Add(btnSave);
            Controls.Add(btnAdd);
            Controls.Add(label1);
            this.Name = "ClientForm";
            this.Text = "ClientForm";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvClient).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox txtClientId;
        private TextBox txtAddress;
        private Label label3;
        private TextBox txtClientName;
        private Label lblName;
        private TextBox txtPhone;
        private Label label5;
        private Button btnAdd;
        private Button btnSave;
        private Button btnEdit;
        private Button btnDelete;
        private Panel panel1;
        private DataGridView dgvClient;
    }
}