using Microsoft.EntityFrameworkCore;
using Poddy.Models;

namespace Poddy.Data;

public class PoddyDbContext : DbContext
{
    public PoddyDbContext(DbContextOptions<PoddyDbContext> options) : base(options)
    {
    }

    public DbSet<User> Users { get; set; }
    public DbSet<Business> Businesses { get; set; }
    public DbSet<LoyaltyProgram> LoyaltyPrograms { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        // User configuration
        modelBuilder.Entity<User>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.HasIndex(e => e.Email).IsUnique();
            entity.Property(e => e.Email).HasMaxLength(255);
            entity.Property(e => e.FirstName).HasMaxLength(100);
            entity.Property(e => e.LastName).HasMaxLength(100);
        });

        // Business configuration
        modelBuilder.Entity<Business>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.Name).HasMaxLength(200);
            entity.Property(e => e.Category).HasMaxLength(100);
            entity.Property(e => e.Subcategory).HasMaxLength(100);
            entity.Property(e => e.Address).HasMaxLength(500);
            entity.Property(e => e.About).HasMaxLength(2000);
            
            entity.HasOne(e => e.User)
                .WithMany(e => e.Businesses)
                .HasForeignKey(e => e.UserId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        // LoyaltyProgram configuration
        modelBuilder.Entity<LoyaltyProgram>(entity =>
        {
            entity.HasKey(e => e.Id);
            entity.Property(e => e.WelcomeGift).HasMaxLength(500);
            entity.Property(e => e.SilverReward).HasMaxLength(500);
            entity.Property(e => e.GoldReward).HasMaxLength(500);
            
            entity.HasOne(e => e.Business)
                .WithOne(e => e.LoyaltyProgram)
                .HasForeignKey<LoyaltyProgram>(e => e.BusinessId)
                .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
