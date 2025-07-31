using Microsoft.EntityFrameworkCore;

namespace TaskManager.Infrastructure.Entities;

public class TaskManagerContext : DbContext
{
    public TaskManagerContext() { }

    public TaskManagerContext(DbContextOptions<TaskManagerContext> options) : base(options) { }

    public DbSet<Assignment> Assignments { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        var assembly = typeof(TaskManagerContext).Assembly;
        
        modelBuilder.ApplyConfigurationsFromAssembly(assembly);
    }
}