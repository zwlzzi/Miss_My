using HKING.Logs.Manager;
using Missile.sql;
using Missile.sql.SqlDB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Missile.Forms
{
    public partial class Form_result_details : Form
    {
        string _code;
        public Form_result_details(string code)
        {
            InitializeComponent();


            _code = code;
            using (Model1 model = new Model1())
            {
                var detail = model.es_result_details.Where(u => u.qr_code == _code && u.status == 1).ToList();
                if (detail.Count > 0)
                {
                    dgv1.DataSource = detail;
                    loaddav(dgv1);
                }
                var paths=model.es_img_path.Where(u => u.qrcode == _code && u.status == 1).ToList();
                if (paths.Count > 0)
                {
                    myDataGridView1.DataSource = paths;
                    myDataGridView1.BackgroundColor = Color.FromArgb(60, 60, 60);
                    myDataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    myDataGridView1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                    myDataGridView1.RowHeadersVisible = false;
                    myDataGridView1.RowsDefaultCellStyle.BackColor = Color.FromArgb(60, 60, 60);
                    myDataGridView1.RowsDefaultCellStyle.ForeColor = Color.White;
                }
            }
        }

        void loaddav(DataGridView dav)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<DataGridView>(loaddav), dav);
            }
            else
            {
                dav.BackgroundColor = Color.FromArgb(60, 60, 60);
                dav.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                dav.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                dav.RowHeadersVisible = false;

                dav.RowsDefaultCellStyle.BackColor = Color.FromArgb(60, 60, 60);
                dav.RowsDefaultCellStyle.ForeColor = Color.White;
                int conts = 0;
                foreach (DataGridViewRow item in dav.Rows)
                {
                    conts++;
                    if (dav.Rows.Count - 1 == conts)
                    {
                        continue;
                    }
                    if (item.Cells[7].Value != null)
                    {
                        if (item.Cells[7].Value.ToString() == "OK")
                        {
                            item.Cells[7].Style.BackColor = Color.Green;
                        }
                        else
                        {
                            item.Cells[7].Style.BackColor = Color.Red;
                        }
                    }
                }
                //dav.ForeColor = Color.Black;
            }//));
        }
        private void BtnSave_Click(object sender, EventArgs e)
        {
            #region
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.FileName = _code;
            saveFileDialog.Filter = "Execl files (*.xls)|*.xls";
            saveFileDialog.FilterIndex = 0;
            saveFileDialog.RestoreDirectory = true;
            saveFileDialog.CreatePrompt = true;
            saveFileDialog.Title = "Export Excel File";
            saveFileDialog.ShowDialog();
            if (saveFileDialog.FileName == "")
                return;
            Stream myStream;
            myStream = saveFileDialog.OpenFile();
            StreamWriter sw = new StreamWriter(myStream, System.Text.Encoding.GetEncoding(-0));

            string str = "";
            try
            {
                for (int i = 0; i < dgv1.ColumnCount; i++)
                {
                    if (i > 0)
                    {
                        str += "\t";
                    }
                    str += dgv1.Columns[i].HeaderText;
                }
                sw.WriteLine(str);
                for (int j = 0; j < dgv1.Rows.Count; j++)
                {
                    string tempStr = "";
                    for (int k = 0; k < dgv1.Columns.Count; k++)
                    {
                        if (k > 0)
                        {
                            tempStr += "\t";
                        }
                        tempStr += dgv1.Rows[j].Cells[k].Value == null ? " " : dgv1.Rows[j].Cells[k].Value.ToString();
                    }
                    sw.WriteLine(tempStr);
                }
                sw.Close();
                myStream.Close();
            }

            catch (Exception ex)
            {
                LogManager.Error.WriteLog("数据保存失败", ex);
            }
            finally
            {
                sw.Close();
                myStream.Close();
            }
            #endregion
        }
        ShowImage form;

        private void dgv1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            DataGridViewRow dr = ((HKING.MyDataGridView)sender).CurrentRow;
            if (dr == null)
            {
                MessageBox.Show("请选择要查询的数据");
                return;
            }
            string imgpath = (dr.Cells["imgpath"].Value).ToString();
            if (!File.Exists(imgpath))
            {
                MessageBox.Show("文件不存在");
                return;
            }
            if (form == null || form.IsDisposed || form.Disposing)
            {
                form = new ShowImage();
                form.path = imgpath;
                form.Show();
            }
            else
            {
                form.BringToFront();
            }
        }
    }
}
