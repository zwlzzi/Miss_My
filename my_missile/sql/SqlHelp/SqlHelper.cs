using Cam3DlistResult;
using Missile.sql.SqlDB;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using NLog;
using System;
using System.IO;
using System.Linq;

namespace Missile.sql.SqlHelp
{
    public class SqlHelper
    {
        private static readonly Logger mLogger = LogManager.GetCurrentClassLogger();

        /// <summary>
        /// 保存图片文件路径
        /// </summary>
        /// <param name="Qrcode"></param>
        /// <param name="range"></param>
        /// <param name="status"></param>
        /// <param name="path"></param>
        public static void SaveSqlImg(string Qrcode, string range, int status, string path)
        {
            using (Model1 missiles = new Model1())
            {
                var imgpath = missiles.es_img_path.FirstOrDefault(u => u.qrcode == Qrcode && u.range == range && u.status == 1);
                if (imgpath != null)
                {
                    imgpath.status = 0;
                    missiles.SaveChanges();
                }
                var obj = new es_img_path()
                {
                    qrcode = Qrcode,
                    range = range,
                    imgpath = path,
                    status = 1,
                    created_at = DateTime.Now
                };
                missiles.es_img_path.Add(obj);
                missiles.SaveChanges();
            }
        }

        /// <summary>
        /// 保存壁厚曲线文件到DB
        /// </summary>
        /// <param name="Qrcode"></param>
        /// <param name="fileName"></param>
        /// <param name="filePath"></param>
        public static void SaveThicknessFilePath2DB(string Qrcode, string Types, string fileName, string filePath)
        {
            using (Model1 missiles = new Model1())
            {
                try
                {
                    var obj = new thickness()
                    {
                        scan_type = Types,
                        code = Qrcode,
                        file_name = fileName,
                        file_path = filePath,
                        status = 1,
                        created_at = DateTime.Now
                    };
                    missiles.thickness.Add(obj);
                    missiles.SaveChanges();
                }
                catch (Exception ex)
                {
                    mLogger.Error("SaveThicknessFilePath2DB");
                    mLogger.Error(ex);
                }
            }
        }

        /// <summary>
        /// 保存3D图记录
        /// </summary>
        /// <param name="qrcode"></param>
        /// <param name="img_type"></param>
        /// <param name="img_path"></param>
        public static void Save3DefectImg(string qrcode, string scan_type, string img_type, string img_path)
        {
            if (!File.Exists(img_path))
            {
                /*LogManager.Error.WriteLog($"图片不存在，无法保存, img_path:{img_path}");
                return;*/
            }
            FileInfo file = new FileInfo(img_path);
            using (Model1 DbContext = new Model1())
            {
                img_3d record = new img_3d()
                {
                    code = qrcode,
                    scan_type = scan_type,
                    img_type = img_type,
                    img_name = file.Name,
                    status = 1,
                    img_path = img_path,
                    created_at = DateTime.Now
                };
                DbContext.Entry(record).State = System.Data.Entity.EntityState.Added;
                DbContext.SaveChanges();
            }
        }

        /// <summary>
        /// 保存2D图记录
        /// </summary>
        /// <param name="qrcode"></param>
        /// <param name="img_type"></param>
        /// <param name="img_path"></param>
        public static void Save2DefectImg(string qrcode, string scan_type, string img_type, string img_path)
        {
            if (!File.Exists(img_path))
            {
                /*LogManager.Error.WriteLog($"图片不存在，无法保存, img_path:{img_path}");
                return;*/
            }
            FileInfo file = new FileInfo(img_path);
            using (Model1 DbContext = new Model1())
            {
                img_2d record = new img_2d()
                {
                    code = qrcode,
                    scan_type = scan_type,
                    img_type = img_type,
                    img_name = file.Name,
                    img_path = img_path,
                    status = 1,
                    created_at = DateTime.Now
                };
                DbContext.Entry(record).State = System.Data.Entity.EntityState.Added;
                DbContext.SaveChanges();
            }
        }

