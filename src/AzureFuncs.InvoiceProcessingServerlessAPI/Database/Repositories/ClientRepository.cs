namespace AzureFuncs.InvoiceProcessingServerlessAPI.Database.Repositories;
public interface IClientRepository
{
    Task<List<Client>> GetClients(int userId);
    Task<PagedResult<Client>> GetPageListAsync(int userId, int pageNumber, int pageSize);
    Task<Client> GetClientById(long clientId, int userId);
    Task<Client> InsertClient(Client clientToInsert);
    Task<Client> UpdateClient(Client clientToUpdate);
    Task<long> DeleteClient(long clientId);
}
public class ClientRepository(IInvoiceProcessingContextFactory invoiceProcessingContextFactory) : IClientRepository
{
    private readonly IInvoiceProcessingContextFactory _invoiceProcessingContextFactory = invoiceProcessingContextFactory;

    public async Task<long> DeleteClient(long clientId)
    {
        await using var ctx = _invoiceProcessingContextFactory.Get();
        var client = await ctx.Client.FindAsync(clientId);
        if (client != null)
        {
            ctx.Client.Remove(client);
            await ctx.SaveChangesAsync();
        }

        return clientId;
    }

    public async Task<Client> GetClientById(long clientId, int userId)
    {
        await using var ctx = _invoiceProcessingContextFactory.Get();

        return await ctx.Client.Where(u => u.UserId == userId && u.ClientId == clientId).FirstOrDefaultAsync() ?? default!;
    }

    public async Task<List<Client>> GetClients(int userId)
    {
        await using var ctx = _invoiceProcessingContextFactory.ReadOnly();
        return await ctx.Client.Where(c => c.UserId == userId)
                               .OrderByDescending(c => c.ClientId)
                               .ToListAsync();
    }

    public async Task<PagedResult<Client>> GetPageListAsync(int userId, int pageNumber, int pageSize)
    {
        await using var ctx = _invoiceProcessingContextFactory.ReadOnly();
        var query = from client in ctx.Client
                    where client.UserId == userId
                    orderby client.ClientId descending
                    select client;

        var totalRecords = await query.CountAsync();
        var skip = (pageNumber - 1) * pageSize;
        var results = await query.Skip(skip).Take(pageSize).ToListAsync();

        return new PagedResult<Client>(results, pageNumber, pageSize, totalRecords) ?? default!;
    }
    public async Task<Client> InsertClient(Client clientToInsert)
    {
        await using var ctx = _invoiceProcessingContextFactory.Get();
        await ctx.Client.AddAsync(clientToInsert);
        await ctx.SaveChangesAsync();

        return clientToInsert ?? default!;
    }

    public async Task<Client> UpdateClient(Client clientToUpdate)
    {
        await using var ctx = _invoiceProcessingContextFactory.Get();
        ctx.Client.Update(clientToUpdate);
        await ctx.SaveChangesAsync();

        return clientToUpdate ?? default!;
    }
}

