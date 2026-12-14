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
using MyProgectDV.Model;

namespace MyProgectDV.UI
{
    /// <summary>
    /// Interaction logic for OrderCustomerDetails.xaml
    /// </summary>
    public partial class OrderCustomerDetails : Page
    {
        string customerId;
        public OrderCustomerDetails(string customerId)
        {
            InitializeComponent();
            this.customerId = customerId;
            var c = CustomerService.GetCustomers().FirstOrDefault(x => x.customerID == customerId);
            if (c != null)
            {
                tbID.Text = c.customerID;
                tbName.Text = c.name;
                tbLname.Text = c.lastname;
                tbPhone.Text = c.phonenunber;
                tbEmail.Text = c.mail;
            }
        }
    }
}
