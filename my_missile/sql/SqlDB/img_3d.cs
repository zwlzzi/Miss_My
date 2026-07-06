namespace Missile.sql.SqlDB
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("img_3d")]
    public partial class img_3d
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int id { get; set; }

        public string code { get; set; }

        /// <summary>
        /// 扫描类型, 内壁:inner, 外壁：outer
        /// </summary>
        public string scan_type { get; set; }

        /// <summary>
        /// 图片类型, jpeg, ply
        /// </summary>
        public string img_type { get; set; }

        /// <summary>
        /// 图片名
        /// </summary>
        public string img_name { get; set; }

        public int status { get; set; }
        public string img_path { get; set; }

        public DateTime? created_at { get; set; }

    }
}
