using MyProgectDV.BL;
using MyProgectDV.Model;
using MyProgectDV.UI;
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
using MyProgectDV.UIC;

namespace MyProgectDV
{
    /// <summary>
    /// Interaction logic for ManePage.xaml
    /// </summary>
    public partial class ManePage : Page
    {
        public ManePage()
        {
            InitializeComponent();
        }
        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (PassService.GetPass().Count != 0)
            {
                if (PassService.GetPass().LastOrDefault().status == true)
                {
                    NavigationService.Navigate(new PassPaage());
                }
                else
                    NavigationService.Navigate(new ManagerManePage());
            }
            else
                NavigationService.Navigate(new ManagerManePage());
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new CustomerManePage());
        }
    }
}
