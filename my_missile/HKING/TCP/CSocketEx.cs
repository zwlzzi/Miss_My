/*********************************************************************************
 * Module: DotNet SOCKET TCP/UDP CLASS
 * PowerBy: Criss  1724253303 AllRights Reserved
 * Update: 2019.09.01_1700
 * Release:https://www.51halcon.com/thread-873-1-1.html
 * *******************************************************************************/
using System;
using System.Text;
using System.Net;
using System.Net.Sockets;
using System.Threading;
using NLog;

namespace HKING.tcp
{
    public class StateObject
    {
        public Socket workSocket = null;
        public const int BufferSize = 4096;
        public byte[] buffer = new byte[BufferSize];
    }

    /**
     * SOCKET状态标志位
     * */
    public enum SocketState
    {
        /// <summary>
        /// 未知状态
        /// </summary>
        NONE,
        /// <summary>
        /// 在线状态
        /// </summary>
        ONLINE,
        /// <summary>
        /// 离线状态
        /// </summary>
        OFFLINE,
        /// <summary>
        /// 错误状态
        /// </summary>
        ERROR,
        /// <summary>
        /// 连接成功状态
        /// </summary>
        CONNECTED,
        /// <summary>
        /// 断开连接状态
        /// </summary>
        DISCONNECT
    };

    #region 自定义消息/状态 EventArgs
    /// <summary>
    /// 自定义 Socket 消息体
    /// </summary>
    public class SocketMsgEventArgs:EventArgs
    {
        public byte[] data;
        public int nLength;
        public SocketMsgEventArgs()
        {
            data = null;
            nLength = 0;
        }
    }

    /// <summary>
    /// 自定义 Socket 状态体
    /// </summary>
    public class SocketStateEventArgs : EventArgs
    {
        public SocketState state;
        public byte[] stateInfo;

        public SocketStateEventArgs()
        {
            state = SocketState.NONE;
            stateInfo = null;
        }
    }

    #endregion

   
    /// <summary>
    /// TCP服务端类
    /// </summary>
    public class TCPServer : ITcpService
    {
        private static readonly Logger mLogger = LogManager.GetCurrentClassLogger();

        //私有变量
        private SocketMsgEventArgs m_msgEvent = new SocketMsgEventArgs();
        private SocketStateEventArgs m_stateEvent = new SocketStateEventArgs();
        private Socket m_Listener = null; //仅用于接受连接
        private Socket m_Client = null; //用于单客户数据通讯
        private string m_strClientInfo = null; //客户端IP+端口数据
        private bool m_bServiceState = false;
        private bool m_bClientState = false;

        public event TcpEvent.MsgCallBack SocketMsgEvent;
        public event TcpEvent.StateCallBack SocketStateEvent;

        /// <summary>
        /// 客户端IP+端口数据
        /// </summary>
        public string ClientInfo
        {
            get
            {
                return m_strClientInfo;
            }
        }

        /// <summary>
        /// 初始化服务
        /// </summary>
        /// <param name="strAddr"></param>
        /// <param name="nPort"></param>
        public void InitService(string strAddr, int nPort)
        {
            try
            {
                //创建套接字  
                m_Listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);

                IPEndPoint ipe = new IPEndPoint(IPAddress.Parse(strAddr.Trim()), nPort);
                m_Listener.Bind(ipe);
                m_Listener.Listen(10);

                //开启异步监听连接    
                m_Listener.BeginAccept(new AsyncCallback(AcceptCallback), m_Listener);
                m_stateEvent.state = SocketState.ONLINE;
                SocketStateEvent?.Invoke(this, m_stateEvent);
                m_bServiceState = true;
            }
            catch (Exception ex)
            {
                mLogger.Error("InitService err");
                mLogger.Error(ex);

                m_stateEvent.state = SocketState.ERROR;
                m_stateEvent.stateInfo = Encoding.Default.GetBytes(ex.Message);
                SocketStateEvent?.Invoke(this, m_stateEvent);
                m_bServiceState = false;
            }
        }

