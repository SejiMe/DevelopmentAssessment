namespace api.features.onboarding_event.common;

public record OnboardingEventRequest(
    string EventName,
    string? Description,
    DateTime EventDate
);
