namespace api.features.customer_onboarding.common;

public record CustomerSignatureResponse(
    Guid OnboardedCustomerId,
    string CustomerSignature,
    bool CustomerHasSigned
);
