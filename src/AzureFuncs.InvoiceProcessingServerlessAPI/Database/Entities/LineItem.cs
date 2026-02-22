namespace AzureFuncs.InvoiceProcessingServerlessAPI.Database.Entities;
public sealed class LineItem : BaseEntity
{
    public long LineItemId { get; set; }
    public Guid InvoiceId { get; set; }
    public InvoiceUnit Unit { get; set; }
    public int? Quantity { get; set; }
    public decimal? Amount { get; set; }
    public string? Description { get; set; }
    public Invoice? Invoice { get; set; }

    [NotMapped]
    public decimal GetTotalAmount
    {
        get
        {
            return Unit switch {
                InvoiceUnit.Hours => Quantity.GetValueOrDefault() * Amount.GetValueOrDefault(),
                InvoiceUnit.Pieces => Quantity.GetValueOrDefault() * Amount.GetValueOrDefault(),
                _ => 0m
            };

        }
    }
}