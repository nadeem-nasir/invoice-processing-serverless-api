namespace AzureFuncs.InvoiceProcessingServerlessAPI.Mapper
{
    public class ViewModelToDataMapping
    {
        public static Database.Entities.Client MapClientViewModelToEntity(ClientInputModel clientInputModel)
        {
            if (clientInputModel is null) return null!;

            return new Database.Entities.Client {
                UserId = clientInputModel.UserId,
                OrganisationNumber = clientInputModel.OrganisationNumber,
                CompanyName = clientInputModel.CompanyName,
                Reference = clientInputModel.Reference,
                PhoneNumber = clientInputModel.PhoneNumber,
                BillingEmail = clientInputModel.BillingEmail,
            };
        }
    }
}
