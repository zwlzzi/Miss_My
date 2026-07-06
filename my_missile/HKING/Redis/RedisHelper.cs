using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HKING.Redis
{
    public class RedisHelper
    {
        //可读的redis链接地址
        // string WriteServerList= IniAPI.INIGetStringValue(iniFile, "Redis", "IP", "");
        public string WriteServerList = "127.0.0.1,abortConnect=false";
        private static readonly object Locker = new object();

        private static ConnectionMultiplexer redisConn;

        private static RedisHelper m_obj;

        private RedisHelper()
        {
            if (redisConn == null)
            {
                lock (Locker)
                {
                    if (redisConn == null || !redisConn.IsConnected)
                    {
                        redisConn = ConnectionMultiplexer.Connect(WriteServerList);
                    }
                }
            }
        }
        //请求时的参数封装
        public static RedisHelper InitInstance()
        {
            if (m_obj == null)
            {
                m_obj = new RedisHelper();
            }
            return m_obj;
        }

        public bool Test()
        {
            var db = redisConn.GetDatabase();
            return db.StringSet("abcKey", "Hello world");

        }


        /// <summary>
        /// 读取某个key的值，若不存在返回默认值
        /// </summary>
        /// <param name="key"></param>
        /// <param name="dbNo"></param>
        /// <returns></returns>
        public string ReadKey(string key, int dbNo = -1, string defaultRet = "", bool deleteAfterRead = false)
        {
            var db = redisConn.GetDatabase(dbNo);
            if (!db.KeyExists(key)) return defaultRet;
            string res = db.StringGet(key);
            if (deleteAfterRead)
            {
                db.KeyDelete(key);
            }
            return res;
        }

        public bool KeyExists(string key, int dbNo = -1)
        {
            var db = redisConn.GetDatabase(dbNo);
            return db.KeyExists(key);
        }

        public bool WriteKeyVal(string key, string val, int s = 10800, int dbNo = -1)
        {
            var db = redisConn.GetDatabase(dbNo);
            return db.StringSet(key, val, TimeSpan.FromSeconds(s));
        }
        /// <summary>
        /// 队列写入
        /// </summary>
        /// <param name="key">键</param>
        /// <param name="val">value</param>
        /// <param name="dbNo">DB位置</param>
        /// <returns></returns>
        public long LPush(string key, string val, int dbNo = -1)
        {
            var db = redisConn.GetDatabase(dbNo);
            return db.ListLeftPush(key, val);
        }
        /// <summary>
        /// 队列读取
        /// </summary>
        /// <param name="key"></param>
        /// <param name="dbNo"></param>
        /// <returns></returns>
        public string RPop(string key, int dbNo = -1)
        {
            var db = redisConn.GetDatabase(dbNo);
            return (string)db.ListRightPop(key);
        }
    }
}
