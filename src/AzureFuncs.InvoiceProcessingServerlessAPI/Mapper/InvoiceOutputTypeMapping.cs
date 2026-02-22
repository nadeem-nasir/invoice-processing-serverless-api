namespace AzureFuncs.InvoiceProcessingServerlessAPI;
public static class InvoiceOutputTypeMapping
{
    public static InvoiceOutputTypeModel ToInvoiceOutputTypeModel(InvoiceInputModel invoiceInputModel)
    {
        return new InvoiceOutputTypeModel {
            InvoiceId = invoiceInputModel.InvoiceId,
            UserId = invoiceInputModel.UserId,
            ClientId = invoiceInputModel.ClientId,
            CurrencyCode = invoiceInputModel.CurrencyCode,
            InvoiceExpireTermValue = invoiceInputModel.InvoiceExpireTermValue
        };
    }

    public static List<LineItemInputModelOutputTypeModel> ToLineItemOutputTypeModel(List<LineItemInputModel> lineItemInputModel)
    {
        return lineItemInputModel.Select(ToLineItemOutputTypeModel).ToList();
    }
    public static LineItemInputModelOutputTypeModel ToLineItemOutputTypeModel(LineItemInputModel lineItemInputModel)
    {
        return new LineItemInputModelOutputTypeModel {
            InvoiceId = lineItemInputModel.InvoiceId,
            LineItemId = lineItemInputModel.LineItemId,
            Unit = lineItemInputModel.Unit,
            Amount = lineItemInputModel.Amount,
            Description = lineItemInputModel.Description,
            Quantity = lineItemInputModel.Quantity,
        };
    }
}
