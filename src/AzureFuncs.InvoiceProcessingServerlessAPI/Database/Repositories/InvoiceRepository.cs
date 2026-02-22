namespace AzureFuncs.InvoiceProcessingServerlessAPI.Database.Repositories;
public interface IInvoiceRepository
{
    Task<Invoice> InsertInvoice(Invoice invoiceToInsert);
    Task<Invoice> UpdateInvoice(Invoice invoiceToUpdate, List<LineItem>? invoiceLineItemToDelete);
    Task<Invoice> GetInvoiceById(Guid invoiceId, int userId);
    Task<Invoice> GetInvoiceDetailAsync(Guid invoiceId);
    Task<PagedResult<Invoice>> GetInvoicePageListAsync(int userId, int pageNumber, int pageSize);
    Task<PagedResult<Invoice>> GetInvoicePageListAsync(int userId, int pageNumber, int pageSize, string userStatus = "");

}
public class InvoiceRepository(IInvoiceProcessingContextFactory invoiceProcessingContextFactory) : IInvoiceRepository
{
    private readonly IInvoiceProcessingContextFactory _invoiceProcessingContextFactory = invoiceProcessingContextFactory;

    public async Task<PagedResult<Invoice>> GetInvoicePageListAsync(int userId, int pageNumber, int pageSize, string userStatus = "")
    {
        await using var ctx = _invoiceProcessingContextFactory.ReadOnly();
        var query = from invoice in ctx.Invoice
                                      .Include(i => i.LineItem)
                                      .Include(c => c.Client)
                    where invoice.UserId == userId
                    orderby invoice.InvoiceId descending
                    select invoice;

        var totalRecords = await query.CountAsync();
        var skip = (pageNumber - 1) * pageSize;
        var results = await query.Skip(skip).Take(pageSize).ToListAsync();

        return new PagedResult<Invoice>(results, pageNumber, pageSize, totalRecords) ?? default!;
    }

    public async Task<PagedResult<Invoice>> GetInvoicePageListAsync(int userId, int pageNumber, int pageSize)
    {
        await using var ctx = _invoiceProcessingContextFactory.ReadOnly();
        var query = from invoice in ctx.Invoice
                    where invoice.UserId == userId
                    orderby invoice.InvoiceId descending
                    select invoice;

        var totalRecords = await query.CountAsync();
        var skip = (pageNumber - 1) * pageSize;
        var results = await query.Skip(skip).Take(pageSize).ToListAsync();

        return new PagedResult<Invoice>(results, pageNumber, pageSize, totalRecords) ?? default!;
    }

    public async Task<Invoice> InsertInvoice(Invoice invoiceToInsert)
    {
        await using var ctx = _invoiceProcessingContextFactory.Get();
        await ctx.Invoice.AddAsync(invoiceToInsert);
        await ctx.SaveChangesAsync();

        return invoiceToInsert ?? default!;
    }

    public async Task<Invoice> UpdateInvoice(Invoice invoiceToUpdate, List<LineItem>? invoiceLineItemToDelete)
    {
        await using var ctx = _invoiceProcessingContextFactory.Get();

        invoiceLineItemToDelete?.ForEach(invoiceLineItem => {
            ctx.Entry(invoiceLineItem).State = EntityState.Deleted;
        });

        ctx.Invoice.Update(invoiceToUpdate);
        await ctx.SaveChangesAsync();

        return invoiceToUpdate;
    }

    public async Task<Invoice> GetInvoiceById(Guid invoiceId, int userId)
    {
        await using var ctx = _invoiceProcessingContextFactory.ReadOnly();
        var query = from invoice in ctx.Invoice
                                      .Include(i => i.LineItem)

                    where invoice.UserId == userId &&
                          invoice.InvoiceId == invoiceId &&
                          invoice.Status == InvoiceStatus.Saved
                    select invoice;

        return query.FirstOrDefault() ?? default!;

    }

    public async Task<Invoice> GetInvoiceDetailAsync(Guid invoiceId)
    {
        await using var ctx = _invoiceProcessingContextFactory.ReadOnly();
        var query = from invoice in ctx.Invoice
                                      .Include(i => i.LineItem)
                                      .Include(c => c.Client)
                                      .Include(u => u.User)
                    where invoice.InvoiceId == invoiceId
                    select invoice;

        return query.FirstOrDefault() ?? default!;

    }

}

