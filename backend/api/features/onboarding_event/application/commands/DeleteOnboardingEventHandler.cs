namespace api.features.onboarding_event.application;

public partial class OnboardingEventHandler
{
    public bool DeleteOnboardingEventHandler(int onboardingEventId)
    {
        var onboardingEvent = _dbContext.OnboardingEvent
            .FirstOrDefault(e => e.PK_OnboardingEvent == onboardingEventId);

        if (onboardingEvent is null)
            return false;

        var hasOnboardedCustomers = _dbContext.OnboardedCustomers
            .Any(o => o.FK_OnboardingEvent == onboardingEventId);

        _validator.ValidateCanDelete(hasOnboardedCustomers);

        _dbContext.OnboardingEvent.Remove(onboardingEvent);
        _dbContext.SaveChanges();

        return true;
    }
}
