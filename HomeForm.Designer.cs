namespace PestControl
{
    partial class HomeForm
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            label1 = new Label();
            btnClient = new Button();
            panel1 = new Panel();
            btnPackage = new Button();
            btnPayment = new Button();
            btnExit = new Button();
            panel1.SuspendLayout();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 16.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(274, 20);
            label1.Name = "label1";
            label1.Size = new Size(179, 38);
            label1.TabIndex = 0;
            label1.Text = "Post Control";
            // 
            // btnClient
            // 
            btnClient.BackColor = SystemColors.ButtonHighlight;
            btnClient.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnClient.Location = new Point(26, 71);
            btnClient.Name = "btnClient";
            btnClient.Size = new Size(176, 72);
            btnClient.TabIndex = 1;
            btnClient.Text = "CLIENT";
            btnClient.UseVisualStyleBackColor = false;
            // 
            // panel1
            // 
            panel1.Controls.Add(btnExit);
            panel1.Controls.Add(btnPayment);
            panel1.Controls.Add(btnPackage);
            panel1.Controls.Add(btnClient);
            panel1.Location = new Point(11, 96);
            panel1.Name = "panel1";
            panel1.Size = new Size(716, 342);
            panel1.TabIndex = 2;
            // 
            // btnPackage
            // 
            btnPackage.BackColor = SystemColors.ButtonHighlight;
            btnPackage.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPackage.Location = new Point(277, 71);
            btnPackage.Name = "btnPackage";
            btnPackage.Size = new Size(165, 72);
            btnPackage.TabIndex = 2;
            btnPackage.Text = "PACKAGE";
            btnPackage.UseVisualStyleBackColor = false;
            // 
            // btnPayment
            // 
            btnPayment.BackColor = SystemColors.ButtonHighlight;
            btnPayment.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnPayment.Location = new Point(531, 71);
            btnPayment.Name = "btnPayment";
            btnPayment.Size = new Size(169, 72);
            btnPayment.TabIndex = 3;
            btnPayment.Text = "PAYMENT";
            btnPayment.UseVisualStyleBackColor = false;
            // 
            // btnExit
            // 
            btnExit.BackColor = Color.IndianRed;
            btnExit.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            btnExit.Location = new Point(277, 187);
            btnExit.Name = "btnExit";
            btnExit.Size = new Size(165, 66);
            btnExit.TabIndex = 4;
            btnExit.Text = "EXIT";
            btnExit.UseVisualStyleBackColor = false;
            // 
            // HomeForm
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.ActiveBorder;
            ClientSize = new Size(735, 450);
            Controls.Add(panel1);
            Controls.Add(label1);
            Name = "HomeForm";
            Text = "HomeForm";
            panel1.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label label1;
        private Button btnClient;
        private Panel panel1;
        private Button btnExit;
        private Button btnPayment;
        private Button btnPackage;
    }
}
