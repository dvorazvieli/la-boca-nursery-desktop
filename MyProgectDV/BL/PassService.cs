using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyProgectDV.Model;

namespace MyProgectDV.BL
{
    class PassService
    {
        public static List<Model.Pass> GetPass()
        {
            return Globali.myDB.Pass.ToList();
        }
        public static void AddPass(Pass p1)
        {
            Globali.myDB.Pass.Add(p1);
            Globali.myDB.SaveChanges();
        }
        public static void UpDatePass()
        {
            Globali.myDB.SaveChanges();
        }
        internal static void UpDatePass(Pass p1)
        {
            throw new NotImplementedException();
        }
        internal static int GetCode()
        {
            if (GetPass().Count == 0)
                return 1;
            return GetPass().Max(x => x.Id) + 1;
        }
    }
}
