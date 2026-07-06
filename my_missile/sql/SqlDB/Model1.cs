using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace Missile.sql.SqlDB
{
    public partial class Model1 : DbContext
    {
        public Model1()
            : base("name=Model1")
        {
        }

        public virtual DbSet<admindata> admindata { get; set; }
        public virtual DbSet<equipmentstatus> equipmentstatus { get; set; }
        public virtual DbSet<es_formula> es_formula { get; set; }
        public virtual DbSet<es_img_path> es_img_path { get; set; }
        public virtual DbSet<es_result> es_result { get; set; }
        public virtual DbSet<es_result_details> es_result_details { get; set; }
        public virtual DbSet<es_result_range> es_result_range { get; set; }
        public virtual DbSet<img_3d> img_3d { get; set; }
        public virtual DbSet<img_2d> img_2d { get; set; }
        public virtual DbSet<csv_wave> csv_wave { get; set; }
        public virtual DbSet<report> report { get; set; }
        public virtual DbSet<thickness> thickness { get; set; }
        public virtual DbSet<defect> defect { get; set; }

        public virtual DbSet<ultra> ultra { get; set; }
        public virtual DbSet<ultra_report> ultra_report { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<admindata>()
                .Property(e => e.name)
                .IsUnicode(false);

            modelBuilder.Entity<admindata>()
                .Property(e => e.pwd)
                .IsUnicode(false);

            modelBuilder.Entity<admindata>()
                .Property(e => e.admin)
                .IsUnicode(false);

            modelBuilder.Entity<admindata>()
                .Property(e => e.project)
                .IsUnicode(false);

            modelBuilder.Entity<admindata>()
                .Property(e => e.job)
                .IsUnicode(false);

            modelBuilder.Entity<admindata>()
                .Property(e => e.gender)
                .IsUnicode(false);

            modelBuilder.Entity<equipmentstatus>()
                .Property(e => e.plcstatus)
                .IsUnicode(false);

            modelBuilder.Entity<es_formula>()
                .Property(e => e.formula_params)
                .IsUnicode(false);

            modelBuilder.Entity<es_img_path>()
                .Property(e => e.qrcode)
                .IsUnicode(false);

            modelBuilder.Entity<es_img_path>()
                .Property(e => e.range)
                .IsUnicode(false);

            modelBuilder.Entity<es_img_path>()
                .Property(e => e.imgpath)
                .IsUnicode(false);

            modelBuilder.Entity<es_result>()
                .Property(e => e.qr_code)
                .IsUnicode(false);

            modelBuilder.Entity<es_result>()
                .Property(e => e.detect_result)
                .IsUnicode(false);

            modelBuilder.Entity<es_result>()
                .Property(e => e.imagepath)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_details>()
                .Property(e => e.qr_code)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_details>()
                .Property(e => e.detect_item)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_details>()
                .Property(e => e.min)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_details>()
                .Property(e => e.max)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_details>()
                .Property(e => e.actual_value)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_details>()
                .Property(e => e.detect_result)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_details>()
                .Property(e => e.imagepath)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result1)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result2)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result3)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result4)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result5)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result6)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result7)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result8)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result9)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result10)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result11)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result12)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result13)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result14)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result15)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result16)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result17)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result18)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result19)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result20)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result21)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result22)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result23)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result24)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result25)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result26)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result27)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result28)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result29)
                .IsUnicode(false);

            modelBuilder.Entity<es_result_range>()
                .Property(e => e.result30)
                .IsUnicode(false);
        }
    }
}
