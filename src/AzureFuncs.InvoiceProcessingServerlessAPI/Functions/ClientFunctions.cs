using AzureFuncs.InvoiceProcessingServerlessAPI.Mapper;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using FromBodyAttribute = Microsoft.Azure.Functions.Worker.Http.FromBodyAttribute;
namespace AzureFuncs.InvoiceProcessingServerlessAPI.Functions;
public class ClientFunctions(ILogger<ClientFunctions> logger, IValidator<ClientInputModel> validator, IClientRepository clientRepository)
{
    private readonly ILogger<ClientFunctions> _logger = logger;
    private readonly IValidator<ClientInputModel> _validator = validator;
    private readonly IClientRepository _clientRepository = clientRepository;

    [Function(nameof(CreateClientAsync))]
    public async Task<IActionResult> CreateClientAsync([HttpTrigger(AuthorizationLevel.Function, "post", Route = "client")]
        HttpRequest req, [FromBody] ClientInputModel clientInputModel,
        FunctionContext executionContext)
    {
        var validationResult = await _validator.ValidateAsync(clientInputModel);
        if (validationResult.IsValid)
        {
            var clientEntity = ViewModelToDataMapping.MapClientViewModelToEntity(clientInputModel);
            await _clientRepository.InsertClient(clientEntity);

            return new OkObjectResult(clientInputModel);
        }
        return new BadRequestObjectResult(validationResult);
    }

    [Function(nameof(GetClient))]
    public IActionResult GetClient([HttpTrigger(AuthorizationLevel.Anonymous, "get", Route = "client/{userId}")]
            HttpRequestData req,
            [SqlInput("SELECT * FROM [dbo].[Client] WHERE UserId = @UserId",
                SqlConnectionStringSettingName,
                parameters: "@UserId={userId}")]
            IEnumerable<ClientViewModel> clientViewModel)
    {
        return new OkObjectResult(clientViewModel); ;
    }
}

