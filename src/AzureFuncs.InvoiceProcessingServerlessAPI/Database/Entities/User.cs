namespace AzureFuncs.InvoiceProcessingServerlessAPI.Database.Entities;
public sealed class User : BaseEntity
{
    public int UserId { get; set; }
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public List<Client>? Client { get; set; } = [];
    public List<Invoice>? Invoice { get; set; }
}
