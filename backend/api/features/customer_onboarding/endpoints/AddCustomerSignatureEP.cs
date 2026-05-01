using api.features.customer_onboarding.application;
using api.features.customer_onboarding.application.services;
using api.features.customer_onboarding.common;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace api.features.customer_onboarding.endpoints;

public class AddCustomerSignatureEP : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoint)
    {
        var group = endpoint.MapGroup("onboarded-customers")
            .WithTags("Onboarding Customers");

        group.MapPost("{onboardedCustomerId:guid}/signature", EndpointHandler)
            .Accepts<IFormFile>("multipart/form-data")
            .DisableAntiforgery();
    }

    private static async Task<Results<Ok<CustomerSignatureResponse>, NotFound, BadRequest<string>>> EndpointHandler(
        Guid onboardedCustomerId,
        [FromForm] IFormFile signatureImage,
        [FromServices] ISignatureService signatureService,
        [FromServices] CustomerOnboardingHandler handler,
        CancellationToken cancellationToken)
    {
        try
        {
            var base64Signature = await signatureService.ConvertImageToBase64Async(
                signatureImage,
                cancellationToken);

            var response = handler.AddCustomerSignatureHandler(onboardedCustomerId, base64Signature);

            return response is null
                ? TypedResults.NotFound()
                : TypedResults.Ok(response);
        }
        catch (ArgumentException ex)
        {
            return TypedResults.BadRequest(ex.Message);
        }
    }
}
