using HKING.Logs.Manager;
using Missile.sql;
using Missile.sql.SqlDB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Missile.Forms
{
    public partial class Form_Data_query : Form
    {
        public Form_Data_query()
        {
            InitializeComponent();


        }

        void loaddav(DataGridView dav)
        {
            try
            {
                this.Invoke(new MethodInvoker(delegate
                {
                    dav.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dgv1.AutoResizeColumns(DataGridViewAutoSizeColumnsMode.AllCells);
                    dav.RowHeadersVisible = false;
                    dav.BackgroundColor = Color.FromArgb(16, 41, 57);
                    dav.RowsDefaultCellStyle.BackColor = Color.FromArgb(16, 41, 57);
                    dav.RowsDefaultCellStyle.ForeColor = Color.White;
                    int conts = 0;
                    foreach (DataGridViewRow item in dav.Rows)
                    {
                        conts++;

                        if (item.Cells[3].Value != null)
                        {
                            if (item.Cells[2].Value.ToString() == "OK")
                            {
                                item.Cells[2].Style.BackColor = Color.Green;
                            }
                            else
                            {
                                item.Cells[2].Style.BackColor = Color.Red;
                            }
                        }
                    }
                    dav.ForeColor = Color.Black;
                }));
            }
            catch (Exception ex)
            {

                MessageBox.Show("读取数据失败:" + ex.Message);
                LogManager.Error.WriteLog("读取数据失败", ex);
            }

        }



        private void butss_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(butss.Text))
            {
                MessageBox.Show("请先输入二维码信息", "提醒");
                return;
            }
            else
            {
                each();
            }
        }
        private void each()
        {
            try
            {
                using (Model1 missiles = new Model1())
                {
                    var data = missiles.es_result.Where(u => u.qr_code == txtss.Text && u.status == 1).ToList();
                    if (data != null&&data.Count>0)
                    {
                        dgv1.DataSource = data;
                        loaddav(dgv1);
                    }
                    else
                    {
                        MessageBox.Show($"未查询到:{txtss.Text}");
                    }
                };
            }
            catch (Exception ex)
            {
                MessageBox.Show("读取数据失败:" + ex.Message);
                LogManager.Error.WriteLog("读取数据失败", ex);
            }

        }
        #region 加载更多数据
        int i = 0;
        void deach()
        {
            try
            {
                i += 15;
                using (Model1 missiles = new Model1())
                {
                    var data = missiles.es_result.Where(u => u.status == 1).Take(i).OrderByDescending(u => u.id).ToList();
                    if (data != null)
                    {
                        dgv1.DataSource = data;
                        loaddav(dgv1);
                    }
                    else
                    {
                        MessageBox.Show("未查询到");
                    }

                };
            }
            catch (Exception ex)
            {

                MessageBox.Show("读取数据失败:" + ex.Message);
                LogManager.Error.WriteLog("读取数据失败", ex);
            }

        }
        #endregion
        private void Form_Data_Duery_Load(object sender, EventArgs e)
        {
            deach();
        }
        private void dgv1_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                DataGridViewRow dr = dgv1.CurrentRow;
                if (dr == null)
                {
                    MessageBox.Show("请选择要查询的数据");
                    return;
                }
                string _code = (dr.Cells["qr_code"].Value).ToString();
                Form_result_details fm = new Form_result_details(_code);
                fm.ShowDialog();
            }
            catch (Exception ex)
            {
                MessageBox.Show("读取数据失败:" + ex.Message);
                LogManager.Error.WriteLog("读取数据失败", ex);
            }

        }

        private void butRegister_Click(object sender, EventArgs e)
        {
            deach();
        }
    }
}
