
using FileHelp.MD5Help;
using HKING.Logs.Manager;
using Missile.sql;
using Missile.sql.SqlDB;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Missile.Forms
{
    public partial class Form_admin : Form
    {
        public Form_admin()
        {
            InitializeComponent();
        }

        public delegate void DeleAdminMsgInt(string name, string admn, bool sr); //管理员权限
        public DeleAdminMsgInt DeleAdmin;

        private void but_login_Click(object sender, EventArgs e)
        {
            string pwd = StringChangeMD5.Md5DataConversion(txtpwd.Text);
            using (Model1 model = new Model1())
            {
                var rec = model.admindata.FirstOrDefault(u => u.name == txtname.Text && u.pwd == pwd); //多条件查询
                {
                    if (rec != null&& DeleAdmin!=null)
                    {
                        DeleAdmin(rec.name, rec.admin, true);
                        this.Hide();
                    }
                    else
                    {
                        MessageBox.Show("账号或密码错误");
                    }
                }
            };
        }

       

        private void txtname_MouseDown(object sender, MouseEventArgs e)
        {
            PCHMI.标准键盘 NIKKEY = new PCHMI.标准键盘();
            NIKKEY.InTxt = txtname.Text;
            NIKKEY.WinTxt = "用户名";
            NIKKEY.SunLen = 20;
            NIKKEY.PasswordChar = '\0';
            NIKKEY.ShowDialog();
            if (NIKKEY.Confirm)
            {
                txtname.Text = NIKKEY.OutTxt;
            }
        }

        private void txtpwd_MouseDown(object sender, MouseEventArgs e)
        {
            PCHMI.标准键盘 NIKKEY = new PCHMI.标准键盘();
            NIKKEY.PasswordChar = '*';
            //NIKKEY.InTxt = txtpwd.Text;
            NIKKEY.WinTxt = "密码";
            NIKKEY.SunLen = 20;
            NIKKEY.ShowDialog();
            if (NIKKEY.Confirm)
            {
                txtpwd.Text = NIKKEY.OutTxt;
            }
        }

        private void txtpwd_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                string pwd = StringChangeMD5.Md5DataConversion(txtpwd.Text);
                using (Model1 model = new Model1())
                {
                    var rec = model.admindata.FirstOrDefault(u => u.name == txtname.Text && u.pwd == pwd&&u.status==1); //多条件查询
                    {
                        if (rec != null)
                        {
                            DeleAdmin(rec.name, rec.admin, true);
                            this.Hide();
                        }
                        else
                        {
                            MessageBox.Show("账号或密码错误");
                        }
                    }
                };

            }
        }

        private void button2_Click(object sender, EventArgs e)
        {
            try
            {
                using (Model1 model = new Model1())
                {
                    var names = model.admindata.FirstOrDefault(u => u.name == txtname.Text);
                    if (names != null)
                    {
                        MessageBox.Show("用户已存在");
                        return;
                    }
                    admindata admindata = new admindata()
                    {
                        name = txtname.Text,
                        pwd = StringChangeMD5.Md5DataConversion(txtpwd.Text),
                        admin = cob_Super.SelectedItem.ToString(),
                        created_at = DateTime.Now,
                        job= txt_job.Text,
                        gender= cob_gender.SelectedItem.ToString(),
                        project= "1",
                        status=1,
                        
                    };
                    model.admindata.Add(admindata);
                    model.SaveChanges();
                    MessageBox.Show("基础权限注册成功");
                }
            }
            catch (Exception ex)
            {
                LogManager.Error.WriteLog($"注册失败:{ex.Message}");
            }
            
        }

        private void Form_admin_Load(object sender, EventArgs e)
        {
            cob_gender.SelectedIndex = 0;
        }
    }
}
