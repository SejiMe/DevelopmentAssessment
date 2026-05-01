using api.features.onboarding_event.common;

namespace api.features.onboarding_event.application.validations;

public class OnboardingEventValidator
{
    public void Validate(OnboardingEventRequest request)
    {
        if (string.IsNullOrWhiteSpace(request.EventName))
            throw new ArgumentException("Event name cannot be empty.", nameof(request.EventName));

        if (request.EventDate.Date < DateTime.UtcNow.Date)
            throw new ArgumentException("Event date must not be a past date.", nameof(request.EventDate));
    }

    public void ValidateCanDelete(bool hasOnboardedCustomers)
    {
        if (hasOnboardedCustomers)
            throw new InvalidOperationException("Onboarding event cannot be deleted because customers are referencing it.");
    }
}
