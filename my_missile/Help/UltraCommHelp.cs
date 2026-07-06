using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Missile.Help
{
   public enum EnumUltraCommHelp
    {
        [Description("C全扫启动")]
        CFULISTART =1,
        [Description("C绝缘层启动")]
        CFULLSTOP =2,
        [Description("复核启动")]
        CPARTFSTART =3,
        [Description("扫描停止")]
        CPARTSTOP =4,
    }
}
