using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyProgectDV.Model;

namespace MyProgectDV.BL
{
    class ProductsService
    {
        public static List<Model.Products> GetProducts()
        {
            return Globali.myDB.Products.ToList();
        }
        public static void AddProduct(Products p1)
        {
            Globali.myDB.Products.Add(p1);
            Globali.myDB.SaveChanges();
        }
        public static void UpDateProducts()
        {
            Globali.myDB.SaveChanges();
        }
        internal static void UpDateClients(Products p1)
        {
            throw new NotImplementedException();
        }
        internal static int GetCode()
        {
            if (GetProducts().Count == 0)
                return 1;
            return GetProducts().Max(x => x.IdProduct) + 1;
        }
    }
}
