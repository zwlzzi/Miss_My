using HKING.Logs.Manager;
using Missile.sql;
using Missile.sql.SqlDB;
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static Missile.Global;

namespace Missile.Forms
{
    public class FormHelp : Form
    {
        public void LoadDavInitRange(DataGridView dav, Dictionary<string, jsonresult> m_Standards)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<DataGridView, Dictionary<string, jsonresult>>(LoadDavInitRange), dav, m_Standards);
            }
            else
            {
                try
                {
                    if (dav.Columns.Count == 0)
                    {
                        dav.Columns.Add("col1", "检测项");
                        dav.Columns.Add("col2", "公差最大值");
                        dav.Columns.Add("col3", "公差最小值");
                        dav.Columns.Add("col4", "实测值");
                        dav.Columns.Add("col5", "判定结果");
                    }
                    dav.Rows.Clear();
                    foreach (var item in m_Standards)
                    {
                        dav.Rows.Add(item.Value.title, item.Value.max, item.Value.min, item.Value.val, item.Value.result);
                    }
                    for (int i = 0; i < dav.Columns.Count; i++)
                    {
                        dav.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
                    }
                    dav.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
                    dav.RowHeadersVisible = false;
                    dav.Rows[0].Selected = false;
                    dav.AllowUserToAddRows = false;
                }
                catch (Exception ex)
                {
                    LogManager.Error.WriteLog($"DataGridView:{ex}");
                }
            }
        }
        #region 生产数量
        /// <summary>
        /// 生产数量
        /// </summary>
        /// <param name="btn">总数量</param>
        /// <param name="btn2">OK数量</param>
        /// <param name="btn3">NG数量</param>
        public void ReadResultNum(Label btn, Label btn2, Label btn3)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<Label, Label, Label>(ReadResultNum), btn, btn2, btn3);
            }
            else
            {
                try
                {
                    using (Model1 model = new Model1())
                    {
                        DateTime datetimes = Convert.ToDateTime(DateTime.Now.ToString("D").ToString());
                        var num = model.es_result.Where(u => u.created_at > datetimes && u.status == 1)
                        .Select(x => x.qr_code).Distinct().Count();
                        btn.Text = num.ToString();
                        var OKnum = model.es_result.Where(u => u.created_at > datetimes && u.detect_result == "OK" && u.status == 1)
                       .Select(x => x.qr_code).Distinct().Count();
                        btn2.Text = OKnum.ToString();
                        var NGnum = model.es_result.Where(u => u.created_at > datetimes && u.detect_result == "NG" && u.status == 1)
                      .Select(x => x.qr_code).Distinct().Count();
                        btn3.Text = NGnum.ToString();
                    }
                }
                catch (Exception ex)
                {
                    LogManager.Error.WriteLog($"生产数量获取失败 ,错误内容: {ex.Message}");
                }

            }
        }
        #endregion

        public void ShowProcessResult<T>(T result, DataGridView dav, Dictionary<string, jsonresult> m_Standards)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<T, DataGridView, Dictionary<string, jsonresult>>(ShowProcessResult), result, dav, m_Standards);
            }
            else
            {
                Type type = result.GetType();
                PropertyInfo[] propertyInfos = type.GetProperties();
                foreach (PropertyInfo property in propertyInfos)
                {
                    float val = (float)property.GetValue(result);
                    if (!m_Standards.ContainsKey(property.Name) || val == 0)
                    {
                        continue;
                    }
                    DavResult obj = Convertsui(m_Standards[property.Name], val);
                    foreach (DataGridViewRow item in dav.Rows)
                    {
                        if (item.Cells[0].Value.ToString() == obj.title)   //检测项目 一样就添加进去
                        {
                            /*if (item.Cells[3].Value==null)
                            {
                                continue;
                            }*/
                            item.Cells[4].Value = obj.detect;
                            item.Cells[3].Value = obj.value.ToString("0.00");
                            item.Cells[4].Style.BackColor = item.Cells[4].Value.ToString() == "OK" ? Color.Green : Color.Red;

                           /* if(Form1.Save3DetectResultHandle != null)
                            {
                                Form1.Save3DetectResultHandle(this, item);
                            }*/
                        }
                    }
                }
            }
        }

        /// <summary>
        /// 根据上下限判定
        /// </summary>
        /// <param name="standard"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public DavResult Convertsui(jsonresult standard, double result)
        {
            DavResult param = new DavResult
            {
                min = double.Parse(standard.min),
                max = double.Parse(standard.max),
                value = result,
                detect = double.Parse(standard.min) <= result && result <= double.Parse(standard.max) ? "OK" : "NG",
                title = standard.title
            };
            return param;
        }

        /// <summary>
        /// 类型转换
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="getesult"></param>
        /// <param name="typeNme"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public T TransFormAtionField<T>(T getesult, string typeNme, short[] result)
        {
            var obj = getesult;
            Type type = obj.GetType();
            FieldInfo[] propertyInfos = type.GetFields();
            foreach (FieldInfo property in propertyInfos)
            {
                for (int i = 0; i < result.Length; i++)
                {
                    if (property.Name == typeNme + i.ToString())
                    {
                        property.SetValue(obj, result[i]);
                    }
                }
            }
            return obj;
        }

        /// <summary>
        /// 保存数据 DataGridView
        /// </summary>
        public bool SaveresultDav(DataGridView dgv, string qrCode)
        {
            try
            {
                DataStatus(qrCode);
                bool allresult = true;   // DataGridViewRow 里的结果 及长度判断
                int conts = 0;
                Model1 model = new Model1();
                Model1 context = null;
                context = new Model1();
                context.Configuration.AutoDetectChangesEnabled = true;
                int count = 0;
               
                foreach (DataGridViewRow item in dgv.Rows)
                {
                    ++count;
                    conts++;
                    if (dgv.Rows.Count + 1 == conts || item.Cells[4].Value == null)
                    {
                        item.Cells[3].Value = 0;
                        item.Cells[4].Value = "NG";
                        item.Cells[4].Style.BackColor = Color.Red;
                        allresult = false;
                        //continue;
                    }
                    es_result_details tp_Test = new es_result_details()
                    {
                        qr_code = qrCode,
                        detect_item = item.Cells[0].Value.ToString(),
                        min = item.Cells[2].Value.ToString(),
                        actual_value = item.Cells[3].Value.ToString(),
                        max = item.Cells[1].Value.ToString(),
                        detect_result = item.Cells[4].Value.ToString(),
                        created_at = DateTime.Now,
                        status = 1,
                        sent = 0
                    };
                    if (item.Cells[4].Value.ToString() == "NG" || item.Cells[4].Value == null)
                    {
                        allresult = false;
                    }
                    context = AddToContext(context, tp_Test, count, 100, true);
                }
                context.SaveChanges();
                es_result _Result = new es_result()
                {
                    qr_code = qrCode,
                    detect_result = allresult ? "OK" : "NG",
                    status = 1,
                    sent = 0,
                    created_at = DateTime.Now,
                };
                model.es_result.Add(_Result);
                model.SaveChanges();
                return allresult;
            }
            catch (Exception ex)
            {
                LogManager.Fatal.WriteLog($"数据保存失败,错误内容: {ex.Message}");
                return false;
            }

        }
        /// <summary>
        /// 将数据状态置为无效
        /// </summary>
        /// <param name="qrcode"></param>
        private void DataStatus(string qrcode)
        {
            try
            {
                using (Model1 model = new Model1())
                {
                    var result = model.es_result.Where(u => u.qr_code == qrcode && u.status == 1);
                    var result_details = model.es_result_details.Where(u => u.qr_code == qrcode && u.status == 1);
                    foreach (var item in result)
                    {
                        item.status = 0;
                        model.Entry(item).State = System.Data.Entity.EntityState.Modified;
                    }
                    foreach (var item in result_details)
                    {
                        item.status = 0;
                        model.Entry(item).State = System.Data.Entity.EntityState.Modified;
                    }
                    model.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw ex;
            }
            
        }
        /// <summary>
        /// 批量保存
        /// </summary>
        /// <param name="context"></param>
        /// <param name="entity"></param>
        /// <param name="count"></param>
        /// <param name="commitCount"></param>
        /// <param name="recreateContext"></param>
        /// <returns></returns>
        public Model1 AddToContext(Model1 context,
                    es_result_details entity, int count, int commitCount, bool recreateContext)
        {
            context.Set<es_result_details>().Add(entity);

            if (count % commitCount == 0)
            {
                context.SaveChanges();
                if (recreateContext)
                {
                    context.Dispose();
                    context = new Model1();
                    context.Configuration.AutoDetectChangesEnabled = false;
                }
            }
            return context;
        }


        /// <summary>
        /// 类型转换
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="getesult"></param>
        /// <param name="typeNme"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public object TransFormAtionField(string typeNme, short[] result)
        {
            object obj = new EquipmentStatus();
            Type type = obj.GetType();
            FieldInfo[] propertyInfos = type.GetFields();
            foreach (FieldInfo property in propertyInfos)
            {
                for (int i = 0; i < result.Length; i++)
                {
                    if (property.Name == typeNme + (i + 1).ToString())
                    {
                        property.SetValue(obj, result[i]);
                    }
                }
            }
            return obj;
        }
        /// <summary>
        /// 类型转换
        /// </summary>
        /// <typeparam name="T"></typeparam>
        /// <param name="getesult"></param>
        /// <param name="typeNme"></param>
        /// <param name="result"></param>
        /// <returns></returns>
        public T TransFormAtionProperty<T>(T getesult, string typeNme, int[] result)
        {
            Type type = result.GetType();
            PropertyInfo[] propertyInfos = type.GetProperties();
            foreach (PropertyInfo property in propertyInfos)
            {
                for (int i = 0; i < result.Length; i++)
                {
                    if (property.Name == typeNme + i.ToString())
                    {
                        property.SetValue(getesult, result[i]);
                    }
                }
            }
            return getesult;
        }

        public static Form_Login Form_Login = new Form_Login();
        //public static Formlogin formlogin = new Formlogin();

    }
}
