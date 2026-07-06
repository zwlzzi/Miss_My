namespace Missile.sql
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    public partial class Equipmentstatus
    {
        public int id { get; set; }

        [StringLength(255)]
        public string plcstatus { get; set; }

        public DateTime? created_at { get; set; }

        public int? status { get; set; }
    }
}