        /// <summary>
        ///  旧数据全部置为不可用状态
        /// </summary>
        /// <param name="code"></param>
        public static void ImgModifyState(string code)
        {
            try
            {
                using (Model1 DbContext = new Model1())
                {
                    var d2 = DbContext.img_2d.Where(u => u.code == code && u.status == 1).ToList();
                    foreach (var item in d2)
                    {
                        item.status = 0;
                        DbContext.Entry(item).State = System.Data.Entity.EntityState.Modified;
                    }
                    var d3 = DbContext.img_3d.Where(u => u.code == code && u.status == 1).ToList();
                    foreach (var item in d3)
                    {
                        item.status = 0;
                        DbContext.Entry(item).State = System.Data.Entity.EntityState.Modified;
                    }

                    var defects = DbContext.defect.Where(u => u.code == code && u.status == 1).ToList();
                    foreach (var item in defects)
                    {
                        item.status = 0;
                        DbContext.Entry(item).State = System.Data.Entity.EntityState.Modified;
                    }

                    var rep = DbContext.report.Where(u => u.code == code && u.status == 1).ToList();
                    foreach (var item in rep)
                    {
                        item.status = 0;
                        DbContext.Entry(item).State = System.Data.Entity.EntityState.Modified;
                    }

                    var thick = DbContext.thickness.Where(u => u.code == code && u.status == 1).ToList();
                    foreach (var item in thick)
                    {
                        item.status = 0;
                        DbContext.Entry(item).State = System.Data.Entity.EntityState.Modified;
                    }

                    var csv_wave = DbContext.csv_wave.Where(u => u.code == code && u.status == 1).ToList();
                    foreach (var item in csv_wave)
                    {
                        item.status = 0;
                        DbContext.Entry(item).State = System.Data.Entity.EntityState.Modified;
                    }
                    var ultra = DbContext.ultra.Where(u => u.code == code && u.status == 1).ToList();
                    foreach (var item in ultra)
                    {
                        item.status = 0;
                        DbContext.Entry(item).State = System.Data.Entity.EntityState.Modified;
                    }
                    var ultra_report = DbContext.ultra_report.Where(u => u.code == code && u.status == 1).ToList();
                    foreach (var item in ultra_report)
                    {
                        item.status = 0;
                        DbContext.Entry(ultra_report).State = System.Data.Entity.EntityState.Modified;
                    }
                    DbContext.SaveChanges();
                }
            }
            catch (Exception ex)
            {
                throw new Exception($"修改图片路径状态失败，错误内容：{ex.Message}");
            }
        }

        /// <summary>
        /// 保存波形信息
        /// </summary>
        /// <param name="qrcode"></param>
        public static void SaveWave(string qrcode, string ultraDataPath, string Delist, string ultraImg = "")
        {
            using (Model1 DbContext = new Model1())
            {
                csv_wave record = new csv_wave()
                {
                    code = qrcode,
                    file_path = ultraDataPath,
                    img_paths = ultraImg,
                    status = 1,
                    report = Delist,
                    created_at = DateTime.Now
                };
                DbContext.Entry(record).State = System.Data.Entity.EntityState.Added;
                DbContext.SaveChanges();
            }
        }

        /// <summary>
        /// 保存3D尺寸结果信息
        /// </summary>
        /// <param name="qrcode"></param>
        public static void SaveDetail(string qrcode, string content, string max, string min, string actual_value, string result)
        {
            using (Model1 DbContext = new Model1())
            {
                es_result_details record = new es_result_details()
                {
                    qr_code = qrcode,
                    detect_item = content,
                    min = min,
                    max = max,
                    actual_value = actual_value,
                    detect_result = result,
                    created_at = DateTime.Now
                };
                DbContext.Entry(record).State = System.Data.Entity.EntityState.Added;
                DbContext.SaveChanges();
            }
        }

        /// <summary>
        /// 保存报告
        /// </summary>
        /// <param name="qrcode"></param>
        /// <param name="report_type"></param>
        /// <param name="report_content"></param>
        public static void SaveReport(string qrcode, string report_type, string report_content)
        {
            using (Model1 DbContext = new Model1())
            {
                report record = new report()
                {
                    code = qrcode,
                    report_type = report_type,
                    defect_content = report_content,
                    status = 1,
                    created_at = DateTime.Now
                };
                DbContext.Entry(record).State = System.Data.Entity.EntityState.Added;
                DbContext.SaveChanges();
            }
        }

