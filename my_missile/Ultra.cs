using Cam3DlistResult;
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
using System.Drawing.Imaging;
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
using static HalconDotNetDD2Ddetect.NewDD2Ddetect;
using static Missile.Global;
using nLogger = NLog.Logger;
using nLogManager = NLog.LogManager;
using TiffConverter = GoLMI.TiffConverter;

namespace Missile
{
    public partial class Form1
    {

        int indexD = 0;
        int nWid = 5;
        int startOffset = 237; //调节用
        int mLen = 350;
        int nCirs = 52;
        bool ifScanOn = false;

        int nLoop = 0;

        private void Init()
        {

            mconfigParam = new ConfigParam();
            mconfigParam.doorLow = int.Parse(IniAPI.INIGetStringValue(Global.UltraIniPath, "UltraA", "DoorLow", "0"));
            mconfigParam.doorHight = int.Parse(IniAPI.INIGetStringValue(Global.UltraIniPath, "UltraA", "DoorHigh", "0"));
            mconfigParam.AThre = int.Parse(IniAPI.INIGetStringValue(Global.UltraIniPath, "UltraA", "AThre", "0"));
            mconfigParam.colorMap = int.Parse(IniAPI.INIGetStringValue(Global.UltraIniPath, "UltraC", "ColorMap", "0"));

            if (0 == mconfigParam.doorLow || 0 == mconfigParam.doorHight || 0 == mconfigParam.AThre)
            {
                LogManager.Error.WriteLog($"超声波配置文件读取失败");
            }
            mconfigParam.sockRsvA = IniAPI.INIGetStringValue(Global.UltraIniPath, "Socket", "sockRsvA");
            mconfigParam.sockRsvC = IniAPI.INIGetStringValue(Global.UltraIniPath, "Socket", "sockRsvC");
            mconfigParam.KeyAwav = IniAPI.INIGetStringValue(Global.UltraIniPath, "Redis", "KeyAwav")/* = awav*/;
            mconfigParam.KeyImage = IniAPI.INIGetStringValue(Global.UltraIniPath, "Redis", "KeyImage")/* = iamge*/;
            mconfigParam.KeyCoord = IniAPI.INIGetStringValue(Global.UltraIniPath, "Redis", "KeyCoord");/* = coord*/
            mconfigParam.KeyDwav = IniAPI.INIGetStringValue(Global.UltraIniPath, "Redis", "KeyDwav");/* = adef*/
            mconfigParam.KeyDImg = IniAPI.INIGetStringValue(Global.UltraIniPath, "Redis", "KeyDImg");/* = def*/

            mconfigParam.plcStartStop = IniAPI.INIGetStringValue(Global.UltraIniPath, "PLC", "StartStop");/* = D961*/

            lists = new List<List<int>>();

        }


        #region 触发超声波启动
        private short WaveRunNum = -1;
        private Task UltraThread = null;
        bool ifReadRedis = false;
        /// <summary>
        /// redis 状态 ， true 是awav，false 是 cwav 正在进行的 是复检 还是全扫
        /// </summary>
        bool B_AorC = true;
        /// <summary>
        /// 触发超声波启动
        /// </summary>
        private void ThreadShowWaveMethod()
        {
            OperateResult<short> data;
            while (Global.IsWorking)
            {
                try
                {
                    data = mInovancePLC.ReadInt16(PlcDB.超声波状态信号);
                    if (data.IsSuccess)
                    {
                        if (WaveRunNum == data.Content)
                        {
                            Thread.Sleep(100);
                            continue;
                        }

                        if (data.Content == 1)
                        {
                            mInovancePLC.Write(PlcDB.wave超声波移动到位, 0);
                            //mRedisClient.WriteKey(RedisDefine.Key_空耦状态, "启动");
                            mRedisClient.WriteKey(RedisDefine.Key_空耦状态, "开始");
                            //GetSocket.Send("3");         //原来是3
                            /* if (GetSocket.)
                             {

                             }*/
                            if (Appearance != null && Appearance.coordinates != null && !Appearance.IsBool)
                            {
                                var path = $@"E:\chart\{rn.Next(1, 15)}.jpg";
                                Appearance.IsBool = true;
                                var img = HalconHelp.ReadImage(path);
                                HalconHelp.ImageFitWindow(img, Appearance.hWindow.HalconWindow, true);
                                img.Dispose();
                                Appearance.coordinates.chartpath = path;
                                SqlHelper.SaveSeleDefect(FileHelper.qrCode, Appearance.coordinates);
                            }
                            mBRedisClient_Chaoshengbo.DeleteKey("adef");

                            TcpConnect("3");

                            LogManager.Info.WriteLog($"启动超声波 ----<3> ");
                            //全检发1，复检发3
                            ReadRedisUltraData();

                            ifReadRedis = true;

                            //ShowWave();
                        }
                        else if (data.Content == 2 && ifReadRedis)
                        //else if (data.Content == 2)
                        {
                            try
                            {
                                B_AorC = true;   //复合或全扫结束后 初始化为true
                                ifReadRedis = false;
                                mInovancePLC.Write(PlcDB.wave超声波复检完成, 0);
                                //GetSocket.Send("0");
                                mRedisClient.WriteKey(RedisDefine.Key_空耦状态, "结束");
                                Thread.Sleep(5000);
                                if (UltraThread != null && UltraThread.Status == TaskStatus.Running)
                                {
                                    UltraThread.Dispose();
                                }
                                if (WaveRecheckHandle != null)
                                {
                                    WaveRecheckHandle(null, null);
                                }

                            }
                            catch (Exception ex)
                            {
                                LogManager.Error.WriteLog($"超声波文件读取失败,错误内容: {ex.Message}");
                            }
                        }
                        WaveRunNum = data.Content;
                    }

                    data = mInovancePLC.ReadInt16(PlcDB.wave超声波复检完成);

                    Thread.Sleep(10);
                }
                catch (Exception)
                {

                }

            }
        }
        #endregion


