using AzureFuncs.InvoiceProcessingServerlessAPI.Middleware;
using Microsoft.AspNetCore.Builder;

var host = new HostBuilder()
    .ConfigureAppConfiguration((context, config) => {
        config
        .SetBasePath(Directory.GetCurrentDirectory())
        .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
        .AddJsonFile($"appsettings.{context.HostingEnvironment.EnvironmentName}.json", optional: true)
        .AddJsonFile("local.settings.json", optional: true, reloadOnChange: true)
        //.AddKeyVault()
        .AddEnvironmentVariables();
    })
    .ConfigureFunctionsWebApplication(builder => {
        builder.UseMiddleware<LoggingMiddleware>();
    })
     .ConfigureServices((hostContext, services) => {
         services.AddApplicationInsightsTelemetryWorkerService();
         services.ConfigureFunctionsApplicationInsights();
         services.AddSqlDatabase(hostContext.Configuration);
         services.AddRepositories();
         services.AddServices();
         services.AddFluentValidation();
     })
    .Build()
    //.ApplyMigrations()
    //.SeedData();
    ;

await host.RunAsync();