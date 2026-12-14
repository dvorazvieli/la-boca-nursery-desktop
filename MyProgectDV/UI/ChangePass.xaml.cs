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
    /// Interaction logic for ChangePass.xaml
    /// </summary>
    public partial class ChangePass : Page
    {
        Pass p1;
        public ChangePass()
        {
            InitializeComponent();
            p1 = new Pass();    
        }

        private void MenuItem_Click(object sender, RoutedEventArgs e)
        {                     
            p1.pass1 = tbP.Text;
            p1.Id = BL.PassService.GetCode();
            p1.status = true;
            PassService.AddPass(p1);
            PassService.UpDatePass();
            NavigationService.Navigate(new ManagerPage0());
        }

        private void MenuItem_Click_1(object sender, RoutedEventArgs e)
        {
            PassService.GetPass().LastOrDefault().status = false;
            PassService.UpDatePass();
            NavigationService.Navigate(new ManagerPage0());
        }

        private void MenuItem_Click_2(object sender, RoutedEventArgs e)
        {
            NavigationService.Navigate(new ManagerPage0());
        }
    }
}
