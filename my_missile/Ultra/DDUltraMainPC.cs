using HslCommunication.Enthernet.Redis;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

namespace Missile.Ultra
{
   class DDUltraMain
    {
        public DDUltraMain(string dir)
        {
            ConfigInit();
        }


        public RedisClient mBRedisClient;
        public string path;
        private int ConfigInit()
        {
            if (new FileInfo(Global.UltraIniPath).Exists)
            {
                byte[] byt = Encoding.UTF8.GetBytes(new FileInfo(Global.UltraIniPath).FullName);
                try
                {
                    UltraDataHelp.InitConfig(byt);
                }
                catch (Exception e)
                {
                    return -1;
                }
                return 0;
            }
            return -1;
        }
        /// <summary>
        /// 读取redis  绘制图像  计算缺陷
        /// </summary>
        /// <returns></returns>
        public bool ScanProcess(out string errinfo)
        {
            try
            {
                errinfo = string.Empty;
                if (mBRedisClient.GetListLength("image").Content >= 10000)
                {

                    ReadredisToArray("coord", out IntPtr dataCod, out int len);
                    UltraDataHelp.checkIndex(dataCod, len);
                    Marshal.FreeHGlobal(dataCod);
                    /////////////////////////////////
                    ReadredisToArray("image", out IntPtr dataImg, out int len1);
                    UltraDataHelp.CsanImage(dataImg, len1);
                    Marshal.FreeHGlobal(dataImg);
                }
                
                return true;
            }
            catch (Exception ex)
            {
                errinfo = ex.Message;
                return false;
            }
        }
        public void ReadredisToArray(string key, out IntPtr data, out int len)
        {
            List<string> redisData;
            List<int> resData = new List<int>();
            redisData = mBRedisClient.ListRange(key, 0, -1).Content.ToList();
            for (int i = 0; i < redisData.Count; i++)
            {
                if (int.TryParse(redisData[i], out int value))
                {
                    resData.Add(value);
                }

            }
            int[] Arr = resData.ToArray();
            data = Marshal.AllocHGlobal(resData.Count * Marshal.SizeOf(typeof(int)));
            Marshal.Copy(Arr, 0, data, resData.Count);
            len = resData.Count;

        }
    }
}
