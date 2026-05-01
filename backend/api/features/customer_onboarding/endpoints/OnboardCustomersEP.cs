using api.features.customer_onboarding.application;
using api.features.customer_onboarding.common;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace api.features.customer_onboarding.endpoints;

public class OnboardCustomersEP : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoint)
    {
        var group = endpoint.MapGroup("onboarded-customers")
            .WithTags("Onboarding Customers");

        group.MapPost("", EndpointHandler);
    }

    private Results<Created<OnboardedCustomerResponse>, NotFound, BadRequest<string>> EndpointHandler(
        [FromBody] OnboardCustomerRequest request,
        [FromServices] CustomerOnboardingHandler handler)
    {
        try
        {
            var response = handler.OnboardCustomerHandler(request);

            return response is null
                ? TypedResults.NotFound()
                : TypedResults.Created("/onboarded-customers", response);
        }
        catch (ArgumentException ex)
        {
            return TypedResults.BadRequest(ex.Message);
        }
    }
}
