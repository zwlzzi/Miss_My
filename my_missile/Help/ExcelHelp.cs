using System;
using System.Collections.Generic;
using System.Linq;
using System.Reflection;
using System.Text;
using System.Threading.Tasks;
using Excel = Microsoft.Office.Interop.Excel;

namespace Missile.Help
{
    public class ExcelHelp
    {

        Excel.Application excel = new Excel.Application();

        public void SaveExcelData(string ExcelPath, ThicknessStruct info)
        {
            Excel.Workbook workbook = excel.Workbooks.Open(ExcelPath);
            Excel.Worksheet worksheet = workbook.ActiveSheet;
            //Type type = info.GetType();
            //FieldInfo[] propertyInfos = type.GetFields();
            //foreach (FieldInfo property in propertyInfos)
            //{
            //    if (property.Name.StartsWith("m"))
            //    {
            //        var data = float.Parse(property.GetValue(info).ToString()) * 0.25f;
            //        property.SetValue(info, data);
            //    }
            //}

            if (info.seriesNo == 1 || info.seriesNo == 4 || info.seriesNo == 7 || info.seriesNo == 10)
            {
                worksheet.Cells[7, 3 + (info.seriesNo - 1) / 3] = (info.m200*0.3).ToString("0.000");
                worksheet.Cells[8, 3 + (info.seriesNo - 1) / 3] = (info.m500*0.3).ToString("0.000");
                worksheet.Cells[9, 3 + (info.seriesNo - 1) / 3] = (info.m800*0.3).ToString("0.000");
            }
            worksheet.Cells[7, 8 + info.seriesNo - 1] = (info.m300*0.3).ToString("0.000");
            worksheet.Cells[8, 8 + info.seriesNo - 1] = (info.m700*0.3).ToString("0.000");
            // 保存Excel文件
            workbook.Save();
            // 关闭Excel对象
            workbook.Close();
        }

        public void SaveExcelData(string ExcelPath, object info)
        {
            Excel.Workbook workbook = excel.Workbooks.Open(ExcelPath);
            Excel.Worksheet worksheet = workbook.ActiveSheet;

            worksheet.Cells[14, 2] = "QRCODE";
            worksheet.Cells[14, 4] = "OK4";
            worksheet.Cells[14, 5] = "OK5";
            worksheet.Cells[14, 6] = "OK6";
            worksheet.Cells[14, 7] = "OK7";
            worksheet.Cells[14, 8] = "OK8";
            worksheet.Cells[14, 9] = "OK9";
            worksheet.Cells[14, 10] = "OK10";
            worksheet.Cells[14, 11] = "OK11";
            worksheet.Cells[14, 12] = "OK12";
            worksheet.Cells[14, 13] = "OK13";
            worksheet.Cells[14, 14] = "OK14";
            // 保存Excel文件
            workbook.Save();
            // 关闭Excel对象
            workbook.Close();
        }
    }
}
