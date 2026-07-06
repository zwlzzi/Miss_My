namespace Missile.sql
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("admindata")]
    public partial class admindata
    {
        public int id { get; set; }

        [Required]
        [StringLength(255)]
        public string name { get; set; }

        [Required]
        [StringLength(255)]
        public string pwd { get; set; }

        [Required]
        [StringLength(255)]
        public string admin { get; set; }

        [StringLength(255)]
        public string project { get; set; }

        [StringLength(255)]
        public string job { get; set; }

        [StringLength(10)]
        public string gender { get; set; }

        public DateTime? created_at { get; set; }

        public DateTime? updated_at { get; set; }

        public int? status { get; set; }
    }
}