        private void AcceptCallback(IAsyncResult iar)
        {
            try
            {
                m_Listener = (Socket)iar.AsyncState;
                Socket client = m_Listener.EndAccept(iar); //结束接收请求

                if (null != client)
                {
                    m_Client = client;
                    //创建状态对象    
                    StateObject state = new StateObject();
                    state.workSocket = client;
                    m_strClientInfo = client.RemoteEndPoint.ToString();

                    //发送信息
                    m_stateEvent.state = SocketState.CONNECTED;
                    m_stateEvent.stateInfo = null;
                    m_stateEvent.stateInfo = Encoding.Default.GetBytes(m_strClientInfo);
                    SocketStateEvent?.Invoke(this, m_stateEvent);
                    m_bClientState = true;

                    //开始接受消息
                    client.BeginReceive(state.buffer, 0, StateObject.BufferSize, 0, new AsyncCallback(ReceiveCallback), state);
                }
                else
                {
                    m_stateEvent.state = SocketState.OFFLINE;
                    m_stateEvent.stateInfo = null;
                    m_stateEvent.stateInfo = Encoding.Default.GetBytes(m_strClientInfo);
                    SocketStateEvent?.Invoke(this, m_stateEvent);
                    m_bClientState = false;
                }
            }
            catch (Exception ex)
            {
                mLogger.Error("AcceptCallback err");
                mLogger.Error(ex);
                Console.WriteLine(ex.Message);
            }
        }

        /// <summary>
        /// 服务是否有正常初始化
        /// true:正常
        /// </summary>
        /// <returns></returns>
        public bool IsServiceConnected()
        {
            return m_bServiceState;
        }

        /// <summary>
        /// 客户端是否有链接上
        /// true:已链接
        /// </summary>
        /// <returns></returns>
        public bool IsClientConnected()
        {
            return m_bClientState;
        }

        private void ReceiveCallback(IAsyncResult ar)
        {
            try
            {
                StateObject state = (StateObject)ar.AsyncState;
                Socket client = state.workSocket;
                //读取数据
                int bytesRead = client.EndReceive(ar);
                if (bytesRead > 0)
                {
                    m_msgEvent.data = state.buffer;
                    m_msgEvent.nLength = bytesRead;
                    SocketMsgEvent?.Invoke(this, m_msgEvent);

                    //继续接收异步消息
                    m_Client.BeginReceive(state.buffer, 0, StateObject.BufferSize, 0, new AsyncCallback(ReceiveCallback), state);
                }
                else
                {
                    m_stateEvent.state = SocketState.DISCONNECT;
                    m_stateEvent.stateInfo = null;
                    SocketStateEvent?.Invoke(this, m_stateEvent);
                    m_bClientState = false;
                    m_Listener.BeginAccept(new AsyncCallback(AcceptCallback), m_Listener);
                }
            }
            catch (Exception ex)
            {
                mLogger.Error("ReceiveCallback err");
                mLogger.Error(ex);
                Console.WriteLine(ex.Message);
            }
        }

        public void SendMsg(String data)
        {
            if (m_Client != null)
            {
                byte[] byteArray = Encoding.Default.GetBytes(data);
                m_Client.BeginSend(byteArray, 0, byteArray.Length, 0, new AsyncCallback(SendCallback), m_Client);
            }

        }

        public void SendMsg(byte[] data)
        {
            if (m_Client != null)
            {
                m_Client.BeginSend(data, 0, data.Length, 0, new AsyncCallback(SendCallback), m_Client);
            }

        }

        private void SendCallback(IAsyncResult ar)
        {
            try
            {
                Socket handler = (Socket)ar.AsyncState;
                int bytesSent = handler.EndSend(ar);
            }
            catch (Exception ex)
            {
                mLogger.Error("SendCallback err");
                mLogger.Error(ex);
                m_stateEvent.state = SocketState.ERROR;
                m_stateEvent.stateInfo = Encoding.Default.GetBytes(ex.Message);
                SocketStateEvent?.Invoke(this, m_stateEvent);
            }
        }

