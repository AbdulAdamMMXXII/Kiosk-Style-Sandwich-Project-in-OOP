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
    public partial class Form2Checkout : Form
    {
        //Backward button 16 & 17 + the bit on 19
        private FormKiosk1 formKiosk1;
        private ListBox.ObjectCollection selectedItems;

        public Form2Checkout(ListBox.ObjectCollection items, string total, FormKiosk1 formKiosk1)
        {
            InitializeComponent();
            lblTotalPrice.Text = total;
            lstBReviewItems.Items.AddRange(items);

            //Generate a reandom 4 digits and represent to the payment card's last 4 digits
            Random generator = new Random();
            string shoppingReference = generator.Next(0, 1000).ToString("D4");
            lblLast4Digits.Text = shoppingReference.ToString();

            //Backwards to formkiosk1
            this.formKiosk1 = formKiosk1;
        }


        private void btnProcessPayment_Click(object sender, EventArgs e)
        {
            Form4_Receipt form4_Receipt = new Form4_Receipt(lstBReviewItems.Items, lblTotalPrice.Text);
            form4_Receipt.Show();
            Hide();
        }

        //Backwards button
        private void btnBack_Click(object sender, EventArgs e)
        {
            selectedItems = lstBReviewItems.Items;
            formKiosk1.UpdateSelectedItems(selectedItems);
            formKiosk1.Show();
            Hide();

        }
    }
}
