using api.features.customer_registration.application;
using api.features.customer_registration.common;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace api.features.customer_registration.endpoints;

public class GetCustomerByIdEP : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder endpoint)
    {
        var group = endpoint.MapGroup("customers")
            .WithTags("Customer Registration");

        group.MapGet("{customerId:guid}", EndpointHandler);
    }

    private Results<Ok<CustomerDetailsResponse>, NotFound> EndpointHandler(
        Guid customerId,
        [FromServices] CustomerHandler handler)
    {
        var customer = handler.GetCustomerByIdHandle(customerId);

        return customer is null
            ? TypedResults.NotFound()
            : TypedResults.Ok(customer);
    }
}
