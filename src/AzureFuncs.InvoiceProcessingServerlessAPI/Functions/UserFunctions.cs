using Microsoft.AspNetCore.Mvc;

namespace AzureFuncs.InvoiceProcessingServerlessAPI.Functions;

public class UserFunctions(ILogger<UserFunctions> logger, IValidator<UserInputModel> validator)
{
    private readonly ILogger<UserFunctions> _logger = logger;
    private readonly IValidator<UserInputModel> _validator = validator;

    [Function(nameof(CreateUserAsync))]
    [SqlOutput("[dbo].[User]", SqlConnectionStringSettingName)]
    public async Task<UserInputModel> CreateUserAsync([HttpTrigger(AuthorizationLevel.Function, "post", Route = "user")]
        HttpRequestData req,
        FunctionContext executionContext)
    {
        var userInputModel = await req.ParseBodyAsync<UserInputModel>();

        var validationResult = await _validator.ValidateAsync(userInputModel);

        return userInputModel;

    }

    [Function(nameof(GetUser))]
    public IActionResult GetUser([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "user/{userId}")]
            HttpRequestData req,
            [SqlInput("SELECT * FROM [dbo].[User] WHERE UserId = @UserId",
                 SqlConnectionStringSettingName,
                parameters: "@UserId={userId}")]
            IEnumerable<UserViewModel> userViewModel)
    {
        return new OkObjectResult(userViewModel.FirstOrDefault() ?? default!);
    }
}

