using MyProgectDV.Model;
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
using MyProgectDV.BL;

namespace MyProgectDV.UIC
{
    /// <summary>
    /// Interaction logic for OrderPage.xaml
    /// </summary>
    public partial class OrderPage : Page
    {
        Order order;
        double acount;        
        public OrderPage(Order order)
        {
            InitializeComponent();
            var productInOrder = order.ProductsInOrder;
            foreach (var p in productInOrder)
            {
                acount += p.includedPrice;
            }
            tb1.Text = acount.ToString();
            this.order = order; 
            lvAllProduct.ItemsSource = order.ProductsInOrder;
            order.orderNum = OrderService.GetCode();
            order.price = acount;
        }       

        private void Button_Click(object sender, RoutedEventArgs e)
        {    
            order.ProductsInOrder.Remove((sender as Button).DataContext as ProductsInOrder);
            lvAllProduct.ItemsSource = null;
            lvAllProduct.ItemsSource = order.ProductsInOrder;
            acount = 0;
            var productInOrder = order.ProductsInOrder;
            foreach (var p in productInOrder)
            {
                acount += p.includedPrice;
            }
            tb1.Text = acount.ToString();
        }
      
        private void Button_Click_navigate_1(object sender, RoutedEventArgs e)
        {
            frame.Navigate(new wishCard(order));
        }

        private void Button_Click_Cloused(object sender, RoutedEventArgs e)
        {
            frame.Navigate(new OrderDetail(order));          
        }
    }
}
