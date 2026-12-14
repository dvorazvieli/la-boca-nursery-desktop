using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using MyProgectDV.Model;

namespace MyProgectDV.BL
{
    class Globali
    {
        public static myDBEntities22 myDB;
        static Globali()
        {
            myDB = new myDBEntities22();
        }
    }
}
