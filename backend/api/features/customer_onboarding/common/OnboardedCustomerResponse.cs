namespace api.features.customer_onboarding.common;

public record OnboardedCustomerResponse(
    Guid OnboardedCustomerId,
    Guid CustomerId,
    int OnboardingEventId,
    string CustomerFullName,
    string EventName,
    string Status,
    bool CustomerHasSigned,
    DateTime CreatedDate
);
