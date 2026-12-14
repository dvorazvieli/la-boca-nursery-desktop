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
using System.Windows.Navigation;
using System.Windows.Shapes;
using MyProgectDV.UI;
using MyProgectDV.BL;
using MyProgectDV.Model;
using static System.Net.Mime.MediaTypeNames;

namespace MyProgectDV.UI
{
    /// <summary>
    /// Interaction logic for UpdateProduct.xaml
    /// </summary>
    public partial class UpdateProduct : Page
    {
        public UpdateProduct()
        {
            InitializeComponent();
            lvAllProducts.ItemsSource = ProductsService.GetProducts().Where(x => x.status == true); 
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new UpDateProduct2());
        }
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            int id = ((sender as Button).DataContext as Products).IdProduct;
            MessageBoxResult ans = MessageBox.Show("?" + "האם למחוק מוצר" + " " + ((sender as Button).DataContext as Products).IdProduct, "Question", MessageBoxButton.OKCancel);
            if (ans == MessageBoxResult.OK)
            {
                var p = ProductsService.GetProducts();
                var p2 = p.FirstOrDefault(y => y.IdProduct == id);
                p.Remove((sender as Button).DataContext as Products);
                lvAllProducts.ItemsSource = null;
                lvAllProducts.ItemsSource = p.Where(x => x.status == true);
                ProductsService.GetProducts().FirstOrDefault(x => x.IdProduct == p2.IdProduct).status = false;
                ProductsService.GetProducts();
            }
        }
        private void plus_Click(object sender, RoutedEventArgs e)
        {
            Products p1;
            p1 = ((sender as Button).DataContext as Products);
            int stock = p1.stock++;
            int id = p1.IdProduct;
            var p = ProductsService.GetProducts();
            p.FirstOrDefault(y => y.IdProduct == id).stock = stock;
            lvAllProducts.ItemsSource = null;
            lvAllProducts.ItemsSource = p.Where(x => x.status == true).Where(x => x.name.StartsWith(tbS.Text));
            ProductsService.GetProducts().FirstOrDefault(x => x.IdProduct == id).stock++;
            ProductsService.UpDateProducts();           
        }

        private void minus_Click(object sender, RoutedEventArgs e)
        {
            if (((sender as Button).DataContext as Products).stock != 0)
            {
                Products p1;
                p1 = ((sender as Button).DataContext as Products);
                int stock = p1.stock--;
                int id = p1.IdProduct;
                var p = ProductsService.GetProducts();
                p.FirstOrDefault(y => y.IdProduct == id).stock = stock;
                lvAllProducts.ItemsSource = null;
                lvAllProducts.ItemsSource = p.Where(x => x.status == true).Where(x => x.name.StartsWith(tbS.Text));
                ProductsService.GetProducts().FirstOrDefault(x => x.IdProduct == id).stock--;
                ProductsService.UpDateProducts();
            }
        }
        private void bS_Click(object sender, RoutedEventArgs e)
        {
            var p = ProductsService.GetProducts().Where(x => x.status == true).Where(x => x.name.StartsWith(tbS.Text));
            if (p.FirstOrDefault() == null)
            {
                MessageBox.Show("לא נמצאו פרטים מתאימים לחיפוש שלך");
            }
            else
            {
                lvAllProducts.ItemsSource = p;
            }
        }
    }
}
