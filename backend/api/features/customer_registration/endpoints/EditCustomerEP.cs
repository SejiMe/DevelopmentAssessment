using api.features.customer_registration.application;
using api.features.customer_registration.common;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace api.features.customer_registration.endpoints;

public class EditCustomerEP : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoint)
    {
        var group = endpoint.MapGroup("customers")
            .WithTags("Customer Registration");

        group.MapPut("{customerId:guid}", EndpointHandler);
    }

    private Results<Ok<CustomerDetailsResponse>, NotFound, BadRequest<string>> EndpointHandler(
        Guid customerId,
        [FromBody] EditCustomerRequest request,
        [FromServices] CustomerHandler handler)
    {
        try
        {
            var customer = handler.EditCustomerHandler(customerId, request);

            return customer is null
                ? TypedResults.NotFound()
                : TypedResults.Ok(customer);
        }
        catch (ArgumentException ex)
        {
            return TypedResults.BadRequest(ex.Message);
        }
    }
}
