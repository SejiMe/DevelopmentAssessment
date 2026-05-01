namespace api.features.customer_onboarding.common;

public record OnboardCustomerRequest(
    Guid CustomerId,
    int OnboardingEventId,
    string? CustomerSignature
);