        #region 超声波复检坐标位置

        private structDefParams _defparms = new structDefParams();
        private List<Defect2Dinfo> Results2DX = new List<Defect2Dinfo>(); //tang0417 替换 Result2D
        private List<double[]> Dim2Ds = new List<double[]>();

        /// <summary>
        /// <param>"Diam2Dall"</param>
        /// </summary>"2D 筒体长度[0]， 贴附层深度[1]
        private double[] Diam2Dall = new double[2];

        private short UltrasonicRetest = 0;
        private object UltrasonicRetestObj = new object();

        private CameraDefectCoordinates CameraDefect = new CameraDefectCoordinates();

        private void UltrasonicRetestThread()
        {
            while (Global.IsWorking)
            {
                try
                {
                    lock (UltrasonicRetestObj)
                    {
                        var CAndA = mInovancePLC.ReadInt16(PlcDB.复检扫描);
                        if (!CAndA.IsSuccess)
                        {
                            Thread.Sleep(100);
                            continue;
                        }
                        //发送给超声波 是a扫 还是c扫
                        var data = mInovancePLC.ReadInt16(PlcDB.PLC请求复检坐标2D);
                        if (data.Content == 0)
                        {
                            Thread.Sleep(100);
                            continue;
                        }

                        if (UltrasonicRetest != data.Content && ck_obtained.Checked)  //复检数量超过5 个 就需要手动介入
                        {
                            try
                            {
                                UltrasonicRetest = data.Content;
                                if (data.Content == 1)
                                {

                                    B_AorC = false;
                                    var GetCamResult3D = mRedisClient.ListRightPop(Redis_CamResult3D).Content;
                                    if (!string.IsNullOrEmpty(GetCamResult3D))
                                    {
                                        Results3D = JsonConvert.DeserializeObject<List<CameraDefectCoordinates>>(GetCamResult3D);//升序排列，让PLC 按顺序进行复检
                                    }
                                    var DefectTyp = Results3D.Where(u => u.defectTypes == DefectTypes.凸起);

                                    var GetCamResult2D = mRedisClient.ListLeftPop(Redis_CamResult2D).Content;
                                    if (!string.IsNullOrEmpty(GetCamResult2D))
                                    {
                                        Results2DX = JsonHelp.JsonChange2D(GetCamResult2D);//升序排列，让PLC 按顺序进行复检
                                    }

                                    //mBRedisClient_Chaoshengbo.WriteKey(RedisDefine.Key_当前步序, "超声波复核");

                                    short intresult = 2;
                                    if (Results2DX.Count > 0 || Results3D.Count > 0)
                                    {

                                        mRedisClient.WriteKey(RedisDefine.Key_当前步序, "超声波复核");
                                        if (Results3D.Count > 0)
                                        {

                                            mInovancePLC.Write(PlcDB.复检数据3D2D选择, (short)1);
                                            var _3Dresult = Results3D.First();
                                            if (_3Dresult.PlcX > formula_Field.翼装起始坐标 && _3Dresult.PlcX < formula_Field.翼装终点坐标)
                                            {
                                                LogManager.Info.WriteLog($"3D  x坐标{_3Dresult.PlcX},y坐标{_3Dresult.PlcY},翼装坐标，禁止复检");
                                                Results3D.Remove(_3Dresult); //清空redis
                                                continue;
                                            }
                                            CameraDefect = _3Dresult;
                                            mInovancePLC.Write(PlcDB.wave超声波复检X坐标, new float[] { _3Dresult.PlcX, _3Dresult.PlcY });
                                            LogManager.Info.WriteLog($"3D  x坐标{_3Dresult.PlcX},y坐标{_3Dresult.PlcY}发送成功");
                                            if (CAndA.Content == 2)
                                            {
                                                mInovancePLC.Write(PlcDB.超声波复检Y方向弧长, new float[] { _3Dresult.hgt, _3Dresult.wid });
                                            }
                                            // mInovancePLC.Write(PlcDB.超声波数据采集完成, (short)4);
                                            Results3D.Remove(_3Dresult);
                                        }
                                        else if (Results2DX.Count > 0)
                                        {
                                            mInovancePLC.Write(PlcDB.复检数据3D2D选择, (short)2);
                                            var _2Dresult = Results2DX.First();
                                            if (_2Dresult.Xmm > formula_Field.翼装起始坐标 && _2Dresult.Xmm < formula_Field.翼装终点坐标)
                                            {
                                                LogManager.Info.WriteLog($"2D 第:{ _2Dresult.numY}行,第:{ _2Dresult.numX}个 x坐标{_2Dresult.Xmm},y坐标{_2Dresult.Ymm},为翼装坐标 禁止复检");
                                                Results2DX.Remove(_2Dresult);
                                                continue;
                                            }
                                            mInovancePLC.Write(PlcDB.wave超声波复检X坐标, new float[] { _2Dresult.Xmm, _2Dresult.Ymm });
                                            LogManager.Info.WriteLog($"2D 第:{ _2Dresult.numY}行,第:{ _2Dresult.numX}个 x坐标{_2Dresult.Xmm},y坐标{_2Dresult.Ymm}发送成功");
                                            if (CAndA.Content == 2)
                                            {
                                                mInovancePLC.Write(PlcDB.超声波复检Y方向弧长, new float[] { _2Dresult.fCol, _2Dresult.fRow });
                                            }

                                            Results2DX.Remove(_2Dresult);
                                        }
                                        intresult += 1;
                                    }
                                    if (intresult == 2)
                                    {
                                        mRedisClient.WriteKey(RedisDefine.Key_当前步序, "空耦检测完成");
                                        mRedisClient.WriteKey(RedisDefine.Key_空耦状态, "结束");

                                        try
                                        {
                                            foreach (Control ctl in m_FrmReports.panelAll.Controls)
                                            {
                                                var item = (AppearanceReport)ctl;
                                                if (item.coordinates != null && !item.IsBool)
                                                {
                                                    var path = $@"E:\chart\{rn.Next(1, 15)}.jpg";
                                                    item.IsBool = true;
                                                    var img = HalconHelp.ReadImage(path);
                                                    HalconHelp.ImageFitWindow(img, item.hWindow.HalconWindow, true);
                                                    img.Dispose();
                                                    item.coordinates.chartpath = path;
                                                    SqlHelper.SaveSeleDefect(FileHelper.qrCode, item.coordinates);
                                                }
                                            }
                                        }
                                        catch (Exception ex)
                                        {
                                            LogManager.Error.WriteLog($"曲线图片显示到报告界面出错,错误内容：{ex.Message}");
                                        }
                                    }
                                    Thread.Sleep(200);
                                    mInovancePLC.Write(PlcDB.复检数据3D2D选择, (short)0);
                                    mInovancePLC.Write(PlcDB.PLC请求复检坐标2D, intresult);  //
                                }
                            }
                            catch (Exception ex)
                            {
                                throw new Exception(ex.Message);
                            }
                        }
                        Thread.Sleep(50);
                    }
                }
                catch (Exception ex)
                {
                    LogManager.Error.WriteLog($"超声波复检坐标出现错误,错误内容: {ex.Message}");
                }
            }
        }

