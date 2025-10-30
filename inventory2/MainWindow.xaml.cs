using inventory;
using System.Text;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace inventory2
{
    /// <summary>
    /// Interaction logic for MainWindow.xaml
    /// </summary>
    public partial class MainWindow : Window
    {
        inventorycontext _context = new inventorycontext();
        public MainWindow()
        {
            InitializeComponent();
        }

        private void BtnLogin_Click(object sender, RoutedEventArgs e)
        {
            var admin = (from s in _context.Users
                         where s.Name == txtUsername.Text && s.Password == txtPassword.Password && s.Role == "Administrator"
                         select s).FirstOrDefault();
            if (admin != null)
            {
                Master master = new Master();
                master.Show();
                this.Close();
            }
            else
            {
                txtMessage.Text = "incorrect password or userName";
            }
            var user = (from s in _context.Users
                        where s.Name == txtUsername.Text && s.Password == txtPassword.Password && s.Role == "Stock Clerk"
                        select s).FirstOrDefault();
            if (user != null)
            {
                Product product = new Product();
                product.Show();
                this.Close();
            }
            else
            {
                txtMessage.Text = "incorrect password or userName";
            }
        }
    }
}