namespace AzureFuncs.InvoiceProcessingServerlessAPI.Database.Repositories;
public interface IUserRepository
{
    Task<User> GetUserById(Guid userId);
    Task<User> UpdateUser(User userToUpdate);
    Task<User> InsertUser(User userToInsert);
}
public class UserRepository(IInvoiceProcessingContextFactory invoiceProcessingContextFactory) : IUserRepository
{
    private readonly IInvoiceProcessingContextFactory _invoiceProcessingContextFactory = invoiceProcessingContextFactory;

    public async Task<User> GetUserById(Guid userId)
    {
        await using var ctx = _invoiceProcessingContextFactory.Get();

        return await ctx.User.FindAsync(userId) ?? default!;
    }


    public async Task<User> UpdateUser(User userToUpdate)
    {
        await using var ctx = _invoiceProcessingContextFactory.Get();
        ctx.User.Update(userToUpdate);
        await ctx.SaveChangesAsync();

        return userToUpdate ?? default!;
    }

    public async Task<User> InsertUser(User userToInsert)
    {
        await using var ctx = _invoiceProcessingContextFactory.Get();
        await ctx.User.AddAsync(userToInsert);
        await ctx.SaveChangesAsync();

        return userToInsert ?? default!;
    }
}

