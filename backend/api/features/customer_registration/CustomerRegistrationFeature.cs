using System;
using api.features.customer_registration.application;


namespace api.features.customer_registration;

public class CustomerRegistrationFeature : IFeature
{
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddScoped<CustomerHandler>();

    }
}
