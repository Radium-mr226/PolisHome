using System;
using System.ComponentModel.DataAnnotations.Schema;
using System.Data.Entity;
using System.Linq;

namespace WindowsFormsApp.Models
{
    public partial class PolisDB : DbContext
    {
        public PolisDB()
            : base("name=PolisDB")
        {
            Database.SetInitializer<PolisDB>(null);
        }

        public virtual DbSet<additional_service> additional_service { get; set; }
        public virtual DbSet<contracts> contracts { get; set; }
        public virtual DbSet<servise_in_tarifs> servise_in_tarifs { get; set; }
        public virtual DbSet<sysdiagrams> sysdiagrams { get; set; }
        public virtual DbSet<tarifs> tarifs { get; set; }
        public virtual DbSet<users> users { get; set; }

        protected override void OnModelCreating(DbModelBuilder modelBuilder)
        {
            modelBuilder.HasDefaultSchema("public");
            modelBuilder.Entity<additional_service>()
                .HasMany(e => e.servise_in_tarifs)
                .WithRequired(e => e.additional_service)
                .HasForeignKey(e => e.additional_service_id)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<contracts>()
                .Property(e => e.total_cost)
                .HasPrecision(18, 0);

            modelBuilder.Entity<servise_in_tarifs>()
                .Property(e => e.cost)
                .HasPrecision(18, 0);

            modelBuilder.Entity<tarifs>()
                .Property(e => e.tarif_defence)
                .HasPrecision(18, 0);

            modelBuilder.Entity<tarifs>()
                .Property(e => e.tarif_cost)
                .HasPrecision(18, 0);

            modelBuilder.Entity<tarifs>()
                .HasMany(e => e.contracts)
                .WithRequired(e => e.tarifs)
                .HasForeignKey(e => e.tarif_id)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<tarifs>()
                .HasMany(e => e.servise_in_tarifs)
                .WithRequired(e => e.tarifs)
                .HasForeignKey(e => e.tarif_id)
                .WillCascadeOnDelete(false);

            modelBuilder.Entity<users>()
                .HasMany(e => e.contracts)
                .WithRequired(e => e.users)
                .HasForeignKey(e => e.user_id)
                .WillCascadeOnDelete(false);
        }
    }
}
