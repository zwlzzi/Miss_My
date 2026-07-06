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

        /// <summary>
        ///  链接内壁 外壁 2D相机
        /// </summary>
        private void ConnectInner2DCamera()
        {
            try
            {
                if (WallCamera != null)
                {
                    WallCamera.CameraCallBackHander -= FlshImageBitmap;
                    WallCamera.CameraClear();
                    WallCamera = new HikCamera();
                }
                B_OneWallImg = true;
                string SerialNumber = IniAPI.INIGetStringValue(Global.IniPath, "cam", "SN", "");
                string ExposureTime = IniAPI.INIGetStringValue(Global.IniPath, "cam", "EX", "");
                WallCamera.InitialCam(SerialNumber, float.Parse(ExposureTime));
                // WallCamera.SetImageBuffer((UInt32)2);
                WallCamera.SetExposureTime(float.Parse(ExposureTime));
                WallCamera.SetTriggerMode(true);
                WallCamera.SetTriggerSource(MyCamera.MV_CAM_TRIGGER_SOURCE.MV_TRIGGER_SOURCE_LINE0);

                WallCamera.RegisterExceptionCallBack(new MyCamera.cbExceptiondelegate((uint no, IntPtr ptr) =>
                {
                    LogManager.Error.WriteLog($"相机异常：{no}");
                }), Handle);

                WallCamera.CameraCallBackHander += FlshImageBitmap;

                LogManager.Info.WriteLog("链接内壁2D相机成功");
                //WallHikGrabThread();
                HandleImgWall();
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog("链接内壁2D相机失败:" + ex.Message);
                MessageBox.Show("链接内壁2D相机失败:" + ex.Message);
            }
            try
            {
                if (OutWallCamera != null)
                {
                    OutWallCamera.CameraCallBackHander -= FlshOutAllImageBitmap;
                    OutWallCamera.CameraClear();
                    OutWallCamera = new HikCamera();
                }
                isFirst = true;
                string SerialNumber2 = IniAPI.INIGetStringValue(Global.IniPath, "cam", "SN2", "");
                string ExposureTime2 = IniAPI.INIGetStringValue(Global.IniPath, "cam", "EX2", "");
                OutWallCamera.InitialCam(SerialNumber2, float.Parse(ExposureTime2));
                OutWallCamera.SetExposureTime(float.Parse(ExposureTime2));
                OutWallCamera.SetTriggerMode(true);
                OutWallCamera.SetTriggerSource(MyCamera.MV_CAM_TRIGGER_SOURCE.MV_TRIGGER_SOURCE_LINE0);

                OutWallCamera.RegisterExceptionCallBack(new MyCamera.cbExceptiondelegate((uint no, IntPtr ptr) =>
                {
                    LogManager.Error.WriteLog($"相机异常：{no}");
                }), Handle);

                OutWallCamera.CameraCallBackHander += FlshOutAllImageBitmap;
                LogManager.Info.WriteLog("链接外壁2D相机成功");
                //
                //OutWallHiKGrabThread();
                HandleImgOutWall();
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog("链接外壁2D相机失败:" + ex.Message);
                MessageBox.Show("链接外壁2D相机失败:" + ex.Message);
            }
        }
        #region 海康软触发

        /// <summary>
        /// 拍照信号
        /// </summary>
        private short _LastGrabSignal = -1;

        /// <summary>
        /// 内壁软触发拍照线程
        /// </summary>
        private void WallHikGrabThread()
        {
            WallCamera.SetTriggerSource(MyCamera.MV_CAM_TRIGGER_SOURCE.MV_TRIGGER_SOURCE_SOFTWARE);
            WallTriggerThread = new Thread(() =>
            {
                OperateResult<short> data;
                while (Global.IsWorking)
                {
                    try
                    {
                        data = mInovancePLC.ReadInt16(PlcDB.内壁_请求拍照信号);
                        if (data.IsSuccess && data.Content != _LastGrabSignal)
                        {
                            if ((data.Content == 1) && WallCamera != null && WallCamera.isConnected)
                            {
                                LogManager.Info.WriteLog($"收到内壁拍照请求信号，当前要拍照的2D图片序号:{ImgLenCount}");
                                WallCamera.TriggerOnce();
                            }
                            _LastGrabSignal = data.Content;
                        }
                        else
                        {
                            Thread.Sleep(10);
                        }
                    }
                    catch (Exception ex)
                    {
                        LogManager.Error.WriteLog($"外壁2D相机触发失败，错误内容:{ex}");
                    }
                }
            });
            WallTriggerThread.IsBackground = true;
            WallTriggerThread.Start();
        }
        short _LastOutWallGrabSignal = -1;
        /// <summary>
        /// 外壁软触发拍照线程
        /// </summary>
        private void OutWallHiKGrabThread()
        {
            OutWallCamera.SetTriggerSource(MyCamera.MV_CAM_TRIGGER_SOURCE.MV_TRIGGER_SOURCE_SOFTWARE);
            OutWallTriggerThread = new Thread(() =>
            {
                OperateResult<short> data;
                while (Global.IsWorking)
                {
                    try
                    {
                        data = mInovancePLC.ReadInt16(PlcDB.外壁_请求拍照信号);
                        if (data.IsSuccess && data.Content != _LastOutWallGrabSignal)
                        {
                            if ((data.Content == 1) && OutWallCamera != null && OutWallCamera.isConnected)
                            {
                                LogManager.Info.WriteLog($"收到内壁拍照请求信号");
                                OutWallCamera.TriggerOnce();
                            }
                            _LastOutWallGrabSignal = data.Content;
                        }
                        else
                        {
                            Thread.Sleep(10);
                        }
                    }
                    catch (Exception ex)
                    {
                        LogManager.Error.WriteLog($"外壁2D相机触发失败，错误内容:{ex}");
                    }

                }
            });
            OutWallTriggerThread.IsBackground = true;
            OutWallTriggerThread.Start();
        }


        #region 2D采集

        #region 内壁2D处理

        private int imgcount = 1;//总数量

        /// <summary>
        /// 单行拍照次数
        /// </summary>
        private int ImgLenCount = 1;//方向

        /// <summary>
        ///  第一次链接内壁相机会收到一张图像，不作处理
        /// </summary>
        private bool B_OneWallImg = true;

        int TrggerOk = 0;

        private void SendPlcTrgger()
        {
            if (TrggerOk == 2)
            {
                TrggerOk = 0;
                Thread.Sleep(1000);
                mInovancePLC.Write(PlcDB.拍照完成信号, (short)1);
                LogManager.Info.WriteLog($"拍照完成信号已发！！");
            }
        }
        /// <summary>
        /// 接收内壁2D内壁图片
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="data"></param>
        public void FlshImageBitmap(object sender, MyCamera.MV_SAVE_IMG_TO_FILE_PARAM data)
        {
            try
            {
                if (B_OneWallImg || FileHelper.imgLenNum > formula_Field.筒体旋转次数)
                {
                    B_OneWallImg = false;
                    return;
                }
                int wall = ImgLenCount;
                int len = FileHelper.imgLenNum;
                Task.Run(() =>
                {
                    mRedisClient.WriteKey(RedisDefine.Key_当前步序, "2D拍照");
                    var imgObj = new SaveImgQueueObj()
                    {
                        FilePath = FileHelper.FileTimePath2DOriginalLen() + "\\" + wall.ToString().PadLeft(2, '0') + ".jpg",
                        Img = data,
                        Total = imgcount,
                        Index_Y = len,
                        Index_X = wall
                    };
                    ImgWallQueueObjs.Enqueue(imgObj);
                });
                if (ImgLenCount == formula_Field.内壁拍照次数2D)
                {
                    ImgLenCount = 0;
                    TrggerOk += 1;
                    SendPlcTrgger();
                }
                imgcount++;
                ImgLenCount++;
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"内壁:2D图片添加到队列失败，序号为{FileHelper.imgLenNum}:第{ImgLenCount}张,错误内容为{ex.Message}");
            }
        }
        /// <summary>
        /// 内壁单组2D视觉检测
        /// </summary>
        /// <param name="cameraCount"></param>
        private void Hander2DX(int cameraCount)
        {
            mRedisClient.WriteKey(RedisDefine.Key_当前步序, "2D检测");
            NewDD2.ImgParams = new double[11] { 64, formula_Field.内壁拍照次数2D, formula_Field.筒体旋转次数, 65, 43, 153, 0.0625, 160.5, 2.5, 1, 3 };   //tang0417 +  //可加入 配方  formula_Field
            _defparms.rectangularity = new float[2] { 0.6F, 1.0F };
            _defparms.hgt_wid_ratio = new float[2] { 0.6F, 1.5F };
            _defparms.dimsOut = new float[2] { 1.5F, 0.0F };
            NewDD2.GetDefParams = _defparms;
            Task.Run(() =>
            {
                try
                {
                    string fileName = Path.Combine(FileHelper.FileTimePath2DOriginal(), $"L{cameraCount.ToString().PadLeft(2, '0')}");
                    //NewDD2.DoAction(hWindowControl1.HalconWindow, fileName, out int[] defoet, out double[] cate);

                    NewDD2.DD2DdetectX(hWindowWall.HalconWindow, cameraCount, fileName, out List<Defect2Dinfo> defectinfos, out bool ifOK);  //tang0417 替换Do Action
                    if (ifOK)
                    {
                        LogManager.Info.WriteLog($"2D内壁 X方向拼接成功");
                        ImgWallAllYIndex.Add(Path.Combine(fileName, Global.tileX));
                        cb_imgYAllindex.BeginInvoke(new ThreadStart(() =>
                        {
                            cb_imgYAllindex.Items.Add($"Y{cameraCount}");
                            cb_imgYAllindex.SelectedIndex = cb_imgYAllindex.Items.Count - 1;
                        }));

                        Results2DX.AddRange(defectinfos);  //tang0417 +

                        m_FrmReports.ControlsAddImg2D(defectinfos);
                    }
                }
                catch (Exception ex)
                {
                    LogManager.Error.WriteLog($"2D内壁 X方向拼接失败：{ex}");
                }
            });
        }

        /// <summary>
        /// 获得绝热层尾部尺寸
        /// </summary>
        /// <param name="dir"></param>
        /// <returns></returns>
        public double GetMeasureDistanceEndFace(string dir)
        {
            List<double> dists = new List<double>();
            DirectoryInfo[] subdirs = new DirectoryInfo(dir).GetDirectories();
            /////////////////////////////////////////////////每一列 处理
            for (int i = 0; i < subdirs.Length; i++)
            {
                double ret = MeasureDistanceEndFace(subdirs[i].FullName);
                if (ret > 0)
                {
                    dists.Add(ret);
                }

            }
            /////////////////////////////////////////////////12列运行完，处理一下
            dists.Sort();
            double distance = dists[6];
            return distance;
        }

        /// <summary>
        /// 计算绝热层尾部尺寸
        /// </summary>
        /// <param name="dir"></param>
        /// <returns></returns>
        private double MeasureDistanceEndFace(string dir)
        {
            double distance = 0;
            try
            {
                //HOperatorSet.ListFiles((HTuple)dir, (HTuple)"files", out HTuple files);
                //hv_Files.Dispose();
                //HOperatorSet.ReadImage(out HObject himg,@"F:\2d\Wall1\Wall\original\L00\12.jpg");
                HOperatorSet.ListFiles(dir, "files", out HTuple files);
                string files5 = files.TupleSelect(5).S;
                int[] rect1 = new int[] { 800, 2800, 2200, 3700 };
                int[] thre1 = new int[] { 0, 100 };
                int[] rect2 = new int[] { 800, 2200, 2200, 2600 };
                int[] thre2 = new int[] { 200, 255 };

                int ret1 = NewDD2.MeasurePositon(files.TupleSelect(11), rect1, thre1, 0, out double[] outdata1); //12.jpg
                int ret2 = NewDD2.MeasurePositon(files.TupleSelect(12), rect2, thre2, 0, out double[] outdata2); //13.jpg
                if (0 == ret1 && 0 == ret2)
                {
                    distance = (outdata2[3] - outdata1[1] + 4096) * (46.0 / 3177.0) /*+ 84.0*/;  // 像素65/4096，  plc间距 84 要调整
                }
            }
            catch (Exception ex)
            {
                distance = -1;
                LogManager.Error.WriteLog($"计算绝热层尾部尺寸失败：{ex}");
            }
            return distance;
        }
        /// <summary>
        /// 内壁2D整体拼接
        /// </summary>
        private void Hander2DY()
        {
            mRedisClient.WriteKey(RedisDefine.Key_当前步序, "2D拼接");

            Task.Run(() =>
            {
                try
                {
                    string[] sub = new string[formula_Field.筒体旋转次数];
                    for (int i = 0; i < formula_Field.筒体旋转次数; i++)
                    {
                        sub[i] = $"L{(i).ToString().PadLeft(2, '0')}";
                    }
                    var sourceDirPath = FileHelper.FileTimePath2DOriginal();
                    var destFilePath = FileHelper.FileTimePath2DOAllImg();
                    LogManager.Info.WriteLog($"开始拼接全图, sourceDirPath:{sourceDirPath}, destFilePath:{destFilePath}, dirs:{String.Join(",", sub)}");
                    //ewDD2.DoActionAll(hWindowControl6.HalconWindow, sourceDirPath, destFilePath, sub, out Diam2Dall);
                    NewDD2.DD2DdetectY(hWindowwallAll.HalconWindow, sourceDirPath, sub, destFilePath, out double[] Dim2D, out bool ifOK1); //tang0417 替换DoActionAll
                    LogManager.Info.WriteLog($"拼接完成, Diam2Dall:{string.Join(",", Diam2Dall)}");

                    SqlHelper.SaveSqlImg(FileHelper.qrCode, Range.Check2D, 1, FileHelper.FileTimePath2DOAllImg());

                    HOperatorSet.ReadImage(out HObject image, destFilePath + ".jpg");
                    HalconHelp.ImageFitWindow(image, hWindowwallAll.HalconWindow, true);

                    //2d

                    TieFu();
                    try
                    {

                        //SqlHelper.Save2DefectImg(FileHelper.qrCode, "full", "jpg", destFilePath + ".jpg");
                        SqlHelper.Save2DefectImg(FileHelper.qrCode, "inner_full", "jpg", destFilePath + ".jpg");
                    }
                    catch (Exception ex)
                    {
                        LogManager.Error.WriteLog($"保存拼接完整的2D图失败:{ex.Message}");
                    }
                    //  BaseHole to reLocate(0,0)  tang0530
                    int holeindex = System.Convert.ToInt32(NewDD2.ImgParams[9]) - 1;
                    string thisfiledir = Path.Combine(sourceDirPath, sub[holeindex]); // "\L00\"
                    NewDD2.computeBaseHole(thisfiledir/*, out double[] baseCenter*/);
                    /*
                                        Global.Range1 range = new Range1();
                                        range.R8 = (float)GetMeasureDistanceEndFace(FileHelper.FileTimePath2DOriginal());

                                        m_FrmReports.showData(range);*/
                    //保存报告


                    var listresult = NewDD2.defectTrans(Results2DX);   //tang0417 +纯计算
                    Results2DX.Clear();
                    listresult.Distinct().GroupBy(u => u.Xmm).Select(c => c.First()).ToList();
                    Results2DX.AddRange(listresult);
                    ReportParaqms reportParaqms = new ReportParaqms();
                    reportParaqms.details = new JArray();
                    foreach (var item in Results2DX)
                    {
                        JObject obj = new JObject();
                        obj.Add("图片序号", $"{item.CurrentImgNum + 1}");
                        obj.Add("缺陷坐标", $"X坐标:{item.Xmm},Y坐标:{item.Ymm}");
                        reportParaqms.details.Add(obj);
                    }
                    SqlHelper.SaveReport(FileHelper.qrCode, "2d", JsonConvert.SerializeObject(reportParaqms));
                    //把2D检测坐标写到Redis
                    string param = JsonConvert.SerializeObject(Results2DX);
                    mRedisClient.ListLeftPush(Redis_CamResult2D, param);
                    m_FrmReports.ControlsAdd2D(Results2DX);
                }
                catch (Exception ex)
                {
                    LogManager.Error.WriteLog($"2D Y方向拼接失败：{ex.ToString()}");
                }

            });
        }

        #endregion 内壁2D处理

        #region 外壁2D处理

        private int imgoutallcount = 1;//总数量
        private int ImgoutallLenCount = 1;//方向
        private bool OcrStatus = true;

        private bool isFirst = true;

        public void FlshOutAllImageBitmap(object sender, MyCamera.MV_SAVE_IMG_TO_FILE_PARAM data)
        {
            if (isFirst || FileHelper.imgLenNum > formula_Field.筒体旋转次数)
            {
                isFirst = false;
                return;
            }
            /* int WritePlc = 0;
             send:
             var Trgger = mInovancePLC.Write(PlcDB.外壁_请求拍照信号完成, (short)1);
             if (!Trgger.IsSuccess && WritePlc <= 3)
             {
                 WritePlc++;
                 LogManager.Error.WriteLog($"外壁:2D图片发送给PLC 拍照完成信号失败，序号为{FileHelper.imgOutLenNum}:第{imgoutallcount}张,错误内容为{Trgger.Message}");
                 goto send;
             }
             Thread.Sleep(100);
             mInovancePLC.Write(PlcDB.外壁_请求拍照信号完成, (short)0);*/
            if (OcrStatus)   // OCR 识别
            {
                try
                {

                    string imgpath = $@"E:\OCR\{DateTime.Now.ToString("yy-MM-dd-HH-mm-ss")}.jpg";
                    OutWallCamera.SaveImage(imgpath, data);
                    var img = HalconHelp.ReadImage(imgpath);
                    OcrImgFashHander(null, img);
                    OcrStatus = false;
                }
                catch (Exception ex)
                {
                    //产品码为空的情况
                    mRedisClient.WriteKey(RedisDefine.Key_产品码, string.Empty);
                    //mRedisClient.WriteKey(RedisDefine.Key_产品码, m_FrmReports.emptyCode);
                    Form1.mRedisClient.WriteKey(RedisDefine.Key_空耦状态, "待机");
                    LogManager.Error.WriteLog($"Ocr 识别失败，错误内容：{ex.Message}");
                    return;
                }
                return;
            }
            try
            {
                int outwall = ImgoutallLenCount;
                int len = FileHelper.imgOutLenNum;
                Task.Run(() =>
                {
                    var ImgObj = new SaveImgQueueObj()
                    {
                        FilePath = FileHelper.FileTimePath2DOOutWallLen() + "\\" + outwall.ToString().PadLeft(2, '0') + ".jpg",
                        Img = data,
                        Total = imgoutallcount,
                        Index_X = outwall,
                        Index_Y = len,
                    };
                    ImgOutWallQueueObjs.Enqueue(ImgObj);
                });
                if (ImgoutallLenCount == formula_Field.外壁拍照次数2D)
                {
                    ImgoutallLenCount = 0;//0
                    //FileHelper.imgOutLenNum += 1;
                    TrggerOk += 1;
                    SendPlcTrgger();
                }
                imgoutallcount++;
                ImgoutallLenCount++;
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"外壁:2D图片保存失败，序号为{FileHelper.imgOutLenNum}:第{imgoutallcount}张,错误内容为{ex.Message}");
            }
        }

        #endregion 外壁2D处理

        #endregion
        #endregion

        #region 队列保存图片

        #region 内壁
        object wallObj = new object();
        private void HandleImgWall()
        {
            Thread thread = new Thread(() =>
            {
                while (Global.IsWorking)
                {
                    lock (wallObj)
                    {
                        try
                        {
                            var obj = new SaveImgQueueObj();
                            if (ImgWallQueueObjs.Count > 0)
                            {
                                bool QueStatus = ImgWallQueueObjs.TryDequeue(out obj);
                                if (QueStatus)
                                {
                                    WallCamera.SaveImage(obj.FilePath, obj.Img);

                                    LogManager.Info.WriteLog($"内壁:2D保存, imgSavePath:{obj.FilePath}");
                                    // HOperatorSet.WriteImage(image, "jpg", 0, imgSavePath);
                                    ImgWallIndex.Add(obj.FilePath);
                                    cb_imgXWallindex.BeginInvoke(new ThreadStart(() =>
                                    {
                                        cb_imgXWallindex.Items.Add($"Y{ obj.Index_Y}-{obj.Index_X.ToString().PadLeft(2, '0')}");
                                        cb_imgXWallindex.SelectedIndex = cb_imgXWallindex.Items.Count - 1;
                                    }));
                                    Invoke(new Action(() =>
                                    {
                                        labInCameraNum.Text = $"总数为:{obj.Total} 序号为{obj.Index_Y} X:{obj.Index_X}";
                                    }));
                                    if (obj.Index_X == formula_Field.内壁拍照次数2D)
                                    {
                                        try
                                        {
                                            m_FrmReports.Show2dCamera(obj.Index_Y);
                                            Hander2DX(obj.Index_Y);
                                            LogManager.Info.WriteLog($"内壁:2D拼接第{obj.Index_Y}次");
                                        }
                                        catch (Exception ex)
                                        {
                                            LogManager.Error.WriteLog($"内壁:图像处理失败:{ex.Message}");
                                        }
                                        try
                                        {
                                            FileInfo fileInfo = new FileInfo(obj.FilePath);
                                            SqlHelper.Save2DefectImg(FileHelper.qrCode, "inner", "jpg", fileInfo.Directory.FullName + "\\tileX.jpg");
                                            //SqlHelper.Save2DefectImg(FileHelper.qrCode, "part", "jpg", fileInfo.Directory.FullName + "\\tileX.jpg");
                                        }
                                        catch (Exception ex)
                                        {
                                            LogManager.Error.WriteLog($"内壁:保存图片至数据库异常:{ex.Message}");
                                        }

                                        if (obj.Index_Y == formula_Field.筒体旋转次数 - 1)
                                        {
                                            for (int i = 0; i < 11; i++)//不加延时，2D拼接会失败
                                            {
                                                Thread.Sleep(1000);

                                                if (i == 10)
                                                {
                                                    Hander2DY();
                                                }
                                            }
                                        }
                                    }
                                    Thread.Sleep(300);
                                }
                            }
                            else
                            {
                                Thread.Sleep(100);
                            }
                        }
                        catch (Exception ex)
                        {
                            LogManager.Error.WriteLog($"内壁:2D保存错误，错误信息：{ex.Message}");
                        }

                    }
                }
            });
            thread.IsBackground = true;
            thread.Start();
        }

        #endregion 内壁

        #region 外壁
        object OutWallObj = new object();
        private void HandleImgOutWall()
        {
            Thread thread = new Thread(() =>
            {
                while (Global.IsWorking)
                {
                    lock (OutWallObj)
                    {
                        try
                        {
                            var obj = new SaveImgQueueObj();
                            if (ImgOutWallQueueObjs.Count > 0)
                            {
                                bool QueStatus = ImgOutWallQueueObjs.TryDequeue(out obj);
                                if (QueStatus)
                                {
                                    var imgSavePath = FileHelper.FileTimePath2DOOutWallLen() + "\\" + obj.Index_X.ToString().PadLeft(2, '0') + ".jpg";
                                    LogManager.Info.WriteLog($"外壁:2D保存, imgSavePath:{imgSavePath}");

                                    OutWallCamera.SaveImage(imgSavePath, obj.Img);
                                    ImgOutWallIndex.Add(imgSavePath);
                                    cb_imgXOutWallindex.BeginInvoke(new ThreadStart(() =>
                                    {
                                        cb_imgXOutWallindex.Items.Add($"Y{obj.Index_Y}-{obj.Index_X.ToString().PadLeft(2, '0')}");
                                        cb_imgXOutWallindex.SelectedIndex = cb_imgXOutWallindex.Items.Count - 1;
                                    }));

                                    Invoke(new Action(() =>
                                    {
                                        labIntputCameraNum.Text = $"总数为:{obj.Total} 序号为{obj.Index_Y} X:{obj.Index_X}";
                                    }));
                                    if (obj.Index_X == formula_Field.外壁拍照次数2D)
                                    {
                                        try
                                        {
                                            //imgSavePath = FileHelper.FileTimePath2DOOutWallLen() + "\\" + "test.tiff";
                                            OutWall.action(OuthWindow.HalconWindow, hWindowOutwallAll.HalconWindow, FileHelper.FileTimePath2DOutWall(), FileHelper.FileTimePath2DOutWallManual(), FileHelper.FileOutWall2DOAllImg());
                                            //OutWall.action(hWindowControl1.HalconWindow, hWindowOutwallAll.HalconWindow, FileHelper.FileTimePath2DOutWall(), FileHelper.FileOutWall2DOAllImg());
                                            // hWindowControl1
                                        }
                                        catch (Exception ex)
                                        {
                                            LogManager.Error.WriteLog($"外壁:拼接未完成, {ex}");
                                        }
                                    }
                                    //if (obj.Index_X == formula_Field.外壁拍照次数2D && obj.Index_Y == formula_Field.筒体旋转次数 - 1)
                                    //{
                                    //    var sourceDirPath = FileHelper.FileTimePath2DOutWall();
                                    //    var destFilePath = FileHelper.FileOutWall2DOAllImg();
                                    //    现在大屏有外壁一条条的图了
                                    //    HDevelopExport.action(hWindowOutwallAll.HalconWindow, sourceDirPath, destFilePath, out List<Defect2Dinfo> defectdto);

                                    //    SqlHelper.SaveSqlImg(FileHelper.qrCode, Range.CheckOut2D, 1, FileHelper.FileOutWall2DOAllImg());
                                    //    将外壁2D拼接图保存到数据库
                                    //    SqlHelper.Save2DefectImg(FileHelper.qrCode, "outer_full", "jpg", destFilePath + ".jpg");
                                    //}
                                    Thread.Sleep(300);
                                }
                            }
                            else
                            {
                                Thread.Sleep(100);
                            }
                        }
                        catch (Exception ex)
                        {
                            LogManager.Error.WriteLog($"外壁:2D保存失败, 错误内容：{ex.Message}");
                        }

                    }

                }
            });
            thread.IsBackground = true;
            thread.Start();
        }

        #endregion 外壁

        #endregion 队列保存图片
    }
}
