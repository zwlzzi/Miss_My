using System;
using System.Runtime.InteropServices;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.IO;
using System.Drawing.Drawing2D;
using System.Windows.Forms.DataVisualization.Charting;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Net;
using System.Net.Sockets;
using System.Net.NetworkInformation;
using HslCommunication;
using HslCommunication.Profinet.Inovance;
using ServiceStack.Redis;
using RedisUtility;
using HalconDotNet;
using log4net;
using System.Configuration;


//using Microsoft.Extensions.Hosting;
//using System.Threading.Tasks;


namespace DDUltraMainPC
{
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
    public partial class DDUltraMainForm : Form
    {
        public DDUltraMainForm()
        {
            InitializeComponent();
            dt = new DataTable();
            
            dt.Columns.Add(new DataColumn("序号", typeof(int)));
            dt.Columns.Add(new DataColumn("坐标X", typeof(int)));
            dt.Columns.Add(new DataColumn("坐标Y", typeof(int)));
            dt.Columns.Add(new DataColumn("高度", typeof(int)));
            dt.Columns.Add(new DataColumn("宽度", typeof(int)));
            dt.Columns.Add(new DataColumn("面积", typeof(int)));

            Init();
        }
        ILog Logger = LogManager.GetLogger(System.Reflection.MethodBase.GetCurrentMethod().DeclaringType);
        #region Variables
        //-------------------------------------------  read .config
        string Savedir;
        public static string configInipath = @".\Configs\Ultraconfig.ini";
        ConfigParam mconfigParam;
        DataTable dt;
        //-------------------------------------------PLC
        public InovanceTcpNet mInovancePLC;
        bool plcConnected = false;
        bool taskOver = false;
        bool ifRec = false;
        Thread plcListen;
        //Thread backgroundThread = new Thread(new ThreadStart(longTest.RunLoop));
        //-------------------------------------------Tcp
        string ipAddr = "192.168.201.69";
        int port = 8877;
        System.Net.Sockets.Socket sock_cli;
        //System.Net.IPEndPoint ipendport;
        int indexD = 0;
        int nWid = 5;
        int startOffset = 237; //调节用
        int mLen = 350;
        int nCirs = 52;
        bool ifScanOn = false;
        //--------------------------------------------Form
        string message;
        //--------------------------------------------Redis
        //--------------------------------------------Save Files
        string dir;
        public static RedisHandle RedisHandle { get; set; }
        #endregion

