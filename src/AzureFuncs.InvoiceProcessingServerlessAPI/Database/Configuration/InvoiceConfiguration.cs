namespace AzureFuncs.InvoiceProcessingServerlessAPI.Database.Configuration;
public class InvoiceConfiguration : IEntityTypeConfiguration<Invoice>
{
    public void Configure(EntityTypeBuilder<Invoice> builder)
    {
        builder.ToTable(typeof(Invoice).Name, DatabaseConstants.DefaultSchemaName);
        builder.HasKey(x => x.InvoiceId);
        builder.Property(x => x.UserId);
        builder.Property(x => x.ClientId);
        builder.Property(x => x.CurrencyCode).HasMaxLength(3);
        builder.Property(x => x.InvoiceExpireTermValue);
        builder.Property(x => x.Status);
        builder.HasOne(c => c.User).WithMany(b => b.Invoice).OnDelete(DeleteBehavior.NoAction);
        builder.HasOne(c => c.Client).WithMany(b => b.Invoice).OnDelete(DeleteBehavior.NoAction);
    }
}
