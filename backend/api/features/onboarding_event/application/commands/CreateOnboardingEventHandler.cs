using api.features.onboarding_event.common;

namespace api.features.onboarding_event.application;

public partial class OnboardingEventHandler
{
    public OnboardingEventResponse CreateOnboardingEventHandler(OnboardingEventRequest request)
    {
        _validator.Validate(request);

        var onboardingEvent = new OnboardingEvent
        {
            EventName = request.EventName,
            Description = request.Description,
            EventDate = request.EventDate
        };

        _dbContext.OnboardingEvent.Add(onboardingEvent);
        _dbContext.SaveChanges();

        return MapOnboardingEvent(onboardingEvent);
    }
}
