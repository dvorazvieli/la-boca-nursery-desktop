using MyProgectDV.Model;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MyProgectDV.BL
{
    internal class CityService
    {
        public static List<Model.Cities> GetCities()
        {
            return Globali.myDB.Cities.ToList();
        }

        public static void AddCity(Cities c1)
        {
            Globali.myDB.Cities.Add(c1);
            Globali.myDB.SaveChanges();
        }
        public static void UpDateCity()
        {
            Globali.myDB.SaveChanges();
        }

        internal static int GetCode()
        {
            if (GetCities().Count == 0)
                return 1;
            return GetCities().Max(x => x.Id) + 1;
        }
    }
}
