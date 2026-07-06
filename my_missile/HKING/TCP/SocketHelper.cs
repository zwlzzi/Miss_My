using HKING.Logs.Manager;
using System;
using System.Text;

namespace HKING.tcp
{

    public class IPInfo
    {
        public string m_strIPAddr;
        public int m_nIPPort;
        public IPInfo()
        {
            m_strIPAddr = "127.0.0.1";
            m_nIPPort = 60000;
        }

        public IPInfo(string ip, int port)
        {
            m_strIPAddr = ip;
            m_nIPPort = port;
        }
    }


    public class SocketHelper
    {
        /// <summary>
        /// 网口Socket服务
        /// </summary>
        /// <param name="buff"></param>
        /// <param name="nLen"></param>
        public delegate void SocketMessage(byte[] buff, int nLen);

        /// <summary>
        /// 定义Socket接口变量
        /// </summary>
        public ITcpService m_Socket = null;
        /// <summary>
        /// 服务器或者客户端标志位
        /// true:服务器，false:客户端
        /// </summary>
        private bool m_IsTcpServer = true;

        /// <summary>
        /// ip地址和端口
        /// </summary>
        public IPInfo m_IPInfo;

        //网口接收消息委托
        public SocketMessage m_SockMsg = null;
        public SocketMessage m_SockState = null;


        //析构函数
        ~SocketHelper()
        {
            CloseSocket();
        }

        public SocketHelper(IPInfo ip_info)
        {
            m_IPInfo = ip_info;
        }


        /// <summary>
        /// 网口初始化
        /// </summary>
        /// <param name="_IsTcpServer">true为服务器；false为客户端</param>
        /// <returns></returns>
        public bool InitSocket(bool _IsTcpServer)
        {
            try
            {
                m_IsTcpServer = _IsTcpServer;
                if (m_IsTcpServer)
                {
                    m_Socket = new TCPServer();
                }
                else
                {
                    m_Socket = new TCPClient();
                    //允许作为客户端使用重连机制 间隔 5s 默认为false
                    ((TCPClient)m_Socket).EnableReConnect(true, 2000);
                }
                m_Socket.SocketStateEvent += RecvSockState;
                m_Socket.SocketMsgEvent += RecvSockMsg;
                m_Socket.InitService(m_IPInfo.m_strIPAddr, m_IPInfo.m_nIPPort);
            }
            catch (Exception ex)
            {
               LogManager.Error.WriteLog("InitSocket err");
               LogManager.Error.WriteLog(ex.Message);
                return false;
            }
            return true;
        }

        public void RegCallback(SocketMessage state, SocketMessage msg)
        {
            m_SockMsg = msg;
            m_SockState = state;
        }

        //关闭网口
        public void CloseSocket()
        {
            if(null != m_Socket)
            {
                m_Socket.CloseSocket();
            }
        }

        //接收网口状态
        private void RecvSockState(object sender, SocketStateEventArgs state)
        {
            string strTmp = "";
            if (state.stateInfo.Length > 0) { strTmp = Encoding.Default.GetString(state.stateInfo); }

            if (null != m_SockState)
            {
                string strState = string.Format("{0} {1}", state.state.ToString(), strTmp);
                byte[] buff = Encoding.Default.GetBytes(strState);
                m_SockState(buff, buff.Length);
            }
        }

        //接收网口信息
        private void RecvSockMsg(object sender, SocketMsgEventArgs msg)
        {
            if(null != m_SockMsg)
            {
                m_SockMsg(msg.data, msg.nLength);
            }
            
        }

        //发送数据
        public void Send(string str)
        {
            m_Socket.SendMsg(str);
        }
        public void Send(byte[] str)
        {
            m_Socket.SendMsg(str);
        }
        /// <summary>
        /// 获取客户端/服务端信息（IP+端口）
        /// </summary>
        /// <returns></returns>
        public string GetTCPInfo()
        {
            if (m_IsTcpServer)
            {
                TCPServer server = (TCPServer)m_Socket;
                return server.ClientInfo;
            }
            else
            {
                TCPClient client = (TCPClient)m_Socket;
                return client.ClientInfo;
            }
        }
            
    }

}
