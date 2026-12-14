using MyProgectDV.BL;
using MyProgectDV.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Net;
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
    /// Interaction logic for UpDateProduct2.xaml
    /// </summary>
    public partial class UpDateProduct2 : Page
    {
        Products p1;

        public UpDateProduct2()
        {
            InitializeComponent();
            cb1.ItemsSource = null;
            cb1.ItemsSource = CategoriesService.GetCategories().Where(x => x.status == true);
            p1 = new Products();
            this.DataContext = null;
            this.DataContext = p1;           
            img1.Source = MyPicture.GetImage(p1.picture);
            p1.IdProduct= BL.ProductsService.GetCode();
            p1.status = true;            
        }
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {            
            if (p1.name == null || p1.stock == 0 || p1.price == 0 || p1.picture == null )
            {
                MessageBox.Show(".אחד או יותר מהפרטים חסרים");
            }
            else
            {
                ProductsService.AddProduct(p1);
                ProductsService.UpDateProducts();
                NavigationService.GoBack();
                NavigationService.Navigate(new UpdateProduct());
            }          
        }

        private void Button_Click_2(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new AddCategoryPage());
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //שמירת שם התמונה שנבחרה בתוך התכנוה שם תמונה של המוצר
            p1.picture = MyPicture.UploadImage_Dlg();
            //להציג את התמונה המשויכת למוצר במקור של הפקד תמונה
            img1.Source = MyPicture.GetImage(p1.picture);

        }
    }
}
