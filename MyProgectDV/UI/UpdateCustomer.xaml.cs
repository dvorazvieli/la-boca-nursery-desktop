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
    /// Interaction logic for UpdateCustomer.xaml
    /// </summary>
    public partial class UpdateCustomer : Page
    {
        public UpdateCustomer()
        {
            InitializeComponent();
            lvAllCustomer.ItemsSource = CustomerService.GetCustomers().Where(x => x.status == true).Where(x => x.lastname.StartsWith(tbS.Text) || x.name.StartsWith(tbS.Text));
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new UpdateCustomer2());
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            string id = ((sender as Button).DataContext as Customers).customerID;
            MessageBoxResult ans = MessageBox.Show("?" + "האם למחוק לקוח" + " " + ((sender as Button).DataContext as Customers).customerID, "Question", MessageBoxButton.OKCancel);
            if (ans == MessageBoxResult.OK)
            {
                var c = CustomerService.GetCustomers();
                var c2 = c.FirstOrDefault(y => y.customerID == id);
                c.Remove((sender as Button).DataContext as Customers);
                lvAllCustomer.ItemsSource = null;
                lvAllCustomer.ItemsSource = c.Where(x => x.status == true);
                CustomerService.GetCustomers().FirstOrDefault(x => x.customerID == c2.customerID).status = false;
                CustomerService.UpDateClients();
            }
        }

        private void bS_Click(object sender, RoutedEventArgs e)
        {
            var c = CustomerService.GetCustomers().Where(x => x.status == true).Where(x => x.lastname.StartsWith(tbS.Text) || x.name.StartsWith(tbS.Text));
            if (c.FirstOrDefault() == null)
            {
                MessageBox.Show("לא נמצאו פרטים מתאימים לחיפוש שלך");
            }
            else
            {
                lvAllCustomer.ItemsSource = c;
            }
        }
    }
}
