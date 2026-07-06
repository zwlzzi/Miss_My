using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;

namespace DDUltraRedisMainPCandPLC
{
    public static class PictureHelper
    {
        
        public static byte[] GetPictureBytes(string imgfile)
        {
            System.IO.FileInfo fi = new FileInfo(imgfile);
            byte[] buffer = new byte[fi.Length];
            using (FileStream fs=new FileStream(imgfile, FileMode.Open, FileAccess.Read))
            {
                fs.Read(buffer, 0, buffer.Length);
            }
            return buffer;
        }
        public static List<byte[]> GetCsvBytes(string csvfile)
        {
            List<byte[]> list = new List<byte[]>();
            using(FileStream fs=new FileStream(csvfile, FileMode.Open, FileAccess.Read))
            {
                using(StreamReader sr=new StreamReader(fs))
                {
                    while (!sr.EndOfStream)
                    {
                        string line = sr.ReadLine();
                        byte[] buffer = System.Text.Encoding.UTF8.GetBytes(line);
                        list.Add(buffer);
                    }
                }
            }
            return list;
           
        }
    }
}
