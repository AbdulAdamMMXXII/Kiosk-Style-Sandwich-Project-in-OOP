using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace KisokDemo1
{
    class Cart
    {

        private List<Product> products;
        private decimal total;
        private int maxSize = 12; // maximum items selections.
        public Cart()
        {
            products = new List<Product>();
        }

        public void AddToCart(Product product)
        {
            if (products.Count >= maxSize)
            {
                MessageBox.Show("Your cart is full. Please remove some items to add new items.", "Maximum selection", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                ShowCart();
                return;
            }

            products.Add(product);
            ShowCart();
        }

        public void RemoveFromCart(Product product)
        {
            products.Remove(product);
            ShowCart();
        }

        public List<Product> GetAllProducts()
        {
            return products;
        }

        public decimal Total()
        {
            total = 0.0m;

            foreach (var item in products)
            {
                total += item.price;
            }

            return total;
        }

        private void ShowCart()
        {
            Console.WriteLine("Your cart:");
            foreach (var item in products)
            {
                Console.WriteLine(item.name + " - " + item.price);
            }
            Console.WriteLine("Total: " + Total());
        }
        public bool IsEmpty()
        {
            return products.Count == 0;
        }



    }
}
