using api.features.customer_registration.common;

namespace api.features.customer_registration.application;

public partial class CustomerHandler
{
    public CustomerDetailsResponse? EditCustomerHandler(Guid customerId, EditCustomerRequest request)
    {
        var customer = _dbContext.Customer.FirstOrDefault(c => c.PK_Customer == customerId);
        if (customer is null)
            return null;

        customer.ChangeName(
            request.FirstName ?? customer.FirstName,
            request.LastName ?? customer.LastName
        );

        if (request.Email is not null || request.MobileNumber is not null)
        {
            customer.ChangeContactDetails(
                request.MobileNumber ?? customer.PhoneNumber,
                request.Email ?? customer.Email
            );
        }

        _dbContext.SaveChanges();

        return MapCustomerDetails(customer);
    }
}
