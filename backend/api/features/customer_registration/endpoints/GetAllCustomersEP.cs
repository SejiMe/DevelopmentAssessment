using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using api.features.customer_registration.application;
using api.features.customer_registration.common;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace api.features.customer_registration.endpoints
{
    public class GetAllCustomersEP : IEndpoint
    {
        public void MapEndpoint(IEndpointRouteBuilder endpoint)
        {
            var group = endpoint.MapGroup("customers")
            .WithTags("Customer Registration")
            .WithDescription("Fetch all Customers");

            group.MapGet("", EndpointHandler);
        }

        private ValueTask<Results<Ok<List<CustomerDetailsResponse>>, BadRequest>> EndpointHandler([FromServices] CustomerHandler handler)
        {
           var customers = handler.GetManyCustomersHandler();

            return ValueTask.FromResult<Results<Ok<List<CustomerDetailsResponse>>, BadRequest>>(
                TypedResults.Ok(customers)
            );
        }
    }
}