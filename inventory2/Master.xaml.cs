using inventory;
using inventory.models;
using Microsoft.EntityFrameworkCore;
using System.Linq;
using System.Windows;
using System.Windows.Controls;

namespace inventory2
{
    public partial class Master : Window
    {
        inventorycontext _context = new inventorycontext();
        public Master()
        {
            InitializeComponent();
            loadmaster();
        }
        public void loadmaster()
        {
            var load = (from s in _context.Product
                       
                        select new
                        {
                             s.ProductID,
                             s.Price,
                             s.Name,
                             s.Description,
                             s.SupplierName
                        }
                        ).ToList();
            var load2 = (from s in _context.Supplier
                         
                         select new

                         {
                             s.SupplierID,
                             s.Name,
                             s.Phone,
                             s.Email
                         }).ToList();
            dgProducts.ItemsSource = load.ToList();
            dgSuppliers.ItemsSource = load2.ToList();
        }
    } 
}