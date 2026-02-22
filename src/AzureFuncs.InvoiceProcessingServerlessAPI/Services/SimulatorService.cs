using Bogus;
namespace AzureFuncs.InvoiceProcessingServerlessAPI.Services;
public interface ISimulatorService
{
    public List<User> GetUsers(int totaluser);
    public Client GetClients();
    public Invoice GetInvoice();
    public List<LineItem> GetLineItem(int totalLineItem);
}
public class SimulatorService : ISimulatorService
{
    public List<User> GetUsers(int totaluser)
    {
        var users = new Faker<User>()
            .RuleFor(i => i.FirstName, (fake) => fake.Person.FirstName)
            .RuleFor(i => i.LastName, (fake) => fake.Person.LastName)
            .RuleFor(i => i.Email, (fake) => fake.Person.Email)
            .RuleFor(i => i.Phone, (fake) => fake.Person.Phone)
            .RuleFor(i => i.DateCreated, (fake) => System.DateTime.UtcNow)
            .Generate(totaluser);

        foreach (var user in users)
        {
            var client = GetClients();

            user.Client?.Add(client);
        }

        return users;
    }

    public Client GetClients()
    {
        var client = new Faker<Client>()
           .RuleFor(i => i.OrganisationNumber, (fake) => fake.Company.Random.AlphaNumeric(10))
           .RuleFor(i => i.CompanyName, (fake) => fake.Company.CompanyName())
           .RuleFor(i => i.Reference, (fake) => fake.Person.FullName)
           .RuleFor(i => i.PhoneNumber, (fake) => fake.Person.Phone)
           .RuleFor(i => i.BillingEmail, (fake) => fake.Person.Email)
           .RuleFor(i => i.DateCreated, (fake) => System.DateTime.UtcNow)
           .Generate();

        return client;
    }

    public List<LineItem> GetLineItem(int totalLineItem)
    {
        var lineItem = new Faker<LineItem>()
           .RuleFor(i => i.Unit, (fake) => fake.PickRandom(InvoiceUnit.Pieces, InvoiceUnit.Hours))
           .RuleFor(i => i.Quantity, (fake) => fake.Random.Number(1, 10))
           .RuleFor(i => i.Amount, (fake) => fake.Finance.Amount())
           .RuleFor(i => i.Description, (fake) => fake.Lorem.Sentence())
           .RuleFor(i => i.DateCreated, (fake) => System.DateTime.UtcNow)
           .Generate(totalLineItem);

        return lineItem;

    }
    public Invoice GetInvoice()
    {
        var invoice = new Faker<Invoice>()
          .RuleFor(i => i.UserId, (fake) => fake.PickRandom(3, 4, 5, 6, 7, 8))
          .RuleFor(i => i.ClientId, (fake) => fake.PickRandom(3, 4, 5, 6, 7, 8))
          .RuleFor(i => i.CurrencyCode, (fake) => fake.Finance.Currency().Code)
          .RuleFor(i => i.InvoiceExpireTermValue, (fake) => fake.PickRandom(5, 10, 15))
          .RuleFor(i => i.Status, (fake) => fake.PickRandom(InvoiceStatus.Saved))
          .RuleFor(i => i.DateCreated, (fake) => System.DateTime.UtcNow)
          .Generate();

        invoice.LineItem = GetLineItem(totalLineItem: 2);

        return invoice;

    }
}
