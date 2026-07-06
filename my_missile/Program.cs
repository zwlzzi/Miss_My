using HKING;
using Missile.Forms;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Missile
{
    static class Program
    {
        /// <summary>
        /// 应用程序的主入口点。
        /// </summary>
        [STAThread]
        static void Main()
        {
            //HslCommunication 授权
            HslHelp.HslcommunTest_AndVerify();
            //HslControls 授权
            HslHelp.HslControlTest_AndVerify();
            //使用 Threading 的同步基元对象 Mutex，根据 ProductName 通过方法操作把判断值赋给 ret 标志
            System.Threading.Mutex mutex = new System.Threading.Mutex(true, Application.ProductName, out bool ret);
            //定义一个变量，用于存储是否已有打开的客户端的标志
            if (ret)
            {
                //如果 ret 标志为 true，则说明没有已打开的客户端，运行程序，打开新的客户端
                System.Windows.Forms.Application.EnableVisualStyles();   //这两行实现   XP   可视风格   
                System.Windows.Forms.Application.DoEvents();             //这两行实现   XP   可视风格   
                System.Windows.Forms.Application.Run( FormHelp.Form_Login);
               // System.Windows.Forms.Application.Run(new FormSetting());
                mutex.ReleaseMutex();
            }
            else
            {
                //如果 ret 标志为 false，则说明已有打开的客户端，不能继续打开，程序退出
                MessageBox.Show(null, "请使用【ctrl】+【alt】+【delete】组合键进入任务管理器，终止原有程序后再启动。\n\n这个程序即将退出。",
                    Application.ProductName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                Application.Exit();//退出程序   
            }
           
        }
    }
}
