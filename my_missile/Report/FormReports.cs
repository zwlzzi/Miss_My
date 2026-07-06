using Cam3DlistResult;
using HalconDotNet;
using HalconDotNetDD2Ddetect;
using HKING.Logs.Manager;
using MeasureTools.Structure;
using Microsoft.VisualBasic;
using Missile.Halcon;
using Missile.Help;
using Missile.sql.SqlHelp;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static Missile.Global;
using Excel = Microsoft.Office.Interop.Excel;

namespace Missile.Forms
{
    public partial class FormReports : Form
    {
        #region 报告
        /// <summary>
        /// 壁厚信息列表
        /// </summary>
        public List<ThicknessStruct> m_ThicknessList = new List<ThicknessStruct>();
        public FormReports()
        {

            InitializeComponent();
            Screen[] screens = Screen.AllScreens;
            if (screens.Length > 1)
            {
                Location = screens[1].WorkingArea.Location;
                StartPosition = FormStartPosition.Manual;
                this.TopMost = true;
            }

            /* this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
             this.MaximizeBox = false;
             this.MinimizeBox = false;
             this.TopLevel = true;*/
           

        }

        private void FormReports_Load(object sender, EventArgs e)
        {
            Form1.OcrImgFashHander += showImg;
            //ToolBlock = new ToolBlock("工具组");
            //ToolBlock.Load();
           /* var js = Form1.mRedisClient.ReadKey("报告");
            if (js.Content!=null&&js.Content.Length>50)
            {
                var obj = JsonConvert.DeserializeObject<ControlCollection>(js.Content);
                foreach (var ctl in obj)
                {
                    var item = (AppearanceReport)ctl;
                    panelAll.Controls.Add(item);
                }
            }*/
           
        }

        public void LoadCharts()
        {
            //Task.Run(()=> { 
            foreach (var item in m_ThicknessList)
            {
                foreach (Control ctl in tableLayoutPanel1.Controls)
                {
                    if (ctl is Chart && int.Parse(ctl.Tag.ToString()) == item.seriesNo)
                    {
                        Chart chart = ctl as Chart;
                        ShowPoints(chart, item);

                        /* chart.Series[0].Name = $"象限{item.seriesNo}";
                         chart.Series[0].Points.Clear();

                         for (int i = 0; i < item.len; i++)
                         {
                             chart.Series[0].Points.AddXY(item.posArr[i], item.thicknessArr[i]);
                             Thread.Sleep(10);
                             Application.DoEvents();
                         }*/
                    }
                }
            }
            // });

        }

