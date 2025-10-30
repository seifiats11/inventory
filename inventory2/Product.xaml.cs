using inventory;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Shapes;

namespace inventory2
{
    /// <summary>
    /// Interaction logic for Product.xaml
    /// </summary>
    public partial class Product : Window
    {
        inventorycontext _context = new inventorycontext();
        public Product()
        {
            InitializeComponent();
            loadProduct();
        }
        public void loadProduct() {
            var load = (from s in _context.Product
                       where s.Quantity < 10
                       select s).ToList();

            var load2 = (from s in _context.Product
                        where s.Quantity > 10
                        select s).ToList();

            dgLowStock.ItemsSource = load;
            dgInStock.ItemsSource = load2;
            

        }

        private void btnReceiveStock_Click(object sender, RoutedEventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtpquantity.Text)||
                string.IsNullOrWhiteSpace(txtpnamne.Text))
            {
                MessageBox.Show("please fill all boxes.");
                return;
            }

            var item = _context.Product.FirstOrDefault(x => x.SupplierID == int.Parse(txtpnamne.Text));
            if (item != null)
            {
                item.Quantity += int.Parse(txtpquantity.Text);
            }
                




            _context.SaveChanges();
            loadProduct();
        }
    }
}