        public void CloseSocket()
        {
            try
            {
                if (null != m_Client)
                {
                    m_Client.BeginDisconnect(false, new AsyncCallback(DisConnectCallback), m_Client);
                }
                if (null != m_Listener)
                {
                    if (m_Listener.Connected)
                    {
                        m_Listener.Shutdown(SocketShutdown.Both);
                        m_Listener.Disconnect(false);
                    }
                    m_Listener.Close();
                    m_bServiceState = false;
                }
            }
            catch (Exception ex)
            {
                mLogger.Error("CloseSocket err");
                mLogger.Error(ex);
                m_stateEvent.state = SocketState.ERROR;
                m_stateEvent.stateInfo = Encoding.Default.GetBytes(ex.Message);
                SocketStateEvent?.Invoke(this, m_stateEvent);
            }

        }

        private void DisConnectCallback(IAsyncResult ar)
        {
            try
            {
                Socket client = (Socket)ar.AsyncState;
                client.EndDisconnect(ar);
                client.Close();
                client.Dispose();
                m_Client = null;
                m_bClientState = false;
            }
            catch (Exception ex)
            {
                mLogger.Error("DisConnectCallback err");
                mLogger.Error(ex);
                Console.WriteLine(ex.Message);
            }
        }
    }

    /// <summary>
    /// TCP客户端类
    /// </summary>
    public class TCPClient : ITcpService
    {

        public event TcpEvent.MsgCallBack SocketMsgEvent = null;
        public event TcpEvent.StateCallBack SocketStateEvent = null;

        //私有方法
        private SocketMsgEventArgs m_msgEvent = new SocketMsgEventArgs();
        private SocketStateEventArgs m_stateEvent = new SocketStateEventArgs();
        private Socket m_Client = null;
        private string m_strClientInfo = null; //客户端IP+端口数据
        private bool m_bClientState = false;
        private bool m_bPersistPort = false;
        private string m_strIPaddr;
        private int m_nIPPort;
        private bool m_bReConnect = false;
        private int m_nReConnDelay = 3000;
        private static readonly Logger mLogger = LogManager.GetCurrentClassLogger();

        /// <summary>
        /// 客户端IP+端口数据
        /// </summary>
        public string ClientInfo
        {
            get
            {
                return m_strClientInfo;
            }
        }

        /// <summary>
        /// 是否固定端口号
        /// true:是，默认false
        /// </summary>
        public bool PersistPort
        {
            set { m_bPersistPort = value; }
        }

        /// <summary>
        /// 链接服务器
        /// </summary>
        /// <param name="strAddr"></param>
        /// <param name="nPort"></param>
        public void InitService(string strAddr, int nPort)
        {
            m_strIPaddr = strAddr.Trim();
            m_nIPPort = nPort;
            int tryNums = 4;

            while (!ConnectService() && tryNums > 0)
            {
                tryNums--;
            }
            if (tryNums <= 0)
            {
                throw new ApplicationException("连接服务器失败");
            }
        }
        /// <summary>
        /// 是否支持断线重连
        /// </summary>
        /// <param name="bEn">true:支持</param>
        /// <param name="nDelay">延迟多久重连，单位ms</param>
        public void EnableReConnect(bool bEn, int nDelay = 3000)
        {
            m_bReConnect = bEn;
            m_nReConnDelay = nDelay;
        }

        /// <summary>
        /// 是否已链接
        /// </summary>
        /// <returns></returns>
        public bool IsServiceConnected()
        {
            return m_bClientState;
        }

      
        public void SendMsg(String data)
        {
            try
            {
                if (null != m_Client)
                {
                    byte[] byteData = Encoding.UTF8.GetBytes(data);
                    m_Client.BeginSend(byteData, 0, byteData.Length, 0, new AsyncCallback(SendCallback), m_Client);
                }
            }
            catch (Exception ex)
            {
                mLogger.Error("CloseSocket err"+ex.Message);
            }
           
        }

        public void SendMsg(byte[] data)
        {
            if (null != m_Client)
            {
                m_Client.BeginSend(data, 0, data.Length, 0, new AsyncCallback(SendCallback), m_Client);
            }

        }

        public void CloseSocket()
        {
            try
            {
                if (null != m_Client)
                {
                    m_Client.BeginDisconnect(false, new AsyncCallback(DisConnectCallback), m_Client);
                }
            }
            catch (Exception ex)
            {
                mLogger.Error("CloseSocket err");
                mLogger.Error(ex);
                m_stateEvent.state = SocketState.ERROR;
                m_stateEvent.stateInfo = Encoding.Default.GetBytes(ex.Message);
                SocketStateEvent?.Invoke(this, m_stateEvent);
            }
        }

        private bool ConnectService()
        {
            //端口及IP  
            IPEndPoint ipe = new IPEndPoint(IPAddress.Parse(m_strIPaddr), m_nIPPort);
            //创建套接字  
            Socket client = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
            //固定端口
            if (m_bPersistPort)
            {
                client.Bind(ipe);
            }
            //开始连接到服务器
            IAsyncResult result = client.BeginConnect(ipe, new AsyncCallback(ConnectCallback), client);

            bool success = result.AsyncWaitHandle.WaitOne(2000, true);
            if (client.Connected)
            {
                // client.EndConnect(result);
            }
            else
            {
                client.Close();
                return false;
            }
            return true;
        }

        private void ConnectCallback(IAsyncResult ar)
        {
            try
            {
                Socket client = (Socket)ar.AsyncState;
                client.EndConnect(ar);
                m_Client = client;

                //创建状态对象    
                StateObject state = new StateObject();
                state.workSocket = client;


                //开启数据回调
                client.BeginReceive(state.buffer, 0, StateObject.BufferSize, 0, new AsyncCallback(ReceiveCallBack), state);
                m_strClientInfo = client.LocalEndPoint.ToString();

                m_stateEvent.state = SocketState.CONNECTED;
                m_stateEvent.stateInfo = Encoding.Default.GetBytes(m_strClientInfo);
                SocketStateEvent?.Invoke(this, m_stateEvent);
                m_bClientState = true;
            }
            catch (Exception ex)
            {
                mLogger.Error("ConnectCallback err");
                mLogger.Error(ex);
                m_stateEvent.state = SocketState.ERROR;
                m_stateEvent.stateInfo = Encoding.Default.GetBytes(ex.Message);
                SocketStateEvent?.Invoke(this, m_stateEvent);
                m_bClientState = false;
            }
        }



        private void ReceiveCallBack(IAsyncResult ar)
        {
            try
            {
                StateObject state = (StateObject)ar.AsyncState;
                Socket client = state.workSocket;
                //读取数据   
                int bytesRead = client.EndReceive(ar);
                if (bytesRead > 0)
                {
                    m_msgEvent.data = state.buffer;
                    m_msgEvent.nLength = bytesRead;
                    SocketMsgEvent?.Invoke(this, m_msgEvent);
                    client.BeginReceive(state.buffer, 0, StateObject.BufferSize, 0, new AsyncCallback(ReceiveCallBack), state);
                }
                else
                {
                    m_stateEvent.state = SocketState.OFFLINE;
                    m_stateEvent.stateInfo = Encoding.Default.GetBytes("Tcp Server Was Closed");
                    SocketStateEvent?.Invoke(this, m_stateEvent);
                    CloseSocket();

                    if (m_bReConnect)
                    {
                        Thread.Sleep(m_nReConnDelay);
                        ConnectService();
                    }
                }
            }
            catch (Exception ex)
            {
                mLogger.Error("ReceiveCallBack err");
                mLogger.Error(ex);
                Console.WriteLine(ex.Message);
            }
        }

        private void SendCallback(IAsyncResult ar)
        {
            try
            {
                Socket client = (Socket)ar.AsyncState;
                int bytesSent = client.EndSend(ar);
            }
            catch (Exception ex)
            {
                mLogger.Error("SendCallback err");
                mLogger.Error(ex);
                m_stateEvent.state = SocketState.ERROR;
                m_stateEvent.stateInfo = Encoding.Default.GetBytes(ex.Message);
                SocketStateEvent?.Invoke(this, m_stateEvent);
            }
        }

        private void DisConnectCallback(IAsyncResult ar)
        {
            try
            {
                Socket client = (Socket)ar.AsyncState;
                client.EndDisconnect(ar);
                client.Close();
                client.Dispose();
                m_Client = null;
                m_bClientState = false;
            }
            catch (Exception ex)
            {
                mLogger.Error("DisConnectCallback err");
                mLogger.Error(ex);
                Console.WriteLine(ex.Message);
            }
        }
    }

}
