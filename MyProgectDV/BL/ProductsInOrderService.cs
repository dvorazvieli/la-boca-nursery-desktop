using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyProgectDV.Model;

namespace MyProgectDV.BL
{
    class ProductsInOrderService
    {
        public static List<Model.ProductsInOrder> GetProductsInOrder()
        {
            return Globali.myDB.ProductsInOrder.ToList();
        }
        public static void AddProductsInOrder(ProductsInOrder p1)
        {
            Globali.myDB.ProductsInOrder.Add(p1);
            Globali.myDB.SaveChanges();
        }
        public static void UpDateProductsInOrder()
        {
            Globali.myDB.SaveChanges();
        }

        internal static int GetCode()
        {
            if (GetProductsInOrder().Count == 0)
                return 1;
            return GetProductsInOrder().Max(x => x.productNumInOrder) + 1;
        }
    }
}
