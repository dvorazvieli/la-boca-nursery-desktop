using MyProgectDV.Model;
using MyProgectDV.BL;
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
    /// Interaction logic for OrderDetails.xaml
    /// </summary>
    public partial class OrderDetails : Page
    {
        string pInO;
        public OrderDetails(string pInO)
        {
            InitializeComponent();
            this.pInO = pInO;
            var p = ProductsInOrderService.GetProductsInOrder().Where(x => x.orderNum.ToString() == pInO);
            lvAllProduct.ItemsSource = p;           
        }
    }
}