        private AppearanceReport Report = new AppearanceReport();
        /// <summary>
        /// 报告内的按钮复检 
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="report"></param>
        private void SentRecheck(object sender, AppearanceReport report)
        {
            Report = report;
            var data = mInovancePLC.ReadInt16(PlcDB.PLC请求复检坐标2D);
            if (data.Content != 1)
            {
                MessageBox.Show("设备未准备好复检，请重试");
                return;
            }
            var CAndA = mInovancePLC.ReadInt16(PlcDB.复检扫描);
            if (report.coord != null && report.b_isrecheck)  // 2D 坐标复检
            {
                if (report.coord.Xmm > formula_Field.翼装起始坐标 && report.coord.Xmm < formula_Field.翼装终点坐标)
                {
                    LogManager.Info.WriteLog($"2D 第:{ report.coord.numY}行,第:{ report.coord.numX}个 x坐标{report.coord.Xmm},y坐标{report.coord.Ymm},为翼装坐标 禁止复检");
                    return;
                }
                mInovancePLC.Write(PlcDB.复检数据3D2D选择, (short)2);

                mInovancePLC.Write(PlcDB.wave超声波复检X坐标, new float[] { report.coord.Xmm, report.coord.Ymm });
                LogManager.Info.WriteLog($"2D 第:{ report.coord.numY}行,第:{ report.coord.numX}个 x坐标{report.coord.Xmm},y坐标{report.coord.Ymm}发送成功");
                if (CAndA.Content == 2)
                {
                    mInovancePLC.Write(PlcDB.超声波复检Y方向弧长, new float[] { report.coord.fCol, report.coord.fRow });
                }
            }
            else if (report.coordinates != null && !report.b_isrecheck)// 3D 坐标复检
            {
                if (report.coordinates.PlcX > formula_Field.翼装起始坐标 && report.coordinates.PlcX < formula_Field.翼装终点坐标)
                {
                    LogManager.Info.WriteLog($"3D  x坐标{report.coordinates.PlcX},y坐标{report.coordinates.PlcY},翼装坐标，禁止复检");
                    return;
                }
                mInovancePLC.Write(PlcDB.复检数据3D2D选择, (short)1);
                report.coordinates.y += 400f;
                mInovancePLC.Write(PlcDB.wave超声波复检X坐标, new float[] { report.coordinates.PlcX, report.coordinates.PlcY });
                // var obj = mInovancePLC.ReadFloat(PlcDB.wave超声波复检X坐标, 2);
                LogManager.Info.WriteLog($"3D  x坐标{report.coordinates.PlcX},y坐标{report.coordinates.PlcY}发送成功");
                if (CAndA.Content == 2)
                {
                    mInovancePLC.Write(PlcDB.超声波复检Y方向弧长, new float[] { report.coordinates.hgt, report.coordinates.wid });
                }
            }
            Thread.Sleep(200);
            // mInovancePLC.Write(PlcDB.复检数据3D2D选择, (short)0);
            mInovancePLC.Write(PlcDB.PLC请求复检坐标2D, (short)3);
        }

