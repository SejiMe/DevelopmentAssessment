using System;
using api.features.customer_registration.common;

namespace api.features.customer_registration.application;

public partial class CustomerHandler
{
    public NewCustomerResponse NewCustomerHandler(NewCustomerRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            Customer newCustomer = new(request.MobileNumber, request.Email)
            {
                FirstName = request.FirstName,
                LastName = request.LastName  
            };

            _dbContext.Add(newCustomer);
            _dbContext.SaveChanges();

            return new NewCustomerResponse(newCustomer.FirstName, newCustomer.LastName, newCustomer.FullNameReversed, newCustomer.Email, newCustomer.PhoneNumber);
        }
        catch (ArgumentException)
        {
            _logger.LogError("ArgumentException occurred while handling NewCustomer command.");
            throw;
        }
        catch (Exception)
        {
            throw;
        }
        
    }
}
