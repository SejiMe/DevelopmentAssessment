using api.features.onboarding_event.common;

namespace api.features.onboarding_event.application;

public partial class OnboardingEventHandler
{
    public OnboardingEventResponse? UpdateOnboardingEventHandler(
        int onboardingEventId,
        OnboardingEventRequest request)
    {
        _validator.Validate(request);

        var onboardingEvent = _dbContext.OnboardingEvent
            .FirstOrDefault(e => e.PK_OnboardingEvent == onboardingEventId);

        if (onboardingEvent is null)
            return null;

        onboardingEvent.EventName = request.EventName;
        onboardingEvent.Description = request.Description;
        onboardingEvent.EventDate = request.EventDate;

        _dbContext.SaveChanges();

        return MapOnboardingEvent(onboardingEvent);
    }
}
