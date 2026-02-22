namespace AzureFuncs.InvoiceProcessingServerlessAPI.Models;
public class InvoiceInputModel
{
    public Guid InvoiceId { get; set; } = Guid.NewGuid();
    public int UserId { get; set; }
    public long ClientId { get; set; }
    public string CurrencyCode { get; set; } = default!;
    public int InvoiceExpireTermValue { get; set; }
    public List<LineItemInputModel> LineItem { get; set; } = default!;
}

public class InvoiceInputModelValidator : AbstractValidator<InvoiceInputModel>
{
    public InvoiceInputModelValidator()
    {
        RuleFor(model => model.ClientId).NotNull().NotEmpty().GreaterThan(0);
        RuleFor(model => model.UserId).NotNull().NotEmpty().GreaterThan(0);
        RuleFor(model => model.CurrencyCode).NotNull().NotEmpty();
        RuleFor(model => model.InvoiceExpireTermValue).NotNull().NotEmpty().GreaterThan(0);
        RuleForEach(x => x.LineItem).SetValidator(new LineItemInputModelValidator());
    }
}