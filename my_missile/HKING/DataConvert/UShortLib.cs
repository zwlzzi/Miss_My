using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;

namespace GreatWallProject
{

    public class UShortLib
    {

        #region 字节数组中截取转成16位无符号整型

        public static ushort GetUShortFromByteArray(byte[] source, int start = 0, DataFormat type = DataFormat.ABCD)
        {
            return BitConverter.ToUInt16(ByteArrayLib.Get2ByteArray(source, start, type), 0);
        }

        #endregion 字节数组中截取转成16位无符号整型

        #region 将字节数组中截取转成16位无符号整型数组

        public static ushort[] GetUShortArrayFromByteArray(byte[] source, DataFormat type = DataFormat.ABCD)
        {
            ushort[] result = new ushort[source.Length / 2];

            for (int i = 0; i < result.Length; i++)
            {
                result[i] = GetUShortFromByteArray(source, i * 2, type);
            }
            return result;
        }

        #endregion 将字节数组中截取转成16位无符号整型数组

        #region 将字符串转转成16位无符号整型数组

        public static ushort[] GetUShortArrayFromString(string val)
        {
            List<ushort> Result = new List<ushort>();
            if (val.Contains(' '))
            {
                string[] str = Regex.Split(val, "\\s+", RegexOptions.IgnoreCase);

                foreach (var item in str)
                {
                    Result.Add(Convert.ToUInt16(item));
                }
            }
            else
            {
                Result.Add(Convert.ToUInt16(val));
            }

            return Result.ToArray();
        }

        #endregion 将字符串转转成16位无符号整型数组

        #region 将无符号整型某个位赋值

        /// <summary>
        /// 将无符号整型某个位赋值
        /// </summary>
        /// <param name="_Mask">操作位</param>
        /// <param name="a">操作的整数</param>
        /// <param name="flag">操作数</param>
        /// <returns>返回整数</returns>
        public static ushort SetIntegerSomeBit(int _Mask, ushort a, bool flag)
        {
            if (flag)
            {
                a = Convert.ToUInt16(a | (0x1 << _Mask));
            }
            else
            {
                a = Convert.ToUInt16(a & ~(0x1 << _Mask));
            }
            return a;
        }

        #endregion 将无符号整型某个位赋值

        //=============================================

        /// <summary>
        /// 字符串转16进制字符
        /// </summary>
        /// <param name="_str">字符串</param>
        /// <param name="encode">编码格式</param>
        /// <returns></returns>
        public static string StringToHexString(string _str, Encoding encode)
        {
            //去掉空格
            _str = _str.Replace(" ", "");
            //将字符串转换成字节数组。
            byte[] buffer = encode.GetBytes(_str);
            //定义一个string类型的变量，用于存储转换后的值。
            string result = string.Empty;
            for (int i = 0; i < buffer.Length; i++)
            {
                //将每一个字节数组转换成16进制的字符串，以空格相隔开。
                result += Convert.ToString(buffer[i], 16);
            }
            return result;
        }
    }
}