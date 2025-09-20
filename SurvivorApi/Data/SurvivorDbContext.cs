using Microsoft.EntityFrameworkCore;
using SurvivorApi.Models;

namespace SurvivorApi.Data;

public class SurvivorDbContext : DbContext
{
    public SurvivorDbContext(DbContextOptions<SurvivorDbContext> options) : base(options) { }

    public DbSet<Category> Categories => Set<Category>();
    public DbSet<Competitor> Competitors => Set<Competitor>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Category>().ToTable("Categories");
        modelBuilder.Entity<Competitor>().ToTable("Competitors");

        modelBuilder.Entity<Competitor>()
            .HasOne(c => c.Category)
            .WithMany(cat => cat.Competitors)
            .HasForeignKey(c => c.CategoryId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
