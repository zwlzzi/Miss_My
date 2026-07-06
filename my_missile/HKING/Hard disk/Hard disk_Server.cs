using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HKING
{
    /// <summary>
    /// 获取硬盘 可用内存 转化为 G
    /// </summary>
   public class Hard_disk_Server
    {
        public static float checkdiskspace(string diskname)//diskname硬盘名称
        {
            float totalfreespace = 0;
            System.IO.DriveInfo[] drive = System.IO.DriveInfo.GetDrives();
            for (int i = 0; i < drive.Length; i++)
            {
                if (diskname.ToUpper().StartsWith(drive[i].Name))
                {
                    //转化单位为G
                    totalfreespace = drive[i].TotalFreeSpace / (float)1024 / (float)1024/ (float)1024;
                }
            }
            return totalfreespace;
        }
    }
}
