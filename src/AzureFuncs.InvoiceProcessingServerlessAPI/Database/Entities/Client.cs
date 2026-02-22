namespace AzureFuncs.InvoiceProcessingServerlessAPI.Database.Entities;
public sealed class Client : BaseEntity
{
    public long ClientId { get; set; }
    public int UserId { get; set; }
    public string? OrganisationNumber { get; set; }
    public string? CompanyName { get; set; }
    public string? Reference { get; set; }
    public string? PhoneNumber { get; set; }
    public string? BillingEmail { get; set; }
    public List<Invoice>? Invoice { get; set; }
    public User? User { get; set; }
}
