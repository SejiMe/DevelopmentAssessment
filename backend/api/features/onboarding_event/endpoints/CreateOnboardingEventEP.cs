using api.features.onboarding_event.application;
using api.features.onboarding_event.common;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace api.features.onboarding_event.endpoints;

public class CreateOnboardingEventEP : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoint)
    {
        var group = endpoint.MapGroup("onboarding-events")
            .WithTags("Onboarding Events");

        group.MapPost("", EndpointHandler);
    }

    private Results<Created<OnboardingEventResponse>, BadRequest<string>> EndpointHandler(
        [FromBody] OnboardingEventRequest request,
        [FromServices] OnboardingEventHandler handler)
    {
        try
        {
            var response = handler.CreateOnboardingEventHandler(request);

            return TypedResults.Created($"/onboarding-events/{response.OnboardingEventId}", response);
        }
        catch (ArgumentException ex)
        {
            return TypedResults.BadRequest(ex.Message);
        }
    }
}
