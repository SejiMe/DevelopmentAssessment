using api.features.onboarding_event.application;
using api.features.onboarding_event.common;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace api.features.onboarding_event.endpoints;

public class UpdateOnboardingEventEP : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoint)
    {
        var group = endpoint.MapGroup("onboarding-events")
            .WithTags("Onboarding Events");

        group.MapPut("{onboardingEventId:int}", EndpointHandler);
    }

    private Results<Ok<OnboardingEventResponse>, NotFound, BadRequest<string>> EndpointHandler(
        int onboardingEventId,
        [FromBody] OnboardingEventRequest request,
        [FromServices] OnboardingEventHandler handler)
    {
        try
        {
            var onboardingEvent = handler.UpdateOnboardingEventHandler(onboardingEventId, request);

            return onboardingEvent is null
                ? TypedResults.NotFound()
                : TypedResults.Ok(onboardingEvent);
        }
        catch (ArgumentException ex)
        {
            return TypedResults.BadRequest(ex.Message);
        }
    }
}
