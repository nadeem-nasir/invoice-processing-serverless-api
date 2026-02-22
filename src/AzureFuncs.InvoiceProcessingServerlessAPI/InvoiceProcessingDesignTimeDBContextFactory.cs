using Microsoft.EntityFrameworkCore.Design;
using static AzureFuncs.InvoiceProcessingServerlessAPI.Extensions.StartupExtensions;
namespace AzureFuncs.InvoiceProcessingServerlessAPI;

public class InvoiceProcessingDesignTimeDBContextFactory : IDesignTimeDbContextFactory<InvoiceProcessingContext>
{
    public InvoiceProcessingContext CreateDbContext(string[] args)
    {
        var environment = Environment.GetEnvironmentVariable("ASPNETCORE_ENVIRONMENT");
        var configuration = new ConfigurationBuilder()
        .AddJsonFile("local.settings.json", false)
        .AddJsonFile("appsettings.json", false)
        .AddJsonFile($"appsettings.{environment}.json", optional: true)
        .AddEnvironmentVariables()
        .Build();
        var optionsBuilder = new DbContextOptionsBuilder<InvoiceProcessingContext>();

        var sqlConnectionString = GetSqlConnectionString(configuration);

        optionsBuilder.UseSqlServer(sqlConnectionString);

        return new InvoiceProcessingContext(optionsBuilder.Options);
    }
}
