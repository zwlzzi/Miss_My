namespace Missile.sql.SqlDB
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("es_img_path")]
    public partial class es_img_path
    {
        public int id { get; set; }

        [StringLength(255)]
        public string qrcode { get; set; }

        [StringLength(255)]
        public string range { get; set; }

        public int? status { get; set; }

        [Column(TypeName = "text")]
        [StringLength(65535)]
        public string imgpath { get; set; }

        public DateTime? created_at { get; set; }

        public DateTime? updated_at { get; set; }
    }
}
