using Cam3DlistResult;
using DDUltraMainPC;
using Easson.Helper;
using GoLMI;
using HalconDotNet;
using HalconDotNetDD2Ddetect;
using HKING.Iniapi;
using HKING.Logs.LogHelper;
using HKING.Logs.Manager;
using HKING.tcp;
using HKING.Times;
using HslCommunication;
using HslCommunication.Enthernet.Redis;
using HslCommunication.Profinet.Inovance;
using Missile.CamHelp;
using Missile.Forms;
using Missile.Halcon;
using Missile.Help;
using Missile.sql.SqlDB;
using Missile.sql.SqlHelp;
using Missile.Ultra;
using MvCamCtrl.NET;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Net.NetworkInformation;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static HalconDotNetDD2Ddetect.NewDD2Ddetect;
using static Missile.Global;
using nLogger = NLog.Logger;
using nLogManager = NLog.LogManager;
using TiffConverter = GoLMI.TiffConverter;

namespace Missile
{
    public partial class Form1 : Form
    {
        /// <summary>
        /// 报告窗体
        /// </summary>
        private FormReports m_FrmReports = new FormReports();

        /// <summary>
        /// 壁厚信息列表
        /// </summary>
        public static List<ThicknessStruct> mThicknessList = new List<ThicknessStruct>();

        /// <summary>
        /// 绝热层壁厚信息列表 XHQ
        /// </summary>
        //public static List<ThicknessStruct> juere_ThicknessList = new List<ThicknessStruct>();

        /// <summary>
        /// 3D缺陷txt文件解析结果处理事件
        /// </summary>
        public EventHandler<CameraDefectCoordinates> Defect3DResultHandle;

        /// <summary>
        /// 内壁图片保存成功事件
        /// </summary>
        private EventHandler InnerImgSavedHandle;

        /// <summary>
        /// 内壁图片检测完成事件
        /// </summary>
        private EventHandler<InnerDetectArgs> InnerImgDetectedHandle;

        /// <summary>
        /// 内壁厚度计算完成事件
        /// </summary>
        private EventHandler<ThicknessStruct> CalcThicknessAfterHandle;

        /// <summary>
        /// 绝热层厚度计算完成事件 XHQ
        /// </summary>
        private EventHandler<ThicknessStruct> CalcThicknessOfInsulationAfterHandle;

       // private static readonly nLogger mLogger = nLogManager.GetCurrentClassLogger();

        /// <summary>
        /// LMI 3D 外壁相机
        /// </summary>
        private Lmi3dGo m3D外壁Camera = new Lmi3dGo();

        /// <summary>
        /// LMI 3D 内壁相机
        /// </summary>
        private Lmi3dGo m3D内壁Camera = new Lmi3dGo();

        /// <summary>
        /// 超声波复核handler
        /// </summary>
        public EventHandler WaveRecheckHandle;

        /// <summary>
        /// 保存3D检测结果尺寸信息
        /// </summary>
        public static EventHandler<DataGridViewRow> Save3DetectResultHandle;

        /// <summary>
        /// 保存报告
        /// </summary>
        public static EventHandler<ReportArgs> SaveReportHandle;

        public static EventHandler<HObject> OcrImgFashHander;

        /// <summary>
        /// 汇川PLC客户端
        /// </summary>
        public static InovanceTcpNet mInovancePLC;

        private Dictionary<string, jsonresult> m_Standards = new Dictionary<string, jsonresult>();//检测项

        //处理设备状态,设备删除, 触发3D
        private Thread ProcessEquipmentStatusThread, EquipmentDeleteThread, UlcRetestThread,
          ThreadShowWave, WallTriggerThread, OutWallTriggerThread, Trigger3DThread;

        private FormHelp GetForm = new FormHelp();


        /// <summary>
        /// 超声波曲线数据  保存至CSV
        /// </summary>
        public static StringBuilder sb = new StringBuilder();
        /// <summary>
        ///  本机Redis客户端
        /// </summary>
        public static RedisClient mRedisClient;

        /// <summary>
        ///  超声波 redis
        /// </summary>
        public static RedisClient mBRedisClient_Chaoshengbo;



        public ConcurrentQueue<SaveImgQueueObj> ImgWallQueueObjs = new ConcurrentQueue<SaveImgQueueObj>();

        public ConcurrentQueue<SaveImgQueueObj> ImgOutWallQueueObjs = new ConcurrentQueue<SaveImgQueueObj>();

        private HikCamera WallCamera = new HikCamera(), OutWallCamera = new HikCamera();

        private SocketHelper GetSocket = null;
        private SocketHelper.SocketMessage m_RecvState, m_RecvData;

