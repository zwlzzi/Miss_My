using HalconDotNet;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Missile.Halcon
{
   public class OutWallHelp
    {

        /// <summary>
        /// 读取配置文件，每次内壁、外壁前调用一次。
        /// </summary>
        /// <param name="config_file_name"></param>
        /// <returns></returns>
        [DllImport(@".\outwallbin\lib\outwall.dll")]
        public static extern void outwalldetect(HTuple file_name, HTuple defect_img);
    }
}
