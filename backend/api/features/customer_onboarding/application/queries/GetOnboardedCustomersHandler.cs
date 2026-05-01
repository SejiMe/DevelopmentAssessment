using api.features.customer_onboarding.common;

namespace api.features.customer_onboarding.application;

public partial class CustomerOnboardingHandler
{
    public List<OnboardedCustomerResponse> GetOnboardedCustomersHandler()
    {
        return _dbContext.OnboardedCustomers
            .AsNoTracking()
            .Include(o => o.CustomersNavigation)
            .Include(o => o.OnboardingEventsNavigation)
            .AsEnumerable()
            .Select(o => MapOnboardedCustomer(o))
            .ToList();
    }
}
