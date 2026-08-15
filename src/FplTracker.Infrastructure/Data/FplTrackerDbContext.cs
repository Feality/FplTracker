using FplTracker.Core.Entities;
using Microsoft.EntityFrameworkCore;

namespace FplTracker.Infrastructure.Data;

public class FplTrackerDbContext : DbContext
{
    public FplTrackerDbContext(DbContextOptions<FplTrackerDbContext> options) : base(options)
    {
    }

    public DbSet<Team> Teams => Set<Team>();
    public DbSet<Player> Players => Set<Player>();
    public DbSet<Gameweek> Gameweeks => Set<Gameweek>();
    public DbSet<Fixture> Fixtures => Set<Fixture>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Team>(entity =>
        {
            entity.Property(t => t.Id).ValueGeneratedNever();

            entity.HasMany(t => t.Players)
                .WithOne(p => p.Team)
                .HasForeignKey(p => p.TeamId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Player>(entity =>
        {
            entity.Property(p => p.Id).ValueGeneratedNever();
        });

        modelBuilder.Entity<Gameweek>(entity =>
        {
            entity.Property(g => g.Id).ValueGeneratedNever();

            entity.HasMany(g => g.Fixtures)
                .WithOne(f => f.Gameweek)
                .HasForeignKey(f => f.GameweekId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Fixture>(entity =>
        {
            entity.Property(f => f.Id).ValueGeneratedNever();

            entity.HasOne(f => f.HomeTeam)
                .WithMany()
                .HasForeignKey(f => f.HomeTeamId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(f => f.AwayTeam)
                .WithMany()
                .HasForeignKey(f => f.AwayTeamId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        base.OnModelCreating(modelBuilder);
    }
}
