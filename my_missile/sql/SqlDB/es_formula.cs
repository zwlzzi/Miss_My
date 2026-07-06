namespace Missile.sql.SqlDB
{
    using System;
    using System.Collections.Generic;
    using System.ComponentModel.DataAnnotations;
    using System.ComponentModel.DataAnnotations.Schema;
    using System.Data.Entity.Spatial;

    [Table("es_formula")]
    public partial class es_formula
    {
        [DatabaseGenerated(DatabaseGeneratedOption.None)]
        public int id { get; set; }

        [Column(TypeName = "text")]
        [StringLength(65535)]
        public string formula_params { get; set; }

        public DateTime? created_ct { get; set; }

        public DateTime? updated_at { get; set; }

        public int? status { get; set; }
    }
}
