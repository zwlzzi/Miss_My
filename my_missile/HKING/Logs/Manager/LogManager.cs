using HKING.Logs.LogHelper;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HKING.Logs.Manager
{
    public class LogManager
    {

        public static ILogFile Login
        {
            get
            {
                return Logger.Instance.CurrentFile("Login", LogLevel.Fatal4);
            }
        }

        public static ILogFile Info
        {
            get
            {
                return Logger.Instance.CurrentFile("Info", LogLevel.Info1);
            }
        }

        public static ILogFile Fatal
        {
            get
            {
                return Logger.Instance.CurrentFile("Fatal", LogLevel.Fatal4);
            }
        }

        public static ILogFile System
        {
            get
            {
                return Logger.Instance.CurrentFile("System", LogLevel.Info1);
            }
        }

        public static ILogFile Error
        {
            get
            {
                return Logger.Instance.CurrentFile("Error", LogLevel.Error3);
            }
        }

        public static ILogFile Transport
        {
            get
            {
                return Logger.Instance.CurrentFile("Transport", LogLevel.Info1);
            }
        }


        public static ILogFile Warning
        {
            get
            {
                return Logger.Instance.CurrentFile("Warning", LogLevel.Warning2);
            }
        }

        public static ILogFile Sql
        {
            get
            {
                return Logger.Instance.CurrentFile("Sql", LogLevel.Info1);
            }
        }

        public static ILogFile Daily
        {
            get
            {
                return Logger.Instance.CurrentFile("Daily", LogLevel.Info1);
            }
        }
    }
}
