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
    /// Interaction logic for PassPaage.xaml
    /// </summary>
    public partial class PassPaage : Page
    {
        public PassPaage()
        {
            InitializeComponent();
            pwb.Focus();
        }

        private void Button_Click(object sender, RoutedEventArgs e)
        {
            if (pwb.Password == PassService.GetPass().LastOrDefault().pass1)
            {
                NavigationService.Navigate(new ManagerManePage());
            }
            else
            {
                pwb.Password = null;
                MessageBox.Show("error!");
            }               
        }
    }
}
