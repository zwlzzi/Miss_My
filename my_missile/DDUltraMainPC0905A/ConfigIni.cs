using System;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
 
 
namespace ConfigHelper
{
    class ConfigIni
    {
        
        [System.Runtime.InteropServices.DllImport("kernel32", CharSet = CharSet.Auto)]
        private static extern long WritePrivateProfileString(string section, string key, string val, string filePath);
        
        [System.Runtime.InteropServices.DllImport("kernel32", CharSet = CharSet.Auto)]
        private static extern int GetPrivateProfileString(string section, string key, string def, System.Text.StringBuilder retVal, int size, string filePath);

        [System.Runtime.InteropServices.DllImport("kernel32", CharSet = CharSet.Auto)]    
        private static extern int GetPrivateProfileInt(string section, string key, int nDefault, string filePath);  


        // ini配置文件路径
        //private string strIniFilePath = Directory.GetCurrentDirectory() + @"\Config\config.ini";
        private string strIniFilePath = Directory.GetCurrentDirectory() + DDUltraMainPC.DDUltraMainForm.configInipath;
        //私有化构造器
        private ConfigIni()
        {
            //if (false==new System.IO.FileInfo(strIniFilePath).Exists)
            //{
            //    new System.IO.FileInfo(strIniFilePath).Create();
            //}
        }

        //静态内部类
        private static class InstanceIniFileHelper
        {
            
            public static ConfigIni ini = new ConfigIni();
        }

        /// <summary>
        /// ini读写的创建-单例模式
        /// </summary>
        /// <returns></returns>
        public static ConfigIni Instance
        {
            get { return InstanceIniFileHelper.ini; }
        }

        #region 方法
        /// <summary>  
        /// 获取ini配置文件中的字符串  
        /// </summary>  
        /// <param name="section">节名</param>  
        /// <param name="key">键名</param>  
        /// <returns>结果</returns>  
        public string GetIniString(string section, string key)
        {
            var temp = new System.Text.StringBuilder(1024);
            long liRet = GetPrivateProfileString(section, key, "", temp, 1024, strIniFilePath);
            if (liRet >= 1)
            { return temp.ToString(); }
            else
            { return string.Empty; }
        }

        /// <summary>  
        /// 获取ini配置文件中的整型值  
        /// </summary>  
        /// <param name="section">节名</param>  
        /// <param name="key">键名</param>  
        /// <param name="nDefault">默认值</param>  
        /// <returns></returns>  
        public int GetIniInt(string section, string key, int nDefault)
        {
            return GetPrivateProfileInt(section, key, nDefault, strIniFilePath);
        }

        /// <summary>  
        /// 往ini配置文件写入字符串  
        /// </summary>  
        /// <param name="section">节名</param>  
        /// <param name="key">键名</param>  
        /// <param name="val">要写入的字符串</param>  
        /// <returns>成功true,失败false</returns>  
        public bool WriteIniString(string section, string key, string val)
        {
            long liRet = WritePrivateProfileString(section, key, val, strIniFilePath);
            return (liRet != 0);
        }

        /// <summary>  
        /// 往ini配置文件写入整型数据  
        /// </summary>  
        /// <param name="section">节名</param>  
        /// <param name="key">键名</param>  
        /// <param name="val">要写入的数据</param>  
        /// <returns>成功true,失败false</returns>  
        public bool WriteIniInt(string section, string key, int val)
        {
            return WriteIniString(section, key, val.ToString());
        }
        #endregion

        /*other*/
        public static string GetValue(string section, string key)
        {
            // string strPath = Application.StartupPath + @"/config.ini"; 
            string strPath = "./config.ini";  
            if (File.Exists(strPath))  
            {
                StringBuilder sb = new StringBuilder(255);
                GetPrivateProfileString(section, key, "配置文件不存在，读取未成功!", sb, 255, strPath);
                return sb.ToString();
            }
            else
            {
                return string.Empty;
            }
        }
        public static void SetValue(string section, string key, string value)
        {
            // string strPath = Application.StartupPath + @"/config.ini";  
            string strPath = "./config.ini";      
            WritePrivateProfileString(section, key, value, strPath);
        }

        public void iniDelete(string FilePath)
        {
            File.Delete(FilePath);
        }

    }
}
