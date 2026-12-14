using System;
using System.Collections.Generic;
using System.Linq;
using System.Net.NetworkInformation;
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
using MyProgectDV.Model;

namespace MyProgectDV.UI
{
    /// <summary>
    /// Interaction logic for ManeOrderDetails.xaml
    /// </summary>
    public partial class ManeOrderDetails : Page
    {
        string customerId;
        string pInO;
        public ManeOrderDetails(string customerId,string pInO)
        {
            InitializeComponent();
            this.customerId = customerId;
            this.pInO = pInO;
            f3.NavigationService.Navigate(new ManagerPage0());
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            f3.NavigationService.Navigate(new OrderCustomerDetails(customerId));
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            f3.NavigationService.Navigate(new OrderDetails(pInO));
        }

        private void MenuItem_Click_2(object sender, RoutedEventArgs e)
        {
            f3.NavigationService.Navigate(new OrderSendungDetails(pInO));
        }
    }
}
