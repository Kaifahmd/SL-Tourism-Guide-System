using Microsoft.EntityFrameworkCore;
using SL_TourismGuide.Models;


namespace SL_TourismGuide.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Attraction> Attractions => Set<Attraction>();
        public DbSet<CulturalEvent> CulturalEvents => Set<CulturalEvent>();
        public DbSet<TransportRoute> TransportRoutes => Set<TransportRoute>();
        public DbSet<Translation> Translations => Set<Translation>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Avoid duplicate translations for same entity + lang
            modelBuilder.Entity<Translation>()
                .HasIndex(t => new { t.EntityType, t.EntityId, t.Lang })
                .IsUnique();
        }
    }
}