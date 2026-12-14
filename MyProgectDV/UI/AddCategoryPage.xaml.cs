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
    /// Interaction logic for AddCategoryPage.xaml
    /// </summary>
    public partial class AddCategoryPage : Page
    {
        Categories c1;

        public AddCategoryPage()
        {
            InitializeComponent();
            c1 = new Categories();
            this.DataContext = null;
            this.DataContext = c1;
            c1.Id = BL.CategoriesService.GetCode();
            c1.status = true;
            cb1.ItemsSource = CategoriesService.GetCategories().Where(x => x.status == true);
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (!CategoriesService.GetCategories().Any(x => x.Id.ToString() == tbId.Text))
            {
                c1.name = tbName.Text;
                CategoriesService.AddCategory(c1);
                CategoriesService.UpDateCategory();
                NavigationService.GoBack();
                NavigationService.Navigate(new UpDateProduct2());
            }
            else
            {
                CategoriesService.UpDateCategory();
                NavigationService.Navigate(new UpDateProduct2());
            }
        }

        private void cb1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cb1.SelectedItem != null)
            {
                Categories c1;
                c1 = (cb1.SelectedItem as Categories);
                int id = c1.Id;
                var c = CategoriesService.GetCategories();
                c.Remove(c1);
                cb1.ItemsSource = null;
                cb1.ItemsSource = c.Where(x => x.status == true);
                CategoriesService.GetCategories().FirstOrDefault(x => x.Id == id).status = false;
                CategoriesService.UpDateCategory();
                NavigationService.Navigate(new UpDateProduct2());
            }
        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            cb1.Visibility = Visibility;
        }
    }
}
