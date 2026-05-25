using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Design;
using Microsoft.Extensions.Configuration;

namespace Service.Template.EntityFrameworkCore;

public class VendorServiceDbContextFactory : IDesignTimeDbContextFactory<VendorServiceDbContext>
{
    public VendorServiceDbContext CreateDbContext(string[] args)
    {
        // https://www.npgsql.org/efcore/release-notes/6.0.html#opting-out-of-the-new-timestamp-mapping-logic
        AppContext.SetSwitch("Npgsql.EnableLegacyTimestampBehavior", true);

        var configuration = BuildConfiguration();

        VendorServiceEfCoreEntityExtensionMappings.Configure();

        var builder = new DbContextOptionsBuilder<VendorServiceDbContext>()
            .UseNpgsql(configuration.GetConnectionString("Write"));

        return new VendorServiceDbContext(builder.Options);
    }

    private static IConfigurationRoot BuildConfiguration()
    {
        var builder = new ConfigurationBuilder()
            .SetBasePath(Path.Combine(Directory.GetCurrentDirectory(), "../VendorService.Host/"))
            .AddJsonFile("appsettings.json", optional: false);

        return builder.Build();
    }
}