using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HKING.Logs.LogHelper
{
    public class Logger : MarshalByRefObject
    {
        private Logger() { }

        /// <summary>
        /// 无限制生存期
        /// </summary>
        /// <returns></returns>
        [Obsolete]
        public override object InitializeLifetimeService()
        {
            //Remoting对象 无限生存期
            return null;
        }

        static Logger instance;

        /// <summary>
        /// 日志级别
        /// </summary>
        public static LogLevel LogLevel { get; set; }

        /// <summary>
        /// 实例
        /// </summary>
        public static Logger Instance
        {
            get
            {
                if (instance == null)
                {
                    instance = new Logger();
                }
                return instance;
            }
        }

        private Dictionary<string, ILogFile> ILogFiles = new Dictionary<string, ILogFile>();

        private BindingList<ILogFile> logList = new BindingList<ILogFile>();

        /// <summary>
        /// 文件集合
        /// </summary>
        public BindingList<ILogFile> LogList
        {
            get { return logList; }
            set { logList = value; }
        }

        /// <summary>
        /// 添加日志文件时
        /// </summary>
        public event Action<ILogFile> OnLogFilesAdded;

        /// <summary>
        /// 根目录文件夹名
        /// </summary>
        public string RootPath = "Log";

        /// <summary>
        /// 获取当前可用写入的文件
        /// </summary>
        /// <param name="name"></param>
        /// <param name="level"></param>
        /// <returns></returns>
        public ILogFile CurrentFile(string name, LogLevel level)
        {
            lock (ILogFiles)
            {
                if (!ILogFiles.ContainsKey(name))
                {
                    var path = Path.Combine(AppDomain.CurrentDomain.BaseDirectory, RootPath);
                    if (!Directory.Exists(path))
                    {
                        Directory.CreateDirectory(path);
                    }
                    var result = new LogFile(path, name);
                    ILogFiles.Add(name, result);
                    LogList.Add(result);
                    result.Name = name;

                    if (OnLogFilesAdded != null)
                    {
                        OnLogFilesAdded(result);
                    }

                    result.Level = level;
                    return result;
                }
                else
                {
                    return ILogFiles[name];
                }
            }

        }

        /// <summary>
        /// 关闭时
        /// </summary>
        public void OnServerShutdown()
        {
            foreach (var lf in ILogFiles.Values)
            {
                lf.CloseFile();
            }
        }

        private string path = AppDomain.CurrentDomain.BaseDirectory;


    }

    public enum LogLevel
    {
        /// <summary>
        /// 0
        /// </summary>
        Debug0,
        /// <summary>
        /// 1
        /// </summary>
        Info1,
        /// <summary>
        /// 2
        /// </summary>
        Warning2,
        /// <summary>
        /// 3
        /// </summary>
        Error3,
        /// <summary>
        /// 4
        /// </summary>
        Fatal4
    }
}
