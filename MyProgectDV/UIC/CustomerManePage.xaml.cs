using MyProgectDV.BL;
using MyProgectDV.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.Remoting.Contexts;
using System.Text;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Documents;
using System.Windows.Input;
using System.Windows.Markup;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Navigation;
using System.Windows.Shapes;

namespace MyProgectDV.UIC
{
    /// <summary>
    /// Interaction logic for CustomerManePage.xaml
    /// </summary>
    public partial class CustomerManePage : Page
    {
        Order order;
        public CustomerManePage()
        {
            InitializeComponent();
            order= new Order(); 
            CreateCatalog();
            CreateCatalog2();
        }
        private void CreateCatalog()
        {
            var categories = BL.CategoriesService.GetCategories().Where(x => x.status == true);
            foreach (var category in categories)
            {
                Button button = new Button
                {                                    
                    Content = category.name
                };
                string x = category.name;
                button.Click += Button_Click;  
                tpCategory.Children.Add(button);
            } 
        }
        private void CreateCatalog2()
        {
            var products = BL.ProductsService.GetProducts().Where(x => x.status == true);
            foreach (var product in products)
            {
                Categories c1 = product.Categories;
                string x = c1.name;
                if (x == CategoriesService.GetCategories().FirstOrDefault().name)
                {    
                    UCProduct uCProduct = new UCProduct(product);
                    uCProduct.bN.Click += Button_Click_1;
                    wpProduct.Children.Add(uCProduct);
                }
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            wpProduct.Children.Clear();
            Button clickedButton = sender as Button;
            string buttonText = clickedButton.Content.ToString();          
            var products = BL.ProductsService.GetProducts().Where(x => x.status == true);
            foreach (var product in products)
            {
                Categories c1 = product.Categories;
                string x = c1.name;
                if (x == buttonText)
                {
                    UCProduct uCProduct = new UCProduct(product);
                    uCProduct.bN.Click += Button_Click_1;
                    wpProduct.Children.Add(uCProduct);
                } 
            }
        }       
        private void Button_Click_1(object sender, RoutedEventArgs e) 
        {
            NavigationService.Navigate(new AddOrder((sender as Button).DataContext as Products,order));
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new OrderPage(order));
        }
    }
}