        /// <summary>
        /// 保存缺陷信息
        /// </summary>
        /// <param name="qrcode"></param>
        /// <param name="args"></param>
        /// <param name="report_content"></param>
        public static void SaveDefect(string qrcode, CameraDefectCoordinates args)
        {
            ReportParaqms reportParaqms = new ReportParaqms();
            reportParaqms.details = new JArray();
            {
                JObject obj = new JObject();
                obj.Add("缺陷坐标", $"{args.PlcX}, {args.PlcY}");
                reportParaqms.details.Add(obj);
            }
            {
                JObject obj = new JObject();
                obj.Add("缺陷大小", $"宽 {args.wid}, 高 {args.hgt}, 深度(min/max/avg) {args.min}, {args.max}, {args.avg}");
                reportParaqms.details.Add(obj);
            }
            FileInfo fileInfo = new FileInfo(args.imgPath);
            using (Model1 DbContext = new Model1())
            {
                try
                {
                    defect record = new defect()
                    {
                        code = qrcode,
                        defect_name = fileInfo?.Name.Replace(fileInfo?.Extension, ""),
                        defect_path = fileInfo?.FullName.Replace(fileInfo?.Extension, ".jpeg"),
                        defect_content = JsonConvert.SerializeObject(reportParaqms),
                        status = 1,
                        created_at = DateTime.Now
                    };
                    DbContext.Entry(record).State = System.Data.Entity.EntityState.Added;
                    DbContext.SaveChanges();
                }
                catch (Exception ex)
                {
                    mLogger.Error("SaveDefect");
                    mLogger.Error(ex);
                }
            }
        }
        /// <summary>
        /// 保存缺陷信息
        /// </summary>
        /// <param name="qrcode"></param>
        /// <param name="args"></param>
        /// <param name="report_content"></param>
        public static void SaveSeleDefect(string qrcode, CameraDefectCoordinates args)
        {
            ReportParaqms reportParaqms = new ReportParaqms();
            reportParaqms.details = new JArray();
            {
                JObject obj = new JObject();
                obj.Add("缺陷坐标", $"{args.PlcX}, {args.PlcY}");
                reportParaqms.details.Add(obj);
            }
            {
                JObject obj = new JObject();
                obj.Add("缺陷大小", $"宽 {args.wid}, 高 {args.hgt}, 深度(min/max/avg) {args.min}, {args.max}, {args.avg}");
                reportParaqms.details.Add(obj);
            }
            FileInfo fileInfo2 = new FileInfo(args.chartpath);
            using (Model1 DbContext = new Model1())
            {
                try
                {
                    var fs = JsonConvert.SerializeObject(reportParaqms);
                    var record = DbContext.defect.FirstOrDefault(u => u.defect_content == fs);
                    if (record!=null)
                    {
                        record.defect_ultra = fileInfo2.FullName;
                        record.created_at = DateTime.Now;
                    }
                    DbContext.SaveChanges();
                }
                catch (Exception ex)
                {
                    mLogger.Error("SaveDefect");
                    mLogger.Error(ex);
                }
            }
        }
        /// <summary>
        /// 保存超声波色谱图
        /// </summary>
        /// <param name="qrcode"></param>
        /// <param name="img_name"></param>
        /// <param name="img_path"></param>
        public static void SaveUltra(string qrcode, string img_path)
        {
            FileInfo fileInfo = new FileInfo(img_path);
            using (Model1 DbContext = new Model1())
            {
                ultra report = new ultra()
                {
                    code = qrcode,
                    img_name = fileInfo.Name,
                    img_path = img_path,
                    status = 1,
                    created_at = DateTime.Now
                };
                DbContext.Entry(report).State = System.Data.Entity.EntityState.Added;
                DbContext.SaveChanges();
            }
        }

        /// <summary>
        ///  保存超声波C扫报告
        /// </summary>
        /// <param name="qrcode"></param>
        /// <param name="content"></param>
        public static void SaveUltraReport(string qrcode, string content)
        {
            using (Model1 DbContext = new Model1())
            {
                ultra_report report = new ultra_report()
                {
                    code = qrcode,
                    content = content,
                    status = 1,
                    created_at = DateTime.Now
                };
                DbContext.Entry(report).State = System.Data.Entity.EntityState.Added;
                DbContext.SaveChanges();
            }
        }

    }
}