        private Form_camPinjie Form_CamPinjie;

        private NewDD2Ddetect NewDD2 = new NewDD2Ddetect();
        private PythonShowPly showPly = new PythonShowPly();
        public static Formula_field formula_Field = new Formula_field();

        //共享文件夹路径
        private string MesPath = IniAPI.INIGetStringValue(Global.IniPath, "mespath", "path", @"127.0.0.1\");

        public Form1()
        {
            List<System.Drawing.Bitmap> resources = new List<System.Drawing.Bitmap>();
            SetStyle(ControlStyles.UserPaint, true);
            SetStyle(ControlStyles.AllPaintingInWmPaint, true); // 禁止擦除背景.
            SetStyle(ControlStyles.DoubleBuffer, true); // 双缓冲
            resources.Add(global::Missile.Properties.Resources._1111);
            resources.Add(global::Missile.Properties.Resources.界面视觉123);
            resources.Add(global::Missile.Properties.Resources._0909);
            resources.Add(global::Missile.Properties.Resources._1010);
            resources.Add(global::Missile.Properties.Resources.界面视觉1);
            InitializeComponent();
            this.Size = new Size(2560, 1420);
            Screen[] screens = Screen.AllScreens;
            Location = screens[0].WorkingArea.Location;
            StartPosition = FormStartPosition.Manual;
            this.panel2.BackgroundImage = resources[0];
            this.panel14.BackgroundImage = resources[1];
            this.panel38.BackgroundImage = resources[0];
            this.panel4.BackgroundImage = resources[3];
            this.panel31.BackgroundImage = resources[3];
            this.panel44.BackgroundImage = resources[1];
            this.panel39.BackgroundImage = resources[3];
            this.panel49.BackgroundImage = resources[3];
            this.panel3.BackgroundImage = resources[3];
            this.panel10.BackgroundImage = resources[1];
            this.panel23.BackgroundImage = resources[1];
            this.panel29.BackgroundImage = resources[1];
            this.panel59.BackgroundImage = resources[1];
            this.panel64.BackgroundImage = resources[1];
            this.BackgroundImage = resources[4];
            this.BackgroundImageLayout = ImageLayout.Stretch;
            resources.Clear();
            AddLogView("日志信息", LogManager.Info);
            AddLogView("错误信息", LogManager.Error);

            new ControlMoveResize(btn_show_report, panel_All);
        }

        public EventHandler ShowHander;

        private void Form1_Load(object sender, EventArgs e)
        {
            //var formula = mInovancePLC.ReadInt16(PlcDB.配方).Content;
            //CalcThicknessOfCylinder(1, @"E:\23-09\P10HT200010\15b44588-7c94-4349-a809-585804d43469\3D\wall", @"E:\23-09\P10HT200010\15b44588-7c94-4349-a809-585804d43469\3D\outerwall", 10, out float[] thicknessArr, out float[] posArr, out int len);
            //foreach (var item in thicknessArr)
            //{
            //    Console.WriteLine(item);
            //}
            //Camera3DHelp.Init(Global.ParamsIni);
            //CalcThicknessOfInsulation(1, @"C:\Users\Administrator\Desktop\3D\3D\wall\1.tiff", @"C:\Users\Administrator\Desktop\3D\3D\wall\1_intensity.png");
            Task.Factory.StartNew(() =>
            {
                Control.CheckForIllegalCrossThreadCalls = false;//可以跨线程访问

                Save3DetectResultHandle += Save3DetectResultHandler;
                SaveReportHandle += SaveReportHandler;

                InnerImgSavedHandle += CalcThickness;
                InnerImgSavedHandle += AllInnerImgGrabbedHandler;
                InnerImgSavedHandle += CalcJueReThickness;     //XHQ

                InnerImgDetectedHandle += ParseDefectTxt;
                InnerImgDetectedHandle += SaveDefectImg;
                //InnerImgDetectedHandle += CalcSizeofTail;      //XHQ

                CalcThicknessAfterHandle += SaveThickness2File;
                CalcThicknessAfterHandle += ShowThicknessChart;
                CalcThicknessAfterHandle += ShowThicknessOnReportForm;
                CalcThicknessAfterHandle += ShowOnReport;

                CalcThicknessOfInsulationAfterHandle += SaveJueReThickness2File;       //XHQ
                CalcThicknessOfInsulationAfterHandle += ShowJueReThicknessChart;       //XHQ

                ck_obtained.Checked = bool.Parse(IniAPI.INIGetStringValue(Global.IniPath, "obtained", "自动复检", "false"));
                
                InitEquip();

                form.DeleAdmin = new Form_admin.DeleAdminMsgInt(adminlogn);
                ReadFormulaId();
                //deleteData();

                GetForm.ReadResultNum(ResultNum, OKNum, NGNum);

                FileHelper.imgpath = IniAPI.INIGetStringValue(Global.IniPath, "ImagePath", "path", ""); //图片路径
                                                                                                        //FileHelper.qrCode = DateTime.Now.ToString();

                #region 超声波波形绘制

                ThreadShowWave = new Thread(ThreadShowWaveMethod);
                ThreadShowWave.IsBackground = true;
                ThreadShowWave.Start();

                #endregion 超声波波形绘制

                ProcessEquipmentStatusThread = new Thread(EquipmentStatus);
                ProcessEquipmentStatusThread.IsBackground = true;
                ProcessEquipmentStatusThread.Start();

                EquipmentDeleteThread = new Thread(DeleDataStart);
                EquipmentDeleteThread.IsBackground = true;
                EquipmentDeleteThread.Start();

                UlcRetestThread = new Thread(UltrasonicRetestThread);
                UlcRetestThread.IsBackground = true;
                UlcRetestThread.Start();

                WaveRecheckHandle += ReadUltraData;
                Defect3DResultHandle += SaveDefect2DB;
                Trgger3d();


                ShowHander(this, null);

            });
            m_FrmReports.m_ThicknessList = mThicknessList;
            m_FrmReports.CoordHander += SentRecheck;
            m_FrmReports.Show();

            

        }
        #region 初始化设备
        /// <summary>
        /// 初始化设备
        /// </summary>
        private void InitEquip()
        {
            ConnectRedis();

            ConnectInner2DCamera();

            ConnectInner3DCamera();

            ConnectOuter3DCamera();
            var ip = IniAPI.INIGetStringValue(Global.IniPath, "ultra", "IP", "192.168.201.69");
            var port = IniAPI.INIGetStringValue(Global.IniPath, "ultra", "port", "8877");
            GetSocket = new SocketHelper(new IPInfo() { m_strIPAddr = ip, m_nIPPort = int.Parse(port) });
            GetSocket.InitSocket(false);
            m_RecvState = new SocketHelper.SocketMessage(RecvState);
            m_RecvData = new SocketHelper.SocketMessage(RecvData);
            GetSocket.RegCallback(m_RecvState, m_RecvData);
        }
        private void TcpConnect(string info)
        {
            var ip= IniAPI.INIGetStringValue(Global.IniPath, "ultra", "IP", "192.168.201.69");
            var port= IniAPI.INIGetStringValue(Global.IniPath, "ultra", "port", "8877");
            GetSocket.CloseSocket();
            GetSocket = null;
            GetSocket = new SocketHelper(new IPInfo() { m_strIPAddr = ip, m_nIPPort = int.Parse(port) });
            GetSocket.InitSocket(false);
           /* m_RecvState = new SocketHelper.SocketMessage(RecvState);
            m_RecvData = new SocketHelper.SocketMessage(RecvData);
            GetSocket.RegCallback(m_RecvState, m_RecvData);*/
            GetSocket.Send(info);
            GetSocket.Send(info);
        }
        private void RecvState(byte[] buff, int nLen)
        {
            LogManager.Info.WriteLog($"超声波通讯已连接");
        }

        private void RecvData(byte[] buff, int len)
        {
            string str = Encoding.Default.GetString(buff, 0, len);
        }

        /// <summary>
        /// 链接Redis
        /// </summary>
        private void ConnectRedis()
        {

            
            #region 本机 redis

            var _redisIp = IniAPI.INIGetStringValue(Global.IniPath, "REDIS", "IP", "");
            var _redisPort = IniAPI.INIGetStringValue(Global.IniPath, "REDIS", "PORT", "");
            var _redisPWD = IniAPI.INIGetStringValue(Global.IniPath, "REDIS", "PWD", "");
            mRedisClient = new RedisClient(_redisIp, int.Parse(_redisPort), _redisPWD);
            if (mRedisClient.ConnectServer().IsSuccess)
            {
                LogManager.Info.WriteLog($"REDIS, {_redisIp}:{_redisPort}  已连接");
            }
            else
            {
                LogManager.Error.WriteLog($"REDIS, {_redisIp}:{_redisPort}  连接失败");
                MessageBox.Show($"REDIS, {_redisIp}:{_redisPort}  连接失败");
            }

            #endregion 本机 redis

            #region 超声波  工控机 redis

            var _redis2Ip = IniAPI.INIGetStringValue(Global.IniPath, "REDIS2", "IP", "");
            var _redis2Port = IniAPI.INIGetStringValue(Global.IniPath, "REDIS2", "PORT", "");
            var _redis2PWD = IniAPI.INIGetStringValue(Global.IniPath, "REDIS2", "PWD", "");
            mBRedisClient_Chaoshengbo = new RedisClient(_redis2Ip, int.Parse(_redis2Port), _redis2PWD);
            if (mBRedisClient_Chaoshengbo.ConnectServer().IsSuccess)
            {
                LogManager.Info.WriteLog($"REDIS, {_redis2Ip}:{_redis2Port}  已连接");
            }
            else
            {
                LogManager.Error.WriteLog($"REDIS, {_redis2Ip}:{_redis2Port}  连接失败");
                MessageBox.Show($"REDIS, {_redis2Ip}:{_redis2Port}  连接失败");
            }

            #endregion 超声波  工控机 redis
        }

        #endregion

        #region 线程

        #region 启动数据清除

        private static short Process1LastData = 0;
        private static short ProcessRevolveStatus = 0;  //筒体旋转状态/索引

        private object objDeleDataStart = new object();

        private void DeleDataStart()
        {
            while (Global.IsWorking)
            {
                try
                {
                    lock (objDeleDataStart)
                    {
                        OperateResult<short> data = mInovancePLC.ReadInt16(PlcDB.D923_设备启动);

                        if (data.Content != Process1LastData)
                        {
                            if (data.Content == 1)
                            {
                                deleteData();
                                LogManager.Info.WriteLog("数据清除");
                            }
                            Process1LastData = data.Content;
                        }
                        OperateResult<short> RevolveNumber = mInovancePLC.ReadInt16(PlcDB.D0_筒体旋转状态);

                        if (RevolveNumber.Content != ProcessRevolveStatus)
                        {
                            for (int i = 0; i < 4; i++)
                            {
                                Thread.Sleep(400);
                            }
                            
                            LogManager.Info.WriteLog($"筒体旋转第{RevolveNumber.Content}次");
                            ProcessRevolveStatus = RevolveNumber.Content;
                            FileHelper.imgLenNum = RevolveNumber.Content;
                            FileHelper.imgOutLenNum = RevolveNumber.Content;
                            //ImgoutallLenCount = ImgLenCount = 1;
                            TrggerOk = 0;
                        }

                        Thread.Sleep(50);
                    }
                }
                catch (Exception ex)
                {
                    LogManager.Error.WriteLog($"设备状态错误,错误内容: {ex.Message}");
                }
            }
        }

        

        /// <summary>
        /// 清空界面
        /// </summary>
        private void deleteData()
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(deleteData));
            }
            else
            {
                using (Model1 missile = new Model1())
                {
                    string sql = "flush hosts;";
                    var st = missile.Set<Model1>().SqlQuery(sql);
                }
                m_FrmReports.labcode.Text = string.Empty;
                //mBRedisClient_Chaoshengbo.FlushDB();
                FileHelper.guids = Global.GetGuid();
                OcrStatus = true;
              
                //WallCamera3DId = 0;
                if (m3D内壁Camera != null)
                {
                    m3D内壁Camera.ResetImgNum();
                }
                if (m3D外壁Camera != null)
                {
                    m3D外壁Camera.ResetImgNum();
                }
                ImgWallIndex.Clear();
                ImgWallAllYIndex.Clear();
                Img内壁3DIndex.Clear();
                Img外壁3DIndex.Clear();
                ImgOutWallIndex.Clear();
                ImgOutAllYIndex.Clear();

                cb_imgXOutWallindex.Items.Clear();
                cb_imgYOutAllindex.Items.Clear();
                cb_imgXWallindex.Items.Clear();
                cb_imgYAllindex.Items.Clear();

                cb_内壁3D.Items.Clear();
                cb_外壁.Items.Clear();
                // OuterWallCamera3Did = 0;
                FileHelper.imgLenNum = 1;
                FileHelper.imgOutLenNum = 1;
                imgoutallcount = 1;//总数量
                ImgoutallLenCount = 1;//方向 Results2DX.Clear(); //tang0417
                imgcount = 1;
                ImgLenCount = 1;
                Results3D.Clear();

                if (hWindow_内壁.HalconWindow != null)
                {
                    hWindow_内壁.HalconWindow.ClearWindow();
                }
                if (hWindowOutwallAll.HalconWindow != null)
                {
                    hWindowOutwallAll.HalconWindow.ClearWindow();
                }
                if (hWindowwallAll.HalconWindow != null)
                {
                    hWindowwallAll.HalconWindow.ClearWindow();
                }
                if (hWindowControl2.HalconWindow != null)
                {
                    hWindowControl2.HalconWindow.ClearWindow();
                }
                if (hWindowOutWall.HalconWindow != null)
                {
                    hWindowOutWall.HalconWindow.ClearWindow();
                }
                if (m_FrmReports.hWindowOutWall.HalconWindow != null)
                {
                    m_FrmReports.hWindowOutWall.HalconWindow.ClearWindow();
                }
                if (hWindow_外壁.HalconWindow != null)
                {
                    hWindow_外壁.HalconWindow.ClearWindow();
                }

                if (hWindowWall.HalconWindow != null)
                {
                    hWindowWall.HalconWindow.ClearWindow();
                }
                if (hWindowControl4.HalconWindow != null)
                {
                    hWindowControl4.HalconWindow.ClearWindow();
                }
                if (OuthWindow.HalconWindow != null)
                {
                    OuthWindow.HalconWindow.ClearWindow();
                }
                if (pb_chromatogram.Image != null)
                {
                    pb_chromatogram.Image = null;
                }

                var s = mRedisClient.FlushDB();
                LogManager.Info.WriteLog($"本机Redis清除{s.Message}");

                s = mBRedisClient_Chaoshengbo.FlushDB();
                LogManager.Info.WriteLog($"超声波Redis清除{s.Message}");

                mRedisClient.WriteKey(RedisDefine.Key_当前步序, "待检工件就位");

                mInovancePLC.Write(PlcDB.超声波数据采集完成, (short)0);
                labInCameraNum.Text = "总数为:0 序号为0 X:0";
                labIntputCameraNum.Text = "总数为:0 序号为0 X:0";
                Qquery_Detection_range();
                showPly.KillProcess(process1);
                showPly.KillProcess(process2);
                showPly.KillProcess(process3);
                Camera3DHelp.Free();
                Camera3DHelp.Init(Global.ParamsIni);

                chart_thickness.BeginInvoke(new Action(() =>
                {
                    var total = chart_thickness.Series.Count;
                    for (int i = 0; i < total; i++)
                    {
                        chart_thickness.Series[i].Points.Clear();
                    }
                    chart_thickness.ChartAreas[0].AxisY.Maximum = 10;
                    chart_thickness.ChartAreas[0].AxisY.Minimum = 0;
                }));
                chart_juere.BeginInvoke(new Action(() =>
                {
                    var total = chart_juere.Series.Count;
                    for (int i = 0; i < total; i++)
                    {
                        chart_juere.Series[i].Points.Clear();
                    }

                    chart_juere.ChartAreas[0].AxisY.Maximum = 6;
                    chart_juere.ChartAreas[0].AxisY.Minimum = 0;
                }));
                chart.Series[0].Points.Clear();

                ConnectInner2DCamera();

                /* this.chart_juere.Series.Clear();
                DataPoint dataPoint1 = new System.Windows.Forms.DataVisualization.Charting.DataPoint(0D, 8D);
                 var series2 = new System.Windows.Forms.DataVisualization.Charting.Series();
                 series2.ChartArea = "ChartArea1";
                 series2.ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
                 series2.Legend = "Legend1";
                 series2.Name = "绝热层1";
                 series2.Points.Add(dataPoint1);
                 this.chart_juere.Series.Add(series2);*/

                mThicknessList.Clear();
            }
        }

        #endregion 启动数据清除

        #region 设备状态

        private object objEquipmentStatus = new object();

        /// <summary>
        /// 设备伺服及气缸状态
        /// </summary>
        private void EquipmentStatus()
        {
            while (Global.IsWorking)
            {
                try
                {
                    lock (objEquipmentStatus)
                    {
                        var data = mInovancePLC.ReadInt16(PlcDB.D200_伺服状态, (ushort)20).Content;
                        if (data != null && data.Length > 0)
                        {
                            var eqstatus = GetForm.TransFormAtionField("R", data);
                            var obj = JsonConvert.SerializeObject(eqstatus);
                            mRedisClient.WriteKey(plcStatus, obj);
                        }
                        Thread.Sleep(3000);
                    }
                }
                catch (Exception ex)
                {
                    LogManager.Error.WriteLog($"读取设备状态错误,错误内容: {ex.Message}");
                }
            }
        }

        #endregion 设备状态

        #endregion 线程

        #region 刷新时间

        private void timer1_Tick(object sender, EventArgs e)  //刷新时间
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<object, EventArgs>(timer1_Tick), sender, e);
            }
            else
            {
                //星期四  农历初九
                // 2023年3月1日
                Lab_Time.Text = DateTime.Now.ToString("HH:mm");
                string Iofo = $"{TimeHelp.GetChineseDateTime(DateTime.Now)}\r\n{DateTime.Now.ToString("yyyy年MM月dd日")} {TimeHelp.GetChineseWeekTime()}";
                Lab_Time_pecific_date.Text = Iofo;
            }
        }

        #endregion 刷新时间

        #region 日志加载

        private void AddLogView(string name, ILogFile log)
        {
            var page = new TabPage(name);
            var text = new RichTextBox();
            log.OnWriteLine += t =>
            {
                text.BeginInvoke(new ThreadStart(() =>
                {
                    try
                    {
                        text.AppendText(t + Environment.NewLine);
                        text.ScrollToCaret();
                    }
                    catch { }
                }));
            };
            page.Controls.Add(text);
            text.Dock = DockStyle.Fill;
            text.ReadOnly = true;
            //text.BackColor = Color.FromArgb(66, 66, 66);
            //text.ForeColor = Color.White;
            text.BackColor = Color.White;
            text.ForeColor = Color.Black;
            tabControl1.TabPages.Add(page);
            tabControl1.BackColor = Color.FromArgb(66, 66, 66);
            tabControl1.ForeColor = Color.White;
        }

        #endregion 日志加载

        #region 按钮功能

        private bool enabledtab = false;

        private void btn_log_Click(object sender, EventArgs e)
        {
            enabledtab = !enabledtab;
            tabControl1.Visible = !enabledtab ? false : true;
        }

        private void btn_Close_Click(object sender, EventArgs e)//程序关闭
        {
            Global.IsWorking = false;

           /* var data = m_FrmReports.panelAll.Controls;
            var js = JsonConvert.SerializeObject(data);
            Form1.mRedisClient.WriteKey("报告", js);*/


            Thread.Sleep(1000);
            if (ProcessEquipmentStatusThread != null)
            {
                ProcessEquipmentStatusThread.Abort();
            }
            if (ThreadShowWave != null)
            {
                ThreadShowWave.Abort();
            }
            if (EquipmentDeleteThread != null)
            {
                EquipmentDeleteThread.Abort();
            }
            if (UlcRetestThread != null)
            {
                UlcRetestThread.Abort();
            }
            if (WallTriggerThread != null)
            {
                WallTriggerThread.Abort();
            }
            if (OutWallTriggerThread != null)
            {
                OutWallTriggerThread.Abort();
            }
            if (Trigger3DThread != null)
            {
                Trigger3DThread.Abort();
            }
            if (mRedisClient.IpAddressPing() == IPStatus.Success)
            {
                mRedisClient.ConnectClose();
            }
            timer1.Stop();

            if (m3D外壁Camera != null)
            {
                m3D外壁Camera.GocatorSensorClose();
            }
            if (WallCamera.m_MyCamera != null)
            {
                WallCamera.CameraClear();
            }
            if (OutWallCamera.m_MyCamera != null)
            {
                OutWallCamera.CameraClear();
            }
            if (m3D内壁Camera != null)
            {
                m3D内壁Camera.GocatorSensorClose();
            }

            PythonShowPly.KillProcess(Global.PythonApp);
            if (mInovancePLC != null)
            {
                mInovancePLC.ConnectClose();
                mInovancePLC.Dispose();
            }
            Application.ExitThread();
            Application.DoEvents();
            Application.Exit();//退出程序
            System.Environment.Exit(System.Environment.ExitCode);
            this.Dispose();
        }

        #region 主窗口 切换

        private Form_Data_query data_Query;

        private void form_clear(Form form)
        {
            try
            {
                List<Form> getlist = new List<Form>();
                getlist.Add(data_Query);
                if (getlist.Contains(form))
                {
                    getlist.Remove(form);
                }
                foreach (var item in getlist)
                {
                    if (item != null)
                    {
                        item.Close();
                    }
                }
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"关闭窗体失败:{ex.Message}");
            }
        }

        public void loadform(Form form, Panel panes)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<Form, Panel>(loadform), form, panes);
            }
            else
            {
                try
                {
                    panes.Visible = true;
                    panes.Dock = DockStyle.Fill;
                    panel_All.Visible = false;
                    panes.Controls.Clear();
                    form.TopLevel = false;
                    form.Dock = DockStyle.Fill;
                    panes.Controls.Add(form);
                    panes.Tag = form;
                    form.Show();
                }
                catch (Exception ex)
                {
                    LogManager.Error.WriteLog($"切换窗体失败:{ex.Message}");
                }
            }
        }

        private void btn_hemo_Click(object sender, EventArgs e) //主页
        {
            form_clear(null);
            panel_L.Controls.Clear();
            panel_L.Visible = false;
            panel_All.Visible = true;
        }

        private void btn_Data_Click(object sender, EventArgs e) //数据查询界面
        {
            data_Query = new Form_Data_query();
            form_clear(data_Query);
            loadform(data_Query, panel_L);
        }

        private FormSetting formSet;

        private void btn_set_Click(object sender, EventArgs e)
        {
            formSet = new FormSetting();
            form_clear(formSet);
            loadform(formSet, panel_L);
        }

        #endregion 主窗口 切换

        #region 管理员

        private Form_admin form = new Form_admin();

        private void btn_admin_Click(object sender, EventArgs e)
        {
            this.Invoke(new MethodInvoker(delegate
            {
                if (adm)
                {
                    if (form == null || form.IsDisposed)
                    {
                        form = new Form_admin();
                    }
                    form.ShowDialog();
                }
                else
                {
                    btn_admin.Text = "无权限";
                    btn_Data.Enabled = false;
                    cob_EquipmentFormula.Enabled = false;
                    btn_set.Enabled = false;
                    adm = true;
                }
            }));
        }

        private bool adm = true;

        private void adminlogn(string name, string admi, bool admin)
        {
            this.Invoke(new MethodInvoker(delegate
            {
                if (admin && admi == "管理员")
                {
                    btn_Data.Enabled = true;
                    btn_set.Enabled = true;
                    cob_EquipmentFormula.Enabled = true;
                    btn_admin.Text = "管理员";
                }
                else if (admin && admi == "超级管理员")
                {
                    btn_Data.Enabled = true;
                    btn_set.Enabled = true;
                    cob_EquipmentFormula.Enabled = true;
                    btn_admin.Text = "超级管理员";
                }
                adm = false;
            }));
        }
        /// <summary>
        /// 前段波形
        /// </summary>
        private List<float[]> Frontpoints = new List<float[]>();

        /// <summary>
        /// 运行段波形
        /// </summary>
        private List<float[]> Runningpoints = new List<float[]>();

       

        private void ck_obtained_CheckedChanged(object sender, EventArgs e)
        {
            IniAPI.INIWriteValue(Global.IniPath, "obtained", "自动复检", ((CheckBox)sender).Checked.ToString());
            UltrasonicRetest = 0;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Camera3DHelp.Free();
            Camera3DHelp.Init(Global.ParamsIni);
            CalcThicknessOfCylinder(1, @"E:\23-09\P10HT200010\15b44588-7c94-4349-a809-585804d43469\3D\wall\1.tiff",
                @"E:\23-09\P10HT200010\15b44588-7c94-4349-a809-585804d43469\3D\outerwall\1.tiff", 10, out float[] thicknessArr, out float[] posArr, out int len);
            foreach (var item in thicknessArr)
            {
                Console.WriteLine(item);
            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            DDUltraMainForm dDUltra = new DDUltraMainForm();
            dDUltra.mInovancePLC = mInovancePLC;
            dDUltra.Show();
        }

        private void cob_EquipmentFormula_SelectedIndexChanged(object sender, EventArgs e)
        {
            Qquery_Detection_range();
        }

        /// <summary>
        /// 下拉框选择图片显示
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void cb_imgXindex_SelectedIndexChanged(object sender, EventArgs e)
        {
            try
            {
                HWindowControl hWindow = null;
                string ingpath = string.Empty;
                if (((ComboBox)sender).Tag.ToString() == "1")
                {
                    hWindow = hWindowControl2;
                    ingpath = ImgOutWallIndex[((ComboBox)sender).SelectedIndex];
                }
                else if (((ComboBox)sender).Tag.ToString() == "2")
                {
                    hWindow = hWindowOutWall;
                    ingpath = ImgOutAllYIndex[((ComboBox)sender).SelectedIndex];
                }
                else if (((ComboBox)sender).Tag.ToString() == "3")
                {
                    hWindow = hWindow_内壁;
                    ingpath = Img内壁3DIndex[((ComboBox)sender).SelectedIndex];
                }
                else if (((ComboBox)sender).Tag.ToString() == "4")
                {
                    hWindow = hWindow_外壁;
                    ingpath = Img外壁3DIndex[((ComboBox)sender).SelectedIndex];
                }
                else if (((ComboBox)sender).Tag.ToString() == "5")
                {
                    hWindow = hWindowControl4;
                    ingpath = ImgWallIndex[((ComboBox)sender).SelectedIndex];
                }
                else if (((ComboBox)sender).Tag.ToString() == "6")
                {
                    hWindow = hWindowWall;
                    ingpath = ImgWallAllYIndex[((ComboBox)sender).SelectedIndex];
                }
               
                var img = HalconHelp.ReadImage(ingpath);
              
                HalconHelp.ImageFitWindow(img, hWindow.HalconWindow, true);
                img.Dispose();
               
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"图像显示失败，错误内容{ex.Message}");
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            var data = mInovancePLC.Write(((Button)sender).Tag.ToString(), (short)1);
        }


        private void btn_ReClose_Click(object sender, EventArgs e)
        {
            mInovancePLC.Write(PlcDB.PLC请求复检坐标2D, (short)2);
        }

        private void btn_TF_Click(object sender, EventArgs e)
        {
            if (Form_CamPinjie == null || Form_CamPinjie.IsDisposed || Form_CamPinjie.Disposing)
            {
                Form_CamPinjie = new Form_camPinjie();
                Form_CamPinjie.Show();
            }
            else
            {
                form.BringToFront();
            }
            Form_CamPinjie.ShowNb();
            Form_CamPinjie.ShowWb();
            Form_CamPinjie.ShowNWb();
        }

        /// <summary>
        /// 显示详细报告
        /// 12张曲线图 & EXCEL报告
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void btn_show_report_Click(object sender, EventArgs e)
        {
            if (m_FrmReports == null || m_FrmReports.IsDisposed)
            {
                m_FrmReports = new FormReports();
                m_FrmReports.m_ThicknessList = mThicknessList;
                btn_show_report.Enabled = false;

                m_FrmReports.Show();
                m_FrmReports.Activate();
                m_FrmReports.LoadCharts();
                btn_show_report.Enabled = true;
            }
            else
            {
                m_FrmReports.BringToFront();
                m_FrmReports.WindowState = FormWindowState.Normal;
            }
        }

        #endregion 管理员

        #endregion 按钮功能

        #region 配方 标准值读取

        private void ReadFormulaId()
        {
            //cob_EquipmentFormula.BeginInvoke(new ThreadStart(() =>
            {
                using (Model1 model = new Model1())
                {
                    var formulas = model.es_formula.ToList();
                    foreach (var item in formulas)
                    {
                        cob_EquipmentFormula.Items.Add($"P{item.id}");
                    }
                }
                //cob_EquipmentFormula.SelectedIndex = 0;
            }//));
        }

        /// <summary>
        /// 获取测量界限标准值
        /// </summary>
        private void Qquery_Detection_range()
        {
            try
            {
                var formula = mInovancePLC.ReadInt16(PlcDB.配方).Content;
                int ids = 0;
                if (formula == 0)
                {
                    ids = 10;
                    mRedisClient.WriteKey(RedisDefine.产品型号,"P10");
                }
                else if (formula == 1)
                {
                    ids = 16;
                    mRedisClient.WriteKey(RedisDefine.产品型号, "P16");
                }
                using (Model1 model = new Model1())
                {
                    var range = model.es_result_range.FirstOrDefault(u => u.formula_id == ids);

                    if (range != null)
                    {
                        m_Standards.Clear();
                        int i = 1;
                        Type type = range.GetType();
                        PropertyInfo[] propertyInfos = type.GetProperties();
                        foreach (PropertyInfo property in propertyInfos)
                        {
                            if (property.Name.StartsWith("result") && property.GetValue(range) != null)
                            {
                                try
                                {
                                    var ret = JsonConvert.DeserializeObject<jsonresult>(property.GetValue(range).ToString());
                                    m_Standards.Add($"R{i}", ret);
                                    i++;
                                }
                                catch (Exception)
                                {

                                }
                            }
                        }
                        m_FrmReports.formClear($"P{ids}", m_Standards);
                    }
                    else
                    {
                        MessageBox.Show("标准值获取失败");
                    }
                    var formulaParams = model.es_formula.FirstOrDefault(u => u.id == ids);
                    if (formulaParams != null)
                    {
                        formula_Field = JsonConvert.DeserializeObject<Formula_field>(formulaParams.formula_params);
                        IniAPI.INIWriteValue(Global.ParamsIni, "NImgsIn", "NumOfImages", formula_Field.拍照次数3D内壁.ToString());
                        IniAPI.INIWriteValue(Global.ParamsIni, "NImgsOut", "NumOfImages", formula_Field.拍照次数3D外壁.ToString());
                        IniAPI.INIWriteValue(Global.ParamsIni, "Threshold", "BumpThreshold", formula_Field.凹凸阈值.ToString());
                        m3D外壁Camera.LoadModel(formula_Field.Lmi外壁名称);
                        m3D内壁Camera.LoadModel(formula_Field.Lmi内壁名称);
                    }
                };
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"标准值读取失败:{ex}");
            }
        }

        #endregion 配方 标准值读取
    }
}