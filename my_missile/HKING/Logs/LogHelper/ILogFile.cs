using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HKING.Logs.LogHelper
{
    public interface ILogFile
    {
        /// <summary>
        /// 写入行时触发事件
        /// </summary>
        event Action<string> OnWriteLine;
        /// <summary>
        /// 关闭文件
        /// </summary>
        /// <param name="zipOld"></param>
        void CloseFile(bool zipOld = false);
        /// <summary>
        /// 写日志，一次一行
        /// </summary>
        /// <param name="FormatString"></param>
        /// <param name="args"></param>
        void WriteLog(string FormatString, params object[] args);
        /// <summary>
        /// 日志级别
        /// </summary>
        LogLevel Level { get; set; }
        /// <summary>
        /// 缓存
        /// </summary>
        Queue<string> Cache
        {
            get;
            set;
        }
    }
}
