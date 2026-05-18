using Microsoft.EntityFrameworkCore;
using CaisstyManager.Backend.Models;

namespace CaisstyManager.Backend.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Etablissement> Etablissements { get; set; }
        public DbSet<Societe> Societes { get; set; }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Etablissement>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nom).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Adresse).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Telephone).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.TVA).HasPrecision(5, 2);
                
                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.NumeroFiscal).IsUnique();
            });

            modelBuilder.Entity<Societe>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nom).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Adresse).IsRequired().HasMaxLength(200);
                entity.Property(e => e.Telephone).IsRequired().HasMaxLength(20);
                entity.Property(e => e.Email).IsRequired().HasMaxLength(100);
                entity.Property(e => e.NumeroSiret).HasMaxLength(50);
                entity.Property(e => e.NumeroTva).HasMaxLength(50);
                entity.Property(e => e.LogoUrl).HasMaxLength(500);

                entity.HasIndex(e => e.Email).IsUnique();
                entity.HasIndex(e => e.NumeroSiret).IsUnique();
            });
        }
    }
}