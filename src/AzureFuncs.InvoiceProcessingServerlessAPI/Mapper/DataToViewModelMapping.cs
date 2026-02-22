using AzureFuncs.InvoiceProcessingServerlessAPI.Models.Invoice;
namespace AzureFuncs.InvoiceProcessingServerlessAPI;
public class DataToViewModelMapping
{
    public static InvoiceViewModel MapEntityToViewModel(Database.Entities.Invoice invoice)
    {
        if (invoice is null) return null!;

        var invoiceViewModel = MapInvoice(invoice);
        invoiceViewModel.Client = MapClient(invoice.Client);
        invoiceViewModel.User = MapUser(invoice.User);
        invoiceViewModel.LineItem = MapLineItems(invoice.LineItem ?? default!);
        return invoiceViewModel;

    }

    public static InvoiceViewModel MapEntityToViewModelUsingSwitch(Database.Entities.Invoice invoice)
    {
        if (invoice is null) return null!;

        var invoiceViewModel = MapEntityToViewModel<Database.Entities.Invoice, Models.Invoice.InvoiceViewModel>(invoice);
        invoiceViewModel.Client = MapEntityToViewModel<Database.Entities.Client, Models.Invoice.ClientViewModel>(invoice.Client ?? default!);
        invoiceViewModel.User = MapEntityToViewModel<Database.Entities.User, Models.Invoice.UserViewModel>(invoice.User ?? default!);
        invoiceViewModel.LineItem = invoice.LineItem?.Select(MapEntityToViewModel<Database.Entities.LineItem, Models.Invoice.LineItemViewModel>).ToList();

        return invoiceViewModel;

    }

    private static TViewModel MapEntityToViewModel<TEntity, TViewModel>(TEntity input)
          where TEntity : class
          where TViewModel : class
    {
        var viewModel = input switch {
            Database.Entities.User user => MapUser(user) as TViewModel,
            Database.Entities.Client client => MapClient(client) as TViewModel,
            Database.Entities.LineItem lineItems => MapLineItem(lineItems) as TViewModel,
            Database.Entities.Invoice invoice => MapInvoice(invoice) as TViewModel,
            _ => throw new NotImplementedException()

        } ?? throw new ArgumentNullException(nameof(input));

        return viewModel;
    }

    private static Models.Invoice.UserViewModel MapUser(Database.Entities.User? user)
    {
        if (user is null) return null!;

        return new Models.Invoice.UserViewModel {
            UserId = user.UserId,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Email = user.Email,
            Phone = user.Phone,
            DateCreated = user.DateCreated,
        };
    }

    private static Models.Invoice.ClientViewModel MapClient(Database.Entities.Client? client)
    {
        if (client is null) return null!;

        return new Models.Invoice.ClientViewModel {
            ClientId = client.ClientId,
            UserId = client.UserId,
            OrganisationNumber = client.OrganisationNumber,
            CompanyName = client.CompanyName,
            Reference = client.Reference,
            PhoneNumber = client.PhoneNumber,
            BillingEmail = client.BillingEmail,
            DateCreated = client.DateCreated,
        };
    }

    private static List<Models.Invoice.LineItemViewModel> MapLineItems(List<Database.Entities.LineItem> lineItem) =>

        lineItem?.Select(item => MapLineItem(item)).ToList() ?? [];


    private static Models.Invoice.LineItemViewModel MapLineItem(Database.Entities.LineItem? lineItem)
    {
        if (lineItem is null) return null!;

        return new Models.Invoice.LineItemViewModel {
            LineItemId = lineItem.LineItemId,
            InvoiceId = lineItem.InvoiceId,
            Unit = lineItem.Unit,
            Quantity = lineItem.Quantity,
            Amount = lineItem.Amount,
            Description = lineItem.Description,
            DateCreated = lineItem.DateCreated
        };
    }
    private static Models.Invoice.InvoiceViewModel MapInvoice(Database.Entities.Invoice? invoice)
    {
        if (invoice is null) return null!;

        return new Models.Invoice.InvoiceViewModel {
            InvoiceId = invoice.InvoiceId,
            UserId = invoice.UserId,
            ClientId = invoice.ClientId,
            CurrencyCode = invoice.CurrencyCode,
            SendTimeStamp = invoice.SendTimeStamp,
            InvoiceExpireTermValue = invoice.InvoiceExpireTermValue,
            Status = invoice.Status,
            DateCreated = invoice.DateCreated,
        };
    }
}

