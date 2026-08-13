using System.Reflection;
using Microsoft.EntityFrameworkCore;
using Teretane.Application.Common;
using Teretane.Domain.Common;
using Teretane.Domain.Entities;

namespace Teretane.Infrastructure.Persistence
{
    public class TeretaneDbContext : DbContext
    {
        private readonly ICurrentTenantService _currentTenantService;

        public TeretaneDbContext(DbContextOptions<TeretaneDbContext> options, ICurrentTenantService currentTenantService)
            : base(options)
        {
            _currentTenantService = currentTenantService;
        }

        public DbSet<Teretana> Teretane => Set<Teretana>();
        public DbSet<Clan> Clanovi => Set<Clan>();
        public DbSet<TipClanarine> TipoviClanarina => Set<TipClanarine>();
        public DbSet<Clanarina> Clanarine => Set<Clanarina>();
        public DbSet<Trening> Treninzi => Set<Trening>();

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Clan>()
                .HasIndex(c => new { c.TeretanaId, c.Email })
                .IsUnique();

            modelBuilder.Entity<TipClanarine>()
                .Property(t => t.Cena)
                .HasPrecision(18, 2);

            modelBuilder.Entity<Trening>()
                .HasOne(t => t.Teretana)
                .WithMany()
                .HasForeignKey(t => t.TeretanaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Clanarina>()
                .HasOne(c => c.Teretana)
                .WithMany()
                .HasForeignKey(c => c.TeretanaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Clanarina>()
                .HasOne(c => c.TipClanarine)
                .WithMany(t => t.Clanarine)
                .HasForeignKey(c => c.TipClanarineId)
                .OnDelete(DeleteBehavior.Restrict);

            foreach (var entityType in modelBuilder.Model.GetEntityTypes())
            {
                if (!typeof(ITenantEntity).IsAssignableFrom(entityType.ClrType))
                {
                    continue;
                }

                var method = typeof(TeretaneDbContext)
                    .GetMethod(nameof(ApplyTenantFilter), BindingFlags.NonPublic | BindingFlags.Instance)!
                    .MakeGenericMethod(entityType.ClrType);

                method.Invoke(this, new object[] { modelBuilder });
            }
        }

        private void ApplyTenantFilter<TEntity>(ModelBuilder modelBuilder) where TEntity : class, ITenantEntity
        {
            modelBuilder.Entity<TEntity>().HasQueryFilter(e => e.TeretanaId == _currentTenantService.TeretanaId);
        }
    }
}
