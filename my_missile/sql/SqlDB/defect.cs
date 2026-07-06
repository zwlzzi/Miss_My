namespace Missile.sql.SqlDB
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("defect")]
    public partial class defect
    {
        public int id { get; set; }

        [StringLength(255)]
        public string code { get; set; }
         public string defect_ultra { get; set; }
        /// <summary>
        /// 缺陷图名称
        /// </summary>
        [StringLength(255)]
        public string defect_name { get; set; }

        /// <summary>
        /// 缺陷图路径
        /// </summary>
        [StringLength(255)]
        public string defect_path { get; set; }

        /// <summary>
        /// 缺陷内容
        /// </summary>
        [Column(TypeName = "text")]
        [StringLength(65535)]
        public string defect_content { get; set; }


        public int status { get; set; }
        public DateTime? created_at { get; set; }

    }
}