        private void ShowPoints(Chart chart, ThicknessStruct info)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<Chart, ThicknessStruct>(ShowPoints), chart, info);
            }
            else
            {
                chart.Series[0].Name = $"象限{info.seriesNo}";
                chart.Series[0].Points.Clear();

                for (int i = 0; i < info.len; i++)
                {
                    chart.Series[0].Points.AddXY(info.posArr[i], info.thicknessArr[i]);
                    Thread.Sleep(10);
                    Application.DoEvents();
                }
            }
        }

        public void LoadChart(ThicknessStruct info)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<ThicknessStruct>(LoadChart), info);
            }
            else
            {
                foreach (Control ctl in tableLayoutPanel1.Controls)
                {
                    if (ctl is Chart && int.Parse(ctl.Tag.ToString()) == info.seriesNo)
                    {
                        Chart chart = ctl as Chart;
                        ShowPoints(chart, info);

                        /*  chart.Series[0].Name = $"象限{info.seriesNo}";
                          chart.Series[0].Points.Clear();

                          for (int i = 0; i < info.len; i++)
                          {
                              chart.Series[0].Points.AddXY(info.posArr[i], info.thicknessArr[i]);
                              Thread.Sleep(10);
                              Application.DoEvents();
                          }*/
                    }
                }

            }

        }



        public void ShowReport(ThicknessStruct info)
        {
            int no = info.seriesNo * 10;
            cReportA1.ShowInfo((no + 1).ToString(), info.m200.ToString("0.000"));
            cReportA1.ShowInfo((no + 2).ToString(), info.m300.ToString("0.000"));
            cReportA1.ShowInfo((no + 3).ToString(), info.m500.ToString("0.000"));
            cReportA1.ShowInfo((no + 4).ToString(), info.m700.ToString("0.000"));
            cReportA1.ShowInfo((no + 5).ToString(), info.m800.ToString("0.000"));

        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ExStyle |= 0x02000000;//用双缓冲绘制窗口的所有子控件
                return cp;
            }
        }



        /// <summary>
        /// 打开坐标窗体，显示详细坐标内容
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void chart1_MouseDoubleClick(object sender, MouseEventArgs e)
        {
            /* if (e.Button != MouseButtons.Left)
             {
                 WindowState= FormWindowState.Minimized;

                 if (form == null || form.IsDisposed || form.Disposing)
                 {
                     form = new frmTopMost();
                     form.Top = Screen.PrimaryScreen.Bounds.Height - 120;
                     form.Left = Screen.PrimaryScreen.Bounds.Width - 80;
                     form.GetEvent += max;
                     form.Show();
                 }
                 else
                 {
                     form.BringToFront();
                 }
                 return;
             }*/
            int no = int.Parse(((Chart)sender).Tag.ToString());

            var exists = m_ThicknessList.Exists(p => p.seriesNo == no);
            if (!exists)
            {
                MessageBox.Show($"未找到内壁{no}的壁厚数据");
                return;
            }
            var info = m_ThicknessList.Find(p => p.seriesNo == no);
            FormThicknessPoints.Instance.ShowDialog();
            FormThicknessPoints.Instance.ShowPoints(info);
        }

        Excel.Application excel = new Excel.Application();

        public void SaveExcelData(string ExcelPath, ThicknessStruct info)
        {
            Excel.Workbook workbook = excel.Workbooks.Open(ExcelPath);
            Excel.Worksheet worksheet = workbook.ActiveSheet;
            if (info.seriesNo == 1 || info.seriesNo == 4 || info.seriesNo == 7 || info.seriesNo == 10)
            {
                worksheet.Cells[7, 3 + (info.seriesNo - 1) / 3] = info.m200;
                worksheet.Cells[8, 3 + (info.seriesNo - 1) / 3] = info.m300;
                worksheet.Cells[9, 3 + (info.seriesNo - 1) / 3] = info.m800;
            }
            worksheet.Cells[7, 8 + info.seriesNo - 1] = info.m500;
            worksheet.Cells[8, 8 + info.seriesNo - 1] = info.m700;
            // 保存Excel文件
            workbook.Save();
            // 关闭Excel对象
            workbook.Close();
        }
        #endregion

        #region 缺陷展示

        public string QRcode = string.Empty;
        /// <summary>
        /// 3D缺陷txt文件解析结果处理事件
        /// </summary>
        public EventHandler<CameraDefectCoordinates> Defect3DResultHandle;

        /// <summary>
        /// 内壁图片保存成功事件
        /// </summary>
        public EventHandler InnerImgSavedHandle;


        /// <summary>
        /// 内壁图片检测完成事件
        /// </summary>
        public EventHandler<InnerDetectArgs> InnerImgDetectedHandle;

        /// <summary>
        /// 内壁厚度计算完成事件
        /// </summary>
        public EventHandler<ThicknessStruct> CalcThicknessAfterHandle;

        HDevelopOCR hDevelop = new HDevelopOCR();

        FormHelp GetForm = new FormHelp();
        private Dictionary<string, jsonresult> _Standards = new Dictionary<string, jsonresult>();  //尺寸上下限

        public void formClear(string op, Dictionary<string, jsonresult> m_Standards)
        {
            Invoke(new Action(() =>
            {
                panelAll.BeginInvoke(new ThreadStart(() =>
                {
                    panelAll.Controls.Clear();
                }));
                GetForm.LoadDavInitRange(Dgv, m_Standards);
                labtype.Text = op;
                labtime.Text = DateTime.Now.ToString("F");
                _Standards = m_Standards;
            }));
        }
        /// <summary>
        /// 增加 3D 报告
        /// </summary>
        /// <param name="coordinates"></param>
        public void ControlsAdd3D(CameraDefectCoordinates coordinates)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<CameraDefectCoordinates>(ControlsAdd3D), coordinates);
            }
            else
            {
                var uc = new AppearanceReport();
                uc.coordinates = coordinates;
                uc.CoordHander += Recheck;
                uc.LoadAppearance();
                panelAll.Controls.Add(uc);
                //uc.Parent = panelAll;
                uc.Dock = DockStyle.Top;
                uc.BringToFront();
                uc.Show();
            }
        }
        /// <summary>
        /// 通过 3D 坐标  寻找 2D图像
        /// </summary>
        public void Show2dCamera(int y = 0)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<int>(Show2dCamera), y);
            }
            else
            {
                try
                {
                    if (panelAll.Controls.Count > 0)
                    {
                        foreach (Control ctl in panelAll.Controls)
                        {

                            var item = (AppearanceReport)ctl;
                            if (item.coordinates == null)
                            {
                                continue;
                            }
                            if (item.coordinates != null && item.coordinates.CurrentImgNum == y + 1)
                            {
                                string imgfile2D = FileHelper.SelectImageIndex(y, item.coordinates.x);
                                if (File.Exists(imgfile2D))
                                {
                                    var img = HalconHelp.ReadImage(imgfile2D);
                                    HalconHelp.ImageFitWindow(img, item.hctl_defect_img_show.HalconWindow, true);
                                }
                                else
                                {
                                    LogManager.Error.WriteLog($"3D报告 加载2D 图像显示失败,文件 {imgfile2D} 不存在");
                                }
                            }
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogManager.Error.WriteLog($"3D报告 加载2D 图像显示失败，错误内容{ex.Message}");
                }
                //}
            }
        }
        /// <summary>
        /// 复检
        /// </summary>
        public EventHandler<AppearanceReport> CoordHander;
        public bool Is2DImg = false;
        private void Recheck(object sender, EventArgs e)
        {
            AppearanceReport report = (AppearanceReport)sender;
            CoordHander(null, report);
        }


        /// <summary>
        /// 移除所有2D 图像
        /// </summary>
        /// <param name="coordinates"></param>
        public void ControlsRemoveWall2DImage()
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(ControlsRemoveWall2DImage));
            }
            else
            {
                try
                {
                    foreach (Control ctl in panelAll.Controls)
                    {
                        var item = (AppearanceReport)ctl;
                        if (item.Is2DImg)
                        {
                            panelAll.Controls.Remove(item);
                        }
                    }
                }
                catch (Exception ex)
                {
                    LogManager.Error.WriteLog($"内壁2D图像加载失败,错误内容：{ex.Message}");
                }
            }
        }
        /// <summary>
        ///   每行图片拼接后 得到视觉坐标 绘制缺陷红框
        /// </summary>
        /// <param name="Results2DX"></param>
        public void ControlsAddImg2D(List<Defect2Dinfo> Results2DX)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<List<Defect2Dinfo>>(ControlsAddImg2D), Results2DX);
            }
            else
            {
                foreach (Defect2Dinfo item in Results2DX)
                {
                    var uc = new AppearanceReport();
                    uc.ControlsAddWall2DImage(item);
                    panelAll.BeginInvoke(new ThreadStart(() =>
                    {
                        panelAll.Controls.Add(uc);
                    }));
                    uc.Dock = DockStyle.Top;
                    uc.BringToFront();
                    uc.Show();
                }
            }
        }
        /// <summary>
        /// 2D 最终报告
        /// </summary>
        /// <param name="Results2DX"></param>
        public void ControlsAdd2D(List<Defect2Dinfo> Results2DX)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<List<Defect2Dinfo>>(ControlsAdd2D), Results2DX);
            }
            else
            {
                ControlsRemoveWall2DImage();

                foreach (Defect2Dinfo item in Results2DX)
                {
                    var uc = new AppearanceReport();
                    uc.CoordHander += Recheck;
                    uc.ControlsAddWall2D(item);
                    panelAll.BeginInvoke(new ThreadStart(() =>
                    {
                        panelAll.Controls.Add(uc);
                    }));
                    uc.Dock = DockStyle.Top;
                    uc.BringToFront();
                    uc.Show();
                }
            }
        }

        /// <summary>
        /// 外壁 添加图片报告
        /// </summary>
        /// <param name="Results2DX"></param>
        public void ControlsAddOutWall2D(List<Defect2Dinfo> Results2DX)
        {
            foreach (Defect2Dinfo item in Results2DX)
            {
                var uc = new AppearanceReport();
                uc.ControlsAddOutWall2D(item);

                panelAll.BeginInvoke(new ThreadStart(() =>
                {
                    panelAll.Controls.Add(uc);
                }));
                uc.Dock = DockStyle.Top;
                uc.BringToFront();
                uc.Show();
            }
        }
        public void showData(Range1 range)
        {
            GetForm.ShowProcessResult(range, Dgv, _Standards);
        }
        //ToolBlock ToolBlock;
       
        /// <summary>
        /// 显示 OCR 图片
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="img"></param>
        private void showImg(object sender, HObject Bitimg)
        {
            byte[] buffer = Guid.NewGuid().ToByteArray();
            // var code = HalconHelp.DoAlgorithm(hWindowOutWall.HalconWindow, ToolBlock["Ocr"], Bitimg);   //halcon 引擎
            HalconHelp.ImageFitWindow(Bitimg, hWindowOutWall.HalconWindow, true);
            HTuple code=new HTuple();
            HObject outimg = new HObject();
            string str = string.Empty;
            try
            {
                hDevelop.M_Ocr(Bitimg, hWindowOutWall.HalconWindow, out  code, out outimg);
                string[] scode = code.SArr;
                for (int i = 0; i < scode.Length; i++)
                {
                    str += scode[i];
                }
                if (str.Substring(0, 1) != "P")
                {
                    str = "P100" + str;
                }
                labcode.Text = QRcode = FileHelper.qrCode = str;
                labcode.Text = str;
            }
            catch (Exception)
            {
                labcode.Text = QRcode= str = FileHelper.qrCode = $"P{Global.GetGuid().Substring(0,7)}";
            }
            /*//var code = hDevelop.action(Bitimg, hWindowOutWall.HalconWindow, out HObject outimg);
           
            //var inputCode = string.Empty;

            //if (str.Length != 11 || !str.StartsWith("P10HT"))
            //{
            //    str = Interaction.InputBox("请手动输入产品码","产品码识别错误","",1280,720);
            //    if (str.Length == 0 || str.Length != 11 || !str.StartsWith("P10HT"))
            //    {
            //        MessageBox.Show("输入有误，请重新输入");

            //    }
            //    else
            //    {
            //        MessageBox.Show("输入成功");
            //    }
            //}

            //labcode.Text = QRcode = FileHelper.qrCode = str;
            //labcode.Text = str;
            //var modifyPath = FileHelper.DirPathBase() + "-" + randomNum;
            //try
            //{
            //    FileHelper.RenameDirectory(FileHelper.DirPathBase(), modifyPath);
            //}
            //catch (Exception ex)
            //{
            //    LogManager.Error.WriteLog("OCR转移文件失败，文件夹不存在" + ex.Message);
            //}*/

            /*string newDirectoryName = FileHelper.DirPathBase() + "_" + DateTime.Now.ToString("yyyy-MM-dd-HH-mm-ss");
            try
            {
                if (Directory.Exists(FileHelper.DirPathBase()))
                {
                    var s = FileHelper.DirPathBase();
                    Directory.Move(FileHelper.DirPathBase(), newDirectoryName);
                    LogManager.Info.WriteLog($"{str}文件夹重命名成功！");
                    //Directory.Delete(FileHelper.DirPathBase(),true);
                }
                else
                {
                    LogManager.Info.WriteLog("文件夹不存在！");
                }
            }
            catch (Exception EX)
            {
                LogManager.Info.WriteLog($"文件夹重命名失败：{EX.Message}");
            }*/
            //Console.WriteLine();


            if (str.Substring(0, 1) == "P" || str.Substring(0, 1) == "H")
            {

                Form1.mRedisClient.WriteKey(RedisDefine.Key_产品码, FileHelper.qrCode);
                //扫码的时候将旧数据status置为0
                SqlHelper.ImgModifyState(str);
                HOperatorSet.WriteImage(Bitimg, "bmp", 0, FileHelper.OcrPathFile($"{str}.bmp"));

                try
                {
                    HOperatorSet.WriteImage(outimg, "png", 0, FileHelper.OcrPathFile($"{str}.png"));
                }
                catch (Exception)
                {
                }
                Form1.mInovancePLC.Write(PlcDB.数字码是否成功, (short)1);
                Form1.mInovancePLC.Write(PlcDB.拍照完成信号, (short)1);
                LogManager.Info.WriteLog($"数字码读取成功{str}");
                LogManager.Info.WriteLog($"启动2D拍照-成功");
                Form1.mRedisClient.WriteKey(RedisDefine.Key_空耦状态, "待机");
                return;
            }
            //产品码为空的情况
            //Form1.mRedisClient.WriteKey(RedisDefine.Key_产品码, emptyCode);
            Form1.mRedisClient.WriteKey(RedisDefine.Key_产品码, string.Empty);
            //Form1.mRedisClient.WriteKey(RedisDefine.Key_空耦状态, "待机");
            Form1.mInovancePLC.Write(PlcDB.数字码是否成功, (short)2);
        }
        FormHelp formHelp = new FormHelp();
        /// <summary>
        /// 保存报告
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="row"></param>
        public void SaveReport(ReportArgs args)
        {
            try
            {
                LogManager.Info.WriteLog("[SaveReportHandler]保存报告到DB:开始");
                ReportParaqms reportParaqms = new ReportParaqms();
                reportParaqms.details = new JArray();

                for (int i = 0; i < Dgv.Rows.Count; i++)
                {
                    // JArray tmp = new JArray();
                    JObject obj = new JObject();
                    for (int j = 0; j < Dgv.Columns.Count; j++)
                    {
                        if (Dgv.Rows[i].Cells[j].Value == null || string.IsNullOrEmpty(Dgv.Rows[i].Cells[j].Value.ToString()))
                        {
                            continue;
                        }
                        obj.Add(Dgv.Columns[j].HeaderText, Dgv.Rows[i].Cells[j].Value?.ToString());
                        //tmp.Add(obj);
                    }
                    reportParaqms.details.Add(obj);
                }
                formHelp.SaveresultDav(Dgv, QRcode);
                SqlHelper.SaveReport(QRcode, args.report_type, JsonConvert.SerializeObject(reportParaqms));
                LogManager.Info.WriteLog("[SaveReportHandler]保存报告到DB:完成");
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog("SaveReportHandler");
                LogManager.Error.WriteLog(ex.Message);
            }
        }
        #endregion

        private void FormReports_FormClosing(object sender, FormClosingEventArgs e)
        {
            e.Cancel = true;
            WindowState = FormWindowState.Minimized;
        }
    }


}
