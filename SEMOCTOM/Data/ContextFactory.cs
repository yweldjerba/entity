using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;

namespace SEMOCTOM.Data;

// La meme configuration est utilisee par la console et les commandes de migration.
public class ContextFactory : IDesignTimeDbContextFactory<SemoctomContext>
{
    public SemoctomContext CreateDbContext(string[] args)
    {
        string path = Path.Combine(Directory.GetCurrentDirectory(), "appsettings.json");
        if (!File.Exists(path)) path = Path.Combine(AppContext.BaseDirectory, "appsettings.json");

        using var config = JsonDocument.Parse(File.ReadAllText(path));
        var root = config.RootElement;
        string connection = Environment.GetEnvironmentVariable("SEMOCTOM_CONNECTION")
            ?? root.GetProperty("ConnectionString").GetString()!;
        var version = Version.Parse(root.GetProperty("ServerVersion").GetString()!);
        string type = root.GetProperty("ServerType").GetString()!;
        ServerVersion serverVersion = type.Equals("MariaDB", StringComparison.OrdinalIgnoreCase)
            ? new MariaDbServerVersion(version)
            : new MySqlServerVersion(version);

        var options = new DbContextOptionsBuilder<SemoctomContext>()
            .UseMySql(connection, serverVersion).Options;
        return new SemoctomContext(options);
    }
}
