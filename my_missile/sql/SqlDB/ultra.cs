namespace Missile.sql.SqlDB
{
    using System;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    /// <summary>
    /// 超声波色谱图像表
    /// </summary>
    [Table("ultra")]
    public partial class ultra
    {
        public int id { get; set; }

        [StringLength(255)]
        public string code { get; set; }

        [StringLength(255)]
        public string img_name { get; set; }

        [StringLength(500)]
        public string img_path { get; set; }

        public int status { get; set; }

        public DateTime? created_at { get; set; }
    }
}