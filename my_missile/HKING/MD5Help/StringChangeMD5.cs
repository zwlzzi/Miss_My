using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace FileHelp.MD5Help
{
   public class StringChangeMD5
    {
        public static string Md5DataConversion(string value)
        {
            var md5 = new MD5CryptoServiceProvider();  //实例化MD5对象
            var by = md5.ComputeHash(Encoding.UTF8.GetBytes(value));   //调用ComputeHash方法将字符串进行加密处理
            var str = Convert.ToBase64String(by);      //将字节类型的数组转换为字符串,得到加密后的密码
            return str;
        }


        
    }
}
