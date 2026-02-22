namespace AzureFuncs.InvoiceProcessingServerlessAPI.Models;
public class UserInputModel
{
    public string? FirstName { get; set; }
    public string? LastName { get; set; }
    public string? Email { get; set; }
    public string? Phone { get; set; }
    public DateTimeOffset DateCreated { get; set; } = System.DateTimeOffset.UtcNow;

}

public class UserViewModel : UserInputModel
{
    public int UserId { get; set; }
}


public class UserInputModelValidator : AbstractValidator<UserInputModel>
{
    public UserInputModelValidator()
    {
        RuleFor(model => model.FirstName).NotNull().NotEmpty();
        RuleFor(model => model.LastName).NotNull().NotEmpty();
        RuleFor(model => model.Email).NotNull().NotEmpty().EmailAddress();
    }
}