using api.features.customer_onboarding.common;

namespace api.features.customer_onboarding.application;

public partial class CustomerOnboardingHandler
{
    public CustomerSignatureResponse? AddCustomerSignatureHandler(
        Guid onboardedCustomerId,
        string base64Signature)
    {
        var onboardedCustomer = _dbContext.OnboardedCustomers
            .FirstOrDefault(o => o.PK_CustomerOnboard == onboardedCustomerId);

        if (onboardedCustomer is null)
            return null;

        onboardedCustomer.AddCustomerSignature(base64Signature);
        onboardedCustomer.OnboardingStatus = 'C';

        _dbContext.SaveChanges();

        return new CustomerSignatureResponse(
            onboardedCustomer.PK_CustomerOnboard,
            onboardedCustomer.CustomerSignature,
            onboardedCustomer.CustomerHasSigned
        );
    }
}
