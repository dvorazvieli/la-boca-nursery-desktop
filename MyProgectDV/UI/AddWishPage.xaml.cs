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
using MyProgectDV.Model;
using MyProgectDV.BL;

namespace MyProgectDV.UI
{
    /// <summary>
    /// Interaction logic for AddWishPage.xaml
    /// </summary>
    public partial class AddWishPage : Page
    {
        WishPage w1;
        WishPage wp;
        public AddWishPage()
        {
            InitializeComponent();
            w1 = new WishPage();
            w1.pageKode = WishPageService.GetCode();
            this.DataContext = null;
            this.DataContext = w1;
            img1.Source = MyPicture.GetImage(w1.picture);
            w1.status = true;
            wp = WishPageService.GetWishPage().FirstOrDefault();
            DisplayImage(wp);
        }
        
        private void Button_Click(object sender, RoutedEventArgs e)
        {
            //שמירת שם התמונה שנבחרה בתוך התכנוה שם תמונה של המוצר
            w1.picture = MyPicture.UploadImage_Dlg();
            //להציג את התמונה המשויכת למוצר במקור של הפקד תמונה
            img1.Source = MyPicture.GetImage(w1.picture);

        }

        private void Button_Click_1(object sender, RoutedEventArgs e)
        {
            if (!WishPageService.GetWishPage().Any(x => x.pageKode.ToString() == tbId.Text))
            {
                WishPageService.AddWishPage(w1);
                WishPageService.UpDateWishPage();
                NavigationService.Navigate(new ManagerPage0());
            }
            else
            {
                WishPageService.UpDateWishPage();
                NavigationService.Refresh();
                NavigationService.Navigate(new ManagerPage0());
            }
        }
        //מחיקה
        private void DisplayImage(WishPage wp)
        {
            if (WishPageService.GetWishPage().Any(x => x.status == true))
            {
                if (wp != null && wp.status == true)
                {
                    image.Source = MyPicture.GetImage(wp.picture);
                }
                else
                {
                    wp = WishPageService.GetWishPage().Where(x => x.pageKode == wp.pageKode + 1).FirstOrDefault();
                    DisplayImage(wp);
                }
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
                    }
                    else
                    {
                        if (WishPageService.GetWishPage().Where(x => x.pageKode == wp.pageKode - 1).FirstOrDefault().status == true)
                        {
                            var w = WishPageService.GetWishPage().Where(x => x.pageKode == WishPageService.GetWishPage().Max(y => y.pageKode));
                            image.Source = MyPicture.GetImage(w.FirstOrDefault().picture);
                            wp = w.FirstOrDefault();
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
                    }
                    else
                    {
                        wp = WishPageService.GetWishPage().Where(x => x.pageKode == wp.pageKode - 1).FirstOrDefault();
                        Button_Click_right(sender, e);
                    }
                }
            }
        }

        private void btDel_Click(object sender, RoutedEventArgs e)
        {
            if (wp != null)
            {
                int id = ((sender as Button).DataContext as WishPage).pageKode;
                MessageBoxResult ans = MessageBox.Show("?" + "האם למחוק דף" + " " + wp.pageKode, "Question", MessageBoxButton.OKCancel);
                if (ans == MessageBoxResult.OK)
                {
                    WishPageService.GetWishPage().FirstOrDefault(x => x.pageKode == wp.pageKode).status = false;
                    WishPageService.UpDateWishPage();
                    var w = WishPageService.GetWishPage();
                    DisplayImage(w.FirstOrDefault());
                }
            }
        }
    }
}
