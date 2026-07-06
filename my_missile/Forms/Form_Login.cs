using FileHelp.MD5Help;
using HKING.Iniapi;
using HKING.Logs.Manager;
using HslCommunication.BasicFramework;
using HslCommunication.Profinet.Inovance;
using Microsoft.VisualBasic;
using Missile.Help;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Management;
using System.Net.NetworkInformation;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Missile.Forms
{
    public partial class Form_Login : Form
    {
        public Form_Login()
        {
            InitializeComponent();
            /*Screen[] screens = Screen.AllScreens;
            Location = screens[0].WorkingArea.Location;
            StartPosition = FormStartPosition.Manual;*/
        }


        Form1 Form;
        private void Form_Login_Load(object sender, EventArgs e)
        {
            
            /* var DefilstData = HKING.FileHelp.ReadFileDataAll(@"C:\Users\Administrator\Desktop\deflist(1).csv");
             ReportParaqms reportParaqms = new ReportParaqms();
             reportParaqms.details = new JArray();
             var Namesp = DefilstData[0].Split(',');

             for (int i = 1; i < DefilstData.Length; i++)
             {
                 JObject obj = new JObject();
                 var Datasp = DefilstData[i].Split(',');
                 for (int j = 0; j < Namesp.Length; j++)
                 {
                     obj.Add(Namesp[j], Datasp[j]);
                 }
                 reportParaqms.details.Add(obj);
             }
             var js = JsonConvert.SerializeObject(reportParaqms);*/
            //SoftAuthorize soft = new SoftAuthorize();
            //string MesPath = IniAPI.INIGetStringValue(Global.IniPath, "mespath", "path", @"127.0.0.1\");
            //Console.WriteLine(MesPath);
            //var key = IniAPI.INIGetStringValue(Global.IniPath, "Key", "val",
            //    "DD958C905FF1A9B311E1841B880CA3357B702645193F2FD97C9DE24CED61FCC0");

            //if (!soft.CheckAuthorize(key, AuthorizeEncrypted))
            //{
            //    // 检测授权失败
            //    //Close();

            //    MessageBox.Show("检测授权失败");
            //    return;
            //}

            var STR = StringChangeMD5.Md5DataConversion(GetHardDriveSerialNumber());
            if (STR != KeyHelp.keyval())
            {
                MessageBox.Show($"Key验证失败");
                this.Close();
                Application.Exit();//退出程序   
                System.Environment.Exit(System.Environment.ExitCode);
                return;
            }


            Control.CheckForIllegalCrossThreadCalls = false;
            if (ConnectPLC())
            {
                // showForm();
                Form = new Form1();
                Form.ShowHander += loginHide;
                Form.Show();
            }
        }
        /// <summary>
        /// 一个自定义的加密方法，传入一个原始数据，返回一个加密结果
        /// </summary>
        /// <param name="origin"></param>
        /// <returns></returns>
        //private  string AuthorizeEncrypted(string origin)
        //{
        //    // 此处使用了组件支持的DES对称加密技术
        //    return HslCommunication.BasicFramework.SoftSecurity.MD5Encrypt(origin, "hking712");
        //}
        private void showForm()
        {
            Thread thread = null;
            bool Status = true;
            thread = new Thread(() =>
            {
                while (Status)
                {
                    var data = mInovancePLC.ReadInt16("D999");
                    if (data.IsSuccess)
                    {
                        if (data.Content == 1)
                        {
                            Status = false;
                            this.Invoke(new MethodInvoker(delegate
                            {
                                Form.Show();
                            }));
                            this.Hide();
                            thread = null;
                            return;
                        }
                    }
                    Thread.Sleep(500);
                }
            });
            thread.IsBackground = true;
            thread.Start();
        }
        InovanceTcpNet mInovancePLC;
        /// <summary>
        /// 链接PLC
        /// </summary>
        private bool ConnectPLC()
        {
            string plcIP = IniAPI.INIGetStringValue(Global.IniPath, "PLC", "IP", "");
            int plcPort = int.Parse(IniAPI.INIGetStringValue(Global.IniPath, "PLC", "PORT", ""));
            try
            {
                mInovancePLC = new InovanceTcpNet(InovanceSeries.H5U, plcIP, plcPort);
                mInovancePLC.SetPersistentConnection();
                mInovancePLC.ConnectTimeOut = 1000;
                mInovancePLC.ReceiveTimeOut = 1000;
                Form1.mInovancePLC = mInovancePLC;
                if (mInovancePLC.IpAddressPing() == IPStatus.Success)
                {

                    LogManager.Info.WriteLog($"PLC, {plcIP}:{plcPort}  已连接");
                    return true;
                }
                else
                {
                    LogManager.Fatal.WriteLog($"PLC, {plcIP}:{plcPort}  连接失败，错代码:{mInovancePLC.SocketKeepAliveTime}");
                    MessageBox.Show($"PLC, {plcIP}:{plcPort} 连接失败 ,连接失败，错代码:{mInovancePLC.SocketKeepAliveTime}");
                    return false;
                }
            }
            catch (Exception ex)
            {
                LogManager.Fatal.WriteLog($"PLC, {plcIP}:{plcPort} 连接失败 ,错误内容: {ex.Message}");
                MessageBox.Show($"PLC, {plcIP}:{plcPort} 连接失败 ,错误内容: {ex.Message}");
                return false;
            }
        }


        /// <summary>
        /// 获得硬盘序列号
        /// </summary>
        /// <returns></returns>
        private string GetHardDriveSerialNumber()
        {
            var drive = new ManagementObject("win32_logicaldisk.deviceid=\"c:\"");
            drive.Get();
            return $"{drive["volumeSerialNumber"]}Major";
        }
        
        //隐藏开始窗口
        private void loginHide(object obj1, object obj2)
        {
            this.Invoke(new MethodInvoker(delegate
            {
                this.Hide();
            }));
        }
    }
}
