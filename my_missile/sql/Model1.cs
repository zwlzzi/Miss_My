using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace Missile.sql
{
    public partial class Model1 : DbContext
    {
        public Model1()
            : base("name=Model12")
        {
        }

        public virtual DbSet<admindata> admindata { get; set; }
        public virtual DbSet<Equipmentstatus> Equipmentstatus { get; set; }
        public virtual DbSet<es_result> es_result { get; set; }
        public virtual DbSet<es_result_details> es_result_details { get; set; }
        public virtual DbSet<es_result_range> es_result_range { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<admindata>()
                .Property(e => e.job)
                .IsFixedLength();

            modelBuilder.Entity<admindata>()
                .Property(e => e.gender)
                .IsFixedLength();

            modelBuilder.Entity<Equipmentstatus>()
                .Property(e => e.plcstatus)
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
        }
    }
}
