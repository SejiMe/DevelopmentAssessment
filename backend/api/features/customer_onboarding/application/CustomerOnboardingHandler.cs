using api.features.customer_onboarding.common;

namespace api.features.customer_onboarding.application;

public partial class CustomerOnboardingHandler
{
    private readonly CustomerDbContext _dbContext;

    public CustomerOnboardingHandler(CustomerDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    private static OnboardedCustomerResponse MapOnboardedCustomer(CustomerOnboard onboardedCustomer)
    {
        return new OnboardedCustomerResponse(
            onboardedCustomer.PK_CustomerOnboard,
            onboardedCustomer.FK_Customer,
            onboardedCustomer.FK_OnboardingEvent,
            onboardedCustomer.CustomersNavigation.FullName,
            onboardedCustomer.OnboardingEventsNavigation.EventName,
            onboardedCustomer.OnboardingStatusDescription,
            onboardedCustomer.CustomerHasSigned,
            onboardedCustomer.CreatedDate
        );
    }
}
