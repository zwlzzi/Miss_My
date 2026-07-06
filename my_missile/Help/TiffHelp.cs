using System;
using System.Collections.Generic;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;
using static Missile.Global;

namespace Missile.Help
{
    public class Camera3DHelp
    {

        /// <summary>
        /// 读取配置文件，每次内壁、外壁前调用一次。
        /// </summary>
        /// <param name="config_file_name"></param>
        /// <returns></returns>
        [DllImport(@".\Vision\missile_3d_inspection.dll", EntryPoint = "Init", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool Init(string config_file_name);

        /// <summary>
        /// 释放空间函数，每次内壁、外壁检测完成后调用一次。
        /// </summary>
        /// <returns></returns>
        [DllImport(@".\Vision\missile_3d_inspection.dll", EntryPoint = "Free", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool Free();
       
        /// <summary>
        /// 内壁拼接
        /// </summary>
        /// <param name="path_inner"></param>
        /// <param name="diameter"></param>
        /// <param name="len_inner"></param>
        /// <param name="depth"></param>
        /// <param name="thickness"></param>
        /// <param name="diameter_layers"></param>
        /// <param name="nlayer"></param>
        /// <returns></returns>
        [DllImport(@".\Vision\missile_3d_inspection.dll", EntryPoint = "MergeTheInnerOfMissile", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool MergeTheInnerOfMissile(string path_inner, out float diameter, out float len_inner,
            ref IntPtr depth, ref IntPtr thickness, ref IntPtr diameter_layers,
                                                   out int nlayer);


        /// <summary>
        /// 将2D 图像贴附到点云
        /// </summary>
        /// <param name="missile_img_name">拼接后的2D内壁图像名</param>
        /// <param name="texture_cloud_name">贴图后的点云文件名</param>
        /// <returns></returns>
        [DllImport(@".\Vision\missile_3d_inspection.dll", EntryPoint = "MergeImage2Missile", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool MergeImage2Missile(string missile_img_name, string texture_cloud_name);


        /// <summary>
        ///  // 保存缺陷点云，需在检测完所有缺陷及拼接后再保存点云
        /// </summary>
        /// <param name="defect_cloud_name">缺陷点云</param>
        /// <returns></returns>
        [DllImport(@".\Vision\missile_3d_inspection.dll", EntryPoint = "SaveDefectCloud", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern void SaveDefectCloud(string defect_cloud_name);

        /// <summary>
        /// 计算圆筒壁厚
        /// </summary>
        /// <param name="innerImg">内壁图路径</param>
        /// <param name="outerImg">外壁图路径</param>
        /// <param name="size">每隔多少毫米计算一次壁厚</param>
        /// <param name="offset">壁厚补偿值</param>
        /// <param name="thickness">输出的壁厚数组</param>
        /// <param name="pos">输出的壁厚位置数组</param>
        /// <param name="num">壁厚数组长度</param>
        [DllImport(@".\Vision\missile_3d_inspection.dll", EntryPoint = "CalcThicknessOfCylinder", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool CalcThicknessOfCylinder(string innerImg, string outerImg, float size, float offset, ref IntPtr thickness, 
            ref IntPtr pos, out int num,out float m40, out float m48,out float m60,
            out float m300,out float m700, out float m200, out float m500,out float m800);

        /// <summary>
        /// 计算绝热层尾部尺寸大小           XHQ
        /// </summary>
        /// <param name="innerImgPath">内壁图像所在路径</param>
        /// <param name="diameter">绝热层尾部直径</param>
        /// <param name="len">台阶面距离尾部端口距离/param>
        /// <returns></returns>
        [DllImport(@".\Vision\missile_3d_inspection.dll", EntryPoint = "CalcSizeOfTailInsulation", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool CalcSizeOfTailInsulation(string innerImg, out float diameter, out float len);

        /// <summary>
        /// 计算绝热层厚度                 XHQ
        /// </summary>
        /// <param name="name_img">深度图像名  (*.tiff)</param>
        /// <param name="name_img_grey">灰度图像名  (*_intensity.png)</param>
        /// <param name="Name_txt">数据输出到txt  (*_intensity.png)</param>
        /// <param name="size">用于计算绝热层厚度的圆筒长度大小，如1,5,10,..., 单位：毫米</param>
        /// <param name="min_thickness">绝热层厚度最小值</param>
        /// <param name="max_thickness">绝热层厚度最小值</param>
        /// <param name="offset">绝热层厚度补偿值，默认值：0</param>
        /// <param name="thickness">绝热层厚度（一个数组，数组大小为：num）</param>
        /// <param name="pos">绝热层位置（一个数组，数组大小为：num）</param>
        /// <param name="num">厚度值个数</param>
        /// <returns></returns>
        [DllImport(@".\Vision\missile_3d_inspection.dll", EntryPoint = "CalcThicknessOfInsulation", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool CalcThicknessOfInsulation(string name_img, string name_img_grey,string Name_txt, float size, float min_thickness, float max_thickness, float offset, ref int num);


        /// <summary>
        /// 计算缺陷位置坐标
        /// </summary>
        /// <param name="img_name">深度图</param>
        /// <param name="Img_name_Grey">灰度图</param>
        /// <param name="Img_Index">图片索引</param>
        /// <param name="txtpath">图片路径</param>
        /// <param name="name_img_defect">缺陷图保存路径</param>
        /// <returns></returns>
        [DllImport(@".\Vision\missile_3d_inspection.dll", EntryPoint = "DetectDefect", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool DetectDefect(string img_name,string Img_name_Grey, int Img_Index, string txtpath, string name_img_defect);



        /*****************************************************************************
           说明：  导弹外壁点云拼接
           输入：  path：                深度图像路径，图像名分别为：1.tiff, 2.tiff, ..., 10.tiff
           config_file_name：    配置文件名  (*.ini)
           outer_cloud_name：    拼接后的点云文件名 (*.ply)
          输出:   radius：              导弹外壁半径
         返回：  成功返回 TRUE，否则返回 FALSE(如图像不存在或拍摄不全）
         *****************************************************************************/
        /// <summary>
        /// 导弹外壁点云拼接
        /// 3.导弹外壁只需要拼接，输入为10张（图像个数可变）深度图，输出为：拼接后的ply文件，输出结果保存在文件夹 ./data/result 中。
        /// </summary>
        /// <param name="path_outer">深度图像路径 图像名为  1.tiff、2.tiff、3.tiff----10.tiff</param>
        /// <param name="outer_cloud_name">拼接后的点云文件名（PLY 格式）</param>
        /// <param name="radius_outer">外壁直径</param>
        /// <returns></returns>
        [DllImport(@".\Vision\missile_3d_inspection.dll", EntryPoint = "RegisterTheOuterOfMissile", CharSet = CharSet.Ansi, CallingConvention = CallingConvention.Cdecl)]
        public static extern bool RegisterTheOuterOFMissile(string path_outer, 
                                                    string outer_cloud_name, out float radius_outer);

    }
}
