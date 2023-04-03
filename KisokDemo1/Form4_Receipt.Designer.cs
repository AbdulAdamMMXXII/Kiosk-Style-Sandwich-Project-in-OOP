namespace KisokDemo1
{
    partial class Form4_Receipt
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
            this.lblLogo = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.Receipt = new System.Windows.Forms.ListBox();
            this.btnBackFromReceipt = new System.Windows.Forms.Button();
            this.btnPrintReceipt = new System.Windows.Forms.Button();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblTime = new System.Windows.Forms.Label();
            this.lblShoppingID = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.SuspendLayout();
            // 
            // lblLogo
            // 
            this.lblLogo.AutoSize = true;
            this.lblLogo.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblLogo.ForeColor = System.Drawing.Color.Black;
            this.lblLogo.Location = new System.Drawing.Point(34, 28);
            this.lblLogo.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblLogo.Name = "lblLogo";
            this.lblLogo.Size = new System.Drawing.Size(374, 24);
            this.lblLogo.TabIndex = 3;
            this.lblLogo.Text = "Address: Mia\'s Sandwitch Shop, B\'ham";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(34, 52);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(273, 24);
            this.label1.TabIndex = 4;
            this.label1.Text = "Telephone: 0121XXXXXXX";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(34, 76);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(355, 24);
            this.label2.TabIndex = 5;
            this.label2.Text = "Email: ask.mia@sandwichshop.co.uk";
            // 
            // Receipt
            // 
            this.Receipt.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.Receipt.FormattingEnabled = true;
            this.Receipt.ItemHeight = 16;
            this.Receipt.Location = new System.Drawing.Point(11, 103);
            this.Receipt.Name = "Receipt";
            this.Receipt.Size = new System.Drawing.Size(385, 388);
            this.Receipt.TabIndex = 6;
            // 
            // btnBackFromReceipt
            // 
            this.btnBackFromReceipt.Location = new System.Drawing.Point(38, 599);
            this.btnBackFromReceipt.Name = "btnBackFromReceipt";
            this.btnBackFromReceipt.Size = new System.Drawing.Size(162, 30);
            this.btnBackFromReceipt.TabIndex = 7;
            this.btnBackFromReceipt.Text = "Buy again";
            this.btnBackFromReceipt.UseVisualStyleBackColor = true;
            this.btnBackFromReceipt.Click += new System.EventHandler(this.btnBackFromReceipt_Click);
            // 
            // btnPrintReceipt
            // 
            this.btnPrintReceipt.Location = new System.Drawing.Point(221, 599);
            this.btnPrintReceipt.Name = "btnPrintReceipt";
            this.btnPrintReceipt.Size = new System.Drawing.Size(159, 30);
            this.btnPrintReceipt.TabIndex = 8;
            this.btnPrintReceipt.Text = "Print receipt";
            this.btnPrintReceipt.UseVisualStyleBackColor = true;
            this.btnPrintReceipt.Click += new System.EventHandler(this.btnPrintReceipt_Click);
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.BackColor = System.Drawing.SystemColors.Window;
            this.lblTotal.Font = new System.Drawing.Font("Microsoft Sans Serif", 14.25F, System.Drawing.FontStyle.Bold);
            this.lblTotal.Location = new System.Drawing.Point(266, 512);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(62, 24);
            this.lblTotal.TabIndex = 9;
            this.lblTotal.Text = "Total:";
            this.lblTotal.Click += new System.EventHandler(this.lblTotal_Click);
            // 
            // lblTime
            // 
            this.lblTime.AutoSize = true;
            this.lblTime.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.lblTime.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTime.Location = new System.Drawing.Point(139, 567);
            this.lblTime.Name = "lblTime";
            this.lblTime.Size = new System.Drawing.Size(266, 17);
            this.lblTime.TabIndex = 10;
            this.lblTime.Text = "Time to be displayed during compile-time";
            // 
            // lblShoppingID
            // 
            this.lblShoppingID.AutoSize = true;
            this.lblShoppingID.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.lblShoppingID.ForeColor = System.Drawing.SystemColors.WindowText;
            this.lblShoppingID.Location = new System.Drawing.Point(112, 543);
            this.lblShoppingID.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.lblShoppingID.Name = "lblShoppingID";
            this.lblShoppingID.Size = new System.Drawing.Size(293, 17);
            this.lblShoppingID.TabIndex = 11;
            this.lblShoppingID.Text = "Refrence to be displayed during compile-time";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label3.Location = new System.Drawing.Point(35, 543);
            this.label3.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(70, 17);
            this.label3.TabIndex = 12;
            this.label3.Text = "Refrence:";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Microsoft Sans Serif", 10F);
            this.label4.Location = new System.Drawing.Point(35, 567);
            this.label4.Margin = new System.Windows.Forms.Padding(1, 0, 1, 0);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(104, 17);
            this.label4.TabIndex = 13;
            this.label4.Text = "Date and time: ";
            // 
            // Form4_Receipt
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(128)))));
            this.ClientSize = new System.Drawing.Size(413, 678);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.lblShoppingID);
            this.Controls.Add(this.lblTime);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.btnPrintReceipt);
            this.Controls.Add(this.btnBackFromReceipt);
            this.Controls.Add(this.Receipt);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.lblLogo);
            this.Name = "Form4_Receipt";
            this.Text = "Mia\'s Sandwich Shop - Shopping Receipt page";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label lblLogo;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ListBox Receipt;
        private System.Windows.Forms.Button btnBackFromReceipt;
        private System.Windows.Forms.Button btnPrintReceipt;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblTime;
        private System.Windows.Forms.Label lblShoppingID;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
    }
}