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
    /// Interaction logic for UpdateCustomer2.xaml
    /// </summary>
    public partial class UpdateCustomer2 : Page
    {
        Customers c1;
        public UpdateCustomer2()
        {
            InitializeComponent();
            c1 = new Customers();
            this.DataContext = null;
            this.DataContext = c1;
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            var c = CustomerService.GetCustomers().FirstOrDefault(x => x.customerID == tbID.Text);
            if (c == null)
            {
                if (Validation.GetHasError(tbID) || Validation.GetHasError(tbName) || Validation.GetHasError(tbLname) || Validation.GetHasError(tbEmail) || Validation.GetHasError(tbPhone))
                {
                    MessageBox.Show("זוהתה שגיאה באחד או יותר מין הנתונים");
                }               
                else if (!CustomerService.GetCustomers().Any(x => x.customerID == tbID.Text))
                {
                    c1.mail = tbEmail.Text;
                    c1.status = true;
                    if (c1.customerID == null || c1.name == null || c1.lastname == null || c1.phonenunber == null || c1.mail == null)
                    {
                        MessageBox.Show(".אחד או יותר מהפרטים חסרים");
                    }
                    else
                    {
                        CustomerService.AddClients(c1);
                        CustomerService.UpDateClients();
                        NavigationService.Navigate(new UpdateCustomer());
                    }
                }
                else
                {
                    CustomerService.UpDateClients();
                    NavigationService.Navigate(new UpdateCustomer());
                }
            }
            else
            {
                if (Validation.GetHasError(tbID) || Validation.GetHasError(tbName) || Validation.GetHasError(tbLname) || Validation.GetHasError(tbEmail) || Validation.GetHasError(tbPhone))
                {
                    MessageBox.Show("זוהתה שגיאה באחד או יותר מין הנתונים");
                }
                else
                {
                    CustomerService.GetCustomers().Where(x => x.customerID == tbID.Text).FirstOrDefault().mail = tbEmail.Text;
                    CustomerService.GetCustomers().Where(x => x.customerID == tbID.Text).FirstOrDefault().phonenunber = tbPhone.Text;                    
                    CustomerService.GetCustomers().Where(x => x.customerID == tbID.Text).FirstOrDefault().lastname = tbLname.Text;
                    CustomerService.GetCustomers().Where(x => x.customerID == tbID.Text).FirstOrDefault().name = tbName.Text;
                    CustomerService.GetCustomers().Where(x => x.customerID == tbID.Text).FirstOrDefault().status = true;
                    CustomerService.UpDateClients();
                    NavigationService.Navigate(new UpdateCustomer());
                }
            }           
        }
        private void DisplayCustomer(string id)
        {
            var c = CustomerService.GetCustomers().FirstOrDefault(x => x.customerID == id);
            if (c != null)
            {
                tbName.Text = c.name;
                tbLname.Text = c.lastname;
                tbPhone.Text = c.phonenunber;
                tbEmail.Text = c.mail;
            }
            else 
            {
                if (!Validation.GetHasError(tbID))
                {
                    MessageBox.Show("לקוח חדש");
                }
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            DisplayCustomer(tbID.Text);
        }
    }
}
