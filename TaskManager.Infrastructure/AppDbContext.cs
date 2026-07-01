using Microsoft.EntityFrameworkCore;
using TaskManager.Infrastructure.Entities;

namespace TaskManager.Infrastructure;

public class AppDbContext :DbContext
{
    public DbSet<TaskEntity> Tasks => Set<TaskEntity>();

    public AppDbContext()
    {
        Database.EnsureCreated();
    }

    protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
    {
        optionsBuilder.UseSqlite("Data Source=taskmanager.db");
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<TaskEntity>()
            .HasIndex(t => t.Name)
            .IsUnique();
    }
}