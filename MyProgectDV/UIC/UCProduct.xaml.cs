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
using MyProgectDV.UI;
using MyProgectDV.Model;
using MyProgectDV.BL;
using MyProgectDV.UIC;

namespace MyProgectDV.UIC
{
    /// <summary>
    /// Interaction logic for UCProduct.xaml
    /// </summary>
    public partial class UCProduct : UserControl 
    {
        Products p1;
        public UCProduct(Products p1)
        {
            InitializeComponent();
            if (p1.stock == 0)
            {
                f4.NavigationService.Navigate(new RunOut());
            }
            this.p1 = p1;   
            this.DataContext = p1;
            bN.DataContext = p1;    
            img1.Source = MyPicture.GetImage(p1.picture);                   
        }       
    }
}