        private void Init()
        {
            RedisHandle = new RedisHandle();
            //strSendOn = ConfigurationManager.AppSettings["plcOn"];
            //strSendOff = ConfigurationManager.AppSettings["plcOff"];
            //nWid = Int32.Parse(ConfigurationManager.AppSettings["plcOff"]);
            //port = Int32.Parse(ConfigurationManager.AppSettings["port"]);
            //ipAddr = ConfigurationManager.ConnectionStrings["ipAddr"].ProviderName;
            dir = "D:\\youapi";
            Savedir = ConfigHelper.ConfigIni.Instance.GetIniString("File", "Dir");
            mconfigParam = new ConfigParam();
            mconfigParam.doorLow = ConfigHelper.ConfigIni.Instance.GetIniInt("UltraA", "DoorLow", 0);
            mconfigParam.doorHight = ConfigHelper.ConfigIni.Instance.GetIniInt("UltraA", "DoorHigh", 0);
            mconfigParam.AThre = ConfigHelper.ConfigIni.Instance.GetIniInt("UltraA", "AThre", 0);
            mconfigParam.colorMap = ConfigHelper.ConfigIni.Instance.GetIniInt("UltraC", "ColorMap", 0);

            if (0 == mconfigParam.doorLow || 0 == mconfigParam.doorHight || 0 == mconfigParam.AThre)
            {
                MessageBox.Show(" ConfigIni Door Error");
            }
            mconfigParam.sockRsvA = ConfigHelper.ConfigIni.Instance.GetIniString("Socket", "sockRsvA");
            mconfigParam.sockRsvC = ConfigHelper.ConfigIni.Instance.GetIniString("Socket", "sockRsvC");
            mconfigParam.KeyAwav = ConfigHelper.ConfigIni.Instance.GetIniString("Redis", "KeyAwav")/* = awav*/;
            mconfigParam.KeyImage = ConfigHelper.ConfigIni.Instance.GetIniString("Redis", "KeyImage")/* = iamge*/;
            mconfigParam.KeyCoord = ConfigHelper.ConfigIni.Instance.GetIniString("Redis", "KeyCoord");/* = coord*/
            mconfigParam.KeyDwav = ConfigHelper.ConfigIni.Instance.GetIniString("Redis", "KeyDwav");/* = adef*/
            mconfigParam.KeyDImg = ConfigHelper.ConfigIni.Instance.GetIniString("Redis", "KeyDImg");/* = def*/

            mconfigParam.plcStartStop = ConfigHelper.ConfigIni.Instance.GetIniString("PLC", "StartStop");/* = D961*/
            chart1.ChartAreas[0].CursorX.IsUserEnabled = true;
            chart1.ChartAreas[0].CursorX.LineColor = Color.Black;
            //chart1.ChartAreas[0].CursorY.IsUserEnabled = true;
            chart1.ChartAreas[0].CursorX.Position = mconfigParam.doorHight;
            //
            //chart1.ChartAreas[0].CursorY.IsUserEnabled = true;
            //chart1.ChartAreas[0].CursorY.LineColor = Color.Red;
            //chart1.ChartAreas[0].CursorY.Position = /*mconfigParam.AThre*/(double)numGateThreshold.Value;
            lists = new List<List<int>>();

        }
        private void bnConnect_Click(object sender, EventArgs e)
        {
            
            if (ClearSaveDir())
            {
                MessageBox.Show(dir+" Clear All");
            }
            else
            {
                MessageBox.Show(dir + " Warning !");
            }
            sock_cli = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            System.Net.IPAddress ip = System.Net.IPAddress.Parse(ipAddr);
            System.Net.IPEndPoint ipendport = new System.Net.IPEndPoint(ip, port);
            sock_cli.Connect(ipendport);
            if (sock_cli.Connected)
            {
                message = "To Connect: Success";                
            }
            else
            {
                message = "To Connect: Fail";
            }
            UpdateTextBox(message);          
           // ConnectPLC();
            remoteRedisClear();
            //-----------------------------
            
            plcListen = new Thread(new ThreadStart(plcRunloop));
            plcListen.IsBackground = true;
            if (plcConnected)
            {
                plcListen.Start();               
                plcListen.Join();               
                //WaitCheckOn();
                StartScan();
            }
            
            
        }
        private bool ClearSaveDir()
        {           
            DirectoryInfo di = new DirectoryInfo(dir);
            if (!di.Exists)
            {
                //MessageBox.Show("Save Dir Not Exist");
                return false;
            }
            foreach (var item in di.GetFiles())
            {
                item.Delete();
            }
            if (di.GetFiles().Length>0)
            {
                return false;
            }            
            return true;
        }
        private void UpdateTextBox(string message)
        {
            if (txtState.InvokeRequired)
            {
                BeginInvoke(new Action(()=> 
                {
                    txtState.Text = message;
                    txtState.Invalidate();

                }));
                
            }
            else
            {
                txtState.Text = message;
                txtState.Invalidate();
            }
        }
        
        private void plcRunloop()
        {
            while (plcConnected/*true*/)  // or sockcli.Connnected
            {
                OperateResult<short> readD961 = mInovancePLC.ReadInt16("D961");
                if (readD961.IsSuccess && readD961.Content == 1)
                {
                    ifScanOn = true;
                    break;
                                      
                }
                Thread.Sleep(10);
                
            }
            //StartScan();
            
        }
        
