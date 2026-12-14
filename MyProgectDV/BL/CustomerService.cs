using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyProgectDV.Model;

namespace MyProgectDV.BL
{
    class CustomerService
    {
        public static List<Model.Customers> GetCustomers()
        {
            return Globali.myDB.Customers.ToList();
        }
        public static void AddClients(Customers c1)
        {
            Globali.myDB.Customers.Add(c1);
            Globali.myDB.SaveChanges();
        }
        public static void UpDateClients()
        {
            Globali.myDB.SaveChanges();
        }
        internal static void UpDateClients(Customers c1)
        {
            throw new NotImplementedException();
        }
    }
}
