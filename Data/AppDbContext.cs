using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using VibeToDo.Models;

namespace VibeToDo.Data;

public class AppDbContext : IdentityDbContext
{
    public AppDbContext(DbContextOptions<AppDbContext> options)
        : base(options)
    {
    }

    public DbSet<TodoItem> TodoItems => Set<TodoItem>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<TodoItem>(entity =>
        {
            entity.Property(todo => todo.Title).HasMaxLength(120).IsRequired();
            entity.Property(todo => todo.Description).HasMaxLength(1000);
            entity.Property(todo => todo.Tags).HasMaxLength(250);
            entity.HasIndex(todo => todo.Status);
            entity.HasIndex(todo => todo.Priority);
            entity.HasIndex(todo => todo.DueDate);
        });
    }

    public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        StampTodoTimestamps();
        return base.SaveChangesAsync(cancellationToken);
    }

    private void StampTodoTimestamps()
    {
        var utcNow = DateTime.UtcNow;

        foreach (var entry in ChangeTracker.Entries<TodoItem>())
        {
            if (entry.State == EntityState.Added)
            {
                entry.Entity.CreatedAt = utcNow;
                entry.Entity.UpdatedAt = utcNow;
            }

            if (entry.State == EntityState.Modified)
            {
                entry.Property(todo => todo.CreatedAt).IsModified = false;
                entry.Entity.UpdatedAt = utcNow;
            }
        }
    }
}
