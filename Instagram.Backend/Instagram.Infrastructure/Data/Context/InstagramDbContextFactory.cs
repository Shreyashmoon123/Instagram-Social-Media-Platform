using System.Reflection;
using Instagram.Infrastructure.Data.Context;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Instagram.Infrastructure.Data.Context;

public class InstagramDbContextFactory : IDesignTimeDbContextFactory<InstagramDbContext>
{
    public InstagramDbContext CreateDbContext(string[] args)
    {
        var apiPath = Directory.GetCurrentDirectory();
        var configuration = new ConfigurationBuilder()
            .SetBasePath(apiPath)
            .AddJsonFile("appsettings.json", optional: false)
            .AddUserSecrets(Assembly.Load("Instagram.API"), optional: true)
            .AddEnvironmentVariables()
            .Build();

        var connectionString = configuration.GetConnectionString("DefaultConnection")
            ?? throw new InvalidOperationException(
                "DefaultConnection was not found.");

        var optionsBuilder = new DbContextOptionsBuilder<InstagramDbContext>();

        optionsBuilder.UseSqlServer(connectionString);

        return new InstagramDbContext(optionsBuilder.Options);
    }
}