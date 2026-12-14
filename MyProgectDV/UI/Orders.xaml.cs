using MyProgectDV.BL;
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

namespace MyProgectDV.UI
{
    /// <summary>
    /// Interaction logic for Orders.xaml
    /// </summary>
    public partial class Orders : Page
    {
        public Orders()
        {
            InitializeComponent();
            lvOrders.ItemsSource = OrderService.GetOrder().Where(x => x.status == true);
            lvIsSending.ItemsSource = OrderService.GetOrder().Where(x => x.status == false);
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            int id = ((sender as Button).DataContext as Order).orderNum;
            MessageBoxResult ans = MessageBox.Show("אשר שליחת הזמנה");
            if(ans == MessageBoxResult.OK)
            {
                var o = OrderService.GetOrder();
                var o2 = o.FirstOrDefault(y => y.orderNum == id);
                o.Remove((sender as Button).DataContext as Order);
                lvOrders.ItemsSource = null;
                lvOrders.ItemsSource = o.Where(x => x.status == true);
                OrderService.GetOrder().FirstOrDefault(x => x.orderNum == o2.orderNum).status = false;
                OrderService.UpDateOrder();
                lvIsSending.ItemsSource = null;
                lvIsSending.ItemsSource = OrderService.GetOrder().Where(x => x.status == false);
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            string id = ((sender as Button).DataContext as Order).customerID.ToString();
            string pInO = ((sender as Button).DataContext as Order).orderNum.ToString();
            NavigationService.Navigate(new ManeOrderDetails(id,pInO));
        }
    }
}
