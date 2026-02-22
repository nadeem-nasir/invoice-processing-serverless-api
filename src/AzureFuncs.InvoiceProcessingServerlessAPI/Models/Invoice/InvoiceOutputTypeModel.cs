namespace AzureFuncs.InvoiceProcessingServerlessAPI.Models;
public class InvoiceWithLineItemOutputTypeModel
{
    public InvoiceWithLineItemOutputTypeModel(InvoiceOutputTypeModel InvoiceInput, List<LineItemInputModelOutputTypeModel> LineItemInput)
    {
        ArgumentNullException.ThrowIfNull(InvoiceInput);
        ArgumentNullException.ThrowIfNull(LineItemInput);

        this.InvoiceInput = InvoiceInput;
        this.LineItemInput = LineItemInput;

        LineItemInput.ForEach(item => item.InvoiceId = InvoiceInput.InvoiceId);

        InvoiceId = InvoiceInput.InvoiceId.ToString();
    }
    
    [SqlOutput("[dbo].[Invoice]", connectionStringSetting: "SqlConnectionString")]
    public InvoiceOutputTypeModel InvoiceInput { get; set; } = default!;


    [SqlOutput("[dbo].[LineItem]", connectionStringSetting: "SqlConnectionString")]
    public List<LineItemInputModelOutputTypeModel> LineItemInput { get; set; } = default!;

    [QueueOutput("invoice-processing-sq", Connection = "AzureWebJobsStorage")]
    public string InvoiceId { get; set; } = default!;
}

public class InvoiceOutputTypeModel
{
    public Guid InvoiceId { get; set; }
    public int UserId { get; set; }
    public long ClientId { get; set; }
    public string CurrencyCode { get; set; } = default!;
    public int InvoiceExpireTermValue { get; set; }
    public InvoiceStatus Status { get; set; } = InvoiceStatus.Saved;
    public DateTimeOffset DateCreated { get; set; } = System.DateTimeOffset.UtcNow;
}

public class LineItemInputModelOutputTypeModel
{
    public long LineItemId { get; set; }
    public Guid InvoiceId { get; set; }
    public InvoiceUnit Unit { get; set; }
    public int Quantity { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = default!;
    public DateTimeOffset DateCreated { get; set; } = System.DateTimeOffset.UtcNow;
}