using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KisokDemo1
{
    public partial class Form4_Receipt : Form
    {
        public Form4_Receipt(ListBox.ObjectCollection items, string total)
        {
            InitializeComponent();
            Receipt.Items.AddRange(items);
            lblTotal.Text =  total;
            lblTime.Text = DateTime.Now.ToString("dddd, d MMMM yyyy HH:mm:ss");
            Random generator = new Random();
            string shoppingReference = generator.Next(0, 1000000).ToString("D9"); 
            lblShoppingID.Text = shoppingReference.ToString();
        }

        private void btnBackFromReceipt_Click(object sender, EventArgs e)
        {
            FormKiosk1 FrmKiosk2 = new FormKiosk1();
            FrmKiosk2.Show();
            //Hide page when opening next one
            Hide();
        }

        private void lblTotal_Click(object sender, EventArgs e)
        {
            lblTotal.Text = lblTotal.ToString();
        }

        private void btnPrintReceipt_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Your receipt is printed! \nThanks for shopping at Mia's Sandwich Shop.");
        }
    }
}