        #endregion 超声波复检坐标位置

        #region 超声波复检坐标位置3D

        private List<CameraDefectCoordinates> Results3D = new List<CameraDefectCoordinates>();

        #endregion 超声波复检坐标位置3D
        Dictionary<int, List<string>> keyValues = new Dictionary<int, List<string>>();
        AppearanceReport Appearance = null;
        // <summary>
        /// 从redis读取超声波数据并绘制波形
        /// </summary>
        private void ReadRedisUltraData()
        {
            if (UltraThread != null && UltraThread.Status == TaskStatus.Running)
            {
                UltraThread.Dispose();
            }
            Appearance = new AppearanceReport();
            UltraThread = new Task(async () =>
            {
                chart.Series[0].Name = $"A扫";
                bool B_status = true;
                Thread.Sleep(1000);
                long indexD = 0;
                long nWid = 10; int youbo = -1;
                bool ifFirst = true;
                List<string> listData = new List<string>();
                while (B_status)
                {
                    try
                    {
                        var list = await mBRedisClient_Chaoshengbo.ListRangeAsync(B_AorC ? "awav" : "adef", indexD, indexD + 799);
                        List<string> strlist = list.Content.ToList();
                        if (strlist.Count >= 800)
                        {
                            try
                            {
                                int index = B_AorC ? 0 : 400;
                                await Task.Delay(1);
                                BeginInvoke(new ThreadStart(() =>
                                {
                                    chart.Series[0].Points.Clear();
                                    for (int i = 0; i < 800; i++)
                                    {
                                        chart.Series[0].Points.AddXY(i * 1.0, Int32.Parse(strlist[i]) * 1.0);
                                        if (int.Parse(strlist[i]) > youbo)
                                        {
                                            youbo = int.Parse(strlist[i]);
                                            if (!keyValues.ContainsKey(youbo))
                                            {
                                                keyValues.Clear();
                                                keyValues.Add(youbo, strlist);
                                            }
                                        }
                                    }
                                    if (B_AorC)
                                    {
                                        for (int i = 493; i < 493 + 30; i++)
                                        {
                                            if (Int32.Parse(strlist[i]) < 500)
                                            {
                                                labelWarn.ForeColor = Color.Red;
                                                break;
                                            }
                                        }
                                    }
                                    else
                                    {
                                        LogManager.Info.WriteLog($"超声波 数据长度为{indexD}");
                                        foreach (Control ctl in m_FrmReports.panelAll.Controls)
                                        {
                                            var item = (AppearanceReport)ctl;
                                            if (item.coordinates != null && item.coordinates.PlcX == CameraDefect.PlcX && item.coordinates.PlcY == CameraDefect.PlcY)
                                            {
                                                Appearance = item;
                                            }
                                        }
                                        if (indexD >= 16000 && ifFirst)
                                        {
                                            indexD = 0;
                                            keyValues.TryGetValue(youbo, out List<string> dataval);
                                            if (dataval != null && dataval.Count > 0)
                                            {
                                                for (int i = 0; i < dataval.Count; i++)
                                                {
                                                    chart.Series[0].Points.AddXY(i * 1.0, Int32.Parse(dataval[i]) * 1.0);
                                                }
                                            }
                                            var ultrapath = Path.Combine(FileHelper.FileUtrlWall($"X_{CameraDefect.PlcX}_Y_{CameraDefect.PlcY}"), $"{Global.GetGuid()}.jpg");
                                            chart.SaveImage(ultrapath, ImageFormat.Jpeg);
                                            try
                                            {
                                                foreach (Control ctl in m_FrmReports.panelAll.Controls)
                                                {
                                                    var item = (AppearanceReport)ctl;
                                                    if (item.coordinates != null && item.coordinates.PlcX == CameraDefect.PlcX && item.coordinates.PlcY == CameraDefect.PlcY)
                                                    {
                                                        item.IsBool = true;
                                                        var img = HalconHelp.ReadImage(ultrapath);
                                                        HalconHelp.ImageFitWindow(img, item.hWindow.HalconWindow, true);
                                                        img.Dispose();
                                                    }
                                                }
                                            }
                                            catch (Exception ex)
                                            {
                                                LogManager.Error.WriteLog($"曲线图片显示到报告界面出错,错误内容：{ex.Message}");
                                            }
                                            ifFirst = false;
                                            CameraDefect.chartpath = ultrapath;
                                            SqlHelper.SaveSeleDefect(FileHelper.qrCode, CameraDefect);
                                            mInovancePLC.Write(PlcDB.超声波数据采集完成, (short)4);
                                            mInovancePLC.Write(PlcDB.超声波数据采集完成, (short)4);
                                            LogManager.Info.WriteLog($"曲线绘制成功,发送D1506   :4");
                                            B_status = false;
                                            Thread.Sleep(100);
                                            return;
                                        }
                                    }
                                }));
                            }
                            catch (Exception ex)
                            {
                                LogManager.Error.WriteLog($"超声波波形绘制失败，错误内容：{ex.Message}");
                            }
                            indexD = indexD + 800 * nWid;
                        }
                    }
                    catch (Exception ex)
                    {
                        LogManager.Error.WriteLog($"超声波数据读取失败,错误内容：{ex.Message}");
                    }
                }
            });

            UltraThread.Start();
        }

