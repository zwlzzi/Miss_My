using HKING.Iniapi;
using Missile.Help;
using Missile.sql;
using Missile.sql.SqlDB;
using Missile.sql.SqlHelp;
using Newtonsoft.Json;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Missile.Global;

namespace Missile.Forms
{
    public partial class FormSetting : Form
    {
        public Dictionary<string, string> mSettings = new Dictionary<string, string>();
        private static FormSetting _instance;

        public static FormSetting Instance
        {
            get
            {
                if(_instance == null)
                {
                    _instance = new FormSetting();
                }
                return _instance;
            }
        }
        public FormSetting()
        {
            mSettings.Add("thickness_makeup",(IniAPI.INIGetStringValue(Global.IniPath, "Thickness", "makeup", "0")));
            InitializeComponent();
            dgv.BackgroundColor = Color.FromArgb(60, 60, 60); ;
            dgv.RowsDefaultCellStyle.BackColor = Color.FromArgb(60, 60, 60);
            dgv.RowsDefaultCellStyle.ForeColor = Color.White;
            dgv.RowHeadersVisible = false;
            dgv.Rows[0].Selected = false;
             dgv.AllowUserToAddRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            myDataGridView2.BackgroundColor = Color.FromArgb(60, 60, 60); ;
            myDataGridView2.RowsDefaultCellStyle.BackColor = Color.FromArgb(60, 60, 60);
            myDataGridView2.RowsDefaultCellStyle.ForeColor = Color.White;
            myDataGridView2.RowHeadersVisible = false;
            myDataGridView2.Rows[0].Selected = false;
             myDataGridView2.AllowUserToAddRows = false;
            myDataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }
        public DataGridViewTextBoxEditingControl CellEdit = null;
        private void dgvProductList2_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            e.CellStyle.BackColor = Color.Aquamarine;
            CellEdit = (DataGridViewTextBoxEditingControl)e.Control;
            CellEdit.SelectAll();
            CellEdit.KeyPress += Cells_KeyPress; //绑定事件
        }
        public DataGridViewTextBoxEditingControl CellEdit2 = null;
        private void dgvProductList1_EditingControlShowing(object sender, DataGridViewEditingControlShowingEventArgs e)
        {
            e.CellStyle.BackColor = Color.Aquamarine;
            CellEdit2 = (DataGridViewTextBoxEditingControl)e.Control;
            CellEdit2.SelectAll();
            CellEdit2.KeyPress += Cells_KeyPress1; //绑定事件
        }
        private void Cells_KeyPress1(object sender, KeyPressEventArgs e)
        {
            if (myDataGridView2.CurrentCellAddress.Y == 1|| myDataGridView2.CurrentCellAddress.Y == 2) // 判断当前列是不是要控制的列 我是控制的索引值为2的 列(即第三列)
            {

                if ((e.KeyChar < 48 || e.KeyChar > 57) && e.KeyChar != 8 && e.KeyChar != (char)('.') && e.KeyChar != (char)('-'))
                {
                    e.Handled = true;
                }
            }
        }
        private void Cells_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (dgv.CurrentCellAddress.Y == 1) // 判断当前列是不是要控制的列 我是控制的索引值为2的 列(即第三列)
            {
                if ((e.KeyChar < 48 || e.KeyChar > 57) && e.KeyChar != 8 && e.KeyChar != (char)('.') && e.KeyChar != (char)('-'))
                {
                    e.Handled = true;
                }
            }
        }
       
        private void txtpath_DoubleClick(object sender, EventArgs e)
        {
            FolderBrowserDialog dilog = new FolderBrowserDialog();
            dilog.Description = "请选择文件夹";
            if (dilog.ShowDialog() == DialogResult.OK || dilog.ShowDialog() == DialogResult.Yes)
            {
                txtpath.Text = dilog.SelectedPath;
            }
        }
        private void text_PLC_IP_TextChanged(object sender, EventArgs e)
        {
            IniAPI.INIWriteValue(Global.IniPath, "PLC", ((TextBox)sender).Tag.ToString(), ((TextBox)sender).Text);
        }


        private void txtpath_TextChanged(object sender, EventArgs e)
        {
            IniAPI.INIWriteValue(Global.IniPath, "ImagePath", "path", ((TextBox)sender).Text);
        }

        private void cam_sn_TextChanged(object sender, EventArgs e)
        {
            IniAPI.INIWriteValue(Global.IniPath, "cam", ((TextBox)sender).Tag.ToString(), ((TextBox)sender).Text);
        }

        private void cam3D_IP_TextChanged(object sender, EventArgs e)
        {
            IniAPI.INIWriteValue(Global.IniPath, "cam3D", ((TextBox)sender).Tag.ToString(), ((TextBox)sender).Text);
        }

        private void FormSetting_Load(object sender, EventArgs e)
        {
            text_PLC_IP.Text = IniAPI.INIGetStringValue(Global.IniPath, "PLC", "IP", "");
            txtPlc_prot.Text = IniAPI.INIGetStringValue(Global.IniPath, "PLC", "Prot", "");
            num_thickness_makeup.Value = decimal.Parse(IniAPI.INIGetStringValue(Global.IniPath, "Thickness", "makeup", "0"));

            cam_sn.Text = IniAPI.INIGetStringValue(Global.IniPath, "cam", "SN", "");
            cam_ex.Text = IniAPI.INIGetStringValue(Global.IniPath, "cam", "EX", "");

            cam_sn2.Text = IniAPI.INIGetStringValue(Global.IniPath, "cam", "SN2", "");
            cam_ex2.Text = IniAPI.INIGetStringValue(Global.IniPath, "cam", "EX2", "");

            txtpath.Text = IniAPI.INIGetStringValue(Global.IniPath, "ImagePath", "path", "");
            cam3D_IP内壁.Text = IniAPI.INIGetStringValue(Global.IniPath, "cam3D", "IP", "");
            cam3D_IP外壁.Text = IniAPI.INIGetStringValue(Global.IniPath, "cam3D", "IP2", "");


            byte r = byte.Parse(IniAPI.INIGetStringValue(Global.ParamsIni, "PointColor", "Red", "10"));
            byte g = byte.Parse(IniAPI.INIGetStringValue(Global.ParamsIni, "PointColor", "Green", "10"));
            byte b = byte.Parse(IniAPI.INIGetStringValue(Global.ParamsIni, "PointColor", "Blue", "10"));
            label11.BeginInvoke(new ThreadStart(() =>
            {
                label11.ForeColor = Color.FromArgb(r, g, b);
            }));
           

            using (Model1 model = new Model1())
            {
                var formulas = model.es_formula;
                foreach (var item in formulas)
                {
                    cob_EquipmentFormula.Items.Add($"P{item.id}");
                }
            }
            cob_EquipmentFormula.SelectedIndex = 0;
            ReadValue(dgv);
        }

        private void readSqlFprmula()
        {
            myDataGridView2.BeginInvoke(new ThreadStart(() =>
            {
                myDataGridView2.Rows.Clear();
                Formula_field formula = new Formula_field();
                Type type = formula.GetType();
                PropertyInfo[] propertyInfos = type.GetProperties();
                foreach (PropertyInfo item in propertyInfos)
                {
                    myDataGridView2.Rows.Add(item.Name);
                }
                using (Model1 model = new Model1())
                {
                    int ids = Convert.ToInt32(cob_EquipmentFormula.SelectedItem.ToString().Substring(1));
                    var param = model.es_formula.FirstOrDefault(u => u.id == ids);
                    if (param != null)
                    {
                        var obj = JsonConvert.DeserializeObject<Formula_field>(param.formula_params);

                        foreach (DataGridViewRow item in myDataGridView2.Rows)
                        {
                            if (item.Cells[0].Value == null)
                            {
                                continue;
                            }
                            PropertyInfo fieldInfo = obj.GetType().GetProperty(item.Cells[0].Value.ToString());
                            if (fieldInfo != null)
                            {
                                item.Cells[1].Value = fieldInfo.GetValue(obj);
                            }
                        }
                    }
                }
            }));

        }

        public void Savedav(DataGridView dgv, DataGridView dgv2)
        {

            if (InvokeRequired)
            {
                BeginInvoke(new Action<DataGridView, DataGridView>(Savedav), dgv, dgv2);
            }
            else
            {
                List<SetValue> strList = new List<SetValue>();
                int ids = Convert.ToInt32(cob_EquipmentFormula.SelectedItem.ToString().Substring(1));

                foreach (DataGridViewRow item in dgv.Rows)
                {
                    if (item.Cells[2].Value == null)
                    {
                        continue;
                    }
                    SetValue setValue = new SetValue()
                    {
                        min = double.Parse(item.Cells[1].Value.ToString()),
                        max = double.Parse(item.Cells[2].Value.ToString()),
                        title = item.Cells[0].Value.ToString(),
                    };
                    strList.Add(setValue);
                }
                using (Model1 model = new Model1())
                {
                    var OBJ = model.es_result_range.FirstOrDefault(u => u.formula_id == ids);
                    var formula = model.es_formula.FirstOrDefault(u => u.id == ids);
                    if (OBJ == null)
                    {
                        return;
                    }
                    for (int i = 0; i < strList.Count; i++)
                    {
                        string name = "result" + (i + 1);
                        PropertyInfo fieldInfo = OBJ.GetType().GetProperty(name);
                        if (fieldInfo == null)
                        {
                            continue;
                        }
                        string str = JsonConvert.SerializeObject(strList[i]);
                        object val = Convert.ChangeType(str, fieldInfo.PropertyType);
                        fieldInfo.SetValue(OBJ, val);
                    }
                    if (formula != null)
                    {
                        var JsonObj = JsonConvert.DeserializeObject<Formula_field>(formula.formula_params);
                        foreach (DataGridViewRow item in dgv2.Rows)
                        {
                            if (item.Cells[0].Value == null)
                            {
                                continue;
                            }
                            PropertyInfo fieldInfo = JsonObj.GetType().GetProperty(item.Cells[0].Value.ToString());
                            if (fieldInfo != null)
                            {
                                if (int.TryParse(item.Cells[1].Value.ToString(),out int value))
                                {
                                    fieldInfo.SetValue(JsonObj, value);
                                }
                                else if (float.TryParse(item.Cells[1].Value.ToString(), out float floatvalue))
                                {
                                    fieldInfo.SetValue(JsonObj, floatvalue);
                                }else
                                {
                                    fieldInfo.SetValue(JsonObj, item.Cells[1].Value.ToString());
                                }
                            }
                        }
                        formula.formula_params = JsonConvert.SerializeObject(JsonObj);
                    }
                    model.SaveChanges();
                }
                strList.Clear();
            }
        }
        private void ReadValue(DataGridView dgv)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<DataGridView>(ReadValue), dgv);
            }
            else
            {
                dgv.Rows.Clear();
                int ids = Convert.ToInt32(cob_EquipmentFormula.SelectedItem.ToString().Substring(1));
                using (Model1 model = new Model1())
                {
                    var range = model.es_result_range.FirstOrDefault(
                        u => u.formula_id == ids);
                    if (range != null)
                    {
                        Type type = range.GetType();
                        PropertyInfo[] propertyInfos = type.GetProperties();
                        foreach (PropertyInfo property in propertyInfos)
                        {

                            if (null == property.GetValue(range))
                            {
                                continue;
                            }
                            if (property.Name.StartsWith("result") && !string.IsNullOrEmpty(property.GetValue(range).ToString()))
                            {
                                var tab = JsonConvert.DeserializeObject<SetValue>(property.GetValue(range).ToString());
                                dgv.Rows.Add(tab.title, tab.min, tab.max);
                            }
                        }
                        
                    }
                }
                for (int i = 0; i < dgv.Columns.Count; i++)
                {
                    dgv.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
                }
            }
        }

        private void btn_Save_Set_Click(object sender, EventArgs e)
        {
            Savedav(dgv, myDataGridView2);

            IniAPI.INIWriteValue(Global.IniPath, "Thickness", "makeup", num_thickness_makeup.Value.ToString());
            MessageBox.Show("保存成功");
        }

        private void cob_EquipmentFormula_SelectedIndexChanged(object sender, EventArgs e)
        {
            ReadValue(dgv);
            readSqlFprmula();
            
        }

        private void NImgsOut_SelectedIndexChanged(object sender, EventArgs e)
        {
            IniAPI.INIWriteValue(Global.ParamsIni, ((ComboBox)sender).Name, ((ComboBox)sender).Tag.ToString(), ((ComboBox)sender).SelectedItem.ToString());
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //显示颜色对话框
            DialogResult dr = colorDialog1.ShowDialog();
            //如果选中颜色，单击“确定”按钮则改变文本框的文本颜色
            if (dr == DialogResult.OK)
            {
                label11.BeginInvoke(new ThreadStart(() =>
                {
                    label11.ForeColor = colorDialog1.Color;
                }));
                IniAPI.INIWriteValue(Global.ParamsIni, "PointColor", "Red", label11.ForeColor.R.ToString());
                IniAPI.INIWriteValue(Global.ParamsIni, "PointColor", "Green", label11.ForeColor.G.ToString());
                IniAPI.INIWriteValue(Global.ParamsIni, "PointColor", "Blue", label11.ForeColor.B.ToString());
            }
        }

      
        private void Threshold_TextChanged(object sender, EventArgs e)
        {
            IniAPI.INIWriteValue(Global.IniPath, "Threshold", ((TextBox)sender).Name, ((TextBox)sender).Text);
        }

        private void LenQuantity_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar < 48 || e.KeyChar > 57) && e.KeyChar != 8 && e.KeyChar != (char)('.') && e.KeyChar != (char)('-'))
            {
                e.Handled = true;
            }
            if (e.KeyChar == (char)('-'))
            {
                if ((sender as TextBox).Text != "")
                {
                    e.Handled = true;
                }
            }
            //第1位是负号时候、第2位小数点不可
            if (((TextBox)sender).Text == "-" && e.KeyChar == (char)('.'))
            {
                e.Handled = true;
            }
            //负号只能1次
            if (e.KeyChar == 45 && (((TextBox)sender).SelectionStart != 0 || ((TextBox)sender).Text.IndexOf("-") >= 0))
                e.Handled = true;
            //第1位小数点不可
            if (e.KeyChar == (char)('.') && ((TextBox)sender).Text == "")
            {
                e.Handled = true;
            }
            //小数点只能1次
            if (e.KeyChar == (char)('.') && ((TextBox)sender).Text.IndexOf('.') != -1)
            {
                e.Handled = true;
            }
            //小数点（最大到2位）   
            if (e.KeyChar != '\b' && (((TextBox)sender).SelectionStart) > (((TextBox)sender).Text.LastIndexOf('.')) + 2 && ((TextBox)sender).Text.IndexOf(".") >= 0)
                e.Handled = true;
            //光标在小数点右侧时候判断  
            if (e.KeyChar != '\b' && ((TextBox)sender).SelectionStart >= (((TextBox)sender).Text.LastIndexOf('.')) && ((TextBox)sender).Text.IndexOf(".") >= 0)
            {
                if ((((TextBox)sender).SelectionStart) == (((TextBox)sender).Text.LastIndexOf('.')) + 1)
                {
                    if ((((TextBox)sender).Text.Length).ToString() == (((TextBox)sender).Text.IndexOf(".") + 3).ToString())
                        e.Handled = true;
                }
                if ((((TextBox)sender).SelectionStart) == (((TextBox)sender).Text.LastIndexOf('.')) + 2)
                {
                    if ((((TextBox)sender).Text.Length - 3).ToString() == ((TextBox)sender).Text.IndexOf(".").ToString()) e.Handled = true;
                }
            }
            //第1位是0，第2位必须是小数点
            if (e.KeyChar != (char)('.') && e.KeyChar != 8 && ((TextBox)sender).Text == "0")
            {
                e.Handled = true;
            }
        }

        private void num_thickness_makeup_ValueChanged(object sender, EventArgs e)
        {
            IniAPI.INIWriteValue(Global.IniPath, "Thickness", "makeup", num_thickness_makeup.Value.ToString());
        }
    }
}
