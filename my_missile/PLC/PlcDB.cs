using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace Missile
{
    public class PlcDB
    {
        public const string 伺服名称 = "伺服";
        public const string 气缸名称 = "气缸";
        public const string 配方 = "D1507";

        public const string D200_伺服状态 = "D200";

        public const string D0_筒体旋转状态 = "D0";

        public const string D923_设备启动 = "D923";

        public const string 内壁_拍照完成信号 = "D10";

        public const string 拍照完成信号 = "D1500";
        public const string _3D触发信号 = "D12";
        public const string _3D触发完成信号 = "D13";

        public const string 内壁_请求拍照信号 = "D1501";

        public const string 内壁_请求拍照信号完成 = "D1503";

        public const string 外壁_请求拍照信号 = "D1502";

        public const string 外壁_请求拍照信号完成 = "D1504";


        public const string 拍照结束信号 = "M490";

        public const string 内壁私服位置 = "D704";

        public const string PLC请求复检坐标2D = "D950";

        public const string 视觉需要复检的次数2D = "D951";

        public const string 图片2D缺陷平移 = "D953";

        public const string 图片2D缺陷旋转次数 = "D952";

        public const string 复检数据3D2D选择 = "D960"; //  1 3D  ,2,2D

        public const string 超声波状态信号 = "D961";

        public const string 图片3D缺陷Y = "D962";
        public const string 图片3D缺陷X = "D963";

        public const string wave超声波复检信号 = "D950";
        public const string wave超声波复检X坐标 = "D954";
        public const string wave超声波复检Y坐标 = "D956";


        public const string wave超声波移动到位 = "D991";
        public const string wave超声波复检完成 = "D990";

        /* 上位机指定超声波复检X方向长度 D5008
        上位机指定超声波复检Y方向弧长 D5006*/

        /// <summary>
        ///复检A扫 D5010 = 1
        ///复检C扫 D5010 = 2
        /// </summary>
        public const string 复检扫描 = "D5010";
        /// <summary>
        /// 上位机指定超声波复检X方向长度
        /// </summary>
        public const string 超声波复检X方向长度 = "D5008";
        /// <summary>
        /// 上位机指定超声波复检Y方向弧长
        /// </summary>
        public const string 超声波复检Y方向弧长 = "D5006";

        public const string 数字码是否成功 = "D5012";

        public const string 超声波数据采集完成 = "D1506";
    }

}
