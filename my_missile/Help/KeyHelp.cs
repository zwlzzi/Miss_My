using HKING.Iniapi;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Missile.Help
{
   public class KeyHelp
    {

        public static string keyval()
        {
            return IniAPI.INIGetStringValue(Global.IniPath, "KEY", "val", "");
        }
    }
}
