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
    public partial class ShowImage : Form
    {
        public string path = string.Empty;
        public ShowImage()
        {
            InitializeComponent();
            this.Text = path;
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Dock = DockStyle.None;
            this.pictureBox1.MouseWheel += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseWheel);
            this.pictureBox1.MouseDown += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseDown);
            this.pictureBox1.MouseEnter += new System.EventHandler(this.pictureBox1_MouseEnter);
            this.pictureBox1.MouseMove += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseMove);
            this.pictureBox1.MouseUp += new System.Windows.Forms.MouseEventHandler(this.pictureBox1_MouseUp);

        }
        public System.Drawing.Point mouseDownPoint;//存储鼠标焦点的全局变量
        public bool isSelected = false;
        private void Form1_Load(object sender, EventArgs e)
        {
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.Dock = DockStyle.None;


        }
        //这个事件是鼠标滑轮滚动的触发事件，可以在Designer.cs中注册。

        private void ThreadReadExample1(string CSVPath)
        {
            Thread th = new Thread(() =>
            {
                hslCurveHistory1.ReferenceAxisLeft.Min = -8500;
                hslCurveHistory1.ReferenceAxisLeft.Max = 8500;
                hslCurveHistory1.Text = "正在加载数据...";
                hslCurveHistory1.RemoveAllCurve();
                Thread.Sleep(2000);
                List<float> DT = new List<float>();
                var data = HKING.FileHelp.ReadFileDataAll(CSVPath);

                for (int i = 1; i < data.Length; i++)
                {
                    string[] S = data[i].Split(',');
                    if (S.Length == 1)
                    {
                        S = data[i].Split(';');
                    }
                    for (int j = 0; j < S.Count(); j++)
                    {
                        if (float.TryParse(S[j], out float Resul))
                        {
                            DT.Add(Resul);
                        }
                    }
                }
                // 显示出数据信息来
                Invoke(new Action(() =>
                {
                    hslCurveHistory1.SetScaleByXAxis(0.0625f);
                    hslCurveHistory1.SetLeftCurve("超声波", DT.ToArray(), Color.Blue, HslControls.CurveStyle.Curve, "{0:F2} μs");
                    hslCurveHistory1.RenderCurveUI();
                }));
            });
            th.IsBackground = true;
            th.Start();
        }


        private void pictureBox1_MouseWheel(object sender, MouseEventArgs e)
        {
            double scale = 1;
            if (pictureBox1.Height > 0)
            {
                scale = (double)pictureBox1.Width / (double)pictureBox1.Height;
            }
            pictureBox1.Width += (int)(e.Delta * scale);
            pictureBox1.Height += e.Delta;
        }
        private void pictureBox1_MouseEnter(object sender, EventArgs e)
        {
            pictureBox1.Focus();
            pictureBox1.Cursor = Cursors.SizeAll;
        }

        //在MouseDown处获知鼠标是否按下，并记录下此时的鼠标坐标值；
        private void pictureBox1_MouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button == MouseButtons.Left)
            {
                mouseDownPoint.X = Cursor.Position.X;  //注：全局变量mouseDownPoint前面已定义为Point类型  
                mouseDownPoint.Y = Cursor.Position.Y;
                isSelected = true;
            }
        }

        //在MouseUp处获知鼠标是否松开，终止拖动操作；
        private void pictureBox1_MouseUp(object sender, MouseEventArgs e)
        {
            isSelected = false;

        }

        private bool IsMouseInPanel()
        {
            if (this.panel_Picture.Left < PointToClient(Cursor.Position).X
             && PointToClient(Cursor.Position).X < this.panel_Picture.Left
             + this.panel_Picture.Width && this.panel_Picture.Top
             < PointToClient(Cursor.Position).Y && PointToClient(Cursor.Position).Y
             < this.panel_Picture.Top + this.panel_Picture.Height)
            {
                return true;
            }
            else
            {
                return false;
            }
        }

        //图片平移,在MouseMove处添加拖动函数操作
        private void pictureBox1_MouseMove(object sender, MouseEventArgs e)
        {
            if (isSelected && IsMouseInPanel())//确定已经激发MouseDown事件，和鼠标在picturebox的范围内
            {
                this.pictureBox1.Left = this.pictureBox1.Left + (Cursor.Position.X - mouseDownPoint.X);
                this.pictureBox1.Top = this.pictureBox1.Top + (Cursor.Position.Y - mouseDownPoint.Y);
                mouseDownPoint.X = Cursor.Position.X;
                mouseDownPoint.Y = Cursor.Position.Y;
            }

        }
        PythonShowPly ShowPly = new PythonShowPly();
        private void ShowImage_Load(object sender, EventArgs e)
        {
            if (path.Contains("ply"))
            {
                Task.Run(() =>
                {
                    pictureBox1.Visible = false;
                    hslCurveHistory1.Visible = false;
                    ShowPly.RunPythonScript(process1, @"test_ply.py", PanelShowPly, "-u", new string[2] { path, "3" });
                });
            }
            else if (path.Contains("csv"))
            {
                pictureBox1.Visible = false;
                ThreadReadExample1(path);
            }
            else
            {
                hslCurveHistory1.Visible = false;
                pictureBox1.Load(path);
            }

        }

        private void ShowImage_FormClosed(object sender, FormClosedEventArgs e)
        {
            process1.Close();
            ShowPly.KillProcess(process1);
        }
    }
}
