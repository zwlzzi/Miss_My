namespace Missile.sql
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class es_result
    {
        public int id { get; set; }

        [StringLength(255)]
        public string qr_code { get; set; }

        [StringLength(50)]
        public string detect_result { get; set; }

        public int? status { get; set; }

        [StringLength(255)]
        public string imagepath { get; set; }

        public DateTime? created_at { get; set; }

        public DateTime? updated_at { get; set; }

        public int? sent { get; set; }
    }
}
