using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Missile.Help
{
    public class UltrsPath
    {

        public static string ultraFile = @"D:\youapi";

        public static string imgpath = Path.Combine(ultraFile, "Cscan.bmp");

        public static string csvpath = Path.Combine(ultraFile, "mCoor.csv");
    }
}
