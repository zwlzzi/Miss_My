using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Missile.Help
{
    public class Ultra
    {

        [DllImport(@".\ultraDll\YOUVISIONAPIDLL.dll", CharSet = CharSet.Unicode)]
        public static extern int configandtestTCP();
        [DllImport(@".\ultraDll\YOUVISIONAPIDLL.dll", CharSet = CharSet.Unicode)]
        public static extern int ifRightAdapter();
        [DllImport(@".\ultraDll\YOUVISIONAPIDLL.dll", CharSet = CharSet.Unicode)]
        public static extern int EthernetReceive(String csvfile);
    }
}
