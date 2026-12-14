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

namespace MyProgectDV
{
    /// <summary>
    /// Interaction logic for ManagerManePage.xaml
    /// </summary>
    public partial class ManagerManePage : Page
    {
        public ManagerManePage()
        {
            InitializeComponent();
            f3.NavigationService.Navigate(new ManagerPage0());
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            f3.NavigationService.Navigate(new UpdateCustomer());
        }

        private void MenuItem_Click_3(object sender, RoutedEventArgs e)
        {
            f3.NavigationService.Navigate(new UpdateProduct());
        }

        private void MenuItem_Click_4(object sender, RoutedEventArgs e)
        {
            f3.NavigationService.Navigate(new ChangePass());
        }       

        private void MenuItem_Click_5(object sender, RoutedEventArgs e)
        {
            f3.NavigationService.Navigate(new AddWishPage());  
        }

        private void MenuItem_Click_6(object sender, RoutedEventArgs e)
        {
            f3.NavigationService.Navigate(new Orders());
        }

        private void MenuItem_Click_7(object sender, RoutedEventArgs e)
        {
            f3.NavigationService.Navigate(new addCity());   
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.GoBack();
            NavigationService.Navigate(new ManePage());
        }
    }
}
