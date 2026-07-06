using Cam3DlistResult;
using HalconDotNet;
using HKING.Logs.Manager;
using Missile.Halcon;
using Missile.Help;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Missile.Forms
{
    public partial class AppearanceReport : UserControl
    {
        public AppearanceReport()
        {
            InitializeComponent();
          
        }

        public EventHandler CoordHander;
        public CameraDefectCoordinates coordinates;
        public Defect2Dinfo coord;
        public bool Is2DImg = false;
        public bool IsBool = false;
        /// <summary>
        /// 2D 3D 缺陷坐标选择  false 是3D
        /// </summary>
        public bool b_isrecheck = false;
        public void LoadAppearance()
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(LoadAppearance));
            }
            else
            {

                lab_Index.Text = $"{coordinates.CurrentImgNum}/{coordinates.Index}";
                lab_X.Text = coordinates.PlcX.ToString();
                lab_Y.Text = coordinates.PlcY.ToString();
                lab_Defect_result.Text = coordinates.defectTypes.ToString();
                if (coordinates.img != null)
                {
                    ImageFitWindow(coordinates.img, hWindowControl2.HalconWindow, true);
                }
            }
        }

        public void ControlsAddWall2DImage(Defect2Dinfo coordinates)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<Defect2Dinfo>(ControlsAddWall2DImage), coordinates);
            }
            else
            {
                try
                {
                    Is2DImg = true;
                    lab_Index.Text = $"{coordinates.CurrentImgNum}";
                    string Dir2D = Path.Combine(FileHelper.FileTimePath2DOriginal(), $"L{(coordinates.numY).ToString().PadLeft(2, '0')}");
                    string PicPath = Path.Combine(Dir2D, $"{(coordinates.numX).ToString().PadLeft(2, '0')}.bmp");
                    System.IO.FileInfo fileinfo = new FileInfo(PicPath);
                    if (fileinfo.Exists)
                    {
                        HOperatorSet.ReadImage(out HObject _image, PicPath);
                        HalconHelp.ImageFitWindow(_image, hctl_defect_img_show.HalconWindow, true);
                        float defRow = coordinates.fRow;
                        float defCol = coordinates.fCol;
                        float defHeight = coordinates.fheight;
                        float defWidth = coordinates.fwidth;
                        hctl_defect_img_show.HalconWindow.SetColor("red");
                        hctl_defect_img_show.HalconWindow.SetDraw("margin");
                        hctl_defect_img_show.HalconWindow.SetLineWidth(3);
                        HObject ho_Rectangle = new HObject();
                        ho_Rectangle.Dispose();
                        HOperatorSet.GenRectangle1(out ho_Rectangle, defRow - defHeight / 2 - 3, defCol - defWidth / 2 - 3, defRow + defHeight / 2 + 3, defCol + defWidth / 2 + 3);
                        hctl_defect_img_show.HalconWindow.DispObj(ho_Rectangle);

                        ////合并图窗口
                        float defRow1 = coordinates.fRowDrAll;
                        float defCol1 = coordinates.fColDrAll;
                        float defHeight1 = coordinates.fwidth_Zoom;
                        float defWidth1 = coordinates.fheight_Zoom;
                        hctl_defect_img_show.HalconWindow.SetColor("red");
                        hctl_defect_img_show.HalconWindow.SetDraw("margin");
                        hctl_defect_img_show.HalconWindow.SetLineWidth(3);
                        HObject ho_Rectangle1 = new HObject();
                        ho_Rectangle1.Dispose();
                        HOperatorSet.GenRectangle1(out ho_Rectangle1, defRow1 - defHeight1 / 2 - 3, defCol1 - defWidth1 / 2 - 3, defRow1 + defHeight1 / 2 + 3, defCol1 + defWidth1 / 2 + 3);
                        hctl_defect_img_show.HalconWindow.DispObj(ho_Rectangle1);
                    }
                }
                catch (Exception ex)
                {
                    LogManager.Error.WriteLog($"内壁2D坐标加载失败,错误内容：{ex.Message}");
                }
            }
        }


        public void ControlsAddWall2D(Defect2Dinfo coordinates)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<Defect2Dinfo>(ControlsAddWall2D), coordinates);
            }
            else
            {
                try
                {
                    lab_Index.Text = $"{coordinates.CurrentImgNum}";
                    coord = coordinates;
                    lab_X.Text = $"{ lab_X.Text}/{coordinates.fRow}";
                    lab_Y.Text = $"{ lab_Y.Text}/{coordinates.fCol}";

                    string Dir2D = Path.Combine(FileHelper.FileTimePath2DOriginal(), $"L{(coordinates.numY).ToString().PadLeft(2, '0')}");
                    string PicPath = Path.Combine(Dir2D, $"{(coordinates.numX).ToString().PadLeft(2, '0')}.bmp");
                    System.IO.FileInfo fileinfo = new FileInfo(PicPath);
                    if (fileinfo.Exists)
                    {
                        HOperatorSet.ReadImage(out HObject _image, PicPath);
                        HalconHelp.ImageFitWindow(_image, hctl_defect_img_show.HalconWindow, true);
                        float defRow = coordinates.fRow;
                        float defCol = coordinates.fCol;
                        float defHeight = coordinates.fheight;
                        float defWidth = coordinates.fwidth;
                        hctl_defect_img_show.HalconWindow.SetColor("red");
                        hctl_defect_img_show.HalconWindow.SetDraw("margin");
                        hctl_defect_img_show.HalconWindow.SetLineWidth(3);
                        HObject ho_Rectangle = new HObject();
                        ho_Rectangle.Dispose();
                        HOperatorSet.GenRectangle1(out ho_Rectangle, defRow - defHeight / 2 - 3, defCol - defWidth / 2 - 3, defRow + defHeight / 2 + 3, defCol + defWidth / 2 + 3);
                        hctl_defect_img_show.HalconWindow.DispObj(ho_Rectangle);

                        ////合并图窗口
                        float defRow1 = coordinates.fRowDrAll;
                        float defCol1 = coordinates.fColDrAll;
                        float defHeight1 = coordinates.fwidth_Zoom;
                        float defWidth1 = coordinates.fheight_Zoom;
                        hctl_defect_img_show.HalconWindow.SetColor("red");
                        hctl_defect_img_show.HalconWindow.SetDraw("margin");
                        hctl_defect_img_show.HalconWindow.SetLineWidth(3);
                        HObject ho_Rectangle1 = new HObject();
                        ho_Rectangle1.Dispose();
                        HOperatorSet.GenRectangle1(out ho_Rectangle1, defRow1 - defHeight1 / 2 - 3, defCol1 - defWidth1 / 2 - 3, defRow1 + defHeight1 / 2 + 3, defCol1 + defWidth1 / 2 + 3);
                        hctl_defect_img_show.HalconWindow.DispObj(ho_Rectangle1);
                    }
                }
                catch (Exception ex)
                {
                    LogManager.Error.WriteLog($"内壁2D坐标加载失败,错误内容：{ex.Message}");
                }
            }
        }

        public void ControlsAddOutWall2D(Defect2Dinfo coordinates)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<Defect2Dinfo>(ControlsAddOutWall2D), coordinates);
            }
            else
            {
                try
                {
                    coord = coordinates;
                    lab_X.Text = coordinates.Xmm.ToString();
                    lab_Y.Text = coordinates.Ymm.ToString();

                    string Dir2D = Path.Combine(FileHelper.FileTimePath2DOutWall(), $"L{(coordinates.numY).ToString().PadLeft(2, '0')}");
                    string PicPath = Path.Combine(Dir2D, $"{(coordinates.numX + 1).ToString().PadLeft(2, '0')}.bmp");
                    System.IO.FileInfo fileinfo = new FileInfo(PicPath);
                    if (fileinfo.Exists)
                    {
                        HOperatorSet.ReadImage(out HObject _image, PicPath);
                        HalconHelp.ImageFitWindow(_image, hctl_defect_img_show.HalconWindow, true);
                        /* float defRow = coordinates.fRow;
                         float defCol = coordinates.fCol;
                         float defHeight = coordinates.fheight;
                         float defWidth = coordinates.fwidth;
                         hctl_defect_img_show.HalconWindow.SetColor("red");
                         hctl_defect_img_show.HalconWindow.SetDraw("margin");
                         hctl_defect_img_show.HalconWindow.SetLineWidth(3);
                         HObject ho_Rectangle = new HObject();
                         ho_Rectangle.Dispose();
                         HOperatorSet.GenRectangle1(out ho_Rectangle, defRow - defHeight / 2 - 3, defCol - defWidth / 2 - 3, defRow + defHeight / 2 + 3, defCol + defWidth / 2 + 3);
                         hctl_defect_img_show.HalconWindow.DispObj(ho_Rectangle);

                         ////合并图窗口
                         float defRow1 = coordinates.fRowDrAll;
                         float defCol1 = coordinates.fColDrAll;
                         float defHeight1 = coordinates.fwidth_Zoom;
                         float defWidth1 = coordinates.fheight_Zoom;
                         hctl_defect_img_show.HalconWindow.SetColor("red");
                         hctl_defect_img_show.HalconWindow.SetDraw("margin");
                         hctl_defect_img_show.HalconWindow.SetLineWidth(3);
                         HObject ho_Rectangle1 = new HObject();
                         ho_Rectangle1.Dispose();
                         HOperatorSet.GenRectangle1(out ho_Rectangle1, defRow1 - defHeight1 / 2 - 3, defCol1 - defWidth1 / 2 - 3, defRow1 + defHeight1 / 2 + 3, defCol1 + defWidth1 / 2 + 3);
                         hctl_defect_img_show.HalconWindow.DispObj(ho_Rectangle1);*/
                    }
                }
                catch (Exception ex)
                {

                    LogManager.Error.WriteLog($"外壁2D坐标加载失败,错误内容：{ex.Message}");
                }

            }
        }
        /// <summary>
        /// 显示图片到界面控件
        /// </summary>
        /// <param name="Image"></param>
        /// <param name="hWindowHandle"></param>
        /// <param name="bShowImage"></param>
        private void ImageFitWindow(HObject Image, HTuple hWindowHandle, bool bShowImage = true)
        {
            try
            {
                if (!ObjectValided(Image))
                {
                    //MessageBox.Show("图像无效");
                    return;
                }
                //显示全图
                HTuple Width, Height;
                HOperatorSet.GetImageSize(Image, out Width, out Height);
                HOperatorSet.SetPart(hWindowHandle, 0, 0, Height - 1, Width - 1);
                if (bShowImage)
                    HOperatorSet.DispObj(Image, hWindowHandle);
            }
            catch (Exception)
            {

            }
        }

        public bool ObjectValided(HObject Obj)
        {

            if (Obj == null || !Obj.IsInitialized())
            {
                return false;
            }
            if (Obj.CountObj() < 1)
            {
                return false;
            }
            return true;
        }

        private void AppearanceReport_Load(object sender, EventArgs e)
        {

        }

        private void btn_Recheck_Click(object sender, EventArgs e)
        {

            var dat = MessageBox.Show("是否选择此3D复检，选择“否”将进行2D复检", "提示！请选择复检类型", MessageBoxButtons.YesNoCancel);
            if (dat == DialogResult.Cancel)
            {
                return;
            }
            else if (dat == DialogResult.Yes)
            {
                b_isrecheck = false;
                //3D
                CoordHander(this, null);
            }
            else
            {
                if (coord == null)
                {
                    MessageBox.Show("无2D缺陷坐标");
                    return;
                }
                b_isrecheck = true;
                CoordHander(this, null);
            }
        }


        /// <summary>
        /// 读取并显示曲线
        /// </summary>
        /// <param name="CSVPath"></param>
        public void ThreadReadExample(string imgpath, string CSVPath)
        {
        }
    }
}
