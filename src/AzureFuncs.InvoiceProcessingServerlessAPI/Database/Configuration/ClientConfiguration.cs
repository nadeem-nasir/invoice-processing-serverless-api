namespace AzureFuncs.InvoiceProcessingServerlessAPI.Database.Configuration;
public class ClientConfiguration : IEntityTypeConfiguration<Client>
{
    public void Configure(EntityTypeBuilder<Client> builder)
    {
        builder.ToTable(typeof(Client).Name, DatabaseConstants.DefaultSchemaName);
        builder.HasKey(x => x.ClientId);
        builder.Property(x => x.ClientId).ValueGeneratedOnAdd().UseIdentityColumn();
        builder.Property(x => x.UserId);
        builder.Property(x => x.Reference).HasMaxLength(250);
        builder.Property(x => x.OrganisationNumber).HasMaxLength(24);
        builder.Property(x => x.CompanyName).HasMaxLength(150);
        builder.Property(x => x.PhoneNumber).HasMaxLength(50);
        builder.Property(x => x.BillingEmail).HasMaxLength(250);
        builder.HasOne(c => c.User).WithMany(b => b.Client).OnDelete(DeleteBehavior.Cascade);
    }
}
