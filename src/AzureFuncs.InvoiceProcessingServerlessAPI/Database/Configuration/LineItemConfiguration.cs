namespace AzureFuncs.InvoiceProcessingServerlessAPI.Database.Configuration;
public class LineItemConfiguration : IEntityTypeConfiguration<LineItem>
{
    public void Configure(EntityTypeBuilder<LineItem> builder)
    {
        builder.ToTable(typeof(LineItem).Name, DatabaseConstants.DefaultSchemaName);
        builder.HasKey(x => x.LineItemId);
        builder.Property(x => x.LineItemId).ValueGeneratedOnAdd().UseIdentityColumn(); ;
        builder.Property(x => x.InvoiceId);
        builder.Property(x => x.Unit).HasMaxLength(50);
        builder.Property(x => x.Quantity);
        builder.Property(x => x.Amount).HasColumnType(DatabaseConstants.DefaultDecimalColumnType);
        builder.Property(x => x.Description).HasMaxLength(500);
    }
}