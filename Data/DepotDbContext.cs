using Desktop.Models;
using Microsoft.EntityFrameworkCore;

namespace Desktop.Data;

public class DepotDbContext : DbContext
{
    public DbSet<Client> Clients => Set<Client>();
    public DbSet<Article> Articles => Set<Article>();

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        if (optionsBuilder.IsConfigured) return;

        var folder = Path.Combine(
            Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
            "DepotPro");
        Directory.CreateDirectory(folder);
        var databasePath = Path.Combine(folder, "depotpro.db");
        optionsBuilder.UseSqlite($"Data Source={databasePath}");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Client>()
            .HasIndex(c => c.Code)
            .IsUnique();

        modelBuilder.Entity<Article>()
            .HasIndex(a => a.Code)
            .IsUnique();
    }
}
