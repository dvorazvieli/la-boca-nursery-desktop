using MyProgectDV.BL;
using MyProgectDV.Model;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Navigation;

namespace MyProgectDV.UIC
{
    /// <summary>
    /// Interaction logic for AddOrder.xaml
    /// </summary>
    public partial class AddOrder : Page
    {
        Order order = new Order();
        Products p1 = new Products();       
        int amount = 1;
        public AddOrder(Products p1,Order order)
        {
            InitializeComponent();                       
            img1.Source = MyPicture.GetImage(p1.picture);
            tbPrice.DataContext = p1;
            tbName.DataContext = p1; 
            tbamount.Text = amount.ToString();
            this.order = order;
            order.orderNum = OrderService.GetCode();
            this.p1 = p1;
            st1.DataContext = p1;   
        }
        private void plus_Click(object sender, RoutedEventArgs e)
        {
            if (amount >= ProductsService.GetProducts().FirstOrDefault(x => x.IdProduct == p1.IdProduct).stock)
            {
                MessageBox.Show("המוצר אזל מהמלאי");
            }
            else
            {
                amount++;
                tbamount.DataContext = null;
                tbamount.DataContext = amount;
                tbamount.Text = amount.ToString();
            }
        }

        private void minus_Click(object sender, RoutedEventArgs e)
        {
            if (amount-1 != 0)
            {
                amount--;
                tbamount.DataContext = null;
                tbamount.DataContext = amount;
                tbamount.Text = amount.ToString();
            }
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            ProductsInOrder p = new ProductsInOrder();
            p = order.ProductsInOrder.FirstOrDefault(x => x.productKode == this.p1.IdProduct);
            if(p != null) 
            {
                MessageBoxResult ans = MessageBox.Show("?המוצר קים בהזמנה, האם לעדכן מלאי");
                if (ans == MessageBoxResult.OK)
                { 
                    order.ProductsInOrder.FirstOrDefault(x=>x.productKode==p.productKode).amount += amount;
                    NavigationService.GoBack();
                }
            }
            else 
            {
                p = new ProductsInOrder();
                p.orderNum = order.orderNum;
                p.productKode = this.p1.IdProduct;
                p.Products = p1; 
                p.amount = this.amount;
                p.includedPrice = amount *= (int)p1.price;                
                p.Order = order;
                p.productNumInOrder = ProductsInOrderService.GetCode() + order.ProductsInOrder.Count();
                this.order.ProductsInOrder.Add(p);
                NavigationService.GoBack();
            }
        }
    }
}
