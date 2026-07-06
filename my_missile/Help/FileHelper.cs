using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Missile.Help
{
    public class FileHelper
    {
        /// <summary>
        /// 产品数字码 设备启动时通过时间戳生成
        /// </summary>
        public static string qrCode = "";


        public static string imgpath = @"D:\";
        /// <summary>
        /// 旋转次数（文件夹）
        /// </summary>
        public static int imgLenNum = 1;


        public static int imgOutLenNum = 1;

        public static string guids = string.Empty;
        /// <summary>
        /// 获取最新时间戳文件夹
        /// </summary>
        /// <returns></returns>
        public static string GetLatestDir(string paths)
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

        public static void RenameDirectory(string sourceName, string targetName)
        {
            if (Directory.Exists(sourceName))
            {
                Directory.Move(sourceName, targetName);
            }
        }


        /// <summary>
        /// 工件图片存放根目录路径
        /// </summary>
        /// <returns></returns>
        public static string DirPathBase()//创建一个二维码文件夹
        {
            string NowFolder = Path.Combine(imgpath, DateTime.Now.ToString("yy-MM"), qrCode, guids);
            HKING.FileHelp.CreateFolder(NowFolder);
            var str = Path.Combine(NowFolder, "Excel");
            if (!Directory.Exists(str))
            {
                CopyDirectory(Global.ExcelPath, str);
            }
            return NowFolder;
        }
        public static string OcrPathFile(string IMG)
        {
            string NowFolder = Path.Combine(DirPathBase(), IMG);
            return NowFolder;
        }
        //2d图片
        public static string FileTimePath2D()//创建一个二维码文件夹
        {
            string NowFolder = Path.Combine(DirPathBase(), "2D");
            HKING.FileHelp.CreateFolder(NowFolder);
            return NowFolder;
        }

        public static string UltraFilePath()
        {
            string NowFolder = Path.Combine(DirPathBase(), "curve.csv");
            return NowFolder;
        }
        //原图
        public static string FileTimePath2DOriginal()
        {
            string NowFolder = Path.Combine(FileTimePath2D(), "Wall", "original");
            HKING.FileHelp.CreateFolder(NowFolder);
            return NowFolder;
        }
        /// <summary>
        /// 外壁图片
        /// </summary>
        /// <returns></returns>
        public static string FileTimePath2DOutWall()
        {
            string NowFolder = Path.Combine(FileTimePath2D(), "OutWall");
            HKING.FileHelp.CreateFolder(NowFolder);
            return NowFolder;
        }
        /// <summary>
        /// 复检 曲线图片地址
        /// </summary>
        /// <returns></returns>
        public static string FileUtrlWall(string OP)
        {
            string NowFolder = Path.Combine(FileTimePath2D(), "ChartPath", OP);
            HKING.FileHelp.CreateFolder(NowFolder);
            return NowFolder;
        }
        /// <summary>
        /// 外壁单行拼接后图片
        /// </summary>
        /// <returns></returns>
        public static string FileTimePath2DOutWallManual()
        {
            string NowFolder = Path.Combine(FileTimePath2D(), "OutWallManual");
            HKING.FileHelp.CreateFolder(NowFolder);
            return NowFolder;
        }




        /// <summary>
        /// 拼接后的图片
        /// </summary>
        /// <returns></returns>
        public static string FileOutWall2DOAllImg()
        {
            string NowFolder = Path.Combine(FileTimePath2DOutWall(), "AllImg");
            return NowFolder;
        }
        /// <summary>
        /// 外壁 一个过程 存一个文件夹
        /// </summary>
        /// <returns></returns>
        public static string FileTimePath2DOOutWallLen()
        {
            string NowFolder = Path.Combine(FileTimePath2DOutWall(), $"L{imgOutLenNum.ToString().PadLeft(2, '0')}");
            HKING.FileHelp.CreateFolder(NowFolder);
            return NowFolder;
        }


        /// <summary>
        /// 内壁 一个过程 存一个文件夹
        /// </summary>
        /// <returns></returns>
        public static string FileTimePath2DOriginalLen()
        {
            string NowFolder = Path.Combine(FileTimePath2DOriginal(), $"L{imgLenNum.ToString().PadLeft(2, '0')}");
            HKING.FileHelp.CreateFolder(NowFolder);
            return NowFolder;
        }
        public static string SelectImageIndex(int Idx, float len)
        {
            var ImgImdex = (Form1.formula_Field.筒体标准长度-900) / Form1.formula_Field.内壁拍照次数2D;  //单张图像物理尺寸
            int b = (int)(len / ImgImdex);
            if (b * ImgImdex < len)
            {
                b += 1;
            }  //ImgLenCount.ToString().PadLeft(2, '0') + ".bmp"
            string NowFolder = Path.Combine(FileTimePath2DOriginal(), $"L{Idx.ToString().PadLeft(2, '0')}", $"{b.ToString().PadLeft(2, '0')}.bmp");
            return NowFolder;
        }
        //处理后的图片
        public static string FileTimePath2DManual()
        {
            string NowFolder = Path.Combine(FileTimePath2D(), "Wall", "manual");
            HKING.FileHelp.CreateFolder(NowFolder);
            return NowFolder;
        }
        /// <summary>
        /// 缺陷位置  txt
        /// </summary>
        /// <returns></returns>
        public static string FileTimePath2DOTxt()
        {
            string NowFolder = Path.Combine(FileTimePath2DManual(), "result.txt");
            return NowFolder;
        }


        /// <summary>
        /// 拼接后的图片
        /// </summary>
        /// <returns></returns>
        public static string FileTimePath2DOAllImg()
        {
            string NowFolder = Path.Combine(FileTimePath2DManual(), "AllImg");
            return NowFolder;
        }

        /// <summary>
        /// 3D图片存放目录路径
        /// </summary>
        /// <returns></returns>
        public static string DirPathOf3D()
        {
            string NowFolder = Path.Combine(DirPathBase(), "3D");
            HKING.FileHelp.CreateFolder(NowFolder);
            return NowFolder;
        }

        /// <summary>
        /// 3D图片-内壁-存放目录路径
        /// </summary>
        /// <returns></returns>
        public static string DirPath3D内壁()
        {
            string NowFolder = Path.Combine(DirPathOf3D(), "wall");
            HKING.FileHelp.CreateFolder(NowFolder);
            return NowFolder;
        }
        /// <summary>
        /// 3D图片  内壁  贴图后的点云文件名
        /// </summary>
        /// <returns></returns>
        public static string FilePath3D内壁_贴图()
        {
            string NowFolder = Path.Combine(DirPath3D内壁(), "inner_texture.ply");
            return NowFolder;
        }
        /// <summary>
        /// 3D图片  内壁  灰度图
        /// </summary>
        /// <returns></returns>
        public static string FilePath3D内壁_intensity(int index)
        {
            string NowFolder = Path.Combine(DirPath3D内壁(), $"{index}_intensity.png");
            return NowFolder;
        }

        /// <summary>
        /// 3D图片  内壁 缺陷图
        /// </summary>
        /// <returns></returns>
        public static string FilePath3D内壁_Defect(int index)
        {
            string NowFolder = Path.Combine(DirPath3D内壁(), $"{index}_Defect.png");
            return NowFolder;
        }

        /// <summary>
        /// 绝热层 壁厚曲线 txt 文件
        /// </summary>
        /// <returns></returns>
        public static string FilePath3D内壁_thickness(int index)
        {
            string NowFolder = Path.Combine(DirPath3D内壁(), $"内壁{index}.txt");
            return NowFolder;
        }
        /// <summary>
        /// 贴图所用点点云
        /// </summary>
        /// <returns></returns>
        public static string FilePath3D内壁_拼接()
        {
            string NowFolder = Path.Combine(DirPath3D内壁(), "merge_cloud.ply");
            return NowFolder;
        }
        /// <summary>
        /// 3D图片  内壁 显示凹凸结果的文件名，凹陷为蓝色，凸起为红色(.ply)
        /// </summary>
        /// <returns></returns>
        public static string FilePath3D内壁_凹凸结果()
        {
            string NowFolder = Path.Combine(DirPath3D内壁(), "inner_defect.ply");
            return NowFolder;
        }
        /// <summary>
        /// 3D图片 外壁
        /// </summary>
        /// <returns></returns>
        public static string FilePath3D外壁()
        {
            string NowFolder = Path.Combine(DirPathOf3D(), "outerwall");
            HKING.FileHelp.CreateFolder(NowFolder);
            return NowFolder;
        }


        /// <summary>
        /// 3D图片  内壁 显示凹凸结果的文件名，凹陷为蓝色，凸起为红色(.ply)
        /// </summary>
        /// <returns></returns>
        public static string FilePath3D外壁_贴图()
        {
            string NowFolder = Path.Combine(FilePath3D外壁(), "outer_texture.ply");
            return NowFolder;
        }

        /// <summary>
        /// P108300绝热层厚度检测记录 路径
        /// </summary>
        /// <returns></returns>
        public static string FileThicknessExcelPath()
        {
            string NowFolder = Path.Combine(DirPathBase(), "Excel", "P108300绝热层厚度检测记录.xlsx");
            return NowFolder;
        }
        /// <summary>
        /// 绝热工艺过程检验记录 路径
        /// </summary>
        /// <returns></returns>
        public static string FileTechnologyExcelPath()
        {
            string NowFolder = Path.Combine(DirPathBase(), "Excel", "绝热工艺过程检验记录.xlsx");
            return NowFolder;
        }
        public static string ExcelCopy()
        {
            if (!File.Exists(FileThicknessExcelPath()))
            {
                File.Copy(Global.P108300, FileThicknessExcelPath());
            }
            return FileThicknessExcelPath();
        }
        public static string ExcelFolderCopy()
        {
            if (!File.Exists(FileTechnologyExcelPath()))
            {
                File.Copy(Global.P108300, FileTechnologyExcelPath());
            }
            return FileTechnologyExcelPath();
        }
        /// <summary>
        /// 拷贝文件夹
        /// </summary>
        /// <param name="sourceDirectory"></param>
        /// <param name="targetDirectory"></param>
        public static void CopyDirectory(string sourceDirectory, string targetDirectory)
        {
            DirectoryInfo source = new DirectoryInfo(sourceDirectory);
            DirectoryInfo target = new DirectoryInfo(targetDirectory);

            if (!target.Exists)
            {
                target.Create();
            }

            foreach (FileInfo fileInfo in source.GetFiles())
            {
                string targetFilePath = Path.Combine(target.FullName, fileInfo.Name);
                fileInfo.CopyTo(targetFilePath, true);
            }

            foreach (DirectoryInfo subDirectory in source.GetDirectories())
            {
                string targetSubDirectoryPath = Path.Combine(target.FullName, subDirectory.Name);
                CopyDirectory(subDirectory.FullName, targetSubDirectoryPath);
            }
        }
        /// <summary>
        /// 复检的 类型 和次数
        /// </summary>
        public static string UltraIndex = string.Empty;
        /// <summary>
        /// 拷贝文件
        /// </summary>
        /// <param name="sourceDirectory"></param>
        /// <param name="targetDirectory"></param>
        public static void CopyFile(string sourceDirectory, string targetDirectory)
        {
            DirectoryInfo source = new DirectoryInfo(sourceDirectory);
            DirectoryInfo target = new DirectoryInfo(targetDirectory);

            if (!target.Exists)
            {
                target.Create();
            }
            //string targetFilePath;
            foreach (FileInfo fileInfo in source.GetFiles())
            {
                string targetFilePath = Path.Combine(target.FullName, $"{UltraIndex}{fileInfo.Name}");
                //if (fileInfo.Extension.Equals(".bmp"))
                //{
                //    targetFilePath = Path.Combine(target.FullName, $"{UltraIndex}_Cscan.bmp");
                //}
                //else if (fileInfo.Extension.Equals(".tiff"))
                //{
                //    targetFilePath = Path.Combine(target.FullName, $"{UltraIndex}_Cscan.tiff");
                //}
                //else
                //{
                //    targetFilePath = Path.Combine(target.FullName, $"{UltraIndex}_deflist.csv");
                //}

                fileInfo.CopyTo(targetFilePath, true);
                fileInfo.Delete();
            }
            //foreach (FileInfo fileInfo in source.GetFiles())
            //{
            //    string targetFilePath = Path.Combine(target.FullName,$"{UltraIndex}_{fileInfo.Name}");
            //    fileInfo.CopyTo(targetFilePath, true);
            //}
        }
        public static string UltraPath()
        {
            string NowFolder = Path.Combine(DirPathBase(), "Ultra");
            HKING.FileHelp.CreateFolder(NowFolder);
            return NowFolder;
        }
        public static string UltraImgPath()
        {
            string NowFolder = Path.Combine(UltraPath(), $"{ UltraIndex}_Cscan.bmp");

            return NowFolder;
        }

        public static string UltraDeflistCsvPath()
        {
            string NowFolder = Path.Combine(UltraPath(), $"{ UltraIndex}_deflist.csv");

            return NowFolder;
        }
        //public static string UltraCsv_CPath()
        //{
        //    string NowFolder = Path.Combine(UltraPath(), "C.csv");

        //    return NowFolder;
        //}
        public static string UltraCsv_APath()
        {
            //string NowFolder = Path.Combine(UltraPath(), $"{ UltraIndex}_mCoor.csv");
            string NowFolder = Path.Combine(UltraPath(), $"{ UltraIndex}_mData.csv");
            return NowFolder;
        }
    }

}
