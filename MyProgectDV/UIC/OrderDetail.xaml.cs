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
using MyProgectDV.UI;

namespace MyProgectDV.UIC
{
    /// <summary>
    /// Interaction logic for OrderDetail.xaml
    /// </summary>
    public partial class OrderDetail : Page
    {
        Order order;
        Customers c1;
        public OrderDetail(Order order)
        {
            InitializeComponent();
            this.order = order; 
            if(order.IsWish == true)
            {
                t3.Visibility = Visibility.Visible;
                tbText.Visibility = Visibility.Visible;
            }
            else 
            {
                order.wishPage = 0;
                order.WishPage1 = WishPageService.GetWishPage().FirstOrDefault();
                order.text = "לא נבחר דף ברכה";
            }                                  
            tbPrice.Text=order.price.ToString();
            c1 = new Customers();
            this.DataContext = null;
            stPersonalDetails.DataContext = c1;
            stpOrd.DataContext = this.order;          
            c1.status = true;
            cb1.ItemsSource = null;
            cb1.ItemsSource = CityService.GetCities().Where(x => x.status == true);
        }
        private void Sending() 
        {
            order.sendingAdress = "ללא משלוח";
            tbSendAddress.Clear();
            order.city = 1;
            order.Cities = CityService.GetCities().FirstOrDefault();
        }
        private void DisplayCustomer(string id) 
        {
            var c = CustomerService.GetCustomers().FirstOrDefault(x => x.customerID == id);
            if (c != null)
            {
                tbName.Text = c.name;
                tbLName.Text = c.lastname;
                tbPhone.Text = c.phonenunber;
                tbMail.Text = c.mail;
                order.Customers = c;
            }
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            DisplayCustomer(tbId.Text);             
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            var c = CustomerService.GetCustomers().FirstOrDefault(x => x.customerID == tbId.Text);
            if (c == null)
            {
                if (Validation.GetHasError(tbId) || Validation.GetHasError(tbName) || Validation.GetHasError(tbLName) || Validation.GetHasError(tbMail) || Validation.GetHasError(tbPhone))
                {
                    MessageBox.Show("Error");
                }
                else if (!CustomerService.GetCustomers().Any(x => x.customerID == tbId.Text))
                {
                    c1.mail = tbMail.Text;
                    if (c1.customerID == null || c1.name == null || c1.lastname == null || c1.phonenunber == null || c1.mail == null)
                    {
                        MessageBox.Show("נא למלא את הפרטים החסרים");
                    }
                    else
                    {
                        CustomerService.AddClients(c1);
                        order.Customers = c;
                        CustomerService.UpDateClients();
                        imgV.Visibility = Visibility.Visible;
                    }
                }
                else
                {
                    CustomerService.UpDateClients();
                    imgV.Visibility = Visibility.Visible;
                    order.Customers = c;
                }
            }
            else 
            {
                if (Validation.GetHasError(tbId) || Validation.GetHasError(tbName) || Validation.GetHasError(tbLName) || Validation.GetHasError(tbMail) || Validation.GetHasError(tbPhone))
                {
                    MessageBox.Show("Error");
                }
                else 
                {
                    CustomerService.GetCustomers().Where(x => x.customerID == tbId.Text).FirstOrDefault().mail = tbMail.Text;
                    CustomerService.GetCustomers().Where(x => x.customerID == tbId.Text).FirstOrDefault().phonenunber = tbPhone.Text;
                    CustomerService.GetCustomers().Where(x => x.customerID == tbId.Text).FirstOrDefault().lastname = tbLName.Text;
                    CustomerService.GetCustomers().Where(x => x.customerID == tbId.Text).FirstOrDefault().name = tbName.Text;
                    CustomerService.GetCustomers().Where(x => x.customerID == tbId.Text).FirstOrDefault().status = true;
                    CustomerService.UpDateClients();
                    imgV.Visibility = Visibility.Visible;
                }
            }           
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {           
            var pio = order.ProductsInOrder;
            foreach(var p in pio) 
            {
                ProductsService.GetProducts().FirstOrDefault(x => x.IdProduct == p.productKode).stock -= p.amount;
            }
            if(cbSending.IsChecked == false)
            {
                Sending();
            }
            if (order != null)
            {
                order.dateOfOrder = DateTime.Now;
                order.dateOfSending = DateTime.Now;
                order.customerID = tbId.Text;
                order.status = true;
                if (order.Customers==null|| order.sendingAdress == null || order.text == null || order.Cities == null || order.WishPage1 == null || order.ProductsInOrder == null) 
                {
                    MessageBox.Show("נא למלא את הפרטים החסרים");
                }
                else
                {
                    OrderService.AddOrder(order);
                    OrderService.UpDateOrder();
                    NavigationService.Navigate(new Finish());
                }
            }
        }

        private void cbSending_Click(object sender, RoutedEventArgs e)
        {            
            st3.Visibility = Visibility.Visible;
            order.price += 50;
            cbSending.IsEnabled = true;
        }
    }
}
