using api.features.onboarding_event.application.validations;
using api.features.onboarding_event.common;

namespace api.features.onboarding_event.application;

public partial class OnboardingEventHandler
{
    private readonly CustomerDbContext _dbContext;
    private readonly OnboardingEventValidator _validator;

    public OnboardingEventHandler(
        CustomerDbContext dbContext,
        OnboardingEventValidator validator)
    {
        _dbContext = dbContext;
        _validator = validator;
    }

    private static OnboardingEventResponse MapOnboardingEvent(OnboardingEvent onboardingEvent)
    {
        return new OnboardingEventResponse(
            onboardingEvent.PK_OnboardingEvent,
            onboardingEvent.EventName,
            onboardingEvent.Description,
            onboardingEvent.EventDate,
            onboardingEvent.CreatedAt
        );
    }
}
