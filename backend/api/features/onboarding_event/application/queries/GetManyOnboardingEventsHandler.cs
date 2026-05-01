using api.features.onboarding_event.common;

namespace api.features.onboarding_event.application;

public partial class OnboardingEventHandler
{
    public List<OnboardingEventResponse> GetManyOnboardingEventsHandler()
    {
        return _dbContext.OnboardingEvent
            .AsNoTracking()
            .OrderBy(e => e.EventDate)
            .Select(e => new OnboardingEventResponse(
                e.PK_OnboardingEvent,
                e.EventName,
                e.Description,
                e.EventDate,
                e.CreatedAt
            ))
            .ToList();
    }
}
