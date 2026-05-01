using api.features.onboarding_event.common;

namespace api.features.onboarding_event.application;

public partial class OnboardingEventHandler
{
    public OnboardingEventResponse? GetOnboardingEventHandler(int onboardingEventId)
    {
        var onboardingEvent = _dbContext.OnboardingEvent
            .AsNoTracking()
            .FirstOrDefault(e => e.PK_OnboardingEvent == onboardingEventId);

        return onboardingEvent is null ? null : MapOnboardingEvent(onboardingEvent);
    }
}
