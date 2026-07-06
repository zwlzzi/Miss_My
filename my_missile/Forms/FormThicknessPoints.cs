using Missile.Help;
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
    public partial class FormThicknessPoints : Form
    {
        private static FormThicknessPoints _instance;

        public FormThicknessPoints()
        {
            InitializeComponent();
        }

        private void FormThicknessPoints_Load(object sender, EventArgs e)
        {

        }

        public static FormThicknessPoints Instance
        {
            get
            {
                if(_instance == null)
                {
                    _instance = new FormThicknessPoints();
                }
                return _instance;
            }
        }

        public void ShowPoints(ThicknessStruct info)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<ThicknessStruct>(ShowPoints), info);
            }
            else
            {
               /* if (_instance.IsDisposed)
                {
                    _instance = new FormThicknessPoints();
                }
                _instance.Show();
                _instance.Activate();*/
                
                if(dataGridView1.ColumnCount == 0)
                {
                    dataGridView1.Columns.Add("col", "坐标(位置,  壁厚)");
                }
                dataGridView1.Rows.Clear();
                for(int i = 0; i < info.len; i++)
                {
                    dataGridView1.Rows.Add(String.Format("{0}, {1}", info.posArr[i], info.thicknessArr[i]));
                    Thread.Sleep(10);
                }
                Application.DoEvents();
            }
        }
    }
}
