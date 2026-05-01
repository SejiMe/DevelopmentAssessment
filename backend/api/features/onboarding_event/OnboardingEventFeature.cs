using api.features.onboarding_event.application;
using api.features.onboarding_event.application.validations;

namespace api.features.onboarding_event;

public class OnboardingEventFeature : IFeature
{
    public void ConfigureServices(IServiceCollection services)
    {
        services.AddScoped<OnboardingEventHandler>();
        services.AddScoped<OnboardingEventValidator>();
    }
}
