namespace Missile.sql.SqlDB
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;
    /// <summary>
    /// 超声波表
    /// </summary>
    [Table("csv_wave")]
    public partial class csv_wave
    {
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int id { get; set; }

        public string code { get; set; }

        /// <summary>
        /// csv波形文件路径
        /// </summary>
        public string file_path { get; set; }

        /// <summary>
        /// 波形图片组合，多个用逗号分割
        /// </summary>
        public string img_paths { get; set; }
        public string report { get; set; }

        public int status { get; set; }

        public DateTime? created_at { get; set; }

    }
}