        /// <summary>
        /// 保存c扫到数据库 缺陷坐标报告
        /// </summary>
        /// <param name="list"></param>
        private void SaveUltra(List<int[]> list, Bitmap img)
        {
            try
            {
                ReportParaqms reportParaqms = new ReportParaqms();
                for (int i = 0; i < list.Count; i++)
                {
                    Graphics g = Graphics.FromImage(img);

                    g.DrawRectangle(new Pen(Color.Black, 0.2f), new Rectangle(list[i][1] - list[i][2] / 2, list[i][0] - list[i][3] / 2, list[i][2], list[i][3]));
                    g.DrawString((i + 1).ToString(), new Font("Times New Roman", 6), new SolidBrush(Color.Black), new PointF(list[i][1] - list[i][2] / 2 - 5, list[i][0] - 4));
                    JObject obj = new JObject();
                    obj.Add("序号", (i + 1));
                    obj.Add("坐标X", list[i][1] * 2 + 880);
                    obj.Add("坐标Y", list[i][0] * 10);
                    obj.Add("宽度", list[i][2] * 2);
                    obj.Add("高度", list[i][3] * 10);
                    obj.Add("面积", list[i][4] * 2 * 10);
                    reportParaqms.details.Add(obj);
                }
                SqlHelper.SaveUltraReport(FileHelper.qrCode, JsonConvert.SerializeObject(reportParaqms));
                LogManager.Info.WriteLog("[C扫] 保存报告到DB:完成");
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"[C扫] 保存报告到DB、绘制图像:失败，错误内容：{ex}");
            }

        }


