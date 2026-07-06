using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
/// <summary>
/// 3D检测帮助类
/// </summary>
namespace Missile.Help
{
    /// <summary>
    /// 内壁3D检测结果参数
    /// </summary>
    public class InnerDetectArgs : EventArgs
    {
        /// <summary>
        /// 图像序号
        /// </summary>
        public int CurrentImgNum;
        /// <summary>
        /// 缺陷描述文件路径
        /// </summary>
        public string txtFilePath;

        /// <summary>
        /// 缺陷图路径
        /// </summary>
        public string defectImgPath;
    }

    /// <summary>
    /// 壁厚测量结果struct
    /// </summary>
    public struct ThicknessStruct
    {

      public  string TxtPath;
        /// <summary>
        /// 图片序号
        /// </summary>
        public int seriesNo;

        /// <summary>
        /// 位置数组
        /// </summary>
        public float[] posArr;

        /// <summary>
        /// 壁厚数组
        /// </summary>
        public float[] thicknessArr;

        /// <summary>
        /// 位置|壁厚 数组有效长度
        /// </summary>
        public int len;
        public float m40;
        public float m48;
        public float m60;
        public float m300;
        public float m700;
        public float m200;
        public float m500;
        public float m800;
    }
}
