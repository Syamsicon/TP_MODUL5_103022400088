using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace TP_MODUL5_103022400088
{
    public class HaloGeneric 
    {
        public void SapaUser<T>(T nama) 
        {
            Console.WriteLine("Halo user " + nama);
        }
    }
}
