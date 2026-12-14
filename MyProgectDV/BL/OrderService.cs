using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyProgectDV.Model;

namespace MyProgectDV.BL
{
    class OrderService
    {
        public static List<Model.Order> GetOrder()
        {
            return Globali.myDB.Order.ToList();
        }
        public static void AddOrder(Order o1)
        {
            Globali.myDB.Order.Add(o1);
            Globali.myDB.SaveChanges();
        }
        public static void UpDateOrder()
        {
            Globali.myDB.SaveChanges();
        }
        internal static void UpDateOrder(Order o1)
        {
            throw new NotImplementedException();
        }
        internal static int GetCode()
        {
            if (GetOrder().Count == 0)
                return 1;
            return GetOrder().Max(x => x.orderNum) + 1;
        }
    }
}
