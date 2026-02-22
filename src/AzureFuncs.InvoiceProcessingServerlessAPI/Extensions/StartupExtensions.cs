using Azure.Identity;
using AzureFuncs.InvoiceProcessingServerlessAPI.Providers;

namespace AzureFuncs.InvoiceProcessingServerlessAPI.Extensions;
public static class StartupExtensions
{
    /// <summary>
    /// this integration uses a number of different authenticaton options to authenticate to Azure Key Vault. 
    /// By excluding the ones you aren’t using, you can drastically improve your startup time
    /// might affect your application’s startup time and it will take longer to start up.
    /// Also don't work for binding to use Key Vault references in Azure Functions.
    /// For Binding to work connection should be added in local.settings.json or appsettings in azure portal
    /// behavior is different in the isolated worker. Using KeyVault settings in your worker process only apply to that process and are not accessible to the host
    /// Key Vault configurations should be managed on the host side, not the worker side. Misusing the Key Vault might lead to excessive requests, surpassing the set threshold
    /// more details https://github.com/Azure/azure-functions-dotnet-worker/issues/418
    /// and: https://github.com/Azure/azure-functions-dotnet-worker/issues/418
    ///  and  https://github.com/Azure/azure-functions-dotnet-worker/issues/869
    /// For best practices with Key Vault, always use Key Vault Reference.
    /// </summary>
    /// <param name="config"></param>
    /// <returns></returns>
    public static IConfigurationBuilder AddKeyVault(this IConfigurationBuilder config)
    {
        var builtConfig = config.Build();
        var keyVaultPrefix = builtConfig["KeyVault:Prefix"];
        var keyVaultName = builtConfig["KeyVault:Name"];

        ArgumentException.ThrowIfNullOrWhiteSpace(keyVaultPrefix, nameof(keyVaultPrefix));
        ArgumentException.ThrowIfNullOrWhiteSpace(keyVaultName, nameof(keyVaultName));

        config.AddAzureKeyVault(
         new Uri($"https://{keyVaultName}.vault.azure.net/"),
         new DefaultAzureCredential(GetDefaultAzureCredentialOptions()),
         new PrefixKeyVaultSecretProvider(keyVaultPrefix));

        return config;

    }

    public static IServiceCollection AddSqlDatabase(this IServiceCollection services, IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration, nameof(configuration));

        var sqlConnectionString = GetSqlConnectionString(configuration);
        ArgumentNullException.ThrowIfNull(sqlConnectionString, nameof(sqlConnectionString));

        string? migrationsAssemblyName = typeof(InvoiceProcessingContext).Assembly.FullName;

        services.AddDbContext<InvoiceProcessingContext>(options =>
                        options.UseSqlServer
                        (
                          sqlConnectionString,
                          sqlServerOptionsAction: sqlOptions => {
                              sqlOptions.MigrationsAssembly(migrationsAssemblyName);
                              sqlOptions.EnableRetryOnFailure(maxRetryCount: 15, maxRetryDelay: TimeSpan.FromSeconds(30), errorNumbersToAdd: null);
                          }
                        ));

        return services;

    }

    public static IServiceCollection AddRepositories(this IServiceCollection services)
    {
        services.AddScoped<IInvoiceProcessingContextFactory, InvoiceProcessingContextFactory>();
        services.AddScoped<IInvoiceRepository, InvoiceRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IClientRepository, ClientRepository>();

        return services;

    }

    public static IServiceCollection AddServices(this IServiceCollection services)
    {
        services.AddSingleton<ISimulatorService, SimulatorService>();

        return services;

    }

    /// <summary>
    /// // This method is an extension method for the IHost interface that applies migrations to the database
    /// </summary>
    /// <param name="host"></param>
    /// <returns></returns>
    public static IHost ApplyMigrations(this IHost host)
    {
        // This line gets the invoice processing context service from the host
        var db = host.Services.GetRequiredService<InvoiceProcessingContext>();
        // This line sets the command timeout for the database to 160 seconds
        db.Database.SetCommandTimeout(320);
        // This line applies any pending migrations to the database
        db.Database.Migrate();

        // This line returns the host object
        return host;

    }

    /// <summary>
    /// // This method is an extension method for the IHost interface that seeds data into the database
    /// </summary>
    /// <param name="host"></param>
    /// <returns></returns>
    public static IHost SeedData(this IHost host)
    {
        // This line gets the invoice processing context service from the host
        var db = host.Services.GetRequiredService<InvoiceProcessingContext>();
        // This line gets the simulator service from the host
        var simulatorService = host.Services.GetRequiredService<ISimulatorService>();
        // This line gets a list of two users from the simulator service
        var users = simulatorService.GetUsers(10);
        // This loop iterates over the users and adds them to the database
        foreach (var user in users)
        {
            db.User.Add(user);
        }

        // This line saves the changes to the database
        db.SaveChanges();

        // This line returns the host object
        return host;
    }

    public static IServiceCollection AddFluentValidation(this IServiceCollection services)
    {
        services.AddScoped<IValidator<InvoiceInputModel>, InvoiceInputModelValidator>();
        services.AddScoped<IValidator<ClientInputModel>, ClientInputModelValidator>();
        services.AddScoped<IValidator<UserInputModel>, UserInputModelValidator>();

        return services;
    }

    /// <summary>
    /// This method get the SQL connection string.
    /// First it will try to get from the environment variables
    /// If it is not found, it gets it configuration .
    /// </summary>
    /// <param name="configuration"></param>
    /// <returns></returns>
    public static string GetSqlConnectionString(IConfiguration configuration)
    {
        ArgumentNullException.ThrowIfNull(configuration, nameof(configuration));
        var sqlConnectionString = Environment.GetEnvironmentVariable(SqlConnectionStringSettingName);
        if (string.IsNullOrWhiteSpace(sqlConnectionString))
        {
            sqlConnectionString = configuration.GetConnectionString(SqlConnectionStringSettingName);
        }

        ArgumentNullException.ThrowIfNull(sqlConnectionString, nameof(sqlConnectionString));

        return sqlConnectionString;

    }
    /// <summary>
    /// Which ones you exclude will depend on your situation, but in this case, we are excluding all except ManagedIdentityCredential and VisualStudioCredential.
    /// VisualStudioCredential is used when you are running the application locally in Visual Studio.
    /// ManagedIdentityCredential is used when the application is deployed to Azure.
    /// Function app should use system-assigned managed identity and have access to the key vault. 
    /// Visual studio user should have access to the key vault.
    /// Visual studio user and Function app atleast needs to have Get,List permissions or Key Vault Secrets User role on the key vault.
    /// </summary>
    /// <returns></returns>
    private static DefaultAzureCredentialOptions GetDefaultAzureCredentialOptions()
    {
        return new DefaultAzureCredentialOptions {
            ExcludeAzureCliCredential = true,
            ExcludeEnvironmentCredential = true,
            ExcludeInteractiveBrowserCredential = true,
            ExcludeAzureDeveloperCliCredential = true,
            ExcludeAzurePowerShellCredential = true,
            ExcludeSharedTokenCacheCredential = true,
            ExcludeVisualStudioCodeCredential = true,
            ExcludeWorkloadIdentityCredential = true,
            ExcludeManagedIdentityCredential = false,
            ExcludeVisualStudioCredential = !IsLocalEnvironment()

        };
    }

    public static bool IsLocalEnvironment()
    {
        return string.IsNullOrEmpty(Environment.GetEnvironmentVariable(AzureWebsiteInstanceId));
    }
}

