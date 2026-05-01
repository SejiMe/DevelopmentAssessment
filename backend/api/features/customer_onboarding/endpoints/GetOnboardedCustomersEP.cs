using api.features.customer_onboarding.application;
using api.features.customer_onboarding.common;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace api.features.customer_onboarding.endpoints;

public class GetOnboardedCustomersEP : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoint)
    {
        var group = endpoint.MapGroup("onboarded-customers")
            .WithTags("Onboarding Customers")
            .WithDescription("Fetch all onboarded customers");

        group.MapGet("", EndpointHandler);
    }

    private Ok<List<OnboardedCustomerResponse>> EndpointHandler(
        [FromServices] CustomerOnboardingHandler handler)
    {
        var onboardedCustomers = handler.GetOnboardedCustomersHandler();

        return TypedResults.Ok(onboardedCustomers);
    }
}
