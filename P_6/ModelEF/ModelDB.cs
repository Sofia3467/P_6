using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace P_6.ModelEF
{
    public partial class ModelDB : DbContext
    {
        public ModelDB()
            : base("name=ModelDB")
        {
        }

        public virtual DbSet<Brands> Brands { get; set; }
        public virtual DbSet<Motorbikes> Motorbikes { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.Entity<Brands>()
                .HasMany(e => e.Motorbikes)
                .WithRequired(e => e.Brands)
                .HasForeignKey(e => e.BrandID);
        }
    }
}
