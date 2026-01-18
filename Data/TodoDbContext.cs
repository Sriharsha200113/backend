using Microsoft.EntityFrameworkCore;
using TodoApi.Models;

namespace TodoApi.Data;

public class TodoDbContext : DbContext
{
    public TodoDbContext(DbContextOptions<TodoDbContext> options) : base(options)
    {
    }

    public DbSet<Todo> Todos => Set<Todo>();
    public DbSet<Category> Categories => Set<Category>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<Todo>(entity =>
        {
            entity.HasIndex(e => e.Completed);
            entity.HasIndex(e => e.Priority);
            entity.HasIndex(e => e.Category);
            entity.HasIndex(e => e.Position);

            entity.Property(e => e.Priority)
                .HasConversion<string>();
        });

        modelBuilder.Entity<Category>(entity =>
        {
            entity.HasIndex(e => e.Name).IsUnique();
        });

        // Seed default categories
        modelBuilder.Entity<Category>().HasData(
            new Category { Id = 1, Name = "Work", Color = "#ef4444" },
            new Category { Id = 2, Name = "Personal", Color = "#22c55e" },
            new Category { Id = 3, Name = "Shopping", Color = "#f59e0b" },
            new Category { Id = 4, Name = "Health", Color = "#06b6d4" }
        );
    }
}
