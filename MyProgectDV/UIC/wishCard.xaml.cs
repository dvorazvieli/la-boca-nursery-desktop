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

namespace MyProgectDV.UIC
{
    /// <summary>
    /// Interaction logic for wishCard.xaml
    /// </summary>
    public partial class wishCard : Page
    {
        Order order;
        WishPage wp;
        public wishCard(Order order)
        {
            InitializeComponent();
            this.order = order;
            wp = WishPageService.GetWishPage().FirstOrDefault(x => x.status == true);
            DisplayImage(wp);
        }
        private void DisplayImage(WishPage wp)
        {
            if (wp != null)
            {
                image.Source = MyPicture.GetImage(wp.picture);
            }
        }
        private void Button_Click_right(object sender, RoutedEventArgs e)
        {
            if (WishPageService.GetWishPage().Count() != 0)
            {
                if (wp.pageKode + 1 <= WishPageService.GetWishPage().Count())
                {
                    if (WishPageService.GetWishPage().Where(x => x.pageKode == wp.pageKode + 1).FirstOrDefault().status == true)
                    {
                        var w = WishPageService.GetWishPage().Where(x => x.pageKode == wp.pageKode + 1);
                        image.Source = MyPicture.GetImage(w.FirstOrDefault().picture);
                        wp = w.FirstOrDefault();
                        imgV.Visibility = Visibility.Hidden;
                    }
                    else
                    {
                        var w = WishPageService.GetWishPage().FirstOrDefault(x => x.pageKode > wp.pageKode && x.status == true);
                        if (w == null)
                        {
                            w = WishPageService.GetWishPage().Where(x => x.pageKode == WishPageService.GetWishPage().Min(y => y.pageKode)).FirstOrDefault();
                        }
                        image.Source = MyPicture.GetImage(w.picture);
                        wp = w;
                        imgV.Visibility = Visibility.Hidden;
                    }
                }
                else
                {
                    if (wp.status == true)
                    {
                        int kode = WishPageService.GetWishPage().Where(x => x.status == true).Min(y => y.pageKode);
                        var w = WishPageService.GetWishPage().Where(x => x.pageKode == kode).FirstOrDefault();
                        image.Source = MyPicture.GetImage(w.picture);
                        wp = w;
                        imgV.Visibility = Visibility.Hidden;
                    }
                    else
                    {
                        wp = WishPageService.GetWishPage().Where(x => x.pageKode == wp.pageKode + 1).FirstOrDefault();
                        Button_Click_right(sender, e);
                    }
                }
            }
        }
        private void Button_Click_left(object sender, RoutedEventArgs e)
        {
            if (WishPageService.GetWishPage().Count() != 0 && WishPageService.GetWishPage().Any(x => x.status == true))
            {
                if (wp.pageKode - 1 != 0)
                {
                    if (WishPageService.GetWishPage().Where(x => x.pageKode == wp.pageKode - 1).FirstOrDefault().status == true)
                    {
                        var w = WishPageService.GetWishPage().Where(x => x.pageKode == wp.pageKode - 1);
                        image.Source = MyPicture.GetImage(w.FirstOrDefault().picture);
                        wp = w.FirstOrDefault();
                        imgV.Visibility = Visibility.Hidden;
                    }
                    else
                    {
                        if (WishPageService.GetWishPage().Where(x => x.pageKode == wp.pageKode - 1).FirstOrDefault().status == true)
                        {
                            var w = WishPageService.GetWishPage().Where(x => x.pageKode == WishPageService.GetWishPage().Max(y => y.pageKode));
                            image.Source = MyPicture.GetImage(w.FirstOrDefault().picture);
                            wp = w.FirstOrDefault();
                            imgV.Visibility = Visibility.Hidden;
                        }
                        else
                        {
                            wp = WishPageService.GetWishPage().Where(x => x.pageKode == wp.pageKode - 1).FirstOrDefault();
                            Button_Click_left(sender, e);
                        }
                    }
                }
                else
                {
                    if (wp.status == true)
                    {
                        int kode = WishPageService.GetWishPage().Where(x => x.status == true).Max(y => y.pageKode);
                        var w = WishPageService.GetWishPage().Where(x => x.pageKode == kode).FirstOrDefault();
                        image.Source = MyPicture.GetImage(w.picture);
                        wp = w;
                        imgV.Visibility = Visibility.Hidden;
                    }
                    else
                    {
                        wp = WishPageService.GetWishPage().Where(x => x.pageKode == wp.pageKode - 1).FirstOrDefault();
                        Button_Click_right(sender, e);
                    }
                }
            }
        }

        private void btCh_Click(object sender, RoutedEventArgs e)
        {
            if (wp != null)
            {
                order.IsWish = true;
                order.wishPage = wp.pageKode;
                order.WishPage1 = WishPageService.GetWishPage().Where(x => x.pageKode == wp.pageKode).FirstOrDefault();
                imgV.Visibility = Visibility.Visible;
            }
        }
    }
}
