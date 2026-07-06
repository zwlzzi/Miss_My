namespace Missile.sql.SqlDB
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    /// <summary>
    /// 超声波C扫报告表
    /// </summary>
    [Table("ultra_report")]
    public partial class ultra_report
    {
        public int id { get; set; }

        [StringLength(255)]
        public string code { get; set; }

        public string content { get; set; }

        public int status { get; set; }

        public DateTime? created_at { get; set; }
    }
}