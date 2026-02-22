namespace AzureFuncs.InvoiceProcessingServerlessAPI.Models;
public class ClientInputModel
{
    public int UserId { get; set; }

    public required string OrganisationNumber { get; set; } = default!;

    public required string CompanyName { get; set; } = default!;

    public required string Reference { get; set; } = default!;

    public string? PhoneNumber { get; set; }

    public required string BillingEmail { get; set; } = default!;

    public DateTimeOffset DateCreated { get; set; } = System.DateTimeOffset.UtcNow;
}

public class ClientViewModel : ClientInputModel
{
    public long ClientId { get; set; }
}
public class ClientInputModelValidator : AbstractValidator<ClientInputModel>
{
    public ClientInputModelValidator()
    {
        RuleFor(model => model.UserId).NotNull().NotEmpty().GreaterThan(0);
        RuleFor(model => model.OrganisationNumber).NotNull().NotEmpty();
        RuleFor(model => model.CompanyName).NotNull().NotEmpty();
        RuleFor(model => model.Reference).NotNull().NotEmpty();
        RuleFor(model => model.BillingEmail).NotNull().NotEmpty().EmailAddress();
    }
}