        private static readonly object _obj = new object();        
        private void StartScan()
        {
            
            //--------------------------------
            string dataSend = "1";
            if (ifScanOn && sock_cli.Connected)
            {

                sock_cli.Send(Encoding.UTF8.GetBytes(dataSend.ToUpper()));
               
                Logger.Debug("Start ScanRuning");
                ScanRuning();
                ScanRuningDispLine();

            }                        
            //---------------------------------waite to scan_end
            //WaiteStop();
        }
        int nLoop = 0;
        /// <summary>
        /// 启动超声波
        /// </summary>
        private async void ScanRuning()
        {
            await Task.Run(/*async*/()=> 
            {
                while (ifScanOn)
                {
                    var task1=/*await*/ Task.Run(()=> 
                    {
                        
                        if (RedisHandle.GetListCount("awav") >= indexD + 800 * nWid)
                        {
                            dispMess(400);

                        }

                        else
                        {
                            OperateResult<short> readD961 = mInovancePLC.ReadInt16("D961");
                            if (readD961.IsSuccess && readD961.Content == 2 && nLoop >= nCirs)
                            {
                              
                                ifScanOn = false;
                                taskOver = true;
                                Logger.Debug("ScanOff ");

                            }
                        }

                    });
                   
                    Thread.Sleep(10);
                }
                Logger.Debug("Exited While, To UltraImage");
             
            });
            
        }
        private async void ScanRuningDispLine()
        {
            await Task.Run(/*async*/ () =>
            {
                while (ifScanOn && nLoop < nCirs)
                {
                    var task2=/*await*/ Task.Run(() =>
                    {
                        if (RedisHandle.GetListCount("image") >= startOffset + mLen * (nLoop + 1))
                        {
                            List<string> listm = RedisHandle.GetRangefromList("image", startOffset + mLen * nLoop, startOffset + mLen * (nLoop + 1) - 1);
                            bmp = VecToImage(ref listm, nLoop % 2 == 1 ? 0 : 1);
                            DispPicVec(bmp);
                            nLoop = nLoop + 1;
                        }
                    });
                    Thread.Sleep(500);
                }
                Logger.Debug("Exited While, To UltraImage");
                if (nLoop >= nCirs)
                {
                    if (0 < ListToTiffandDetect(ref lists, out List<float[]> deflist))
                    {

                        DrawBboxToImage(ref bmp, Path.Combine(Savedir, "deflist.csv"));
                        Logger.Debug("DrawBboxToImage Finish");
                    }

                }
                //try
                //{
                //UltraImage();
                //}
                //catch (Exception)
                //{

                //    //throw;
                //    message = "Get 9";
                //    UpdateTextBox(message);
                //}


            });

            //WaiteResultandReceive();                                    
        }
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
                    int rgbv = Convert.ToInt32(255.0 / mconfigParam.colorMap * (lists[i][j]> mconfigParam.colorMap ? mconfigParam.colorMap: lists[i][j]));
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
        private void plcWaitScanOffAsync()  // 先监控plc, 到位后 改监控 server      //不用
        {
            
            Task.Run(async() => 
            {
                await Task.Delay(5 * 60 * 1000);
                while (plcConnected/*true*/)  // or sockcli.Connnected
                {
                    OperateResult<short> readD961 = mInovancePLC.ReadInt16("D961");
                    if (readD961.IsSuccess && readD961.Content == 2)
                    {
                        ifScanOn = false;
                        taskOver = true;
                        break;

                    }
                    Thread.Sleep(200);

                }
                vMonitorandRec();
                
            });
            
        }
        private void WaiteResultandReceive()
        {
            //Thread.Sleep(300);
            //if (plcListen.IsAlive)
            //{
            //    plcListen.Abort();
            //}
            //plcListen = new Thread(new ThreadStart(vMonitorandRec));

            //plcListen.Start();
            //plcListen.Join();
            //if (ifRec)
            //{

            //}
        }
        private void vMonitorandRec()
        {
            if (sock_cli.Connected/* && taskOver*/)
            {
                //string dataSend = "0";
                byte[] buffer = new byte[1024];
                //sock_cli.Send(Encoding.UTF8.GetBytes(dataSend.ToUpper()));

                while (true)
                {
                    if (sock_cli.Receive(buffer) >0)
                    {
                        string strRec = Encoding.UTF8.GetString(buffer);
                        char[] chrs = strRec.ToCharArray();
                        if (chrs[0]== '9')
                        {
                            ifRec = true;
                            break;
                            //return;
                        }
                        
                    }
                    Thread.Sleep(300);
                }
                //message = "Get 9";
                ////--------------------------------------              
                //UpdateTextBox(message);
                UltraImage();
            }
            
        }
        private async void remoteRedisClear()
        {
            await Task.Run(()=> 
            {
                if (sock_cli.Connected)
                {
                    RedisHandle.FlushAll();
                }
            });
        }
              
