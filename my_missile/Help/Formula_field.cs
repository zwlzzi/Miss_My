using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Missile.Help
{
   public class Formula_field
    {
        public int 筒体旋转次数 { get; set; } = 12;
        public int 外壁拍照次数2D { get; set; } = 11;
        public int 内壁拍照次数2D { get; set; } = 8;
        public int 拍照次数3D外壁 { get; set; } = 12;
        public int 拍照次数3D内壁 { get; set; } = 12;
        public int 曲线最大值 { get; set; } = 9500;
        public int 曲线最小值 { get; set; } = -9500;
        public float 凹凸阈值 { get; set; } = 0.5f;
        public string Lmi外壁名称 { get; set; } = "M10";
        public string Lmi内壁名称 { get; set; } = "M10";

        public float 筒体标准长度 { get; set; } = 1618;
        public float 壁厚补偿值 { get; set; } = 1;
        public float 绝热层隔多少毫米计算一次壁厚 { get; set; } = 1.0f;
        public float 绝热层厚度最小值 { get; set; } = 1.0f;
        public float 绝热层厚度最大值 { get; set; } = 4.0f;
        public float 绝热层厚度补偿值 { get; set; } = 0.0f;
        public float 筒体内壁长度补偿补偿值 { get; set; } = 8f;
        public float 筒体外壁长度补偿补偿值 { get; set; } = 32f;
        public float 翼装起始坐标 { get; set; } = 1000f;
        public float 翼装终点坐标 { get; set; } = 1300f;


    }
}
