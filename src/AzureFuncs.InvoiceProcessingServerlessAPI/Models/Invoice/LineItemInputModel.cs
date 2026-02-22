namespace AzureFuncs.InvoiceProcessingServerlessAPI.Models;
public class LineItemInputModel
{
    public long LineItemId { get; set; }
    public Guid InvoiceId { get; set; }
    public InvoiceUnit Unit { get; set; }
    public int Quantity { get; set; }
    public decimal Amount { get; set; }
    public string Description { get; set; } = string.Empty;
}

public class LineItemInputModelValidator : AbstractValidator<LineItemInputModel>
{
    public LineItemInputModelValidator()
    {
        RuleFor(model => model.Unit).NotNull().NotEmpty();
        RuleFor(model => model.Quantity).NotNull().NotEmpty().GreaterThan(0);
        RuleFor(model => model.Amount).NotNull().NotEmpty().GreaterThan(0);
        RuleFor(model => model.Description).NotNull().NotEmpty().Length(5, 500);
    }
}
