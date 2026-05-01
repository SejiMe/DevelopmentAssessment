using api.features.customer_registration.application;
using api.features.customer_registration.common;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace api.features.customer_registration.endpoints;

public class CreateCustomerEP : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoint)
    {
        var group = endpoint.MapGroup("customers")
            .WithTags("Customer Registration");

        group.MapPost("", EndpointHandler);
    }

    private Results<Created<NewCustomerResponse>, BadRequest<string>> EndpointHandler(
        [FromBody] NewCustomerRequest request,
        [FromServices] CustomerHandler handler)
    {
        try
        {
            var response = handler.NewCustomerHandler(request);
            return TypedResults.Created("/customers", response);
        }
        catch (ArgumentException ex)
        {
            return TypedResults.BadRequest(ex.Message);
        }
    }
}
