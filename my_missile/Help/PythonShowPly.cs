using HKING.Iniapi;
using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Linq;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Missile.Help
{
    public class PythonShowPly
    {
        #region Python
        [DllImport("user32.dll", EntryPoint = "GetWindowThreadProcessId", SetLastError = true,
        CharSet = CharSet.Unicode, ExactSpelling = true,
        CallingConvention = CallingConvention.StdCall)]
        private static extern long GetWindowThreadProcessId(long hWnd, long lpdwProcessId);
        [DllImport("user32.dll", SetLastError = true)]
        private static extern IntPtr FindWindow(string lpClassName, string lpWindowName);

        [DllImport("user32.dll", SetLastError = true)]
        private static extern long SetParent(IntPtr hWndChild, IntPtr hWndNewParent);

        [DllImport("user32.dll", EntryPoint = "GetWindowLongA", SetLastError = true)]
        private static extern long GetWindowLong(IntPtr hwnd, int nIndex);

        [DllImport("user32.dll", EntryPoint = "SetWindowLongA", SetLastError = true)]
        private static extern long SetWindowLong(IntPtr hwnd, int nIndex, long dwNewLong);
        //private static extern int SetWindowLong(IntPtr hWnd, int nIndex, IntPtr dwNewLong);
        [DllImport("user32.dll", SetLastError = true)]
        private static extern long SetWindowPos(IntPtr hwnd, long hWndInsertAfter, long x, long y, long cx, long cy, long wFlags);
        [DllImport("user32.dll", SetLastError = true)]
        private static extern bool MoveWindow(IntPtr hwnd, int x, int y, int cx, int cy, bool repaint);
        [DllImport("user32.dll", EntryPoint = "PostMessageA", SetLastError = true)]
        private static extern bool PostMessage(IntPtr hwnd, uint Msg, long wParam, long lParam);
        private const int SWP_NOOWNERZORDER = 0x200;
        private const int SWP_NOREDRAW = 0x8;
        private const int SWP_NOZORDER = 0x4;
        private const int SWP_SHOWWINDOW = 0x0040;
        private const int WS_EX_MDICHILD = 0x40;
        private const int SWP_FRAMECHANGED = 0x20;
        private const int SWP_NOACTIVATE = 0x10;
        private const int SWP_ASYNCWINDOWPOS = 0x4000;
        private const int SWP_NOMOVE = 0x2;
        private const int SWP_NOSIZE = 0x1;
        private const int GWL_STYLE = (-16);
        private const int WS_VISIBLE = 0x10000000;
        private const int WM_CLOSE = 0x10;
        private const int WS_CHILD = 0x40000000;
        #endregion
        public static string ancondaPath = IniAPI.INIGetStringValue(Global.PythonIniPath, "python", "path", @"D:\anaconda\envs\missile_3d\python.exe");

        public int pressID = 0;
        public void RunPythonScript(Process p, string sArgName, Panel param, string args = "", params string[] teps)
        {
            //Process p = new Process();

            String path = Path.Combine(Application.StartupPath, "Python", sArgName);
            //string sArgs = "";
            string sArgs = path;
            foreach (string sigstr in teps)
            {
                sArgs += " " + sigstr;//传递参数
            }
            sArgs += " " + args;

            p.StartInfo.FileName = ancondaPath;
            p.StartInfo.Arguments = sArgs;
            p.StartInfo.UseShellExecute = false;
            p.StartInfo.RedirectStandardOutput = true;
            p.StartInfo.RedirectStandardInput = true;
            p.StartInfo.RedirectStandardError = true;
            p.StartInfo.CreateNoWindow = true;
            p.StartInfo.WindowStyle = ProcessWindowStyle.Maximized;

            p.Start();
            //等待窗口打开
            while (p.MainWindowHandle.ToInt32() == 0)
            {
                System.Threading.Thread.Sleep(100);
            }

            #region 嵌入窗体

            IntPtr appWin = p.MainWindowHandle;//3D模型显示窗口
            SetWindowLong(appWin, GWL_STYLE, WS_VISIBLE);//取消边框
            SetWindowPos(appWin, 0, 0, 0, param.Width, param.Height, 0x46);//设置3D模型窗口大小
            MoveWindow(appWin, 0, 0, param.Width, param.Height, true);//移动3D模型窗口位置
            SetParent(appWin, param.Handle);//将3D模型窗口 嵌入到 指定窗口

            #endregion
            //long s = GetWindowThreadProcessId(appWin.ToInt64(), p.MainWindowHandle.ToInt64());

            // p.BeginOutputReadLine();
            p.OutputDataReceived += new DataReceivedEventHandler(p_OutputDataReceived);

            // p.BeginErrorReadLine();

            p.WaitForExit();
            //Thread.Sleep(5000);
            // p.Kill();
        }



        public static void p_OutputDataReceived(object sender, DataReceivedEventArgs e)
        {
            if (!string.IsNullOrEmpty(e.Data))
            {
                AppendText(e.Data + Environment.NewLine);
            }
        }

        public delegate void AppendTextCallback(string text);
        public static AppendTextCallback m_delegate_append;

        public static void RegisterCallback(AppendTextCallback callback)
        {
            if (m_delegate_append == null)
            {
                m_delegate_append = new AppendTextCallback(callback);
            }

        }

        public static void AppendText(string text)
        {
            //Console.WriteLine(text);
            if (m_delegate_append != null)
            {
                m_delegate_append(text);
            }

        }
        /// <summary>
        /// 关闭进程
        /// </summary>
        /// <param name="processName">进程名</param>
        public static void KillProcess(string processName)
        {
            Process[] myproc = Process.GetProcessesByName(processName);
            foreach (Process item in myproc)
            {
                if (item.ProcessName == processName)
                {
                    item.Kill();
                }
            }
        }

        /// <summary>
        /// 关闭进程
        /// </summary>
        /// <param name="processName">进程名</param>
        public void KillProcess(Process pressID)
        {
            try
            {
                Process myproc = Process.GetProcessById(pressID.Id);
                myproc.Kill();
            }
            catch (Exception)
            {
            }
        }
    }
}
