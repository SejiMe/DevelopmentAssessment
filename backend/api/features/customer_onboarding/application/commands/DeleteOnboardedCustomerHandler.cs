namespace api.features.customer_onboarding.application;

public partial class CustomerOnboardingHandler
{
    public bool DeleteOnboardedCustomerHandler(Guid onboardedCustomerId)
    {
        var onboardedCustomer = _dbContext.OnboardedCustomers
            .FirstOrDefault(o => o.PK_CustomerOnboard == onboardedCustomerId);

        if (onboardedCustomer is null)
            return false;

        _dbContext.OnboardedCustomers.Remove(onboardedCustomer);
        _dbContext.SaveChanges();

        return true;
    }
}
