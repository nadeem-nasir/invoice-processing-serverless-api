namespace AzureFuncs.InvoiceProcessingServerlessAPI.Functions;

using Azure.Storage.Blobs;
using AzureFuncs.InvoiceProcessingServerlessAPI.Models.Invoice;
public class InvoiceFunctions(ILogger<InvoiceFunctions> logger,
    IValidator<InvoiceInputModel> validator,
    IInvoiceRepository invoiceRepository)
{
    private readonly ILogger _logger = logger ?? throw new ArgumentNullException(nameof(logger), "The logger service is required for logging errors and information.");
    private readonly IValidator<InvoiceInputModel> _validator = validator ?? throw new ArgumentNullException(nameof(validator), $"The validator service for {nameof(InvoiceInputModel)} is required for validating the input model.");
    private readonly IInvoiceRepository _invoiceRepository = invoiceRepository ?? throw new ArgumentNullException(nameof(invoiceRepository), "The invoiceRepository is required ");

    /// <summary>
    ///  Creates an invoice with line items.
    /// </summary>
    /// <param name="req"></param>
    /// <param name="executionContext"></param>
    /// <returns></returns>
    [Function(nameof(CreateInvoiceWithLineItem))]
    public async Task<InvoiceWithLineItemOutputTypeModel> CreateInvoiceWithLineItem(
    [HttpTrigger(AuthorizationLevel.Anonymous, "post", Route = "invoice")] HttpRequestData req, FunctionContext executionContext)
    {
        var invoiceInputModel = await req.ParseBodyAsync<InvoiceInputModel>();

        var validationResult = await _validator.ValidateAsync(invoiceInputModel);

        var invoiceOutputTypeModel = InvoiceOutputTypeMapping.ToInvoiceOutputTypeModel(invoiceInputModel);
        var lineItemOutputTypeModel = InvoiceOutputTypeMapping.ToLineItemOutputTypeModel(invoiceInputModel.LineItem);

        return new InvoiceWithLineItemOutputTypeModel(invoiceOutputTypeModel, lineItemOutputTypeModel);
    }

    /// <summary>
    /// This is a C# function that converts an invoice entity to a JSON file and saves it to a blob storage.
    /// It is triggered by a message in the queue storage that contains the invoice entity ID.
    /// It calls the _invoiceRepository service to get the invoice entity details using the ID.
    /// It calls the DataToViewModelMapping helper class to convert the invoice entity to the invoice view model.
    /// It returns the invoice view model as a JSON file and saves it to the blob storage using the BlobOutput attribute.
    /// </summary>
    /// <param name="message"></param>
    /// <returns></returns>

    [Function(nameof(InvoiceProcessingStep1ToJson))]
    [BlobOutput("invoice-processing-step1-as-json-data/{Id}-output.json", Connection = AzureWebJobsStorageSettingName)]
    public async Task<InvoiceViewModel> InvoiceProcessingStep1ToJson([QueueTrigger("invoice-processing-sq", Connection = AzureWebJobsStorageSettingName)] string message)
    {
        var invoiceEntity = await _invoiceRepository.GetInvoiceDetailAsync(new Guid(message));

        var invoiceViewModel = DataToViewModelMapping.MapEntityToViewModelUsingSwitch(invoiceEntity);

        return invoiceViewModel;
    }

    /* 
     * * Note:
   function that converts an json invoice view model (generated from InvoiceProcessingStep1ToJson) to an HTML file and saves it to a blob storage is in RazorToHtmlConverter.
   It is triggered by the creation or update of a JSON file in the invoice-processing-step1-as-json-data container.
   It reads the JSON file and deserializes it to an invoice view model object.
   It calls the _razorToStringRendererService service to render the InvoiceDetailPreview.cshtml view to a string using the invoice view model as the model.
   It returns the string as an HTML file and saves it to the invoice-processing-step2-as-html-data container.
    */

    /* 
    [Function(nameof(InvoiceProcessingStep2ToHtml))]
    [BlobOutput("invoice-processing-step2-as-html-data/{name}.html", Connection = "AzureWebJobsStorage")]
    public async Task<string> InvoiceProcessingStep2ToHtml([BlobTrigger("invoice-processing-step1-as-json-data/{name}", Connection = "AzureWebJobsStorage")] InvoiceViewModel invoiceViewModel)
    {
        var htmlInvoice = await _razorToStringRendererService.RenderRazorToStringAsync<InvoiceViewModel>("Views/InvoiceDetailPreview.cshtml", model: invoiceViewModel, isPartial: false);

        return htmlInvoice;
    }
    */

    /*
    * Note:
    -- Function that converts an invoice HTML file to a PDF file and saves it to a blob storage is in GeneratePdfFunctions case study and function name is :InvoiceProcessingHtmlToPdf
    -- InvoiceProcessingHtmlToPdf in GeneratePdfFunctions case study that is listening on invoice-processing-step2-as-html-data container and convert the HTML file to a PDF file and saves it to the invoice-processing-step3-as-pdf-data container.
    -- Following function is listing on invoice-processing-step3-as-pdf-data container and send notification to the user.
    */

    /// <summary>
    /// C# function that sends a notification when an invoice PDF file is created or updated in a blob storage.
    /// It is triggered by the creation or update of a PDF file in the invoice-processing-step3-as-pdf-data container.
    /// It reads the PDF file as a stream and gets the file name.
    /// It returns a string value of "send" as a result of the asynchronous task.
    /// </summary>
    /// <param name="pdfStream"></param>
    /// <param name="name"></param>
    /// <returns></returns>

    [Function(nameof(InvoiceProcessingStep4SendNotification))]
    public async Task<string> InvoiceProcessingStep4SendNotification([BlobTrigger("invoice-processing-step3-as-pdf-data/{name}", Connection = AzureWebJobsStorageSettingName)] Stream pdfStream, string name,
                                                                     [BlobInput("invoice-processing-step1-as-json-data")] BlobContainerClient client, CancellationToken cancellationToken)
    {
        _ = client ?? throw new ArgumentNullException(nameof(client));
        _ = pdfStream ?? throw new ArgumentNullException(nameof(pdfStream));
        ArgumentException.ThrowIfNullOrEmpty(name, nameof(name));

        var jsonFileName = name.Replace(".html.pdf", "");
        var invoiceViewModel = await client.DownloadBlobFromStreamAsync<InvoiceViewModel>(jsonFileName, cancellationToken);

        return await Task<string>.FromResult("send");
    }
}



