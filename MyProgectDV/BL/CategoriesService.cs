using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyProgectDV.Model;

namespace MyProgectDV.BL
{
    class CategoriesService
    {
        public static List<Model.Categories> GetCategories()
        {
            return Globali.myDB.Categories.ToList();
        }

        public static void AddCategory(Categories c1)
        {
            Globali.myDB.Categories.Add(c1);
            Globali.myDB.SaveChanges();
        }
        public static void UpDateCategory()
        {
            Globali.myDB.SaveChanges();
        }
        
        internal static int GetCode()
        {
            if (GetCategories().Count == 0)
                return 1;
            return GetCategories().Max(x => x.Id) + 1;
        }
    }
}
