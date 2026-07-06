using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;

namespace HKING.Utililty
{
    public class JsonUtility
    {

        /// <summary>
        /// 通过装箱、反射方式，解析配置文件内容
        /// </summary>
        /// <param name="args"></param>
        /// <param name="box"></param>
        public void ParseConfig(string[] args, object box)
        {
            foreach (string param in args)
            {
                if (param.StartsWith("#")) continue;//忽略注释部分
                string[] items = param.Split('=');
                FieldInfo fieldInfo = box.GetType().GetField(items[0].Trim());
                object val = Convert.ChangeType(items[1].Trim(), fieldInfo.FieldType);
                fieldInfo.SetValue(box, val);
            }
        }
    }
}
