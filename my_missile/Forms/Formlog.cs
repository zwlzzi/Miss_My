using HKING.Logs.LogHelper;
using HKING.Logs.Manager;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Missile.Forms
{
    public partial class Formlog : Form
    {
        public Formlog()
        {
            InitializeComponent();
            AddLogView("日志信息", LogManager.Info);
            AddLogView("错误信息", LogManager.Error);
        }

        private void AddLogView(string name, ILogFile log)
        {
            var page = new TabPage(name);
            var text = new RichTextBox();
            log.OnWriteLine += t =>
            {
                text.BeginInvoke(new ThreadStart(() =>
                {
                    try
                    {
                        text.AppendText(t + Environment.NewLine);
                        text.ScrollToCaret();
                    }
                    catch { }
                }));
            };
            page.Controls.Add(text);
            text.Dock = DockStyle.Fill;
            text.ReadOnly = true;
            text.BackColor = Color.White;
            tabControl1.TabPages.Add(page);
        }
    }
}
