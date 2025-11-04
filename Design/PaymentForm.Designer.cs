namespace PestControl.Design
{
    partial class PaymentForm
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
            panel1 = new Panel();
            label2 = new Label();
            textBox1 = new TextBox();
            label3 = new Label();
            cmbPackage = new ComboBox();
            cmbClient = new ComboBox();
            label4 = new Label();
            txtDeskripsi = new TextBox();
            txtTransactionCode = new TextBox();
            label5 = new Label();
            txtPrice = new TextBox();
            label6 = new Label();
            txtAmount = new TextBox();
            label7 = new Label();
            txtTotal = new TextBox();
            label8 = new Label();
            dgvPayment = new DataGridView();
            label9 = new Label();
            btnDelete = new Button();
            btnEdit = new Button();
            btnSave = new Button();
            btnAdd = new Button();
            dtPayment = new DateTimePicker();
            panel1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPayment).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(477, 9);
            label1.Name = "label1";
            label1.Size = new Size(192, 31);
            label1.TabIndex = 0;
            label1.Text = "PAYMENT FORM";
            // 
            // panel1
            // 
            panel1.Controls.Add(dtPayment);
            panel1.Controls.Add(btnDelete);
            panel1.Controls.Add(btnEdit);
            panel1.Controls.Add(btnSave);
            panel1.Controls.Add(btnAdd);
            panel1.Controls.Add(label9);
            panel1.Controls.Add(dgvPayment);
            panel1.Controls.Add(txtTotal);
            panel1.Controls.Add(label8);
            panel1.Controls.Add(txtAmount);
            panel1.Controls.Add(label7);
            panel1.Controls.Add(txtPrice);
            panel1.Controls.Add(label6);
            panel1.Controls.Add(txtTransactionCode);
            panel1.Controls.Add(label5);
            panel1.Controls.Add(txtDeskripsi);
            panel1.Controls.Add(label4);
            panel1.Controls.Add(cmbClient);
            panel1.Controls.Add(cmbPackage);
            panel1.Controls.Add(label3);
            panel1.Controls.Add(textBox1);
            panel1.Controls.Add(label2);
            panel1.Location = new Point(12, 43);
            panel1.Name = "panel1";
            panel1.Size = new Size(1140, 473);
            panel1.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 9F);
            label2.Location = new Point(12, 32);
            label2.Name = "label2";
            label2.Size = new Size(82, 20);
            label2.TabIndex = 0;
            label2.Text = "Payment Id";
            // 
            // textBox1
            // 
            textBox1.Location = new Point(129, 27);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(368, 27);
            textBox1.TabIndex = 1;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 9F);
            label3.Location = new Point(12, 77);
            label3.Name = "label3";
            label3.Size = new Size(47, 20);
            label3.TabIndex = 2;
            label3.Text = "Client";
            // 
            // cmbPackage
            // 
            cmbPackage.FormattingEnabled = true;
            cmbPackage.Location = new Point(129, 115);
            cmbPackage.Name = "cmbPackage";
            cmbPackage.Size = new Size(83, 28);
            cmbPackage.TabIndex = 4;
            // 
            // cmbClient
            // 
            cmbClient.FormattingEnabled = true;
            cmbClient.Location = new Point(129, 66);
            cmbClient.Name = "cmbClient";
            cmbClient.Size = new Size(368, 28);
            cmbClient.TabIndex = 5;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 9F);
            label4.Location = new Point(12, 126);
            label4.Name = "label4";
            label4.Size = new Size(63, 20);
            label4.TabIndex = 6;
            label4.Text = "Package";
            // 
            // txtDeskripsi
            // 
            txtDeskripsi.Location = new Point(230, 116);
            txtDeskripsi.Multiline = true;
            txtDeskripsi.Name = "txtDeskripsi";
            txtDeskripsi.Size = new Size(267, 162);
            txtDeskripsi.TabIndex = 7;
            // 
            // txtTransactionCode
            // 
            txtTransactionCode.Location = new Point(141, 300);
            txtTransactionCode.Name = "txtTransactionCode";
            txtTransactionCode.Size = new Size(356, 27);
            txtTransactionCode.TabIndex = 9;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI", 9F);
            label5.Location = new Point(12, 303);
            label5.Name = "label5";
            label5.Size = new Size(123, 20);
            label5.TabIndex = 8;
            label5.Text = "Transaction Code";
            // 
            // txtPrice
            // 
            txtPrice.Location = new Point(131, 348);
            txtPrice.Name = "txtPrice";
            txtPrice.Size = new Size(121, 27);
            txtPrice.TabIndex = 11;
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Segoe UI", 9F);
            label6.Location = new Point(18, 348);
            label6.Name = "label6";
            label6.Size = new Size(41, 20);
            label6.TabIndex = 10;
            label6.Text = "Price";
            // 
            // txtAmount
            // 
            txtAmount.Location = new Point(376, 348);
            txtAmount.Name = "txtAmount";
            txtAmount.Size = new Size(121, 27);
            txtAmount.TabIndex = 13;
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Segoe UI", 9F);
            label7.Location = new Point(302, 351);
            label7.Name = "label7";
            label7.Size = new Size(62, 20);
            label7.TabIndex = 12;
            label7.Text = "Amount";
            // 
            // txtTotal
            // 
            txtTotal.Location = new Point(129, 407);
            txtTotal.Name = "txtTotal";
            txtTotal.Size = new Size(210, 27);
            txtTotal.TabIndex = 15;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI", 9F);
            label8.Location = new Point(19, 410);
            label8.Name = "label8";
            label8.Size = new Size(42, 20);
            label8.TabIndex = 14;
            label8.Text = "Total";
            // 
            // dgvPayment
            // 
            dgvPayment.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            dgvPayment.Location = new Point(620, 50);
            dgvPayment.Name = "dgvPayment";
            dgvPayment.RowHeadersWidth = 51;
            dgvPayment.Size = new Size(487, 228);
            dgvPayment.TabIndex = 16;
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI", 9F);
            label9.Location = new Point(620, 13);
            label9.Name = "label9";
            label9.Size = new Size(112, 20);
            label9.TabIndex = 17;
            label9.Text = "Payment Data : ";
            // 
            // btnDelete
            // 
            btnDelete.Location = new Point(978, 321);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(94, 28);
            btnDelete.TabIndex = 21;
            btnDelete.Text = "Delete";
            btnDelete.UseVisualStyleBackColor = true;
            // 
            // btnEdit
            // 
            btnEdit.Location = new Point(866, 321);
            btnEdit.Name = "btnEdit";
            btnEdit.Size = new Size(94, 28);
            btnEdit.TabIndex = 20;
            btnEdit.Text = "Edit";
            btnEdit.UseVisualStyleBackColor = true;
            // 
            // btnSave
            // 
            btnSave.Location = new Point(755, 321);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(94, 28);
            btnSave.TabIndex = 19;
            btnSave.Text = "Save";
            btnSave.UseVisualStyleBackColor = true;
            // 
            // btnAdd
            // 
            btnAdd.Location = new Point(645, 321);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(94, 28);
            btnAdd.TabIndex = 18;
            btnAdd.Text = "Add";
            btnAdd.UseVisualStyleBackColor = true;
            // 
            // dtPayment
            // 
            dtPayment.Location = new Point(822, 393);
            dtPayment.Name = "dtPayment";
            dtPayment.Size = new Size(250, 27);
            dtPayment.TabIndex = 22;
            dtPayment.Visible = false;
            // 
            // PaymentForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1164, 528);
            Controls.Add(panel1);
            Controls.Add(label1);
            Name = "PaymentForm";
            Text = "PaymentForm";
            panel1.ResumeLayout(false);
            panel1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dgvPayment).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Panel panel1;
        private TextBox txtTransactionCode;
        private Label label5;
        private TextBox txtDeskripsi;
        private Label label4;
        private ComboBox cmbClient;
        private ComboBox cmbPackage;
        private Label label3;
        private TextBox textBox1;
        private Label label2;
        private TextBox txtPrice;
        private Label label6;
        private TextBox txtAmount;
        private Label label7;
        private TextBox txtTotal;
        private Label label8;
        private Label label9;
        private DataGridView dgvPayment;
        private DateTimePicker dtPayment;
        private Button btnDelete;
        private Button btnEdit;
        private Button btnSave;
        private Button btnAdd;
    }
}