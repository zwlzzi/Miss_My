using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Missile.Forms
{
    public partial class frmTopMost : Form
    {
        /// <summary>
        /// 悬浮窗口的构造函数
        /// </summary>
        /// <param name="main"></param>
        public frmTopMost()
        {
            InitializeComponent();
        }
        public  EventHandler GetEvent;
        private void btn_hemo_Click(object sender, EventArgs e)
        {
            GetEvent(this, null);
        }

       
    }
}
