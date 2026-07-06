using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Missile.Ultra
{
    class UltraDataHelp
    {
        [DllImport("CPPULTRAIMAGEDLL.dll", EntryPoint = "InitConfig")]
        public static extern int InitConfig(byte[] dir);
        [DllImport("CPPULTRAIMAGEDLL.dll", EntryPoint = "checkIndex")]
        public static extern int checkIndex(IntPtr coord, int size);
        [DllImport("CPPULTRAIMAGEDLL.dll", EntryPoint = "CsanImage")]
        public static extern int CsanImage(IntPtr data, int len/*, int ifCheck, int checkIndex*/);
        [DllImport("CPPULTRAIMAGEDLL.dll", EntryPoint = "CsanImage2")]
        public static extern int CsanImage2(IntPtr data, int len, int ifCheck, int checkIndex);
        [DllImport("CPPULTRAIMAGEDLL.dll", EntryPoint = "CsanImage3")]
        public static extern int CsanImage3(IntPtr data, int len, int ifCheck, int checkIndex);


       
    }
}
