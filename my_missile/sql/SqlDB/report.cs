namespace Missile.sql.SqlDB
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("report")]
    public partial class report
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int id { get; set; }

        public string code { get; set; }
        public string report_type { get; set; }
        public string defect_content { get; set; }
        public int status { get; set; }
        public DateTime? created_at { get; set; }

    }
}
