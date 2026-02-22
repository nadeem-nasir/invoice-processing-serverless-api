namespace AzureFuncs.InvoiceProcessingServerlessAPI.Database.Constants;
public enum InvoiceStatus
{
    Saved = 1,
    Send = 3,
    Customer = 4,
    Paid = 5,
}

public enum InvoiceUnit
{
    Hours,
    Pieces
}