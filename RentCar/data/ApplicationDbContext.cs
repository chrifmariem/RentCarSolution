using Microsoft.EntityFrameworkCore;
using RentCar.Models;

namespace RentCar.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Client> Clients { get; set; }
        public DbSet<Voiture> Voitures { get; set; }
        public DbSet<Location> Locations { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration pour Location
            modelBuilder.Entity<Location>(entity =>
            {
                entity.ToTable("Location");
                entity.HasKey(e => e.Idlocal);

                entity.Property(e => e.DateDebut)
                    .HasColumnName("dateDebut")
                    .HasColumnType("datetime");

                entity.Property(e => e.DateFin)
                    .HasColumnName("dateFin")
                    .HasColumnType("datetime");

                entity.Property(e => e.PrixTot)
                    .HasColumnName("prixTot")
                    .HasColumnType("decimal(18,0)");

                entity.Property(e => e.Statut)
                    .HasColumnName("statut")
                    .HasColumnType("varchar(50)")
                    .HasMaxLength(50);
            });
        }
    }
}