namespace AzureFuncs.InvoiceProcessingServerlessAPI.Database.Entities;
public abstract class BaseEntity
{
    public DateTimeOffset DateCreated { get; set; } = default;
    public DateTimeOffset? DateUpdated { get; set; }
    public DateTimeOffset? DateDeleted { get; set; }
}
