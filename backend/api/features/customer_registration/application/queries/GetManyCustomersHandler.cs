
using api.features.customer_registration.common;

namespace api.features.customer_registration.application;


public partial class CustomerHandler
{
    public List<CustomerDetailsResponse> GetManyCustomersHandler()
    {
        return _dbContext.Customer
            .AsNoTracking()
            .Select(p => new CustomerDetailsResponse
            (
                p.FirstName,
                p.LastName,
                p.FullNameReversed,
                p.FullName,
                p.PK_Customer,
                p.PhoneNumber ?? string.Empty,
                p.Email ?? string.Empty
            ))
            .ToList();
    }
}
