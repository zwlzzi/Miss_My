namespace Missile.sql.SqlDB
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;
    /// <summary>
    /// 壁厚表
    /// </summary>
    [Table("thickness")]
    public partial class thickness
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        public string code { get; set; }
        public string scan_type { get; set; }
        /// <summary>
        /// 壁厚曲线文件路径
        /// </summary>
        public string file_path { get; set; }

        public int status { get; set; }

        /// <summary>
        /// 壁厚曲线文件路径名
        /// </summary>
        public string file_name { get; set; }

        public DateTime? created_at { get; set; }

    }
}