        /// <summary>
        /// 写入到csv文件
        /// </summary>
        private void WriteToCsv(string path)
        {
            try
            {
                using (FileStream fs = new FileStream(path, FileMode.OpenOrCreate))
                using (StreamWriter writer = new StreamWriter(fs))
                {
                    writer.Write(sb.ToString());
                }
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"超声波数据写入CSV文件失败，错误内容:{ex.Message}");
            }
        }

        /// <summary>
        /// 拷贝超声波 的csv 图片文件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="e"></param>
        private void ReadUltraData(object sender, EventArgs e)
        {
            Task.Run(() =>
            {
                try
                {
                    WriteToCsv(FileHelper.UltraCsv_APath());
                    DDUltraMain dDUltra = new DDUltraMain(UltrsPath.ultraFile);
                    dDUltra.mBRedisClient = mBRedisClient_Chaoshengbo;
                    if (!dDUltra.ScanProcess(out string ex))            //超声波主函数
                    {
                        LogManager.Error.WriteLog($"超声波数据 绘制图形,计算缺陷失败,错误内容：{ex}");
                        return;
                    }
                    if (Report != null && Report.coord != null && Report.b_isrecheck)
                    {
                        FileHelper.UltraIndex = $"2D_{Report.coord.CurrentImgNum}_x坐标{Report.coord.Xmm}y坐标{Report.coord.Ymm}";
                    }
                    else if (Report != null && Report.coordinates != null && !Report.b_isrecheck)
                    {
                        FileHelper.UltraIndex = $"3D_{Report.coordinates.CurrentImgNum}_x坐标_{Report.coordinates.x}_y坐标_{Report.coordinates.y}";
                    }

                    FileHelper.CopyFile(UltrsPath.ultraFile, FileHelper.UltraPath());

                    if (File.Exists(FileHelper.UltraImgPath()))
                    {
                        using (var fs = new FileStream(FileHelper.UltraImgPath(), FileMode.Open))
                        {
                            pb_chromatogram.Image = Image.FromStream(fs);
                            LogManager.Info.WriteLog(fs.Name);
                            fs.Close();
                            fs.Dispose();
                        }
                        //

                    }

                    if (File.Exists(FileHelper.UltraCsv_APath()))
                    {
                        //共享csv文件
                        FileInfo file = new FileInfo(FileHelper.UltraCsv_APath());

                        //D:\restrule\share\P10HT200201002\Ultra\_mData.csv

                        //要存的路径
                        var mes = $@"{MesPath}{FileHelper.qrCode}\Ultra";

                        if (!Directory.Exists(mes))
                        {
                            Directory.CreateDirectory(mes);
                        }
                        var CopeFilePath = $@"{mes}\{file.Name}";

                        var newCopyFilePath = $@"D:\restrule\share\{FileHelper.qrCode}\Ultra\{file.Name}";

                        file.CopyTo(CopeFilePath, true);

                        //D:\restrule\share\P10HT200201002\Ultra\Cscan.bmp

                        //共享超声波图像
                        FileInfo file2 = new FileInfo(FileHelper.UltraImgPath());

                        var CopeImgPath = $@"{mes}\{file2.Name}";

                        var newCopeImgPath = $@"D:\restrule\share\{FileHelper.qrCode}\Ultra\{file2.Name}";

                        file2.CopyTo(CopeImgPath, true);

                        //缺陷报告
                        var aDeflistData = string.Empty;
                        if (File.Exists(FileHelper.UltraDeflistCsvPath()))  //解析 超声波缺陷坐标
                        {
                            var DefilstData = HKING.FileHelp.ReadFileDataAll(Help.FileHelper.UltraDeflistCsvPath());
                            ReportParaqms reportParaqms = new ReportParaqms();
                            reportParaqms.details = new JArray();
                            //var Namesp = DefilstData[0].Split(',');
                            var Namesp = "x,y,width,height,area".Split(',');

                            for (int i = 0; i < DefilstData.Length; i++)
                            {
                                JObject obj = new JObject();
                                var Datasp = DefilstData[i].Split(',');
                                for (int j = 0; j < Namesp.Length; j++)
                                {
                                    obj.Add(Namesp[j], Datasp[j]);
                                }
                                reportParaqms.details.Add(obj);
                            }
                            aDeflistData = JsonConvert.SerializeObject(reportParaqms);
                        }

                        //保存超声波文件和图像文件和缺陷报告到数据库
                        SqlHelper.SaveWave(FileHelper.qrCode, newCopyFilePath, aDeflistData, newCopeImgPath);
                    }

                    if (Report != null && (Report.coord != null || Report.coordinates != null))
                    {
                        Report.ThreadReadExample(FileHelper.UltraImgPath(), FileHelper.UltraCsv_APath());
                    }
                }
                catch (Exception ex)
                {
                    LogManager.Error.WriteLog($"超声波数据读取失败,错误内容：{ex.Message}");
                }
                Console.WriteLine();
            });
        }

        /// <summary>
        /// 色谱图显示到界面
        /// </summary>
        /// <param name="bmp"></param>
        private void DispPicVec(Bitmap bmp)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() =>
                {

                    pb_chromatogram.Image = bmp;
                    pb_chromatogram.Size = new Size(pb_chromatogram.Width, 4 * bmp.Height);
                    pb_chromatogram.SizeMode = PictureBoxSizeMode.StretchImage;
                    pb_chromatogram.Invalidate();
                    pb_chromatogram.Show();

                }));
            }
            else
            {

                pb_chromatogram.Image = bmp;
                pb_chromatogram.Size = new Size(pb_chromatogram.Width, 2 * bmp.Height);
                pb_chromatogram.SizeMode = PictureBoxSizeMode.StretchImage;
                pb_chromatogram.Invalidate();
                pb_chromatogram.Show();

            }
        }

        private async void ScanRuningDispLine()
        {
            await Task.Run(/*async*/ () =>
            {
                Bitmap bmp = null;
                while (ifScanOn && nLoop < nCirs)
                {
                    var task2 =/*await*/ Task.Run(() =>
                    {
                        if (mBRedisClient_Chaoshengbo.GetListLength("image").Content >= startOffset + mLen * (nLoop + 1))
                        {
                            var listm = mBRedisClient_Chaoshengbo.ListRange("image", startOffset + mLen * nLoop, startOffset + mLen * (nLoop + 1) - 1).Content.ToList();
                            bmp = VecToImage(ref listm, nLoop % 2 == 1 ? 0 : 1);
                            DispPicVec(bmp);
                            nLoop = nLoop + 1;
                        }
                    });
                    Thread.Sleep(500);
                }
                if (nLoop >= nCirs)
                {
                    if (0 < ListToTiffandDetect(ref lists, out List<float[]> deflist))
                    {

                        DrawBboxToImage(ref bmp, FileHelper.UltraCsv_APath());
                    }

                }

            });

        }

        /// <summary>
        /// 读取csv 曲线显示  并保存到数据库
        /// </summary>
        /// <param name="img"></param>
        /// <param name="csvfile"></param>
        private void DrawBboxToImage(ref Bitmap img, string csvfile)
        {
            List<int[]> list = new List<int[]>();
            if (new FileInfo(csvfile).Exists)
            {
                using (FileStream fs = new FileStream(csvfile, FileMode.Open, FileAccess.Read))
                {
                    using (StreamReader sr = new StreamReader(fs))
                    {
                        while (!sr.EndOfStream)
                        {
                            string line = sr.ReadLine();
                            string[] substrs = line.Split(',');
                            int[] array = new int[substrs.Length];
                            array[0] = (int)(Double.Parse(substrs[0])/* / pixdim[1]*/);//row
                            array[1] = (int)(Double.Parse(substrs[1])/* / pixdim[0]*/);//col
                            array[2] = (int)(Double.Parse(substrs[2]) /*/ pixdim[1]*/);//width
                            array[3] = (int)(Double.Parse(substrs[3]) /*/ pixdim[0]*/);//height
                            array[4] = (int)(Double.Parse(substrs[4]) /*/ pixdim[0] / pixdim[1]*/);//width
                            if ((array[2] <= array[3] && array[2] > 2) || (array[2] >= array[3] && array[3] > 2))
                            {
                                list.Add(new int[] { array[0], array[1], array[2], array[3], array[4] });
                            }
                        }
                    }
                }
            }
            if (list.Count > 0)
            {

                SaveUltra(list, img);
                pb_chromatogram.Image = img;
                pb_chromatogram.Show();

            }
        }
        private int ListToTiffandDetect(ref List<List<int>> src, out List<float[]> outlist)
        {
            outlist = new List<float[]>();
            HImage m_himg = new HImage(/*"uint2", 300, 104*/);
            m_himg.GenImageConst("uint2", mLen, nCirs);//104
            for (int i = 0; i < lists.Count; i++)
            {
                for (int j = 0; j < mLen; j++)
                {
                    m_himg.SetGrayval(i, j, lists[i][j]);
                }
            }
            int[] rect1 = new int[4] { 1, 94, 50, 227 };// 52H:{ 1, 44, 100, 177 }
            int[] rect2 = new int[4] { 1, 237, 50, 282 };//52H:{ 1, 187, 100, 232 }
            DetectRegionOnlyHeat(ref m_himg, rect1, out List<float[]> outlist1);
            DetectRegionOnlyHeat(ref m_himg, rect2, out List<float[]> outlist2);
            outlist.AddRange(outlist1);
            outlist.AddRange(outlist2);
            FileHelper.UltraIndex = Global.GetGuid();
            using (FileStream fs = new FileStream(FileHelper.UltraCsv_APath(), FileMode.Append, FileAccess.Write))
            {
                using (StreamWriter sw = new StreamWriter(fs))
                {
                    for (int i = 0; i < outlist.Count; i++)
                    {
                        string line = outlist[i][0].ToString() + ","
                                     + outlist[i][1].ToString() + ","
                                     + outlist[i][2].ToString() + ","
                                     + outlist[i][3].ToString() + ","
                                     + outlist[i][4].ToString();
                        sw.WriteLine(line);
                    }
                }
            }
            return outlist.Count;
        }
        /// <summary>
        /// halcon 计算缺陷坐标
        /// </summary>
        /// <param name="img"></param>
        /// <param name="rect"></param>
        /// <param name="outlist"></param>
        private void DetectRegionOnlyHeat(ref HImage img, int[] rect, out List<float[]> outlist)
        {
            outlist = new List<float[]>();
            if (null != img)
            {
                HOperatorSet.GenRectangle1(out HObject ho_rect, rect[0], rect[1], rect[2], rect[3]);
                HOperatorSet.ReduceDomain(img, ho_rect, out HObject ho_imgRed);

                HOperatorSet.BinaryThreshold(ho_imgRed, out HObject ho_region, "max_separability", "dark", out HTuple hv_UsedThreshold);
                HOperatorSet.Connection(ho_region, out HObject ho_Connection);
                HOperatorSet.SelectShape(ho_Connection, out HObject ho_Select, "area", "and", 10, 9999);
                HOperatorSet.AreaCenter(/*(HRegion)hr_Select*/ho_Select, out HTuple hv_areas, out HTuple hv_rows, out HTuple hv_cols);
                HOperatorSet.HeightWidthRatio(/*(HRegion)hr_Select*/ho_Select, out HTuple hv_heights, out HTuple hv_widths, out HTuple hv_ratios);
                for (int i = 0; i < hv_rows.TupleLength(); i++)
                {
                    float[] _arr = new float[5] {(float)hv_rows.TupleSelect(i).D,
                                                 (float)hv_cols.TupleSelect(i).D,
                                                 (float)hv_widths.TupleSelect(i).D,
                                                 (float)hv_heights.TupleSelect(i).D,
                                                 (float)hv_areas.TupleSelect(i).D};
                    outlist.Add(_arr);
                }
            }
        }

        ConfigParam mconfigParam;
        List<List<int>> lists;
        private Bitmap VecToImage(ref List<string> src, int ifOdd)  //odd-even Parity
        {
            List<int> one = new List<int>();
            if (1 == ifOdd)
            {
                for (int i = src.Count - mLen; i < src.Count; i++)
                {
                    int grayValue = Int32.Parse(src[i]) /*> mconfigParam.colorMap ? mconfigParam.colorMap : Int32.Parse(src[i])*/;
                    one.Add(Math.Abs(grayValue));
                }
            }
            else
            {
                for (int i = 0; i < mLen; i++)
                {
                    int grayValue = Int32.Parse(src[mLen - i - 1]) /*> mconfigParam.colorMap ? mconfigParam.colorMap : Int32.Parse(src[mLen - i - 1])*/;
                    one.Add(Math.Abs(grayValue));  //above: i or mLen - i - 1
                }
            }
            lists.Add(one);
            Bitmap bmp = new Bitmap(mLen, lists.Count);
            for (int i = 0; i < lists.Count; i++)
            {
                for (int j = 0; j < mLen; j++)
                {
                    //--------------------------------------------------------------
                    int rgbv = Convert.ToInt32(255.0 / mconfigParam.colorMap * (lists[i][j] > mconfigParam.colorMap ? mconfigParam.colorMap : lists[i][j]));
                    int[] rgb3 = PGrayToColor(rgbv);
                    //SolidBrush brush = new SolidBrush(Color.FromArgb(rgb3[2], rgb3[1], rgb3[0]));
                    //--------------------------------------------------------------
                    //int temp = lists[i][j];
                    Color color;
                    if (cBxColorMapInverse.Checked)
                    {
                        color = Color.FromArgb(rgb3[0], rgb3[1], rgb3[2]);
                    }
                    else
                    {
                        color = Color.FromArgb(rgb3[2], rgb3[1], rgb3[0]);
                    }

                    //bmp.SetPixel(0 == ifOdd ? i : mLen - i - 1, 0, color);
                    bmp.SetPixel(j, i, color);
                }
            }

            return bmp;
        }


        public int[] PGrayToColor(int Gray)
        {
            int[] rgb = new int[3];
            int R = 0, G = 0, B = 0;
            //B = P[0];
            //G = P[1];
            //R = P[2];
            byte temp = (byte)(Gray * 0.114 + Gray * 0.587 + Gray * 0.299);
            if (temp >= 0 && temp <= 63)
            {
                R = 0;
                G = (byte)(254 - 4 * temp);
                B = (byte)255;
            }
            if (temp >= 64 && temp <= 127)
            {
                R = 0;
                G = (byte)(4 * temp - 254);
                B = (byte)(510 - 4 * temp);
            }
            if (temp >= 128 && temp <= 191)
            {
                R = (byte)(4 * temp - 510);
                G = (byte)(255);
                B = (byte)0;
            }
            if (temp >= 192 && temp <= 255)
            {
                R = (byte)255;
                G = (byte)(1022 - 4 * temp);
                B = (byte)0;
            }
            rgb[0] = B;
            rgb[1] = G;
            rgb[2] = R;
            return rgb;

        }
    }

    public struct ConfigParam
    {
        public int doorLow;
        public int doorHight;
        public int colorMap;
        public int AThre;
        public string sockRsvA;
        public string sockRsvC;
        public string KeyAwav/* = awav*/;
        public string KeyImage/* = iamge*/;
        public string KeyCoord/* = coord*/;
        public string KeyDwav/* = adef*/;
        public string KeyDImg/* = def*/;
        public string plcStartStop;/* = D961*/

    }
}
