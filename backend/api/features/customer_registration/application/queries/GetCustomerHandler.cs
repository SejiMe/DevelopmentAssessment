using System;
using api.features.customer_registration.common;

namespace api.features.customer_registration.application;

public partial class CustomerHandler
{
    public CustomerDetailsResponse? GetCustomerByIdHandle(Guid customerId)
    {
        var customer = _dbContext.Customer
            .AsNoTracking()
            .FirstOrDefault(c => c.PK_Customer == customerId);

        return customer is null ? null : MapCustomerDetails(customer);
    }
}
