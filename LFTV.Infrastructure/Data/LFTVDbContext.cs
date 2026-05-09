using LFTV.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace LFTV.Infrastructure.Data
{
    public class LFTVDbContext : DbContext
    {
        public LFTVDbContext(DbContextOptions<LFTVDbContext> options) : base(options) { }

        public DbSet<Emission> Emissions { get; set; }
        public DbSet<Programme> Programmes { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Configuration de l'entité Emission
            modelBuilder.Entity<Emission>(entity =>
            {
                entity.HasKey(e => e.Id);
                entity.Property(e => e.Nom).IsRequired().HasMaxLength(100);
                entity.Property(e => e.Type).IsRequired();
                entity.Property(e => e.LienEpisode).HasMaxLength(500);
                entity.Property(e => e.ImageUrl).HasMaxLength(500);
            });

            // Configuration de l'entité Programme
            modelBuilder.Entity<Programme>(entity =>
            {
                entity.HasKey(p => p.Id);
                entity.Property(p => p.Nom).IsRequired().HasMaxLength(100);
                entity.Property(p => p.Jour).IsRequired();
                entity.Property(p => p.HeureDebut).IsRequired();
                entity.Property(p => p.HeureFin).IsRequired();
                entity.Property(p => p.ImageUrl).HasMaxLength(500);

                // Relation avec Emission
                entity.HasOne(p => p.Emission)
                      .WithMany()
                      .HasForeignKey(p => p.EmissionId)
                      .OnDelete(DeleteBehavior.Cascade);
            });
        }
    }
}