using HKING.Logs.LogHelper;
using HKING.Logs.Manager;
using Missile.Help;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Missile.Forms
{
    public partial class Form_camPinjie : Form
    {
        public Form_camPinjie()
        {
            InitializeComponent();
           
        }
        PythonShowPly NshowPly = new PythonShowPly();


        private void ShowPly(Process process, Panel panel, string plyPath)//显示PLY 文件
        {
            Task.Run(() =>
            {
                try
                {
                    if (File.Exists(plyPath))
                    {
                        NshowPly.RunPythonScript(process, @"test_ply.py", panel, "-u", new string[2] { plyPath, "3" });
                    }
                    else
                    {
                        LogManager.Error.WriteLog($"要显示的ply文件不存在，plyPath:{plyPath}");
                    }
                }
                catch (Exception ex)
                {
                    LogManager.Error.WriteLog(ex.Message);
                }
               
            });
        }
        public static string PlyPatnb = string.Empty;
        public static string PlyPatwb = string.Empty;
        public static string PlyPatnwb = string.Empty;
        public void ShowNb()
        {
            NshowPly.KillProcess(process1);
            ShowPly(process1, panel_内壁, PlyPatnb);
        }

        public void ShowWb()
        {
            NshowPly.KillProcess(process2);
            ShowPly(process2, panel_外壁, PlyPatwb);
        }
        public void ShowNWb()
        {
            NshowPly.KillProcess(process3);
            ShowPly(process3, panel_内外壁, PlyPatnwb);
        }
    }
}
