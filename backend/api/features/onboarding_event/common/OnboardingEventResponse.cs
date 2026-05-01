namespace api.features.onboarding_event.common;

public record OnboardingEventResponse(
    int OnboardingEventId,
    string EventName,
    string? Description,
    DateTime EventDate,
    DateTime CreatedAt
);
