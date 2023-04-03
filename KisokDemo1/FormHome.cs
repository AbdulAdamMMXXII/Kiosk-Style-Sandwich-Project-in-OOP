using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.OleDb;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace KisokDemo1
{
    public partial class FormHome : Form
    {
        Product sandwichesAdsImage, drinksAdsImage, saladsAdsImage, dessertsAdsImage;
        public FormHome()
        {
            InitializeComponent();
            ProductsAdvertisementImages();
        }

        private void ProductsAdvertisementImages()
        {
            sandwichesAdsImage = new Product();
            sandwichesAdsImage.image = Image.FromFile("SandwishAdsics.png");

            drinksAdsImage = new Product();
            drinksAdsImage.image = Image.FromFile("Fizzyandnaturaldrinks.png");

            saladsAdsImage = new Product();
            saladsAdsImage.image = Image.FromFile("SaladsAdspic.png");

            dessertsAdsImage = new Product();
            dessertsAdsImage.image = Image.FromFile("DessertsAdspic.png");
        }

        private void btnKiosk2_Click(object sender, EventArgs e)
        {
            FormKiosk1 frmKisok2 = new FormKiosk1();
            frmKisok2.Show();
            Hide();
        }

        private void FormHome_Load(object sender, EventArgs e)
        {
            picBSandwichesAds.Image = sandwichesAdsImage.image;
            picBDrindsAds.Image = drinksAdsImage.image;
            picBSaladsAds.Image = saladsAdsImage.image;
            picBDessertsAds.Image = dessertsAdsImage.image;
        }
    }
}

