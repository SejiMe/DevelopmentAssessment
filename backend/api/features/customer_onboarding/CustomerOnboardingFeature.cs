using System;
using api.features.customer_onboarding.application;
using api.features.customer_onboarding.application.services;

namespace api.features.customer_onboarding;

public class CustomerOnboardingFeature : IFeature
{
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddScoped<CustomerOnboardingHandler>();
        services.AddScoped<ISignatureService, SignatureService>();
    }
}
