using System;
using System.Collections.Generic;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Text.RegularExpressions;
using System.Threading;
using System.Threading.Tasks;

namespace HKING.Logs.LogHelper
{
    internal class LogFile : MarshalByRefObject, ILogFile
    {
        [Obsolete]
        public override object InitializeLifetimeService()
        {
            //Remoting对象 无限生存期
            return null;
        }

        private int maxCache = 300;

        private int _maxLength = 10 * 1024 * 1024;

        private int index = 1;

        private string baseName;

        private string baseDir;

        private FileStream _fs;

        private StreamWriter _sw;

        private DateTime _fileTime;

        public event Action<string> OnWriteLine;
        public Queue<string> Cache
        {
            get;
            set;
        }
        public Queue<string> WriteCache = new Queue<string>();

        public string FileName
        {
            get
            {
                return baseName + DateTime.Now.ToString("yyyyMMdd");
            }
        }

        public string Name
        {
            get;
            set;
        }

        public LogLevel Level { get; set; }

        public LogFile(string strDir, string name)
        {
            try
            {
                baseName = name;
                baseDir = Path.Combine(strDir, name);
                Cache = new Queue<string>();
                var checkTimer = new Timer(CommitWrite);
                checkTimer.Change(100, 0);
            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message + e.StackTrace);
            }

        }

        private void CommitWrite(object state)
        {
            while (true)
            {
                lock (this)
                {
                    while (WriteCache.Count > 0 && _sw != null)
                    {
                        _sw.WriteLine(WriteCache.Dequeue());
                    }
                }
                Thread.Sleep(5000);
            }
        }

        void ZipOld(int maxIndex)
        {
            while (index < maxIndex)
            {
                CloseFile(true);
                index++;
                OpenFile();
            }
        }

        void CheckZip()
        {
            if (_fileTime.Day != DateTime.Now.Day)
            {
                CloseFile(true);
                index = 1;
                OpenFile();
            }
            if (_fs != null && _fs.Length >= _maxLength)
            {
                CloseFile(true);
                index++;
                OpenFile();
            }
        }

        public void ChekDir()
        {
            var dir = Path.Combine(baseDir, baseName + DateTime.Now.ToString("yyyyMM"));
            if (Directory.Exists(dir))
            {
                DirectoryInfo di = new DirectoryInfo(dir);
                var fis = di.GetFiles("*.log").ToList();
                if (fis.Any(p => p.Name.Contains(FileName)))
                {
                    var tis = fis.Select(p =>
                    {
                        var matche = Regex.Match(p.Name, @"\-(?<index>.*?)\.");
                        return int.Parse(matche.Groups["index"].Value);
                    }).ToList();

                    if (tis.Count > 0)
                    {
                        var max = tis.Max();
                        ZipOld(max);
                        index = max;
                    }
                }

            }
        }

        public void OpenFile()
        {
            lock (this)
            {
                try
                {
                    if (_fs != null)
                    {
                        CloseFile();
                    }
                    var dirPerMonth = Path.Combine(baseDir, baseName + DateTime.Now.ToString("yyyyMM"));
                    if (!Directory.Exists(dirPerMonth))
                        Directory.CreateDirectory(dirPerMonth);
                    string filePath = Path.Combine(dirPerMonth, FileName + "-" + index + ".log");
                    _fs = new FileStream(filePath, FileMode.Append);
                    _sw = new StreamWriter(_fs);
                    _sw.AutoFlush = true;
                    _fileTime = File.GetCreationTime(filePath);
                }
                catch (Exception e)
                {
                    Console.WriteLine(e.Message + e.StackTrace);
                }
            }
        }

        public void CloseFile(bool zipOld = false)
        {
            lock (this)
            {
                if (_sw != null)
                {
                    _sw.Close();
                    _sw = null;
                }

                if (_fs != null)
                {
                    _fs.Close();
                    _fs = null;
                }
                //if (zipOld)
                //{
                //    var dirPerMonth = Path.Combine(baseDir, baseName + DateTime.Now.ToString("yyyyMM"));
                //    ThisZipFile(Path.Combine(dirPerMonth, FileName + "-" + index));
                //}
            }
        }

        public void WriteLog(string FormatString, params object[] args)
        {
            if (this.Level < Logger.LogLevel) return;
            try
            {
                string formattedstring;
                if (args.Length > 0)
                {
                    formattedstring = string.Format(CultureInfo.InvariantCulture, FormatString, args);
                }
                else
                {
                    formattedstring = FormatString;
                }
                WriteLine("[{0}]{1}", DateTime.Now.ToString("yy-MM-dd HH:mm:ss.f"), formattedstring);
            }
            catch (Exception e)
            {
                Console.WriteLine("Time:[{0}]; WriteLog Exception! Error Message: [{1}]\n[{2}]", DateTime.Now, e.Message, e.StackTrace);
                Console.WriteLine("出错的FormatString:" + FormatString);
                WriteLine(e.Message + e.StackTrace + ":" + FormatString);
            }
            finally
            {

            }
        }

        void WriteLine(string FormatString, params object[] args)
        {
            WriteLine(string.Format(CultureInfo.InvariantCulture, FormatString, args));
        }

        void WriteLine(string content)
        {
            try
            {
                if (_sw == null)
                {
                    ChekDir();
                    OpenFile();
                }
                CheckZip();

                if (OnWriteLine != null)
                {
                    OnWriteLine(content);
                }
                Cache.Enqueue(content);
                if (Cache.Count > maxCache)
                {
                    Cache.Dequeue();
                }
                WriteCache.Enqueue(content);

            }
            catch (Exception e)
            {
                Console.WriteLine(e.Message + e.StackTrace);
            }
        }
    }
}
