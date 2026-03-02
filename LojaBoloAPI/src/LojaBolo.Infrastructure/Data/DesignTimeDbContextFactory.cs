using System.Text.Json;
using LojaBolo.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace LojaBolo.Infrastructure.Data;

/// <summary>
/// Allows EF Core CLI tools to create the DbContext at design time.
/// </summary>
public class DesignTimeDbContextFactory : IDesignTimeDbContextFactory<LojaBoloDbContext>
{
    public LojaBoloDbContext CreateDbContext(string[] args)
    {
        // Try to read connection string from appsettings.json relative to API project
        var apiSettingsPath = Path.Combine(Directory.GetCurrentDirectory(), "../LojaBolo.API/appsettings.json");

        string connectionString;
        if (File.Exists(apiSettingsPath))
        {
            var json = File.ReadAllText(apiSettingsPath);
            using var doc = JsonDocument.Parse(json);
            connectionString = doc.RootElement
                .GetProperty("ConnectionStrings")
                .GetProperty("DefaultConnection")
                .GetString()!;
        }
        else
        {
            // Fallback: read from environment variable or use default
            connectionString = Environment.GetEnvironmentVariable("DB_CONNECTION")
                ?? "Server=localhost;Port=3306;Database=lojaboloDb;User=root;Password=root;";
        }

        var optionsBuilder = new DbContextOptionsBuilder<LojaBoloDbContext>();
        optionsBuilder.UseMySql(connectionString, ServerVersion.AutoDetect(connectionString));

        return new LojaBoloDbContext(optionsBuilder.Options);
    }
}
