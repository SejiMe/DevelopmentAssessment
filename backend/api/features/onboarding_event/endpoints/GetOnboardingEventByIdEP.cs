using api.features.onboarding_event.application;
using api.features.onboarding_event.common;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace api.features.onboarding_event.endpoints;

public class GetOnboardingEventByIdEP : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoint)
    {
        var group = endpoint.MapGroup("onboarding-events")
            .WithTags("Onboarding Events");

        group.MapGet("{onboardingEventId:int}", EndpointHandler);
    }

    private Results<Ok<OnboardingEventResponse>, NotFound> EndpointHandler(
        int onboardingEventId,
        [FromServices] OnboardingEventHandler handler)
    {
        var onboardingEvent = handler.GetOnboardingEventHandler(onboardingEventId);

        return onboardingEvent is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(onboardingEvent);
    }
}
