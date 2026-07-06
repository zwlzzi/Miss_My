using System;
using System.Collections.Generic;
using System.IO;
using System.Text;

namespace HKING
{
    public class FileHelp
    {
        /// <summary>
        /// 若文件夹不存在，重新创建
        /// </summary>
        /// <param name="Path"></param>
        public static void CreateFolder(string Path)
        {
            if (!Directory.Exists(Path))
                Directory.CreateDirectory(Path);
        }

        
        /// <summary>
        /// 读取文件内容（有换行符）
        /// </summary>
        /// <param name="Path"></param>
        /// <returns></returns>
        public static string ReadFileData(string Path)
        {
            string obj = string.Empty;
            if (!Directory.Exists(Path))
            {
                obj = File.ReadAllText(Path);
            }
            return obj;
        }
        /// <summary>
        /// 读取文件内容(数组格式)
        /// </summary>
        /// <param name="Path"></param>
        /// <returns></returns>
        public static string[] ReadFileDataAll(string Path)
        {
            string[] obj = null;
            try
            {
                if (!Directory.Exists(Path))
                {
                    obj = File.ReadAllLines(Path);
                }
            }
            catch (Exception)
            {
                throw;
            }
            
            return obj;
        }
        /// <summary>
        /// 读取大文件内容   （分批读取） 
        /// /// </summary>
        /// <param name="Path"></param>
        /// <returns></returns>
        public static List<byte> ReadMaxFileData(string Paths)
        {
            if (Directory.Exists(Paths))
            {
                return null;
            }
            //StringBuilder str = new StringBuilder();
            List<byte> bys = new List<byte>();
            using (FileStream fileStream = File.OpenRead(Paths))
            {
                int len = 5;
                int result = 0;
                do
                {
                    byte[] by = new byte[len];
                    result = fileStream.Read(by, 0, 5);
                    for (int i = 0; i < result; i++)
                    {
                        bys.Add(by[i]);
                    }
                } while (len == result);
            }
            return bys;
        }
        /// <summary>
        /// 写入文件流
        /// </summary>
        /// <param name="Paths">文件夹</param>
        /// <param name="Value">写入的内容</param>
        /// <param name="FileName">文件名称</param>
        public static void WriteFile(string Paths, string Value, string FileName = "")
        {
            FileName = Path.Combine(Paths, FileName);
            if (!File.Exists(Paths))
            {
                Directory.CreateDirectory(Paths);
                using (FileStream fileStream = File.Create(FileName))
                {
                    byte[] by = Encoding.Default.GetBytes(Value);
                    fileStream.Write(by, 0, by.Length);
                    fileStream.Flush();
                }
            }
        }
        /// <summary>
        /// 删除文件夹
        /// </summary>
        /// <param name="Path"></param>
        public static void DeleFolder(string Path)
        {
            if (!Directory.Exists(Path))
            {
                Directory.Delete(Path);
                Console.WriteLine($"{Path},文件夹删除成功");
            }
            else
            {
                Console.WriteLine($"{Path},文件夹不存在");
            }
               
        }
        /// <summary>
        /// 删除文件
        /// </summary>
        /// <param name="Path"></param>
        public static void DeleFile(string Path)
        {
            if (!File.Exists(Path))
            {
                File.Delete(Path);
                Console.WriteLine($"{Path},文件删除成功");
            }
            else
            {
                Console.WriteLine($"{Path},文件不存在");
            }
        }

        /// <summary>
        /// 驱动器信息
        /// </summary>
        /// <param name="Paths"></param>
        public static void FileAttribute(string Paths)
        {
            DriveInfo[] drives = DriveInfo.GetDrives();
            foreach (DriveInfo drive in drives)
            {
                if (drive.IsReady)
                {
                    Console.WriteLine($"类型:{drive.DriveType},名称:{drive.Name},总空间:{drive.TotalSize},剩余空间:{drive.AvailableFreeSpace}");
                }
                else
                {
                    Console.WriteLine($"类型:{drive.DriveType}，is not ready");
                }
            }
        }

        /// <summary>
        /// 获取最新时间戳文件夹
        /// </summary>
        /// <returns></returns>
        public string GetLatestDir(string paths)
        {
            DirectoryInfo dir = new DirectoryInfo(paths);//路径A信息
            DirectoryInfo[] subDirs = dir.GetDirectories();
            DirectoryInfo latest = null;//要返回的最新的文件夹
            foreach (DirectoryInfo subDir in subDirs)
            {
                if (latest == null || subDir.LastWriteTime > latest.LastWriteTime)
                {
                    latest = subDir;
                }
            }
            return latest.FullName;
        }
        /// <summary>
        /// 递归 遍历所有子文件夹
        /// </summary>
        /// <param name="directoryList"></param>
        /// <param name="directoryInfo"></param>
        public static void GetAllDirectory(List<DirectoryInfo> directoryList, DirectoryInfo directoryInfo)
        {
            try
            {
                DirectoryInfo[] directoryListChild = directoryInfo.GetDirectories();//一级子文件夹
                if (directoryListChild != null && directoryListChild.Length > 0)  // 递归的跳出条件
                {
                    directoryList.AddRange(directoryListChild);
                    foreach (var child in directoryListChild)
                    {
                        GetAllDirectory(directoryList, child);
                    }
                }
            }
            catch (Exception)
            {
                throw new Exception();
            }
        }
        /// <summary>
        /// 递归 遍历文件 夹内所有文件
        /// </summary>
        /// <param name="directoryList"></param>
        /// <param name="directoryInfo"></param>
        public static List<string> GetFiles(string directory, string pattern = "*.*")
        {
            List<string> files = new List<string>();
            try
            {
                foreach (var item in Directory.GetFiles(directory, pattern))
                {
                    files.Add(item);
                }
                foreach (var item in Directory.GetDirectories(directory))
                {
                    files.AddRange(GetFiles(item, pattern));
                }
            }
            catch (Exception)
            {
                throw new Exception();
            }
            return files;
        }
    }
}
