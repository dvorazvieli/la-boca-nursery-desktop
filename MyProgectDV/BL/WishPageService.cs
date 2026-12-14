using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyProgectDV.BL
{
    internal class WishPageService
    {
        public static List<Model.WishPage> GetWishPage()
        {
            return Globali.myDB.WishPage.ToList();
        }
        public static void AddWishPage(Model.WishPage w1)
        {
            Globali.myDB.WishPage.Add(w1);
            Globali.myDB.SaveChanges();
        }
        public static void UpDateWishPage()
        {
            Globali.myDB.SaveChanges();
        }

        internal static int GetCode()
        {
            if (GetWishPage().Count == 0)
                return 1;
            return GetWishPage().Max(x => x.pageKode) + 1;
        }
    }
}
