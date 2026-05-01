using api.features.customer_onboarding.common;

namespace api.features.customer_onboarding.application;

public partial class CustomerOnboardingHandler
{
    public OnboardedCustomerResponse? OnboardCustomerHandler(OnboardCustomerRequest request)
    {
        var customerExists = _dbContext.Customer.Any(c => c.PK_Customer == request.CustomerId);
        var eventExists = _dbContext.OnboardingEvent.Any(e => e.PK_OnboardingEvent == request.OnboardingEventId);

        if (!customerExists || !eventExists)
            return null;

        var onboardedCustomer = new CustomerOnboard
        {
            FK_Customer = request.CustomerId,
            FK_OnboardingEvent = request.OnboardingEventId,
            OnboardingStatus = string.IsNullOrWhiteSpace(request.CustomerSignature) ? 'P' : 'C',
            CreatedDate = DateTime.UtcNow
        };

        if (!string.IsNullOrWhiteSpace(request.CustomerSignature))
            onboardedCustomer.AddCustomerSignature(request.CustomerSignature);

        _dbContext.OnboardedCustomers.Add(onboardedCustomer);
        _dbContext.SaveChanges();

        var savedOnboarding = _dbContext.OnboardedCustomers
            .AsNoTracking()
            .Include(o => o.CustomersNavigation)
            .Include(o => o.OnboardingEventsNavigation)
            .First(o => o.PK_CustomerOnboard == onboardedCustomer.PK_CustomerOnboard);

        return MapOnboardedCustomer(savedOnboarding);
    }
}
