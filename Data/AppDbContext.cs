using System.IO;
using KisiselButceTakip.Models;
using Microsoft.EntityFrameworkCore;

namespace KisiselButceTakip.Data;

/// <summary>
/// Uygulamanın SQLite veritabanı bağlantısını ve tablo yapılandırmalarını yöneten EF Core bağlam sınıfıdır.
/// </summary>
public class AppDbContext : DbContext
{
    public string DbPath { get; }

    public DbSet<Category> Categories => Set<Category>();

    public DbSet<Account> Accounts => Set<Account>();

    public DbSet<Transaction> Transactions => Set<Transaction>();

    public DbSet<Budget> Budgets => Set<Budget>();

    public DbSet<AiAdvice> AiAdvices => Set<AiAdvice>();

    public AppDbContext()
    {
        DbPath = GetDefaultDatabasePath();
    }

    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
        DbPath = GetDefaultDatabasePath();
    }

    private static string GetDefaultDatabasePath()
    {
        string localAppData = Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData);
        string appFolder = Path.Combine(localAppData, "KisiselButceTakip");
        Directory.CreateDirectory(appFolder);
        return Path.Combine(appFolder, "kisisel_butce.db");
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (!optionsBuilder.IsConfigured)
        {
            optionsBuilder.UseSqlite($"Data Source={DbPath}");
        }
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasKey(c => c.Id);
            entity.Property(c => c.Name).IsRequired().HasMaxLength(100);
            entity.Property(c => c.Type).IsRequired();
        });

        modelBuilder.Entity<Account>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.Name).IsRequired().HasMaxLength(100);
            entity.Property(a => a.Balance).HasColumnType("decimal(18,2)");
        });

        modelBuilder.Entity<Transaction>(entity =>
        {
            entity.HasKey(t => t.Id);
            entity.Property(t => t.Amount).HasColumnType("decimal(18,2)").IsRequired();
            entity.Property(t => t.Date).IsRequired();
            entity.Property(t => t.Description).HasMaxLength(250);

            entity.HasOne(t => t.Category)
                .WithMany(c => c.Transactions)
                .HasForeignKey(t => t.CategoryId)
                .OnDelete(DeleteBehavior.Restrict);

            entity.HasOne(t => t.Account)
                .WithMany(a => a.Transactions)
                .HasForeignKey(t => t.AccountId)
                .OnDelete(DeleteBehavior.Restrict);
        });

        modelBuilder.Entity<Budget>(entity =>
        {
            entity.HasKey(b => b.Id);
            entity.Property(b => b.Month).IsRequired();
            entity.Property(b => b.Year).IsRequired();
            entity.Property(b => b.MonthlyLimit).HasColumnType("decimal(18,2)").IsRequired();

            entity.HasIndex(b => new { b.CategoryId, b.Month, b.Year }).IsUnique();

            entity.HasOne(b => b.Category)
                .WithMany(c => c.Budgets)
                .HasForeignKey(b => b.CategoryId)
                .OnDelete(DeleteBehavior.Cascade);
        });

        modelBuilder.Entity<AiAdvice>(entity =>
        {
            entity.HasKey(a => a.Id);
            entity.Property(a => a.CreatedAt).IsRequired();
            entity.Property(a => a.Month).IsRequired();
            entity.Property(a => a.Year).IsRequired();
            entity.Property(a => a.Text).IsRequired();
            entity.Property(a => a.Source).IsRequired().HasMaxLength(100);
        });
    }
}
