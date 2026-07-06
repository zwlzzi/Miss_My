using HalconDotNet;
using Missile.Forms;
using MvCamCtrl.NET;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Missile
{
    public class Global
    {
        public static string IniPath = Path.Combine(Application.StartupPath, "Configs", "config.ini");

        public static string UltraIniPath = Path.Combine(Application.StartupPath, "Configs", "Ultraconfig.ini");
        public static string FormIniPath = Path.Combine(Application.StartupPath, "Configs", "Formconfig.ini");


        public static string PythonIniPath = @"C:\configs.ini";


        public static string ParamsIni = Path.Combine(Application.StartupPath, "Configs", "params.ini");

        public static string P108300 = Path.Combine(Application.StartupPath, "Excel", "P108300绝热层厚度检测记录.xlsx");
        public static string ExcelPath = Path.Combine(Application.StartupPath, "Excel");
        public static string PythonApp = "python";
        /// <summary>
        /// 控制线程运行
        /// </summary>
        public static bool IsWorking = true;

        /// <summary>
        /// 线程循环间隔(毫秒)
        /// </summary>
        public const int ThreadPause = 100;


        public const string RedisDB = "PlcStatus";
        public struct SetValue
        {
            public double min;
            public double max;
            public string title;
        }
        /// <summary>
        /// redis 设备状态
        /// </summary>
        public const string plcStatus = "PlcStatus";
        /// <summary>
        /// redis 2D Key 
        /// </summary>
        public const string Redis_CamResult2D = "2D检测坐标";
        /// <summary>
        /// redis 3D Key 
        /// </summary>
        public const string Redis_CamResult3D = "3D检测坐标";
        /// <summary>
        /// redis 2D Key 
        /// </summary>
        public const string CamResulttUltraPth = "ResulttUltraPath";
        public static int Idx = 0;
        /// <summary>
        /// 内壁单张图片路径集合
        /// </summary>
        public static List<string> ImgWallIndex = new List<string>();
        /// <summary>
        /// 内壁 y拼接路径集合
        /// </summary>
        public static List<string> ImgWallAllYIndex = new List<string>();
        /// <summary>
        /// 外壁单张图片路径集合
        /// </summary>
        public static List<string> ImgOutWallIndex = new List<string>();
        /// <summary>
        /// 外壁 y拼接路径集合
        /// </summary>
        public static List<string> ImgOutAllYIndex = new List<string>();

        public static List<string> Img内壁3DIndex = new List<string>();

        public static List<string> Img外壁3DIndex = new List<string>();

        public static List<AppearanceReport> ListCustomControl = new List<AppearanceReport>();

        public const string tileX = "tileX.jpg";
        #region 生成GUID
        /// <summary>
        /// 生成GUID，用作临时产品码
        /// 扫码后，替换成扫描的码
        /// </summary>
        /// <returns>99.99999999999%不会重复的字符串</returns>
        public static string GetGuid()
        {
            return Guid.NewGuid().ToString();
        }
        #endregion
        /// <summary>
        /// 伺服、 气缸状态
        /// </summary>
        public struct EquipmentStatus
        {

            public int R1;          //相机Y轴状态
            public int R2;          //前端C轴状态
            public int R3;          //末端C轴状态
            public int R4;          //检测Y轴状态
            public int R5;          //前端Z轴状态
            public int R6;          //末端Z轴状态
            public int R7;          //末端X轴状态
            public int R8;          //上料X轴状态
            public int R9;          //ESTUN平移状态
            public int R10;         //上下料原位磁开状态
            public int R11;         //上下料动位磁开状态
            public int R12;         //末端压料原位磁开状态
            public int R13;         //末端压料动位磁开状态
            public int R14;         //前端压料原位磁开状态
            public int R15;         //前端压料动位磁开状态
            public int R16;         //前端挡块原位状态
            public int R17;         //前端挡块动位状态
            public int R18;         //上料右支撑原位磁开状态
            public int R19;         //上料右支撑动位磁开状态
            public int R20;         //上料左支撑原位磁开状态
         
        }

        public struct jsonresult
        {
            public string title { get; set; }
            public string max { get; set; }
            public string min { get; set; }
            public string val { get; set; }
            public string result { get; set; }
        }

        public struct Range1
        {
            /// <summary>
            /// 内壁直径
            /// </summary>
            public float R1 { get; set; }
            /// <summary>
            /// 内壁长度
            /// </summary>
            public float R2 { get; set; }
            /// <summary>
            /// 筒体外径
            /// </summary>
            public float R3 { get; set; }
            /// <summary>
            /// 壳体厚度 （外径-内径）/2
            /// </summary>
            public float R4 { get; set; }

            /// <summary>
            /// 绝缘层深度
            /// </summary>
            public float R5 { get; set; }
            /// <summary>
            /// 绝缘层厚度
            /// </summary>
            public float R6 { get; set; }
            /// <summary>
            /// 绝缘层直径
            /// </summary>
            public float R7 { get; set; }

            /// <summary>
            /// 绝热层尺寸
            /// </summary>
            public float R8 { get; set; }
            /// <summary>
            /// 台阶面距离尾部端口距离
            /// </summary>
            public float R9 { get; set; }
            public float R10 { get; set; }
            public float R11 { get; set; }
            public float R12 { get; set; }
            public float R13 { get; set; }
            public float R14 { get; set; }
            public float R15 { get; set; }
            public float R16 { get; set; }
            public float R17 { get; set; }
            public float R18 { get; set; }
            public float R19 { get; set; }
            public float R20 { get; set; }
        }


        public class DavResult
        {
            /// <summary>
            /// 最小值
            /// </summary>
            public double min { get; set; }
            /// <summary>
            /// 最大值
            /// </summary>
            public double max { get; set; }
            /// <summary>
            /// 实际值
            /// </summary>
            public double value { get; set; }
            /// <summary>
            /// 测量结果
            /// </summary>
            public string detect { get; set; }
            /// <summary>
            /// 检测项描述
            /// </summary>
            public string title { get; set; }
        }
       
        /// <summary>
        /// 3D视觉缺陷坐标
        /// </summary>
        [StructLayout(LayoutKind.Sequential)]
        public class DefectPos
        {
            public int Index { get; set; }
            public float y { get; set; }
            public float x { get; set; }
            public float wid { get; set; }
            public float hgt { get; set; }
            public float area { get; set; }
        }
    }

    public class Range
    {
        public const string Check2D = "2D内壁视觉拼接";

        public const string CheckOut2D = "2D外壁视觉拼接";
        public const string Check3D = "外壁3D点云";

        public const string texture_Cloud = "内壁贴图后的点云";


        public const string Defect_Cloud = "内壁凹凸点云";

        public const string UltrasonicInstrument = "超声波仪器";


        public const string HslChartPng = "曲线图";




    }

    public struct SaveImgQueueObj
    {
        public int Total { get; set; }
        public string FilePath { get; set; }
        public int Index_X { get; set; }
        public int Index_Y { get; set; }
        public MyCamera.MV_SAVE_IMG_TO_FILE_PARAM Img { get; set; }
    }

    public struct DetailTableParam
    {
        public string Key;
        public string Value;
    }

    /// <summary>
    /// 报告参数
    /// </summary>
    public class ReportArgs : EventArgs
    {
        public string code;
        public string report_type;
        public DataGridView dgv;
    }
    public class ReportParaqms
    {
        public JArray details;
    }
}
