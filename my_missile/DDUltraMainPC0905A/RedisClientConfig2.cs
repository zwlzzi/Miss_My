using ServiceStack.Redis;
using ServiceStack.Common;
using ServiceStack.Common.Extensions;
using ServiceStack.Text;
using System;

namespace RedisUtility
{
    /// <summary>
    /// redis配置项2-示例：假设你有多个Redis服务端，而且它们存储的信息不一样，那么你就会有多个配置项。
    /// </summary>
    public class RedisClientConfig2
    {
        #region Redis配置
        /// <summary>
        ///     读写的地址
        /// </summary>
        public static string[] ReadWriteServers = new string[] { "127.0.0.1:6379" };//本地测试  123ewq@localhost:6380
        /// <summary>
        ///     只读地址
        /// </summary>
        public static string[] ReadOnlyServers = new string[] { "127.0.0.1:6379" };//本地测试没做主从，所以读写同一个
        /// <summary>
        /// MaxWritePoolSize写的频率比读低
        /// </summary>
        public static int MaxWritePoolSize = 5;
        /// <summary>
        /// MaxReadPoolSize读的频繁比较多
        /// Redis最大连接数虽然官方是说1W，但是连接数要控制。
        /// </summary>
        public static int MaxReadPoolSize = 6;
        /// <summary>
        ///     连接最大的空闲时间 默认是240
        /// </summary>
        public static int IdleTimeOutSecs = 60;

        /// <summary>
        ///     连接超时时间，毫秒
        /// </summary>
        public static int ConnectTimeout = 6000;
        /// <summary>
        ///     数据发送超时时间，毫秒
        /// </summary>
        public static int SendTimeout = 6000;
        /// <summary>
        ///     数据接收超时时间，毫秒
        /// </summary>
        public static int ReceiveTimeout = 6000;
        /// <summary>
        ///     连接池取链接的超时时间，毫秒
        /// </summary>
        public static int PoolTimeout = 6000;
        /// <summary>
        ///     默认的数据库，暂无用。内部默认值也是0
        /// </summary>
        public static long DefaultDb = 0;
        #endregion

    }
}
