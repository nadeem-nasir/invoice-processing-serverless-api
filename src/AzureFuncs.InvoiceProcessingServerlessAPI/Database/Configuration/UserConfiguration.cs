namespace AzureFuncs.InvoiceProcessingServerlessAPI.Database.Configuration;
public class UserConfiguration : IEntityTypeConfiguration<User>
{
    public void Configure(EntityTypeBuilder<User> builder)
    {
        builder.ToTable(typeof(User).Name, DatabaseConstants.DefaultSchemaName);
        builder.HasKey(x => x.UserId);
        builder.Property(x => x.UserId);
        builder.Property(x => x.FirstName).HasMaxLength(250);
        builder.Property(x => x.LastName).HasMaxLength(250);
        builder.Property(x => x.Email).HasMaxLength(250);
        builder.Property(x => x.Phone).HasMaxLength(50);
        builder.HasMany(b => b.Invoice).WithOne(c => c.User).OnDelete(DeleteBehavior.Cascade);
    }
}
