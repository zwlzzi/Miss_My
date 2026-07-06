namespace Missile.sql.SqlDB
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("img_2d")]
    public partial class img_2d
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int id { get; set; }

        public string code { get; set; }
        public string scan_type { get; set; }
        public string img_type { get; set; }
        public string img_name { get; set; }
        public int status { get; set; }
        public string img_path { get; set; }

        public DateTime? created_at { get; set; }

    }
}
