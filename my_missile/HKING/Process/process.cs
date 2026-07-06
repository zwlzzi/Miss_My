using System.Collections.Generic;
using System.Threading;

namespace HKING.process
{
    /// <summary>
    /// 开启一个线程，循环多个任务
    /// </summary>
    public class process
    {
        public List<BaseModule> m_ModuleList = new List<BaseModule>();
        public Thread m_Thread;
        public int Refresh_Time = 50;
        //控制工作线程工作，设置为false时，表示程序退出，线程停止
         bool b_IsRunning = true;  
        public void Start()
        {
            if (m_Thread == null)
            {
                m_Thread = new Thread(DoAction);
                m_Thread.IsBackground = true;
                m_Thread.Start();
            }
        }
        public void Stop()
        {
            b_IsRunning = false;
            if (m_Thread!=null|| m_Thread.IsAlive)
            {
                m_Thread.Abort();
            }
        }

        public void DoAction()
        {
            while (true)
            {
                if (!b_IsRunning)
                {
                    break;
                }
                foreach (BaseModule module in m_ModuleList.ToArray())
                {
                    if (!module.m_bIgnore)
                    {
                        module.DoAction();
                    }
                }
                Thread.Sleep(Refresh_Time);
            }
        }
    }
}
