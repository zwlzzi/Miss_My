using System;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.Linq;
using System.IO;
using System.Text;
using System.Threading.Tasks;
using ServiceStack.Redis;
using RedisUtility;
using log4net;


namespace DDUltraMainPC
{
    public class Ultrascan
    {
        [DllImport("CPPULTRAIMAGEDLL.dll", EntryPoint = "InitConfig")]
        public static extern int InitConfig(byte[] dir);
        [DllImport("CPPULTRAIMAGEDLL.dll", EntryPoint = "checkIndex")]
        public static extern int checkIndex(IntPtr coord,  int size);
        [DllImport("CPPULTRAIMAGEDLL.dll", EntryPoint = "CsanImage")]
        public static extern int CsanImage(IntPtr data, int len/*, int ifCheck, int checkIndex*/);
        [DllImport("CPPULTRAIMAGEDLL.dll", EntryPoint = "CsanImage2")]
        public static extern int CsanImage2(IntPtr data, int len, int ifCheck, int checkIndex);
        [DllImport("CPPULTRAIMAGEDLL.dll", EntryPoint = "CsanImage3")]
        public static extern int CsanImage3(IntPtr data, int len, int ifCheck, int checkIndex);
        public Ultrascan()
        {
            try
            {
                ConfigInit();
                redisHandle = new RedisHandle();
                //List<string> keys = redisHandle.GetAllKeys();               
                //string keyall="";
                //if (keys.Count>0)
                //{
                //    for (int i = 0; i < keys.Count; i++)
                //    {
                //        keyall = keyall + keys[i];
                //    }
                //}                
                //Logger.Debug("RedisHandle, keyall:"+keyall);
            }
            catch (Exception e)
            {
                Logger.Debug("Error: new redisHandle()", e);
                throw;
            }           

        }
        ILog Logger = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        public static RedisHandle redisHandle { get; set; }       
        private int ConfigInit()
        {
            if (new FileInfo(DDUltraMainForm.configInipath).Exists)
            {
                //                
                Logger.Debug("Save Path:" + new FileInfo(DDUltraMainForm.configInipath).FullName);
                byte[] byt = Encoding.UTF8.GetBytes(new FileInfo(DDUltraMainForm.configInipath).FullName);                
                try
                {
                    InitConfig(byt);
                }
                catch (Exception e)
                {
                    Logger.Debug("Dll   InitConfig:", e);
                    throw;
                }
                
                return 0;
            }
            else
            {
                System.Windows.Forms.MessageBox.Show("Error: " + DDUltraMainForm.configInipath + " donot Exist");
                Logger.Debug("Error: " + DDUltraMainForm.configInipath + " donot Exist");
            }
            return -1;
        }
        public int ScanProcess()
        {
            Logger.Debug("Enter into ScanProcess, image Count="+ redisHandle.GetListCount("image").ToString());
            if (redisHandle.GetListCount("image") >= 10000)
            {
                
                
                ReadredisToArray("coord", out IntPtr dataCod, out int len);
                try
                {
                    int wid=checkIndex(dataCod, len);

                }
                catch (Exception e)
                {
                    Logger.Debug("Error: DLL checkIndex()", e);
                    throw;
                }
                Marshal.FreeHGlobal(dataCod);
                /////////////////////////////////
                
                ReadredisToArray("image", out IntPtr dataImg, out int len1);
                try
                {
                    CsanImage(dataImg, len1/*,0,0*/);

                }
                catch (Exception e)
                {
                    Logger.Debug("Error: DLL CsanImage()", e);
                    throw;
                }
                Marshal.FreeHGlobal(dataImg);

                
            }

            //IntPtr data = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * 23000);
           
            //IntPtr data = Marshal.AllocHGlobal(resData.Count * Marshal.SizeOf(typeof(int)));
            
            
            return 0;
        }
        public int ScanProcess3(string key)
        {
            Logger.Debug("Enter into ScanProcess3, def Count=" + redisHandle.GetListCount(key).ToString());

            if (redisHandle.GetListCount(key) >= 30)
            {

                //ReadredisToArray("coord", out IntPtr dataCod, out int len);
                //try
                //{
                //    int wid = checkIndex(dataCod, len);

                //}
                //catch (Exception e)
                //{
                //    Logger.Debug("Error: DLL checkIndex()", e);
                //    throw;
                //}
                //Marshal.FreeHGlobal(dataCod);
                /////////////////////////////////

                ReadredisToArray(key, out IntPtr dataImg, out int len1);
                try
                {
                    CsanImage3(dataImg, 30, 0, -1);

                }
                catch (Exception e)
                {
                    Logger.Debug("Error: DLL CsanImage3()", e);
                    throw;
                }
                Marshal.FreeHGlobal(dataImg);


            }

            //IntPtr data = Marshal.AllocHGlobal(Marshal.SizeOf(typeof(int)) * 23000);

            //IntPtr data = Marshal.AllocHGlobal(resData.Count * Marshal.SizeOf(typeof(int)));


            return 0;
        }
        private void ReadredisToArray(string key, out IntPtr data, out int len)
        {
            try
            {
                List<string> redisData;
                List<int> resData = new List<int>();
                redisData = redisHandle.GetRangefromList(key, 0, -1);
                //using (FileStream fs = new FileStream(path, FileMode.Open, FileAccess.Write))
                //{
                //    using (StreamWriter sw = new StreamWriter(fs))
                //    {
                //        for (int i = 0; i < redisData.Count; i++)
                //        {
                //            sw.WriteLine(redisData[i]);
                //        }
                //    }

                //    fs.Close();
                //}
                for (int i = 0; i < redisData.Count; i++)
                {
                    resData.Add(Int32.Parse(redisData[i]));
                }
                int[] Arr = resData.ToArray();
                data = Marshal.AllocHGlobal(resData.Count * Marshal.SizeOf(typeof(int)));
                Marshal.Copy(Arr, 0, data, resData.Count);
                len = resData.Count;
                Logger.Debug(key+" ReadredisToArray Finish, len=" + len.ToString());
            }
            catch (Exception e)
            {
                Logger.Debug("Error: "+key + " ReadredisToArray:",e);
                throw;
            }

        }
        

    }
}
