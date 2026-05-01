using System;
using api.features.customer_registration.common;

namespace api.features.customer_registration.application;

public partial class CustomerHandler
{
    private readonly ILogger<CustomerHandler> _logger;
    private readonly CustomerDbContext _dbContext;
    
    public CustomerHandler(CustomerDbContext dbContext, ILogger<CustomerHandler> logger)
    {
        _logger = logger;
        _dbContext = dbContext;
    }

    private static CustomerDetailsResponse MapCustomerDetails(Customer customer)
    {
        return new CustomerDetailsResponse(
            customer.FirstName,
            customer.LastName,
            customer.FullNameReversed,
            customer.FullName,
            customer.PK_Customer,
            customer.PhoneNumber ?? string.Empty,
            customer.Email ?? string.Empty
        );
    }
}
