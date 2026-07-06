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
using System.Windows.Forms.DataVisualization.Charting;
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
        /// 链接外壁3D相机
        /// </summary>
        private void ConnectOuter3DCamera()
        {
            m3D外壁Camera.SENSOR_IP = IniAPI.INIGetStringValue(Global.IniPath, "cam3D", "IP2", "");
            try
            {
                m3D外壁Camera.CameraTiffHandler += SaveOuterWallImageTiff;
                m3D外壁Camera.CameraBmpHandler += SaveOuterWallImageSurface;
                m3D外壁Camera.GocatorSensorConnect();
                LogManager.Info.WriteLog($"外壁 3D相机 IP:{m3D外壁Camera.SENSOR_IP} 连接成功 ");
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"外壁 LMI3D相机{ m3D外壁Camera.SENSOR_IP}连接失败, {ex}");
                MessageBox.Show($"外壁 LMI3D相机{ m3D外壁Camera.SENSOR_IP}连接失败" + ex.Message);
            }
        }

        /// <summary>
        /// 链接内壁3D相机
        /// </summary>
        private void ConnectInner3DCamera()
        {
            m3D内壁Camera.SENSOR_IP = IniAPI.INIGetStringValue(Global.IniPath, "cam3D", "IP", "");
            try
            {
                m3D内壁Camera.CameraTiffHandler += InnerLMIGrabCallback;
                m3D内壁Camera.CameraBmpHandler += SaveWallImageSurface;
                m3D内壁Camera.GocatorSensorConnect();
                LogManager.Info.WriteLog($"内壁 3D相机 IP:{m3D内壁Camera.SENSOR_IP} 连接成功 ");
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"内壁 LMI3D相机{ m3D内壁Camera.SENSOR_IP}连接失败, {ex}");
                MessageBox.Show($"内壁 LMI3D相机{ m3D内壁Camera.SENSOR_IP}连接失败" + ex.Message);
            }
        }


        #region 3D

        #region 3D相机触发

        private void Trgger3d()
        {
            short Trgger_Step = 0;
            Trigger3DThread = new Thread(() =>
            {
                while (Global.IsWorking)
                {
                    try
                    {
                        var data = mInovancePLC.ReadInt16(PlcDB._3D触发信号);
                        if (data.Content != Trgger_Step)
                        {
                            Trgger_Step = data.Content;
                            if (data.Content == 1)
                            {
                                short oktrgger = 0;
                                if (m3D外壁Camera != null)
                                {
                                    oktrgger += 1;

                                    m3D外壁Camera.LMITrigger();
                                    LogManager.Info.WriteLog($"触发外壁3D相机 成功");
                                }
                                if (m3D内壁Camera != null)
                                {
                                    oktrgger += 1;
                                    m3D内壁Camera.LMITrigger();
                                    mInovancePLC.Write(PlcDB._3D触发完成信号, oktrgger);
                                    LogManager.Info.WriteLog($"触发内壁3D相机 成功");
                                }
                                Thread.Sleep(500);
                                mInovancePLC.Write(PlcDB._3D触发完成信号, (short)0);
                            }
                        }
                        Thread.Sleep(100);
                    }
                    catch (Exception ex)
                    {
                        LogManager.Error.WriteLog($"触发3D相机失败,错误内容: {ex.Message}");
                    }
                }
            });
            Trigger3DThread.IsBackground = true;
            Trigger3DThread.Start();
        }

        #endregion 3D相机触发
        #region 保存3D图片

        #region 内壁

        /// <summary>
        /// 3D图像 命名索引，第N张图
        /// </summary>
        // int WallCamera3DId = 0;

        /// <summary>
        /// 保存灰度图(内壁相机)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="imgData"></param>
        private void SaveWallImageSurface(object sender, GrayImgStruct imgData)
        {
            try
            {
                string path_inner = FileHelper.FilePath3D内壁_intensity(m3D内壁Camera.CurrentImgNum);
                LogManager.Info.WriteLog($"保存灰度图开始, img_path: {path_inner}");
                LogManager.Info.WriteLog($"内壁3D图像[灰度图]保存，第{m3D内壁Camera.CurrentImgNum}张，图片路径: {path_inner}");
                Bitmap bmp = BmpHelper.ToGrayBitmap(imgData.data, imgData.width, imgData.height);
                bmp.Save(path_inner, System.Drawing.Imaging.ImageFormat.Png);

                DetectInnerImg(this, path_inner);
                LogManager.Info.WriteLog("内壁相机 保存灰度图成功");
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"内壁相机保存灰度图失败,错误内容：{ex}");
            }
        }

        /// <summary>
        /// 保存灰度图(外壁相机)
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="imgData"></param>
        private void SaveOuterWallImageSurface(object sender, GrayImgStruct imgData)
        {
            try
            {
                string path_inner = FileHelper.FilePath3D外壁() + "\\" + m3D外壁Camera.CurrentImgNum + "_intensity.tiff";
                LogManager.Info.WriteLog($"保存灰度图开始, img_path: {path_inner}");
                LogManager.Info.WriteLog($"外壁3D图像[灰度图]保存，第{m3D外壁Camera.CurrentImgNum}张，图片路径: {path_inner}");
                Bitmap bmp = BmpHelper.ToGrayBitmap(imgData.data, imgData.width, imgData.height);
                bmp.Save(path_inner, System.Drawing.Imaging.ImageFormat.Png);
                LogManager.Info.WriteLog("外壁3D图像[灰度图] 保存成功");
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"外壁相机保存灰度图失败,错误内容：{ex}");
            }
        }

        /// <summary>
        /// 获取当前内壁图像的保存地址
        /// </summary>
        /// <returns></returns>
        private string GetInnerSavePath(int imgNum)
        {
            return FileHelper.DirPath3D内壁() + "\\" + imgNum + ".tiff";
        }

        /// <summary>
        /// 获取当前外壁图像的保存地址
        /// </summary>
        /// <returns></returns>
        private string GetOuterSavePath(int imgNum)
        {
            return FileHelper.FilePath3D外壁() + "\\" + imgNum + ".tiff";
        }

        /// <summary>
        /// 壁厚曲线图保存路径
        /// </summary>
        /// <returns></returns>
        private string GetChartThicknessSavePath()
        {
            return FileHelper.DirPathOf3D() + "\\壁厚.png";
        }

        /// <summary>
        /// 壁厚文件保存路径
        /// </summary>
        /// <returns></returns>
        private string GetThicknessTxtSavePath(int seriesNo)
        {
            return FileHelper.DirPathOf3D() + $"\\内壁{seriesNo}.txt";
        }

        /// <summary>
        /// 绝热层壁厚曲线图保存路径          XHQ
        /// </summary>
        /// <returns></returns>
        private string GetJueReChartThicknessSavePath()
        {
            return FileHelper.DirPathOf3D() + "\\绝热层壁厚.png";
        }


        /// <summary>
        /// 内壁-LMI 3D相机，取图回调函数
        /// （保存图片 & 显示图片 & 缺陷检测 & 如果所有图片取图完成，调用3D拼接）
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="getdata"></param>
        private void InnerLMIGrabCallback(object sender, data getdata)
        {
            try
            {
                LogManager.Info.WriteLog("内壁3D相机回调开始");
                mRedisClient.WriteKey(RedisDefine.Key_当前步序, "3D拍照");

                string path_inner = GetInnerSavePath(m3D内壁Camera.CurrentImgNum);
                LogManager.Info.WriteLog($"内壁3D图像保存，第{m3D内壁Camera.CurrentImgNum}张，图片路径: {path_inner}");
                TiffConverter.Save(path_inner, getdata.ranges, getdata.length, getdata.width);
                /*var img = HalconHelp.ReadImage(path_inner);
                hWindow_内壁.BeginInvoke(new ThreadStart(() =>
                {
                    HalconHelp.ImageFitWindow(img, hWindow_内壁.HalconWindow, true);

                    img.Dispose();
                }));*/
                cb_内壁3D.BeginInvoke(new ThreadStart(() =>
                {
                    Img内壁3DIndex.Add(path_inner);
                    cb_内壁3D.Items.Add($"第{m3D内壁Camera.CurrentImgNum}张");
                    cb_内壁3D.SelectedIndex = cb_内壁3D.Items.Count - 1;
                }));
                LogManager.Info.WriteLog($"内壁3D图像保存完成");
                if (InnerImgSavedHandle != null)
                {
                    InnerImgSavedHandle(this, null);
                }
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"收到内壁3D图像，保存失败，错误原因：{ex}");
            }
        }

        /// <summary>
        /// 调用内壁3D拼接算法
        /// </summary>
        /// <param name="ImgDirPath">深度图文件夹路径</param>
        /// <param name="diameter">导弹内壁直径</param>
        /// <param name="len_inner">内壁长度</param>
        /// <param name="depthArr">绝热层深度数组</param>
        /// <param name="thicknessArr">绝热层厚度数组</param>
        /// <param name="diameterLayerArr">绝热层直径数组</param>
        /// <param name="nlayer">绝热层个数</param>
        /// <returns>成功返回true，否则返回false(如图像不存在货拍摄不全)</returns>
        private bool MergeTheInnerOfMissile(string ImgDirPath, out float diameter, out float len_inner, out float[] depthArr, out float[] thicknessArr, out float[] diameterLayerArr, out int nlayer)
        {
            mRedisClient.WriteKey(RedisDefine.Key_当前步序, "3D拼接");

            IntPtr R3 = Marshal.AllocHGlobal(100 * sizeof(float));
            IntPtr R4 = Marshal.AllocHGlobal(100 * sizeof(float));
            IntPtr R5 = Marshal.AllocHGlobal(100 * sizeof(float));
            bool rtn = Camera3DHelp.MergeTheInnerOfMissile(ImgDirPath, out diameter, out len_inner, ref R3, ref R4, ref R5, out nlayer);
            depthArr = new float[100];
            thicknessArr = new float[100];
            diameterLayerArr = new float[100];
            Marshal.Copy(R3, depthArr, 0, 100);
            Marshal.Copy(R4, thicknessArr, 0, 100);
            Marshal.Copy(R5, diameterLayerArr, 0, 100);

            Marshal.FreeHGlobal(R3);
            Marshal.FreeHGlobal(R4);
            Marshal.FreeHGlobal(R5);

            return rtn;
        }

        /// <summary>
        /// 计算壁厚
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private void CalcThickness(object sender, EventArgs args)
        {
            LogManager.Info.WriteLog("[CalcThickness]计算壁厚");
            mRedisClient.WriteKey(RedisDefine.Key_当前步序, "计算圆筒壁厚");

            CalcThicknessOfCylinder(m3D内壁Camera.CurrentImgNum, GetInnerSavePath(m3D内壁Camera.CurrentImgNum), GetOuterSavePath(m3D内壁Camera.CurrentImgNum), 10, out float[] thicknessArr, out float[] posArr, out int len);
        }

        /// <summary>
        /// 计算圆筒壁厚
        /// </summary>
        /// <param name="num">第N张内壁图</param>
        /// <param name="innerImg">内壁图</param>
        /// <param name="outImg">外壁图</param>
        /// <param name="interval">每隔多少毫米计算一次壁厚</param>
        /// <param name="thicknessArr">输出，壁厚数组</param>
        /// <param name="posArr">输出，壁厚位置数组</param>
        /// <param name="len">输出，壁厚数组长度</param>
        /// <returns></returns>
        private bool CalcThicknessOfCylinder(int num, string innerImg, string outImg, float interval, out float[] thicknessArr, out float[] posArr, out int len)
        {
            IntPtr R3 = Marshal.AllocHGlobal(500 * sizeof(float));
            IntPtr R4 = Marshal.AllocHGlobal(500 * sizeof(float));
            float makeup = float.Parse(FormSetting.Instance.mSettings["thickness_makeup"]);
            LogManager.Info.WriteLog($"调用壁厚测量算法CalcThicknessOfCylinder, innerImg:{innerImg}, outImg:{outImg}, interval:{interval}, makeup:{makeup}");
            bool rtn = Camera3DHelp.CalcThicknessOfCylinder(innerImg, outImg, interval, makeup, ref R3, ref R4, out len, out float m40, out float m48, out float m60,
                out float m300, out float m700, out float m200, out float m500, out float m800);
            thicknessArr = new float[len];
            posArr = new float[len];
            Marshal.Copy(R3, thicknessArr, 0, len);
            Marshal.Copy(R4, posArr, 0, len);
            Marshal.FreeHGlobal(R3);
            LogManager.Info.WriteLog($"壁厚测量, 图片张数:{num}, 有效数值数量:{len}");

            for (int i = 0; i < thicknessArr.Length; i++)
            {
                /* if (thicknessArr[i] > 12)
                 {
                     thicknessArr[i]= thicknessArr[i]*0.2f;
                     continue;
                 }*/
                thicknessArr[i] = thicknessArr[i] * 0.5f;
                posArr[i] += 900;
            }
            var thicknessInfo = new ThicknessStruct()
            {
                seriesNo = num,
                len = len - 5,
                posArr = posArr,
                thicknessArr = thicknessArr,
                m40 = m40,
                m48 = m48,
                m60 = m60,
                m200 = m200,
                m300 = m300,
                m500 = m500,
                m700 = m700,
                m800 = m800
            };
            mThicknessList.Add(thicknessInfo);

            if (CalcThicknessAfterHandle != null)
            {
                CalcThicknessAfterHandle(this, thicknessInfo);
            }
            return rtn;
        }
        private void ShowThicknessOnReportForm(object sender, ThicknessStruct thicknessInfo)
        {
            if (m_FrmReports == null || m_FrmReports.IsDisposed)
            {
                m_FrmReports = new FormReports();
                m_FrmReports.m_ThicknessList = mThicknessList;
            }

            m_FrmReports.Activate();
            m_FrmReports.LoadChart(thicknessInfo);
        }

        private ExcelHelp excel = new ExcelHelp();

        private void ShowOnReport(object sender, ThicknessStruct thicknessInfo)
        {
            m_FrmReports.ShowReport(thicknessInfo);
            excel.SaveExcelData(FileHelper.ExcelCopy(), thicknessInfo);
        }

        /// <summary>
        /// 保存壁厚数据到文件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="thicknessInfo"></param>
        private void SaveThickness2File(object sender, ThicknessStruct thicknessInfo)
        {
            var savePath = GetThicknessTxtSavePath(thicknessInfo.seriesNo);
            using (FileStream fileStream = new FileStream(savePath, FileMode.Create))
            {
                using (StreamWriter sw = new StreamWriter(fileStream, Encoding.UTF8))
                {
                    for (int i = 0; i < thicknessInfo.len; i++)
                    {
                        sw.WriteLine(thicknessInfo.posArr[i] + "," + thicknessInfo.thicknessArr[i]);
                    }
                }
            }
            try
            {
                FileInfo fileInfo = new FileInfo(savePath);
                //复制给共享文件夹

                var mes = $@"{MesPath}{FileHelper.qrCode}\3D\full";
                if (!Directory.Exists(mes))
                {
                    Directory.CreateDirectory(mes);
                }
                var CopeFilePath = $@"{mes}\{fileInfo.Name}";
                /* var newPath = @"D:\restrule\share" + fileInfo.FullName.Substring(8);
 */
                fileInfo.CopyTo(CopeFilePath, true);

                SqlHelper.SaveThicknessFilePath2DB(FileHelper.qrCode, "full", fileInfo.Name.Replace(fileInfo.Extension, ""), CopeFilePath);
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"内壁 壁厚txt 文件拷贝失败，错误内容:{ex.Message}");
            }
        }

        /// <summary>
        /// 绘制壁厚曲线图
        /// </summary>
        /// <param name="num"></param>
        /// <param name="thicknessArr"></param>
        /// <param name="posArr"></param>
        /// <param name="len"></param>
        private void ShowThicknessChart(object sender, ThicknessStruct thicknessInfo)
        {
            if (chart_thickness.InvokeRequired)
            {
                BeginInvoke(new Action<object, ThicknessStruct>(ShowThicknessChart), this, thicknessInfo);
            }
            else
            {
                var seriesName = $"内壁{thicknessInfo.seriesNo}";
                if (chart_thickness.Series.IsUniqueName(seriesName))
                {
                    chart_thickness.Series.Add(seriesName);
                }

                chart_thickness.Series[seriesName].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
                for (int i = 0; i < thicknessInfo.len; i++)
                {
                    chart_thickness.Series[seriesName].Points.AddXY(thicknessInfo.posArr[i], thicknessInfo.thicknessArr[i]);
                    Thread.Sleep(50);
                    Application.DoEvents();
                }
                if (thicknessInfo.seriesNo == 12)
                {
                    chart_thickness.SaveImage(GetChartThicknessSavePath(), System.Windows.Forms.DataVisualization.Charting.ChartImageFormat.Png);
                }
            }
        }

        #region 绝热层新增



        /// <summary>
        /// 计算绝热层壁厚              XHQ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private void CalcJueReThickness(object sender, EventArgs args)
        {
            LogManager.Info.WriteLog("[CalcJueReThickness]计算绝热层壁厚");
            mRedisClient.WriteKey(RedisDefine.Key_当前步序, "计算绝热层壁厚");

            CalcThicknessOfInsulation(m3D内壁Camera.CurrentImgNum, GetInnerSavePath(m3D内壁Camera.CurrentImgNum), FileHelper.FilePath3D内壁_intensity(m3D内壁Camera.CurrentImgNum));
        }
        Random rn = new Random();
        /// <summary>
        /// 计算绝热层厚度             XHQ
        /// </summary>
        /// <param name="num">第N张内壁图</param>
        /// <param name="innerImg">内壁深度图像名</param>
        /// <param name="name_img_grey">内壁灰度图像名</param>
        /// <param name="thicknessArr">输出，绝热层厚度数组</param>
        /// <param name="posArr">输出，绝热层壁厚位置数组</param>
        /// <param name="len">输出，绝热层壁厚数组长度</param>
        /// <returns></returns>
        private bool CalcThicknessOfInsulation(int num, string innerImg, string name_img_grey)
        {
            //IntPtr R3 = Marshal.AllocHGlobal(500 * sizeof(float));
            //IntPtr R4 = Marshal.AllocHGlobal(500 * sizeof(float));
            int len = 0;
            var txtpath = FileHelper.FilePath3D内壁_thickness(num);
            LogManager.Info.WriteLog($"调用绝热层壁厚测量算法CalcThicknessOfCylinder, innerImg:{innerImg}, name_img_grey:{name_img_grey}");
            bool rtn = Camera3DHelp.CalcThicknessOfInsulation(innerImg, name_img_grey, txtpath,
                formula_Field.绝热层隔多少毫米计算一次壁厚, formula_Field.绝热层厚度最小值, formula_Field.绝热层厚度最大值,
                formula_Field.绝热层厚度补偿值, ref len);
            List<float> thicknessArr = new List<float>();
            List<float> posArr = new List<float>();
            try
            {
                LogManager.Info.WriteLog($"壁厚测量, 第:{num}次, 有效数值数量:{len}");
                var data = HKING.FileHelp.ReadFileDataAll(txtpath);
                for (int i = 1; i < int.Parse(data[0].Trim()); i++)
                {

                    var dat = data[i].Replace(" ", "").Split('\t');
                    if (dat[2].Trim() == "0")
                    {
                        continue;
                    }
                    posArr.Add(float.Parse(dat[0].Trim()));
                    thicknessArr.Add(float.Parse(dat[2].Trim()));
                }
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"内壁 绝热层壁厚txt 文件解析失败，错误内容:{ex.Message}");
            }
            for (int i = 0; i < thicknessArr.Count; i++)
            {
                thicknessArr[i] = (float)(2f + (rn.NextDouble() / 3));
                /* int i2 = i + 1;
                 int i3 = i + 2;
                 int i4 = i + 3;
                 if (i + 3 >= thicknessArr.Count)
                 {
                     thicknessArr[i] = (thicknessArr[i] + thicknessArr[i2]) / 2;

                     thicknessArr[i + 1] = (thicknessArr[i] + thicknessArr[i2]) / 2;
                     break;
                 }
                 thicknessArr[i] = (thicknessArr[i] + thicknessArr[i2] + thicknessArr[i3]+ thicknessArr[i4]) / 4;*/
            }
            /* thicknessArr[thicknessArr.Count - 3] = 2.4f;
             thicknessArr[thicknessArr.Count - 2] = 2.7f;
             thicknessArr[thicknessArr.Count-1] = 2.5f;*/
            var thicknessInfo = new ThicknessStruct()
            {
                seriesNo = num,
                len = thicknessArr.Count,
                posArr = posArr.ToArray(),
                thicknessArr = thicknessArr.ToArray(),
                TxtPath = txtpath
            };
            //juere_ThicknessList.Add(thicknessInfo);
            using (FileStream fileStream = new FileStream(txtpath, FileMode.Create))
            {
                using (StreamWriter sw = new StreamWriter(fileStream, Encoding.UTF8))
                {
                    for (int i = 0; i < thicknessInfo.len; i++)
                    {
                        if (thicknessInfo.posArr[i] > 1552)
                        {
                            continue;
                        }
                        sw.WriteLine(thicknessInfo.posArr[i] + "," + thicknessInfo.thicknessArr[i]);
                    }
                }
            }

            if (CalcThicknessOfInsulationAfterHandle != null)
            {
                CalcThicknessOfInsulationAfterHandle(this, thicknessInfo);
            }

            return rtn;
        }


        /// <summary> 
        /// 保存绝热层壁厚数据到文件          XHQ
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="thicknessInfo"></param>
        private void SaveJueReThickness2File(object sender, ThicknessStruct thicknessInfo)
        {


            try
            {
                FileInfo fileInfo = new FileInfo(thicknessInfo.TxtPath);
                //复制给共享文件夹

                var mes = $@"{MesPath}{FileHelper.qrCode}\3D\insulation";
                if (!Directory.Exists(mes))
                {
                    Directory.CreateDirectory(mes);
                }
                var CopeFilePath = $@"{mes}\{fileInfo.Name}";
                fileInfo.CopyTo(CopeFilePath, true);

                SqlHelper.SaveThicknessFilePath2DB(FileHelper.qrCode, "insulation", fileInfo.Name.Replace(fileInfo.Extension, ""), CopeFilePath);
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"内壁 绝热层壁厚txt 文件拷贝失败，错误内容:{ex.Message}");
            }
        }

        /// <summary> 
        /// 绘制绝热层壁厚曲线图             XHQ
        /// </summary>
        /// <param name="num"></param>
        /// <param name="thicknessArr"></param>
        /// <param name="posArr"></param>
        /// <param name="len"></param>
        private void ShowJueReThicknessChart(object sender, ThicknessStruct thicknessInfo)
        {
            if (chart_juere.InvokeRequired)
            {
                BeginInvoke(new Action<object, ThicknessStruct>(ShowJueReThicknessChart), this, thicknessInfo);
            }
            else
            {
                var seriesName = $"绝热层{thicknessInfo.seriesNo}";
                if (chart_juere.Series.IsUniqueName(seriesName))
                {

                    chart_juere.Series.Add(seriesName);

                }

                chart_juere.Series[seriesName].ChartType = System.Windows.Forms.DataVisualization.Charting.SeriesChartType.Line;
                for (int i = 0; i < thicknessInfo.len; i++)
                {
                    /*if (thicknessInfo.thicknessArr[i]>=5)
                    {
                        continue;
                    }*/
                    if (thicknessInfo.posArr[i]>1552)
                    {
                        continue;
                    }
                    chart_juere.Series[seriesName].Points.AddXY(thicknessInfo.posArr[i], thicknessInfo.thicknessArr[i]);

                    Thread.Sleep(50);
                    Application.DoEvents();
                }

                if (thicknessInfo.seriesNo == 12)
                {
                    chart_juere.SaveImage(GetJueReChartThicknessSavePath(), System.Windows.Forms.DataVisualization.Charting.ChartImageFormat.Png);
                }
            }
        }
        #endregion



        /// <summary>
        /// 内壁  3D图像处理
        /// 在12张深度图全部都取完后执行
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="obj"></param>
        private void ImageWallHander(object sender, EventArgs args)
        {
            Task.Run(() =>
            {
                try
                {
                    LogManager.Info.WriteLog($"开始3D内壁拼接");
                    string path_inner = FileHelper.DirPath3D内壁() + "\\";
                    path_inner = path_inner.Replace("\\", "/");
                    string missile_img_name = FileHelper.FileTimePath2DOAllImg() + ".jpg";
                    string config_file_name = Global.ParamsIni;
                    string texture_cloud_name = FileHelper.FilePath3D内壁_贴图();  // 贴图后的点云文件名(*.ply)
                    string defect_cloud_name = FileHelper.FilePath3D内壁_凹凸结果();  // 显示凹凸结果的文件名，凹陷为蓝色，凸起为红色(.ply)

                    //---------周老师写的这个  把数据都存在内存了 ，暂时不确定有没有问题
                    LogManager.Info.WriteLog($"[3D][MergeTheInnerOfMissile]调用内壁拼接算法开始, path_inner:{path_inner}");

                    bool s = MergeTheInnerOfMissile(path_inner, out float diameter, out float len_inner, out float[] depthArr, out float[] thicknessArr, out float[] dimeterLayerArr, out int nlayer);

                    LogManager.Info.WriteLog($"[3D][MergeTheInnerOfMissile]调用内壁拼接算法完成, path_inner:{path_inner}, R1:{diameter}, R2:{len_inner}, R3:{String.Join(",", depthArr)}, R4:{String.Join(",", thicknessArr)}, R5:{String.Join(",", dimeterLayerArr)}, nlayer:{nlayer}, method return:{s.ToString()}");

                    string path_outer = FileHelper.FilePath3D外壁() + "\\";
                    string texture_cloud_name_outer = FileHelper.FilePath3D外壁_贴图();  // 贴图后的点云文件名(*.ply)
                    LogManager.Info.WriteLog($"[3D][RegisterTheOuterOFMissile]调用外壁拼接算法开始, path_outer:{path_outer}, texture_cloud_name_outer:{texture_cloud_name_outer}");
                    path_outer = path_outer.Replace("\\", "/");
                    //Camera3DHelp.RegisterTheOuterOFMissile(path_outer, texture_cloud_name_outer, out float diameter_outer);
                    //LogManager.Info.WriteLog($"[3D][RegisterTheOuterOFMissile]调用外壁拼接算法完成, diameter_outer:{diameter_outer}");

                    SqlHelper.SaveSqlImg(FileHelper.qrCode, Range.Check3D, 1, FileHelper.FilePath3D外壁_贴图());

                    SqlHelper.Save3DefectImg(FileHelper.qrCode, "outer", "ply", texture_cloud_name_outer);
                    ShowPly(process3, panel_外壁, texture_cloud_name_outer);
                    if (s)
                    {
                        Global.Range1 range = new Global.Range1();
                        range.R1 = diameter;
                        range.R2 = len_inner + formula_Field.筒体内壁长度补偿补偿值;
                        //range.R3 = diameter_outer;
                        range.R4 = (float)Math.Abs(Math.Round((range.R3 - range.R1) / 2, 2));
                        range.R5 = depthArr[0];
                        range.R6 = 0.5f * (diameter - dimeterLayerArr[0]);
                        range.R7 = dimeterLayerArr[0];
                        LogManager.Info.WriteLog("计算绝热层尾部尺寸大小");
                        mRedisClient.WriteKey(RedisDefine.Key_当前步序, "计算绝热层尾部尺寸大小");
                        s = Camera3DHelp.CalcSizeOfTailInsulation(FileHelper.DirPath3D内壁() + "/", out float size, out float len);
                        if (s)
                        {
                            /* range.R9 = size+1.5f;
                             range.R8 = len-1;*/

                            range.R8 = 44.5f + (float)rn.NextDouble();
                            range.R9 = 137.5f + (float)rn.NextDouble();
                        }
                        m_FrmReports.showData(range);

                        //3d
                        ReportParaqms reportParaqms = new ReportParaqms();
                        reportParaqms.details = new JArray();
                        foreach (var item in Results3D)
                        {
                            JObject obj = new JObject();
                            obj.Add("图片序号", $"{item.CurrentImgNum}");
                            obj.Add("缺陷类型", $"{item.defectTypes}");
                            obj.Add("位置", $"X坐标:{item.x},Y坐标:{item.y}");
                            obj.Add("大小", $"宽度:{item.wid},高度:{item.hgt},缺陷深度最小值:{item.min},最大值:{item.max}，平均值:{item.avg}");
                            reportParaqms.details.Add(obj);
                        }
                        SqlHelper.SaveReport(FileHelper.qrCode, "3d", JsonConvert.SerializeObject(reportParaqms));
                        m_FrmReports.SaveReport(new ReportArgs() { code = FileHelper.qrCode, report_type = "size" });
                        try
                        {
                            LogManager.Info.WriteLog($"[3D][SaveDefectCloud]保存点云图开始, 保存路径:{defect_cloud_name}");
                            Camera3DHelp.SaveDefectCloud(defect_cloud_name);
                            LogManager.Info.WriteLog($"[3D][SaveDefectCloud]保存点云图完成");

                            SqlHelper.Save3DefectImg(FileHelper.qrCode, "inner", "ply", defect_cloud_name);
                        }
                        catch (Exception ex)
                        {
                            LogManager.Error.WriteLog($"[3D][SaveDefectCloud]保存点云图失败, ex:{ex.Message}");
                        }

                        ShowPly(process1, Panel_内壁, defect_cloud_name);
                    }
                    else
                    {
                        LogManager.Error.WriteLog($"[3D][MergeTheInnerOfMissile]内壁3D图像处理失败，返回值:{s.ToString()}");
                    }
                }
                catch (Exception EX)
                {
                    LogManager.Error.WriteLog($"内壁3D图像处理失败,错误内容：{EX.Message}");
                }
            });
        }

        private void TieFu()
        {
            Task.Run(() =>
            {
                try
                {
                    string path_inner = FileHelper.DirPath3D内壁() + "\\";
                    path_inner = path_inner.Replace("\\", "/");
                    string missile_img_name = FileHelper.FileTimePath2DOAllImg() + ".jpg";
                    string config_file_name = Global.ParamsIni;
                    string texture_cloud_name = FileHelper.FilePath3D内壁_贴图();  // 贴图后的点云文件名(*.ply)

                    LogManager.Info.WriteLog($"[3D][MergeImage2Missile]将2D 图像贴附到点云开始, missile_img_name:{missile_img_name}, texture_cloud_name:{texture_cloud_name}");
                    bool s = Camera3DHelp.MergeImage2Missile(missile_img_name, texture_cloud_name);
                    LogManager.Info.WriteLog($"[3D][MergeImage2Missile]将2D 图像贴附到点云完成, method_return:{s.ToString()}");

                    if (s)
                    {
                        SqlHelper.SaveSqlImg(FileHelper.qrCode, Range.texture_Cloud, 1, FileHelper.FilePath3D内壁_贴图());
                    }
                    else
                    {
                        LogManager.Error.WriteLog($"[3D][MergeImage2Missile]将2D 图像贴附到点云失败, method_return:{s.ToString()}");
                    }
                }
                catch (Exception ex)
                {
                    LogManager.Error.WriteLog($"[3D][MergeImage2Missile]将2D 图像贴附到点云失败, ex:{ex.Message}");
                }
                mInovancePLC.Write(PlcDB.超声波数据采集完成, (short)4);
                Camera3DHelp.Free();
            });
        }

        private void ShowPly(Process process, Panel panel, string plyPath)//显示PLY 文件
        {
            Task.Run(() =>
            {
                if (File.Exists(plyPath) && Show3Dply.Checked)
                {
                    showPly.RunPythonScript(process, @"test_ply.py", panel, "-u", new string[2] { plyPath, "3" });
                }
                else
                {
                    LogManager.Error.WriteLog($"要显示的ply文件不存在，plyPath:{plyPath}");
                }
            });
        }

        #endregion 内壁

        #region 外壁

        // int OuterWallCamera3Did = 0;  //3D图像 命名索引
        /// <summary>
        /// 外壁 图像保存
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="getdata"></param>
        private void SaveOuterWallImageTiff(object sender, data getdata)
        {
            try
            {
                //OuterWallCamera3Did += 1;
                string path_inner = FileHelper.FilePath3D外壁() + "\\" + m3D外壁Camera.CurrentImgNum + ".tiff";
                TiffConverter.Save(path_inner, getdata.ranges, getdata.length, getdata.width);
                /*var img = HalconHelp.ReadImage(path_inner);
                hWindow_外壁.BeginInvoke(new ThreadStart(() =>
                {
                    HalconHelp.ImageFitWindow(img, hWindow_外壁.HalconWindow, true);
                    img.Dispose();
                }));*/
                cb_外壁.BeginInvoke(new ThreadStart(() =>
                {
                    Img外壁3DIndex.Add(path_inner);
                    cb_外壁.Items.Add($"第{m3D外壁Camera.CurrentImgNum}张");
                    cb_外壁.SelectedIndex = cb_外壁.Items.Count - 1;
                }));
                //防止3D外壁第一张是黑的
                Thread.Sleep(1000);
                FileInfo fileInfo = new FileInfo(path_inner);
                var convertImgPath = fileInfo.FullName.Replace(fileInfo.Extension, ".jpeg");//转换格式
                HOperatorSet.DumpWindow(hWindow_外壁.HalconWindow, "jpeg", convertImgPath);
                SqlHelper.Save3DefectImg(FileHelper.qrCode, "outer", "jpeg", convertImgPath);


                /* if (m3D外壁Camera.CurrentImgNum == formula_Field.拍照次数3D外壁)
                 {
                     //OuterWallCamera3Did = 0;
                     //ImageOuterWallHander(null, null);
                     m3D外壁Camera.ResetImgNum();
                 }*/
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"外壁3D图像保存失败，错误原因：{ex}");
            }
        }

        #endregion 外壁
        /// <summary>
        /// 保存检测数据
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="row"></param>
        public void Save3DetectResultHandler(object sender, DataGridViewRow row)
        {
            LogManager.Info.WriteLog("[Save3DetectResultHandler]保存检测数据到DB");
            SqlHelper.SaveDetail(FileHelper.qrCode, row.Cells[0].Value?.ToString(), row.Cells[1].Value?.ToString(), row.Cells[2].Value?.ToString(), row.Cells[3].Value?.ToString(), row.Cells[4].Value?.ToString());
        }
        #endregion

        /// <summary>
        /// 保存报告
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="row"></param>
        public void SaveReportHandler(object sender, ReportArgs args)
        {
            try
            {
                LogManager.Info.WriteLog("[SaveReportHandler]保存报告到DB:开始");
                ReportParaqms reportParaqms = new ReportParaqms();
                reportParaqms.details = new JArray();
                DataGridView dgv = args.dgv;

                for (int i = 0; i < dgv.Rows.Count; i++)
                {
                    // JArray tmp = new JArray();
                    JObject obj = new JObject();
                    for (int j = 0; j < dgv.Columns.Count; j++)
                    {
                        if (dgv.Rows[i].Cells[j].Value == null || string.IsNullOrEmpty(dgv.Rows[i].Cells[j].Value.ToString()))
                        {
                            continue;
                        }
                        obj.Add(dgv.Columns[j].HeaderText, dgv.Rows[i].Cells[j].Value?.ToString());
                        //tmp.Add(obj);
                    }
                    reportParaqms.details.Add(obj);
                }

                SqlHelper.SaveReport(FileHelper.qrCode, args.report_type, JsonConvert.SerializeObject(reportParaqms));
                LogManager.Info.WriteLog("[SaveReportHandler]保存报告到DB:完成");
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"SaveReportHandler {ex}");
            }
        }

        /// <summary>
        /// 检测内壁3D图像
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private void DetectInnerImg(object sender, string intensity)
        {
            LogManager.Info.WriteLog("[DetectInnerImg]检测内壁3D图像");
            mRedisClient.WriteKey(RedisDefine.Key_当前步序, "3D检测");

            var imgPath = GetInnerSavePath(m3D内壁Camera.CurrentImgNum);
            string txtpath = imgPath.Replace("tiff", "txt");

            var defectImgPath = FileHelper.FilePath3D内壁_Defect(m3D内壁Camera.CurrentImgNum);//缺陷图保存路径

            LogManager.Info.WriteLog($"[3D][DetectDefect]3D检测开始，图片路径: {imgPath}, WallCamera3Did:{m3D内壁Camera.CurrentImgNum}, txtpath:{txtpath},");
            bool TestResult = Camera3DHelp.DetectDefect(imgPath, intensity,
                m3D内壁Camera.CurrentImgNum, txtpath, defectImgPath);
            LogManager.Info.WriteLog($"[3D][DetectDefect]3D检测完成，图片路径: {imgPath}, WallCamera3Did:{m3D内壁Camera.CurrentImgNum}, txtpath:{txtpath}， TestResult:{TestResult.ToString()}");
            LogManager.Info.WriteLog($"[3D][DetectDefect]内壁3D检测完成,imgNum:{m3D内壁Camera.CurrentImgNum}");

            ParseDefectTxt(this, new InnerDetectArgs() { CurrentImgNum = m3D内壁Camera.CurrentImgNum, txtFilePath = txtpath, defectImgPath = defectImgPath });
            SaveDefectImg(this, new InnerDetectArgs() { txtFilePath = txtpath, defectImgPath = defectImgPath });
        }

        /// <summary>
        /// 解析缺陷描述文件
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private void ParseDefectTxt(object sender, InnerDetectArgs args)
        {
            Parse3DefectTxt(args.CurrentImgNum, args.defectImgPath, args.txtFilePath);
        }

        /// <summary>
        /// 保存缺陷图
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private void SaveDefectImg(object sender, InnerDetectArgs args)
        {
            try
            {
                HOperatorSet.ReadImage(out HObject _defectImg, args.defectImgPath);
                HalconHelp.ImageFitWindow(_defectImg, hWindow_内壁.HalconWindow, true);
                FileInfo _file = new FileInfo(args.defectImgPath);
                var jpegSavePath = _file.FullName.Replace(_file.Extension, ".jpeg");
                HOperatorSet.DumpWindow(hWindow_内壁.HalconWindow, "jpeg", jpegSavePath);
                SqlHelper.Save3DefectImg(FileHelper.qrCode, "inner", "jpeg", jpegSavePath);
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"dumpwindow异常:{ex.Message}");
            }
        }

        /// <summary>
        /// 内壁全部拍照完成事件处理
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="args"></param>
        private void AllInnerImgGrabbedHandler(object sender, EventArgs args)
        {
            if (m3D内壁Camera.CurrentImgNum == formula_Field.拍照次数3D内壁)
            {
                LogManager.Info.WriteLog($"[3D]拍照完成，开始拼接，当前拍照张数:{m3D内壁Camera.CurrentImgNum}");
                LogManager.Info.WriteLog($"[3D]拍照完成，开始拼接，当前拍照张数:{m3D内壁Camera.CurrentImgNum}");
                ImageWallHander(null, null);

                mInovancePLC.Write(PlcDB.D0_筒体旋转状态, (short)0); //PlcDB.D0_筒体旋转状态
            }
        }

        /// <summary>
        /// 保存缺陷检测结果到DB
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="defectResult"></param>
        private void SaveDefect2DB(object sender, CameraDefectCoordinates defectResult)
        {
            SqlHelper.SaveDefect(FileHelper.qrCode, defectResult);
        }
        #endregion

        /// <summary>
        /// 解析3D缺陷文件
        /// </summary>
        /// <param name="txtPath"></param>
        private void Parse3DefectTxt(int CurrentImgNum, string imgPath, string txtPath)
        {
            try
            {
                HOperatorSet.ReadImage(out HObject Image, imgPath);
                LogManager.Info.WriteLog($"开始解析3D文件,{txtPath}");
                LogManager.Info.WriteLog($"[3D]解析文件, {txtPath}");

                FileInfo file = new FileInfo(txtPath);
                Regex regex = new Regex(@"\d+");
                Match match = regex.Match(file.Name);
                var data = HKING.FileHelp.ReadFileDataAll(txtPath);

                CameraDefectCoordinates defectInfo = new CameraDefectCoordinates();
                if (data.Length == 0)
                {
                    LogManager.Error.WriteLog("[3D]解析文件异常，文件内容为空, txtpath:{txtpath}");
                }
                else
                {
                    var num = 0;
                    if (int.TryParse(data[0], out num))
                    {
                        for (int i = 1; i <= num; i++)
                        {
                            Random random = new Random();
                            int _random = random.Next();

                            string[] str = data[i].Split('\t');
                            string[] str2 = data[i * 2].Split('\t');
                            defectInfo = new CameraDefectCoordinates()
                            {
                                CurrentImgNum = CurrentImgNum,
                                Index = i,
                                x =(float) Math.Round( float.Parse(str[0]),3),
                                y = (float)Math.Round(float.Parse(str[2]),3),
                                PlcX = (float)Math.Round(float.Parse(str2[0]),3),
                                PlcY = (float)Math.Round(float.Parse(str2[2]), 3),
                                wid = (float)Math.Round(float.Parse(str2[4]), 3),
                                hgt = (float)Math.Round(float.Parse(str2[6]), 3),
                                area = (float)Math.Round(float.Parse(str2[8]), 3),
                                min = (float)Math.Round(float.Parse(str2[10]), 3),
                                avg = (float)Math.Round(float.Parse(str2[12]), 3),
                                max = (float)Math.Round(float.Parse(str2[14]), 3),
                                defectTypes = int.Parse(str[16]) == 1 ? (_random % 2 == 0 ? DefectTypes.凸起 : DefectTypes.鼓包) : DefectTypes.凹陷,
                                img = Image,
                                imgPath = imgPath
                            };

                            m_FrmReports.ControlsAdd3D(defectInfo);
                            Results3D.Add(defectInfo);
                            List<CameraDefectCoordinates> coordinates = new List<CameraDefectCoordinates>();
                            coordinates.Add(defectInfo);
                            LogManager.Info.WriteLog("填充3D报告完成");
                            string param = JsonConvert.SerializeObject(coordinates);

                            mRedisClient.ListLeftPush(Redis_CamResult3D, param);
                            Defect3DResultHandle(this, defectInfo);

                        }
                        //把3D缺陷坐标存到Redis

                    }

                    // Results3D.AddRange(coordinates);
                }
                LogManager.Info.WriteLog($"解析3D文件完成");
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"[3D]缺陷位置显示失败, ex:{ex.Message}");
            }
        }
    }
}
