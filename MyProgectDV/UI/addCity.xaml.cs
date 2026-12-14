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
    /// Interaction logic for addCity.xaml
    /// </summary>
    public partial class addCity : Page
    {
        Cities c1;
        public addCity()
        {
            InitializeComponent();
            c1 = new Cities();
            this.DataContext = null;
            this.DataContext = c1;
            c1.Id = CityService.GetCode();
            cb1.ItemsSource = null;
            cb1.ItemsSource = CityService.GetCities().Where(x => x.status == true);
        }
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (!CityService.GetCities().Any(x => x.Id.ToString() == tbId.Text))
            {
                c1.name = tbName.Text;
                c1.status = true;
                CityService.AddCity(c1);
                CityService.UpDateCity();
                NavigationService.Navigate(new ManagerPage0());
            }
            else
            {
                CityService.UpDateCity();
                NavigationService.Navigate(new ManagerPage0());
            }
        }
        private void cb1_SelectionChanged(object sender, SelectionChangedEventArgs e)
        {
            if (cb1.SelectedItem != null)
            {
                Cities c1;
                c1 = (cb1.SelectedItem as Cities);
                int id = c1.Id;
                var c = CityService.GetCities();
                c.Remove(c1);
                cb1.ItemsSource = null;
                cb1.ItemsSource = c.Where(x => x.status == true);
                CityService.GetCities().FirstOrDefault(x => x.Id == id).status = false;
                CityService.UpDateCity();
            }
        }
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            cb1.Visibility = Visibility;
        }
    }
}
