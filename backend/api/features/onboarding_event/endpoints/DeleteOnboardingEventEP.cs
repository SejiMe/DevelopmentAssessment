using api.features.onboarding_event.application;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace api.features.onboarding_event.endpoints;

public class DeleteOnboardingEventEP : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoint)
    {
        var group = endpoint.MapGroup("onboarding-events")
            .WithTags("Onboarding Events");

        group.MapDelete("{onboardingEventId:int}", EndpointHandler);
    }

    private Results<NoContent, NotFound, BadRequest<string>> EndpointHandler(
        int onboardingEventId,
        [FromServices] OnboardingEventHandler handler)
    {
        try
        {
            var deleted = handler.DeleteOnboardingEventHandler(onboardingEventId);

            return deleted
                ? TypedResults.NoContent()
                : TypedResults.NotFound();
        }
        catch (InvalidOperationException ex)
        {
            return TypedResults.BadRequest(ex.Message);
        }
    }
}
