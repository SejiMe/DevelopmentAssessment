using System;
using System.Reflection;

namespace api.common.extensions;

public static class EndpointDiscovery
{
    private static Type _endpointType = typeof(IEndpoint);
    public static void  MapEndpointsFromAssembly(this IEndpointRouteBuilder routeBuilder, IServiceProvider serviceProvider, params Assembly[] assembly)
    {
          foreach (var ass in assembly)
        {
            Type[] types = GetAssemblyTypes(ass);
            foreach (Type type in types)
            {
                MethodInfo method = GetMethodInfo(type);
                var instance = ActivatorUtilities.CreateInstance(serviceProvider, type);
                var parameters = new object[] { routeBuilder };
                method.Invoke(instance, parameters);
            }
        }
    }

    public static RouteGroupBuilder MapApiGroup(this IEndpointRouteBuilder app, string version = "v1")
    {
        return app.MapGroup($"/api/{version}");
    }
    

     private static MethodInfo GetMethodInfo(Type endpointType) 
        => endpointType
            .GetMethod(nameof(IEndpoint.MapEndpoint), BindingFlags.Public | BindingFlags.Instance)
        ?? throw new InvalidOperationException($"The endpoint type does not implement the required MapEndpoints method. {endpointType.Name}");
    
    private static Type[] GetAssemblyTypes(Assembly assembly) 
        => assembly
            .GetTypes()
            .Where(t => _endpointType.IsAssignableFrom(t) && t is { IsAbstract: false, IsInterface: false})
            .ToArray() ?? throw new InvalidOperationException("No endpoint types found in the provided; assembly.");

}

