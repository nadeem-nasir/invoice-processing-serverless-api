namespace AzureFuncs.InvoiceProcessingServerlessAPI.Database.Entities;
public sealed class Invoice : BaseEntity
{
    public Guid InvoiceId { get; set; }
    public int UserId { get; set; }
    public long ClientId { get; set; }
    public string? CurrencyCode { get; set; }
    public DateTime? SendTimeStamp { get; set; }
    public int InvoiceExpireTermValue { get; set; }
    public InvoiceStatus Status { get; set; } = InvoiceStatus.Saved;
    public List<LineItem>? LineItem { get; set; } = [];
    public Client? Client { get; set; }
    public User? User { get; set; }

}
