using AzureFuncs.InvoiceProcessingServerlessAPI.Database.Configuration;
namespace AzureFuncs.InvoiceProcessingServerlessAPI.Database;
public interface IInvoiceProcessingContextFactory
{
    InvoiceProcessingContext Get();
    InvoiceProcessingContext ReadOnly();
}

public class InvoiceProcessingContextFactory(DbContextOptions<InvoiceProcessingContext> options) : IInvoiceProcessingContextFactory
{
    private readonly DbContextOptions<InvoiceProcessingContext> _options = options;

    public InvoiceProcessingContext Get()
    {
        return new InvoiceProcessingContext(_options);
    }

    public InvoiceProcessingContext ReadOnly()
    {
        var ctx = new InvoiceProcessingContext(_options);

        ctx.ChangeTracker.LazyLoadingEnabled = false;
        ctx.ChangeTracker.AutoDetectChangesEnabled = false;
        ctx.ChangeTracker.QueryTrackingBehavior = QueryTrackingBehavior.NoTracking;

        return ctx;
    }
}

public class InvoiceProcessingContext : DbContext
{
    private static readonly bool _lazyLoadingEnabled = false;

    public InvoiceProcessingContext(DbContextOptions<InvoiceProcessingContext> options) : base(options)
    {
        ChangeTracker.LazyLoadingEnabled = _lazyLoadingEnabled;
    }

    public DbSet<Client> Client { get; set; }
    public DbSet<Invoice> Invoice { get; set; }
    public DbSet<LineItem> LineItem { get; set; }
    public DbSet<User> User { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfiguration(new ClientConfiguration());
        modelBuilder.ApplyConfiguration(new InvoiceConfiguration());
        modelBuilder.ApplyConfiguration(new LineItemConfiguration());
        modelBuilder.ApplyConfiguration(new UserConfiguration());
    }
}
