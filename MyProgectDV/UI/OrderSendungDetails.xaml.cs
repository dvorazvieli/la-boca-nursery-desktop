using MyProgectDV.BL;
using MyProgectDV.Model;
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

namespace MyProgectDV.UI
{
    /// <summary>
    /// Interaction logic for OrderSendungDetails.xaml
    /// </summary>
    public partial class OrderSendungDetails : Page
    {
        string o1;
        public OrderSendungDetails(string o1)
        {
            InitializeComponent();
            this.o1 = o1;
            var o = OrderService.GetOrder().FirstOrDefault(x => x.orderNum.ToString() == o1);
            if (o.IsWish == false) 
            {
                tbText.Visibility = Visibility.Hidden;
                t1.Visibility = Visibility.Hidden;
            }
            if (o != null)
            {
                tbName.Text = o.sendingAdress;
                tbLname.Text = o.Cities.name;
                tbText.Text = o.text;
                WishPage w = o.WishPage1;
                imgC.Source = MyPicture.GetImage(w.picture);
            }
        }
    }
}
