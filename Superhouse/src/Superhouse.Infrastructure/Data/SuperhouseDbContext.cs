using Microsoft.EntityFrameworkCore;
using Superhouse.Domain.Entities;

namespace Superhouse.Infrastructure.Data;

public class SuperhouseDbContext : DbContext
{
    public SuperhouseDbContext(DbContextOptions<SuperhouseDbContext> options)
        : base(options) { }

    public DbSet<Project> Projects => Set<Project>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Project>(entity =>
        {
            entity.HasKey(p => p.Id);
            entity.Property(p => p.Name).IsRequired().HasMaxLength(200);
            entity.Property(p => p.Description).HasMaxLength(1000);
        });
    }
}
