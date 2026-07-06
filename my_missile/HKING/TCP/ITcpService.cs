using System;

namespace HKING.tcp
{
    /// <summary>
    /// TCP委托定义
    /// </summary>
    public struct TcpEvent
    {
        //定义消息事件

        /// <summary>
        /// 接收客户端消息回调
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="msg"></param>
        public delegate void MsgCallBack(object sender, SocketMsgEventArgs msg);

        //定义状态事件

        /// <summary>
        /// 通讯状态位
        /// </summary>
        /// <param name="sender"></param>
        /// <param name="state"></param>
        public delegate void StateCallBack(object sender, SocketStateEventArgs state); 
    }

    /// <summary>
    /// 接口定义
    /// </summary>
    public interface ITcpService
    {
        /// <summary>
        /// 消息事件
        /// </summary>
        event TcpEvent.MsgCallBack SocketMsgEvent;
        /// <summary>
        /// 状态事件
        /// </summary>
        event TcpEvent.StateCallBack SocketStateEvent;

        void InitService(string strAddr, int nPort);

        bool IsServiceConnected();

        void SendMsg(String data);

        void SendMsg(byte[] data);

        void CloseSocket();
    }
}
