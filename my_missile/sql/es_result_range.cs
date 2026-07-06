namespace Missile.sql
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class es_result_range
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int id { get; set; }

        [StringLength(255)]
        public string result1 { get; set; }

        [StringLength(255)]
        public string result2 { get; set; }

        [StringLength(255)]
        public string result3 { get; set; }

        [StringLength(255)]
        public string result4 { get; set; }

        [StringLength(255)]
        public string result5 { get; set; }

        [StringLength(255)]
        public string result6 { get; set; }

        [StringLength(255)]
        public string result7 { get; set; }

        [StringLength(255)]
        public string result8 { get; set; }

        [StringLength(255)]
        public string result9 { get; set; }

        [StringLength(255)]
        public string result10 { get; set; }

        [StringLength(255)]
        public string result11 { get; set; }

        [StringLength(255)]
        public string result12 { get; set; }

        [StringLength(255)]
        public string result13 { get; set; }

        [StringLength(255)]
        public string result14 { get; set; }

        [StringLength(255)]
        public string result15 { get; set; }

        [StringLength(255)]
        public string result16 { get; set; }

        [StringLength(255)]
        public string result17 { get; set; }

        [StringLength(255)]
        public string result18 { get; set; }

        [StringLength(255)]
        public string result19 { get; set; }

        [StringLength(255)]
        public string result20 { get; set; }
    }
}
