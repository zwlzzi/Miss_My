using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Missile.PLC
{
   public class Protocol
    {
        public enum PlcStatusEnum
        {
            生产中,
            停机,
            维修,
            PLC连接失败,
            未知,
            软件程序通讯错误
        }


        /// <summary>
        /// PLC状态
        /// </summary>
        /// <param name="plcStatus"></param>
        /// <returns></returns>
        public static string Communication_protocol(int plcStatus)
        {
            string data = "生产中";
            switch (plcStatus)
            {
                case 0:
                    data = "生产中";
                    break;
                case 1:
                    data = "停机";
                    break;
                case 2:
                    data = "维修";
                    break; 
                case 3:
                    data = "PLC连接失败";
                    break;
                case 4:
                    data = "未知";
                    break;
                case 5:
                    data = "软件程序通讯错误";
                    break;
                default:
                    data = "未知";
                    break;
            }
            return data;
        }


    }
}