        private void dispMess(int chartStartX)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() =>
                {
                    List<string> strlist = RedisHandle.GetRangefromList("awav", indexD, indexD + 799);
                    if (strlist.Count >= 800)
                    {
                        //-------------------------Console
                        //List<int> intlist = bytessTolist(ref bytess);
                        //for (int i = 0; i < 10; i++)
                        //{
                        //    //Console.Write(strlist[i]);
                        //    //Console.Write(intlist[i]);
                        //    Console.Write(strlist[i]);
                        //    Console.Write(",");
                        //}
                        //Console.Write("\n");
                        //--------------------------Chart
                        chart1.Series[0].Points.Clear();

                        try
                        {
                            for (int i = chartStartX; i < 800; i++)
                            {
                                chart1.Series[0].Points.AddXY(i * 1.0/* / acount * 800*/, Int32.Parse(strlist[i]) * 1.0);

                            }
                            for (int i = 493; i < 493+30; i++)
                            {
                                if (Int32.Parse(strlist[i])<500)
                                {
                                    labelWarn.BackColor = Color.Red;
                                    break;
                                }
                            }
                        }
                        catch (Exception)
                        {

                            //throw;
                        }

                        indexD = indexD + 800*nWid;

                    }

                }));

            }
            else
            {
                List<string> strlist = RedisHandle.GetRangefromList("awav", indexD, indexD + 799);
                if (strlist.Count >= 800)
                {
                    //-------------------------Console
                    //List<int> intlist = bytessTolist(ref bytess);
                    //for (int i = 0; i < 10; i++)
                    //{
                    //    //Console.Write(strlist[i]);
                    //    //Console.Write(intlist[i]);
                    //    Console.Write(strlist[i]);
                    //    Console.Write(",");
                    //}
                    //Console.Write("\n");
                    //--------------------------Chart
                    chart1.Series[0].Points.Clear();

                    try
                    {
                        for (int i = chartStartX; i < 800; i++)
                        {
                            chart1.Series[0].Points.AddXY(i * 1.0/* / acount * 800*/, Int32.Parse(strlist[i]) * 1.0);

                        }
                    }
                    catch (Exception)
                    {

                        //throw;
                    }

                    indexD = indexD + 800 * nWid;

                }
            }
            //Task task = new Task(() =>
            //{

            //    //Thread.Sleep(1);
            //    //int indexfirst = 0;
            //    //bool NottoEnd = true;


            //});
            //task.Start();
            
        }
        private async void UltraImage()
        {
            await Task.Run(() =>
            {               
                try
                {
                    Ultrascan ultra = new Ultrascan();
                    ultra.ScanProcess();
                }
                catch (Exception e)
                {
                    MessageBox.Show("UltraImage Error:" + e.Message);
                    throw;
                }
                try
                {
                    DispPic();
                }
                catch (Exception e)
                {
                    MessageBox.Show("DispPic Error");
                    //throw;
                }

                //Task.Run(() =>
                //{
                //    MySQlinsert();
                //});
            });

        }
        private void DispPic()
        {
            if (InvokeRequired)
            {
                Invoke(new Action(() =>
                {
                    string imgPath = Path.Combine(Savedir, "Cscan.bmp");
                    //缺陷画框
                    Bitmap bmp = new Bitmap(imgPath/*new Bitmap(imgPath), pictureBox1.Width, pictureBox1.Height*/);
                    //DrawBboxFromCsvToBmp(ref bmp, "D:\\youapi\\deflist.csv");
                    DrawBboxToImage(ref bmp, Path.Combine(Savedir, "deflist.csv"));
                    pictureBox1.Image = bmp;
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                    pictureBox1.Show();

                    
                }));
            }
            else
            {
                string imgPath = Path.Combine(Savedir, "Cscan.bmp");
                //缺陷画框
                Bitmap bmp = new Bitmap(imgPath/*new Bitmap(imgPath), pictureBox1.Width, pictureBox1.Height*/);
                //DrawBboxFromCsvToBmp(ref bmp, "D:\\youapi\\deflist.csv");
                DrawBboxToImage(ref bmp, Path.Combine(Savedir, "deflist.csv"));
                pictureBox1.Image = bmp;
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                pictureBox1.Show();
                
            }



        }
        
        private void DispPicVec(Bitmap bmp)
        {
            //int hgt = pictureBox1.Height;
            if (InvokeRequired)
            {
                BeginInvoke(new Action(() =>
                {
                    //string imgPath = Path.Combine(Savedir, "Cscan.bmp");
                    ////缺陷画框
                    //Bitmap bmp = new Bitmap(imgPath/*new Bitmap(imgPath), pictureBox1.Width, pictureBox1.Height*/);
                    //DrawBboxFromCsvToBmp(ref bmp, "D:\\youapi\\deflist.csv");                  
                    pictureBox1.Image = bmp;
                    pictureBox1.Size = new Size(pictureBox1.Width, /*(int)(hgt / 106.0 */4 * bmp.Height/*)*/); //2-104  4-52
                    pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                    pictureBox1.Invalidate();
                    //pictureBox1.Refresh();
                    pictureBox1.Show();
                   
                }));
            }
            else
            {
                //string imgPath = Path.Combine(Savedir, "Cscan.bmp");
                ////缺陷画框
                //Bitmap bmp = new Bitmap(imgPath/*new Bitmap(imgPath), pictureBox1.Width, pictureBox1.Height*/);
                ////DrawBboxFromCsvToBmp(ref bmp, "D:\\youapi\\deflist.csv");
                //DrawBboxToImage(ref bmp, Path.Combine(Savedir, "deflist.csv"));
                pictureBox1.Image = bmp;
                pictureBox1.Size = new Size(pictureBox1.Width, /*(int)(hgt / 106.0 */2 * bmp.Height/*)*/);
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                //pictureBox1.Refresh();
                pictureBox1.Invalidate();
                pictureBox1.Show();

            }
        }
        private void MySQlinsert()
        {
            //*******************************
            //using(FileStream fs=new FileStream(dir + "bmp.bmp",FileMode.Open, FileAccess.Read))
            //{
            //    using(StreamReader sr=new StreamReader(fs))
            //    {

            //    }
            //}                      
            //byte[] bytes = PictureHelper.GetPictureBytes(dir + "bmp.bmp");
            ////*******************************
            //string connectStr = "server=127.0.0.1;port=3306;database=mygamedb;user=root;password=root;SslMode=none;";
            //MySqlConnection conn = new MySqlConnection(connectStr);
            //try
            //{
            //    conn.Open();

            //    string sql = "insert into user(username,password,registerdate) value('ETX','1578','" + DateTime.Now + "')";//DateTime.Now调用时间
            //    MySqlCommand cmd = new MySqlCommand(sql, conn);
            //    //cmd.ExecuteNonQuery();//插入 删除 修改
            //    int result = cmd.ExecuteNonQuery();//插入 删除 返回值是数据库中受影响的数据的行数
            //}
            //catch (Exception e)
            //{
            //    Console.WriteLine(e.ToString());
            //    throw;
            //}
            //finally
            //{
            //    conn.Clone();
            //}
        }
        #region Utility


        private void ConnectPLC()
        {
            //string plcIP = IniAPI.INIGetStringValue(Global.IniPath, "PLC", "IP", "");
            string plcIP = "192.168.1.88";
            //int plcPort = int.Parse(IniAPI.INIGetStringValue(Global.IniPath, "PLC", "PORT", ""));
            int plcPort = 502;
            try
            {
                mInovancePLC = new InovanceTcpNet(InovanceSeries.H5U, plcIP, plcPort);
                mInovancePLC.SetPersistentConnection();

                if (mInovancePLC.IpAddressPing() == IPStatus.Success)
                {
                    plcConnected = true;
                    //MessageBox.Show($"PLC, {plcIP}:{plcPort}  已连接");
                    txtToPLC.Text = "PLC OK";
                }
                else
                {
                    //MessageBox.Show($"PLC, {plcIP}:{plcPort}  连接失败，错代码:{mInovancePLC.SocketKeepAliveTime}");
                    txtToPLC.Text = "PLC Failed";
                }
                
            }
            catch (Exception ex)
            {
                //MessageBox.Show($"PLC, {plcIP}:{plcPort} 连接失败 ,错误内容: {ex.Message}");
                txtToPLC.Text = "PLC Failed";
            }
            finally
            {
                txtToPLC.Update();
            }
        }
        private void bnStop_Click(object sender, EventArgs e)
        {
            //if (sock_cli.Connected)
            //{
            //    //sock_cli.Disconnect(true);
            //    string dataSend = "0";
            //    sock_cli.Send(Encoding.UTF8.GetBytes(dataSend.ToUpper()));
            //    //while (true)
            //    //{
            //    //    string str = "start";
            //    //    sock_cli.Send(Encoding.UTF8.GetBytes(str.ToUpper()));
            //    //    byte[] buffer = new Byte[1024];
            //    //    int numRec = sock_cli.Receive(buffer);
            //    //    string str1 = Encoding.UTF8.GetString(buffer, 0, numRec);
            //    //    Console.WriteLine(str1);
            //    //}

            //    //
            //    if (InvokeRequired)
            //    {
            //        Task.Run(new Action(() => {

            //            BeginInvoke(new Action(() => {

            //                txtState.Text = "Send:" + dataSend;
            //                txtState.Update();

            //            }));

            //        }));

            //    }
            //    else
            //    {
            //        txtState.Text = "Send:" + dataSend;
            //        txtState.Update();
            //    }
            //}

            //timer1.Stop();
        }
        private /*async */void plcOffCheck()
        {
            //Task task = new Task(new Action(()=> 
            //{
            //    while (ifplcOn == true)
            //    {
            //        OperateResult<short> readD961 = mInovancePLC.ReadInt16("D961");
            //        if (readD961.IsSuccess && readD961.Content == 0)
            //        {

            //            //timer1.Start();
            //            lock (_obj)
            //            {
            //                ifplcOn = false;
            //                break;                           
            //            }



            //        }
            //        else
            //        {                       
            //            BeginInvoke(new Action(() =>
            //            {
            //                Thread.Sleep(100);
            //                dispMess();
            //                Application.DoEvents();

            //            }));



            //        }
            //    }
            //    if (txtToPLC.InvokeRequired)
            //    {
            //        BeginInvoke(new Action(()=> 
            //        {
            //            txtToPLC.Text = "Check Stop";
            //            txtToPLC.Update();
            //            //txtUltGo.Text = "Go";
            //            //txtUltGo.Refresh();
            //        }));
            //    }
            //    else
            //    {
            //        txtToPLC.Text = "Check Stop";
            //        txtToPLC.Update();
            //        //txtUltGo.Text = "Go";
            //        //txtUltGo.Refresh();
            //    }


            //}));
            //task.Start();
            //await task;



        }
        //private void plcRunloop1()
        //{
        //    if (txtToPLC.InvokeRequired)
        //    {
        //        BeginInvoke(new Action(() =>
        //        {
        //            while (ifplcOn == false)
        //            {
        //                OperateResult<short> readD961 = mInovancePLC.ReadInt16("D961");
        //                if (readD961.IsSuccess && readD961.Content == 1)
        //                {
        //                    //timer1.Start();
        //                    ifplcOn = true;
        //                    txtToPLC.Text = "Check Start";
        //                    txtToPLC.Update();
        //                    //txtUltGo.Text = "Go";
        //                    //txtUltGo.Refresh();
        //                    break;

        //                }
        //            }
        //            bnStart.PerformClick();


        //        }));
        //    }
        //    else
        //    {
        //        while (ifplcOn == false)
        //        {
        //            OperateResult<short> readD961 = mInovancePLC.ReadInt16("D961");
        //            if (readD961.IsSuccess && readD961.Content == 1)
        //            {
        //                //timer1.Start();
        //                ifplcOn = true;
        //                txtToPLC.Text = "Check Start";
        //                txtToPLC.Update();
        //                //txtUltGo.Text = "Go";
        //                //txtUltGo.Refresh();
        //                break;

        //            }
        //        }
        //        bnStart.PerformClick();
        //    }
        //}
        private static List<int> bytessTolist(ref byte[][] bytess)
        {
            List<string> strlist = new List<string>();
            List<int> intlist = new List<int>();
            for (int i = 0; i < 800; i++)
            {
                byte[] bytes = bytess[i];
                string str = System.Text.Encoding.UTF8.GetString(bytes);
                //strlist.Add(str);
                intlist.Add(Int32.Parse(str));
            }
            return intlist;
        }
        Bitmap bmp;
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
            if (new FileInfo(Path.Combine(Savedir, "deflist.csv")).Exists)
            {
                FileInfo fi = new FileInfo(Path.Combine(Savedir, "deflist.csv"));
                fi.Delete();

            }
            using (FileStream fs = new FileStream(Path.Combine(Savedir, "deflist.csv"), FileMode.Append, FileAccess.Write))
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
        private void DetectRegionOnlyHeat(ref HImage img, int[] rect, out List<float[]> outlist)
        {
            outlist = new List<float[]>();
            if (null != img)
            {
                HOperatorSet.GenRectangle1(out HObject ho_rect, rect[0], rect[1], rect[2], rect[3]);
                HOperatorSet.ReduceDomain(img, ho_rect, out HObject ho_imgRed);
                //HImage imgreduce=img.ReduceDomain((HRegion)ho_rect);
                //HRegion hr_Region= ho_imgRed.BinaryThreshold("max_separability", "dark", out HTuple hv_UsedThreshold);
                HOperatorSet.BinaryThreshold(ho_imgRed, out HObject ho_region, "max_separability", "dark", out HTuple hv_UsedThreshold);
                //HRegion hr_RegionConnection=hr_Region.Connection();
                HOperatorSet.Connection(ho_region, out HObject ho_Connection);
                //HRegion hr_Select = hr_RegionConnection.SelectShape("area", "and", 10, 9999);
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
        private void DrawBboxToImage(ref Bitmap img, string csvfile)
        {
            List<int[]>  list = new List<int[]>();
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

                using (MemoryStream ms = new MemoryStream())
                {
                    //Bitmap bmp = new Bitmap(Path.Combine(Savedir, "Cscan.bmp"));
                    Graphics g = Graphics.FromImage(img);
                    for (int i = 0; i < list.Count; i++)
                    {

                        g.DrawRectangle(new Pen(Color.Black, 0.2f), new Rectangle(list[i][1] - list[i][2] / 2, list[i][0] - list[i][3] / 2, list[i][2], list[i][3]));
                        g.DrawString((i+1).ToString(), new Font("Times New Roman", 6), new SolidBrush(Color.Black), new PointF(list[i][1] - list[i][2] / 2 - 5, list[i][0] - 4));
                        DataRow dr = dt.NewRow();
                       
                        dr["序号"] = (i + 1);
                        dr["坐标X"] = list[i][1] * 2 + 880;  //col
                        dr["坐标Y"] = list[i][0] * 10; //row
                        dr["宽度"] = list[i][2] * 2;  //width
                        dr["高度"] = list[i][3] * 10;  //height
                        dr["面积"] = list[i][4] * 2*10;
                        dt.Rows.Add(dr);
                    }
                    dataGridView1.DataSource = dt;
                    
                    //g.Save();
                    //bmp.Save(Path.Combine(Savedir, "Cscan0.bmp"));
                }

                pictureBox1.Image = img;
                pictureBox1.SizeMode = PictureBoxSizeMode.StretchImage;
                pictureBox1.Show();
             
            }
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


        #endregion

        private void btnSetParam_Click(object sender, EventArgs e)
        {
            //ConfigHelper.ConfigIni.Instance.WriteIniString("File", "Dir", "D:\\youapi");
            //ConfigHelper.ConfigIni.Instance.WriteIniInt("MoveMents", "StepXmm", 2);
            //ConfigHelper.ConfigIni.Instance.WriteIniInt("MoveMents", "StepYmm", 5);
            //ConfigHelper.ConfigIni.Instance.WriteIniInt("MoveMents", "TicksPerMM", 1333);
            //ConfigHelper.ConfigIni.Instance.WriteIniString("Redis", "KeyAwav", "awav");
            //ConfigHelper.ConfigIni.Instance.WriteIniString("Redis", "KeyImage", "iamge");
            //ConfigHelper.ConfigIni.Instance.WriteIniString("Redis", "KeyCoord", "coord");
            //---------------------------------------------------------------------------
            //ConfigHelper.ConfigIni.Instance.WriteIniString("PLC", "StartStop", "D961");
            //ConfigHelper.ConfigIni.Instance.WriteIniString("Socket", "sockRsvA", "1");
            //ConfigHelper.ConfigIni.Instance.WriteIniString("Socket", "sockRsvC", "3");
            //ConfigHelper.ConfigIni.Instance.WriteIniString("Redis", "KeyDwav", "adef");
            //ConfigHelper.ConfigIni.Instance.WriteIniString("Redis", "KeyDImg", "def");
            //ConfigHelper.ConfigIni.Instance.WriteIniInt("UltraA", "ConfSource", 3);
            //ConfigHelper.ConfigIni.Instance.WriteIniString("UltraA", "Adapter", "Intel(R) Gigabit ET Dual Port Server Adapter");
            //ConfigHelper.ConfigIni.Instance.WriteIniInt("MoveMents", "Speed", 120);
            //------------------------------------------------------------------------------
            //ConfigHelper.ConfigIni.Instance.WriteIniInt("UltraC", "ColorMap", 2000);
            //ConfigHelper.ConfigIni.Instance.WriteIniInt("UltraA", "DoorLow", 493);
            //ConfigHelper.ConfigIni.Instance.WriteIniInt("UltraA", "DoorHigh", 524);
            ////ConfigHelper.ConfigIni.Instance.WriteIniInt("UltraA", "AThre", 1000);
            //ConfigHelper.ConfigIni.Instance.WriteIniInt("MoveMents", "Distance", 600);
            //ConfigHelper.ConfigIni.Instance.WriteIniInt("MoveMents", "CheckSpeed", 100);
        }

        private void chart1_Paint(object sender, PaintEventArgs e)
        {
            Graphics g = chart1.CreateGraphics();
            g.DrawLine(new Pen(new SolidBrush(Color.Red)), 290, 105, 310, 105);
        }

        private void chart1_PrePaint(object sender, ChartPaintEventArgs e)
        {
            Graphics g = chart1.CreateGraphics();
            g.DrawLine(new Pen(new SolidBrush(Color.Red)), 290, 105, 310, 105);
        }

        private void btnConnectTcp_Click(object sender, EventArgs e)
        {

        }
    }

}
