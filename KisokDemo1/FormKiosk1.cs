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
    public partial class FormKiosk1 : Form
    {
        Cart cart;
        //Tab 1 Sandwiches variables
        Product ClassicCheeseSandwich, SaladSandwich, TunaSandwich, ChickenSandwich, SubmarineSandwich, HamSandwich;
        //Tab 2 Drinks Variables
        Product PepsiDrink, BottleOfWatter, strawberryMirinda, redBull, bottleOfCocacola, sevenUp;
        //Tab 3 Salads variables
        Product VegetableSalad, MixedSalad, fruitSalad, vegetableSalad, fruitAndVeggieSalad, greenSalad;
        //Tab 4 Desserts variables
        Product BlackWhiteChocolateDessert, LemonMintVanillaChocolateDessert, cupcakeIcingDessert, icecreamAndNutsDesserts, strawberryAndBananaDessert, birthdayCakeDessert;

        private void btnSevenUp_Click(object sender, EventArgs e)
        {
            cart.AddToCart(sevenUp);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

        private void btnFruitSalad_Click(object sender, EventArgs e)
        {
            cart.AddToCart(fruitSalad);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

        private void btnFruitAndVeggie_Click(object sender, EventArgs e)
        {
            cart.AddToCart(fruitAndVeggieSalad);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

        private void btnVegetableSalad_Click(object sender, EventArgs e)
        {
            cart.AddToCart(vegetableSalad);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

        private void btnGreenSalad_Click(object sender, EventArgs e)
        {
            cart.AddToCart(greenSalad);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

        private void btnCupcakeIcingDessert_Click(object sender, EventArgs e)
        {
            cart.AddToCart(cupcakeIcingDessert);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

        private void btnIcecreamAndNutsDessert_Click(object sender, EventArgs e)
        {
            cart.AddToCart(icecreamAndNutsDesserts);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

        private void btnStrawberryandBananDessert_Click(object sender, EventArgs e)
        {
            cart.AddToCart(strawberryAndBananaDessert);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

        private void btnBirthdayCakeDessert_Click(object sender, EventArgs e)
        {
            cart.AddToCart(birthdayCakeDessert);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

        private void btnBottleOfCocacola_Click(object sender, EventArgs e)
        {
            cart.AddToCart(bottleOfCocacola);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

        private void btnRedBull_Click(object sender, EventArgs e)
        {
            cart.AddToCart(redBull);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

        private void btnStrawberryMirinda_Click(object sender, EventArgs e)
        {
            cart.AddToCart(strawberryMirinda);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

        BindingSource cartBindingSource;

        //Backwards reference to this form (FormKiosk1) instance in Form2Checkout when creating it.
        private ListBox.ObjectCollection selectedItems;
        public FormKiosk1()
        {
            InitializeComponent();

            CreateSandwiches();
            CreateDrinks();
            CreateSalads();
            CreateDesserts();

            cart = new Cart();

            //Setup cart binding
            cartBindingSource = new BindingSource();
            cartBindingSource.DataSource = cart.GetAllProducts();

            lstBSelectedItems.DataSource = cartBindingSource;
            lstBSelectedItems.DisplayMember = ToString();


        }
        //This public method updates the selected items based on the ListBox in Form2Checkout.
        public void UpdateSelectedItems(ListBox.ObjectCollection selectedItems)
        {
            lstBSelectedItems.DataSource = null;
            lstBSelectedItems.Items.Clear();
            lstBSelectedItems.Items.AddRange(selectedItems);
        }

        //View checkout
        private void btnViewCheckout_Click(object sender, EventArgs e)
        {
            //This conditions applies when the user atte,pts to view the checkout page without having any item in the cart. 
            if (cart.IsEmpty())
            {
                MessageBox.Show("Your cart is empty. You must select one item at least to be able to view the checkout.", "Empty Cart", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else
            {
                //programme continuous as normal
            }

            Form2Checkout form2Checkout = new Form2Checkout(lstBSelectedItems.Items, lblTotal.Text, this);
            form2Checkout.Show();
            //Hide this page while moving to next one
            Hide();
        }

        //Tab 1 Sandwiches
        private void CreateSandwiches()
        {
            //1 sandwiches tab
            ClassicCheeseSandwich = new Product(1, "Classic cheese sandwich", 3.19m);
            ClassicCheeseSandwich.image = Image.FromFile("ClassicCheeseSandwich0.jpg");

            SaladSandwich = new Product(3, "Cheese and salad sandwich", 4.99m);
            SaladSandwich.image = Image.FromFile("CheeseAndSalad sandwichRe1.png");

            TunaSandwich = new Product(2, "Tuna and salad sandwich", 3.49m);
            TunaSandwich.image = Image.FromFile("TunaSaladSandwhich1.jpg");

            ChickenSandwich = new Product(4, "Chicken salami sandwich", 2.99m);
            ChickenSandwich.image = Image.FromFile("SalamisandwichRe1.png");

            SubmarineSandwich = new Product(5, "Submarine sandwich", 2.50m);
            SubmarineSandwich.image = Image.FromFile("SubmarinesandwichRe1.png");

            HamSandwich = new Product(6, "Hamburger sandwich", 3.99m);
            HamSandwich.image = Image.FromFile("Hamandcheese_hamburgerRe.png");
        }

        //Tab 2 Drinks
        private void CreateDrinks()
        {
            //throw new NotImplementedException();
            PepsiDrink = new Product(7, "Pepsi Max", 0.99m);
            PepsiDrink.image = Image.FromFile("PepsiMaxDrink.jpg");

            BottleOfWatter = new Product(8, " Aquafina bottle of water 1litter ", 0.79m);
            BottleOfWatter.image = Image.FromFile("Waterpngegg4.png");

            strawberryMirinda = new Product(9, "Strawberry mirinda", 0.90m);
            strawberryMirinda.image = Image.FromFile("Mirinda strawberry1.jpg");

            redBull = new Product(10, "Red bull", 1.89m);
            redBull.image = Image.FromFile("Red bull 250 ml1.png");

            bottleOfCocacola = new Product(11, "Bottle of cocacola", 2.49m);
            bottleOfCocacola.image = Image.FromFile("AbottleofcocacolaRe1.png");

            sevenUp = new Product(12, "Seven up drink", 1.00m);
            sevenUp.image = Image.FromFile("SevenUpDrinkRe1.jpg");
        }

        //Tab 3 Salads
        private void CreateSalads()
        {
            VegetableSalad = new Product(13, "Vegetable salad", 2.99m);
            VegetableSalad.image = Image.FromFile("VeggieSalad2.jpg");

            fruitSalad = new Product(15, "Fruit salad", 4.99m);
            fruitSalad.image = Image.FromFile("fruit-salad-breakfastRe01.png");

            MixedSalad = new Product(14, "Mixed salad", 3.49m);
            MixedSalad.image = Image.FromFile("MixedSalad01.jpg");

            fruitAndVeggieSalad = new Product(17, "Fruit and veggie salad", 3.99m);
            fruitAndVeggieSalad.image = Image.FromFile("salad-pasta-vegetable-fruit-salad-natural-foodsRe.png");

            vegetableSalad = new Product(16, "Vegetable salad", 2.50m);
            vegetableSalad.image = Image.FromFile("vegetable-salad-green-papaya-saladRe.png");

            greenSalad = new Product(18, "Green salad", 2.99m);
            greenSalad.image = Image.FromFile("Green saladRe.png");
        }

        //Tab 4 Desserts
        private void CreateDesserts()
        {
            BlackWhiteChocolateDessert = new Product(19, "Chocolate, strawberry and grapes dessert", 4.99m);
            BlackWhiteChocolateDessert.image = Image.FromFile("Black&WhiteChocolateStrawberryandGrapesDessert.jpg");

            cupcakeIcingDessert = new Product(21, "Cupcake icing dessert", 2.99m);
            cupcakeIcingDessert.image = Image.FromFile("cupcake-icing-dessert-strawberry-cake-food-frozenRe.png");

            LemonMintVanillaChocolateDessert = new Product(20, "Lemon, mint and vanilla chocolate dessert", 3.50m);
            LemonMintVanillaChocolateDessert.image = Image.FromFile("LemonandMintDessert.jpg");

            icecreamAndNutsDesserts = new Product(22, "Ice cream, strawberry and nuts dessert", 4.00m);
            icecreamAndNutsDesserts.image = Image.FromFile("Ice cream - chocolate and nuts dessertRe01.png");

            strawberryAndBananaDessert = new Product(23, "Strawberry and banana-spilt ice cream dessert", 3.00m);
            strawberryAndBananaDessert.image = Image.FromFile("strawberry-banana-split-ice-creamRe.png");

            birthdayCakeDessert = new Product(24, "Birthday cake slices dessert", 7.49m);
            birthdayCakeDessert.image = Image.FromFile("Birthday cake slices dessertRe.png");
        }


        private void FrmKiosk2_Load(object sender, EventArgs e)
        {
            //1st tab
            //Chesse sandwich description
            txtBDescription.Text = ClassicCheeseSandwich.name + " : " + ClassicCheeseSandwich.price;
            btnCheeseSandwich.Image = ClassicCheeseSandwich.image;
              
            //Tuna and salad descriptin
            txtBTunaSandwichDescription.Text = TunaSandwich.name + " : " + TunaSandwich.price;
            btnTunaSaladSandwhich.Image = TunaSandwich.image;

            // salad sandwich
            txtBSaladSandwich.Text = SaladSandwich.name + " : " + SaladSandwich.price;
            btnSaladSandwich.Image = SaladSandwich.image;

            //chicken sandwich
            txtBChichenSandwich.Text = ChickenSandwich.name + " : " + ChickenSandwich.price;
            btnChickenSandwich.Image = ChickenSandwich.image;

            //submarine sandwich
            txtBSubmarineSandwich.Text = SubmarineSandwich.name + " : " + SubmarineSandwich.price;
            btnSubmarineSandwich.Image = SubmarineSandwich.image;

            //ham sandwich
            txtBHamSandwich.Text = HamSandwich.name + " : " + HamSandwich.price;
            btnHamSandwich.Image = HamSandwich.image;


            //2nd tab
            //Pepsi drink description
            txtBPepsiMaxDescription.Text = PepsiDrink.name + ": " + PepsiDrink.price;
            btnPepsiMax.Image = PepsiDrink.image;

            //Bottle of water description
            txtBBottleOfWaterDescription.Text = BottleOfWatter.name + ": " + BottleOfWatter.price;
            btnBottleOfWater.Image = BottleOfWatter.image;

            //Strawberry mirinda
            txtBStrawberryMirinda.Text = strawberryMirinda.name + ": " + strawberryMirinda.price;
            btnStrawberryMirinda.Image = strawberryMirinda.image;

            //Red bull
            txtBRedBull.Text = redBull.name + ": " + redBull.price;
            btnRedBull.Image = redBull.image;

            //A bottle of cocacola
            txtBBottleOfCocacola.Text = bottleOfCocacola.name + ": " + bottleOfCocacola.price;
            btnBottleOfCocacola.Image = bottleOfCocacola.image;

            txtBSevenUp.Text = sevenUp.name + ": " + sevenUp.price;
            btnSevenUp.Image = sevenUp.image;


            //3rd tab
            //Veggie salad description
            txtBVeggieSalad.Text = VegetableSalad.name + ": " + VegetableSalad.price;
            btnVeggieSalad.Image = VegetableSalad.image;

            //Mixed salad description
            txtBMixedSalad.Text = MixedSalad.name + ": " + MixedSalad.price;
            btnMixedSalad.Image = MixedSalad.image;

            //fruit salad
            txtBFruitSalad.Text = fruitSalad.name + ": " + fruitSalad.price;
            btnFruitSalad.Image = fruitSalad.image;

            //vegetable salad
            txtBVegetableSalad.Text = VegetableSalad.name + ": " + vegetableSalad.price;
            btnVegetableSalad.Image = vegetableSalad.image;

            //fruit and veggie salas
            txtBFruitAndVeggie.Text = fruitAndVeggieSalad.name + ": " + fruitAndVeggieSalad.price;
            btnFruitAndVeggie.Image = fruitAndVeggieSalad.image;

            //green salad
            txtBGreenSalad.Text = greenSalad.name + ": " + greenSalad.price;
            btnGreenSalad.Image = greenSalad.image;


            //4th tab
            //Black and white chocolate dessert description
            txtBBlackWhiteDessert.Text = BlackWhiteChocolateDessert.name + ": " + BlackWhiteChocolateDessert.price;
            btnBlackWhiteChocoDessert.Image = BlackWhiteChocolateDessert.image;

            //Lemon, mint and vanilla chocolate dessert
            txtBLemonMintVanilla.Text = LemonMintVanillaChocolateDessert.name + ": " + LemonMintVanillaChocolateDessert.price;
            btnLemonMintVanilla.Image = LemonMintVanillaChocolateDessert.image;

            //cupcake icing dessert
            txtBCupcakeIcingDessert.Text = cupcakeIcingDessert.name + ": " + cupcakeIcingDessert.price;
            btnCupcakeIcingDessert.Image = cupcakeIcingDessert.image;

            //Ice cream, strawberry and nuts dessert
            txtBIcecreamAndNutsDessert.Text = icecreamAndNutsDesserts.name + ": " + icecreamAndNutsDesserts.price;
            btnIcecreamAndNutsDessert.Image = icecreamAndNutsDesserts.image;

            //strawberry and banana split ice cream dessert
            txtBStrawberryandBananDessert.Text = strawberryAndBananaDessert.name + ": " + strawberryAndBananaDessert.price;
            btnStrawberryandBananDessert.Image = strawberryAndBananaDessert.image;

            //birthday cake slices dessert
            txtBBirthdayCake.Text = birthdayCakeDessert.name + ": " + birthdayCakeDessert.price;
            btnBirthdayCakeDessert.Image = birthdayCakeDessert.image;
        }

        private void btnCheeseSandwich_Click(object sender, EventArgs e)
        {
            cart.AddToCart(ClassicCheeseSandwich);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

        private void btnRemove_Click(object sender, EventArgs e)
        {
            //Remove items
            Product selected = lstBSelectedItems.SelectedItem as Product;
            cart.RemoveFromCart(selected);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

     

        private void btnChickenSandwich_Click(object sender, EventArgs e)
        {
            cart.AddToCart(ChickenSandwich);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

        private void btnSubmarineSandwich_Click(object sender, EventArgs e)
        {
            cart.AddToCart(SubmarineSandwich);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

        private void btnSaladSandwich_Click(object sender, EventArgs e)
        {
            cart.AddToCart(SaladSandwich);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

        private void btnHamSandwich_Click(object sender, EventArgs e)
        {
            cart.AddToCart(HamSandwich);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }
        //Add a tuna and salad sandwich to cart
        private void btnTunaSaladSandwhich_Click(object sender, EventArgs e)
        {
            cart.AddToCart(TunaSandwich);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

        //Add a pepsi item to cart
        private void btnPepsiMax_Click(object sender, EventArgs e)
        {
            cart.AddToCart(PepsiDrink);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

        //Add a bottle of water item to cart
        private void btnBottleOfWater_Click(object sender, EventArgs e)
        {
            cart.AddToCart(BottleOfWatter);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

        //Add vegetable salad to cart
        private void btnVeggieSalad_Click(object sender, EventArgs e)
        {
            cart.AddToCart(VegetableSalad);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

        //Add a mixed salad item to cart
        private void btnMixedSalad_Click(object sender, EventArgs e)
        {
            cart.AddToCart(MixedSalad);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

        //Add a chocolate dessert item to cart
        private void btnBlackWhiteChocoDessert_Click(object sender, EventArgs e)
        {
            cart.AddToCart(BlackWhiteChocolateDessert);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }

        //Add lemon and vanilla dessert to cart
        private void btnLemonMintVanilla_Click(object sender, EventArgs e)
        {
            cart.AddToCart(LemonMintVanillaChocolateDessert);
            cartBindingSource.ResetBindings(false);
            lblTotal.Text = "Total: " + "£" + cart.Total().ToString();
        }
    }
}
