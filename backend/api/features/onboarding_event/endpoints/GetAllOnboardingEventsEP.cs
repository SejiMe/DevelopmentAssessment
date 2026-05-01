using api.features.onboarding_event.application;
using api.features.onboarding_event.common;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace api.features.onboarding_event.endpoints;

public class GetAllOnboardingEventsEP : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoint)
    {
        var group = endpoint.MapGroup("onboarding-events")
            .WithTags("Onboarding Events")
            .WithDescription("Fetch all onboarding events");

        group.MapGet("", EndpointHandler);
    }

    private Ok<List<OnboardingEventResponse>> EndpointHandler(
        [FromServices] OnboardingEventHandler handler)
    {
        var onboardingEvents = handler.GetManyOnboardingEventsHandler();

        return TypedResults.Ok(onboardingEvents);
    }
}
