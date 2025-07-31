using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;
using TaskManager.Infrastructure.Entities;

namespace TaskManager.Infrastructure.Factories;

public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<TaskManagerContext>
{
    private static IConfiguration Configuration => new ConfigurationBuilder()
        .SetBasePath(Directory.GetCurrentDirectory()).AddJsonFile("db-design-settings.json").Build();

    public TaskManagerContext CreateDbContext(string[] args)
    {
        var optionsBuilder = new DbContextOptionsBuilder<TaskManagerContext>();

        var connectionString = Configuration.GetConnectionString("SQLServerConnection");

        if (string.IsNullOrEmpty(connectionString))
        {
            throw new InvalidOperationException("The environment variable 'SQLServerConnection' is not set");
        }

        optionsBuilder.UseSqlServer(connectionString);

        return new TaskManagerContext(optionsBuilder.Options);
    }
}