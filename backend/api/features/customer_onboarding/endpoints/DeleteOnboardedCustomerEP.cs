using api.features.customer_onboarding.application;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace api.features.customer_onboarding.endpoints;

public class DeleteOnboardedCustomerEP : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoint)
    {
        var group = endpoint.MapGroup("onboarded-customers")
            .WithTags("Onboarding Customers");

        group.MapDelete("{onboardedCustomerId:guid}", EndpointHandler);
    }

    private Results<NoContent, NotFound> EndpointHandler(
        Guid onboardedCustomerId,
        [FromServices] CustomerOnboardingHandler handler)
    {
        var deleted = handler.DeleteOnboardedCustomerHandler(onboardedCustomerId);

        return deleted
            ? TypedResults.NoContent()
            : TypedResults.NotFound();
    }
}
