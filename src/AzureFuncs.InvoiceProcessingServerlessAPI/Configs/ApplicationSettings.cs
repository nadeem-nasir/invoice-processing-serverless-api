namespace AzureFuncs.InvoiceProcessingServerlessAPI.Configs;

public class ApplicationSettings
{
    public ConnectionStringsSettings ConnectionStrings { get; set; } = new();
}

public class ConnectionStringsSettings
{
    public string SqlConnectionString { get; set; } = string.Empty;
    public string TestConnectionString { get; set; } = string.Empty;
}