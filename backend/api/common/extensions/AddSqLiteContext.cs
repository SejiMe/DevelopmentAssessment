using System;

namespace api.common.extensions;

public static class DependencyInjectionExtensions
{
    public static void AddSqLiteContext(
        this IServiceCollection services,
        IConfiguration configuration
    )
    {
        var connectionString = configuration.GetConnectionString("CustomerDb");

        services.AddDbContext<CustomerDbContext>(options =>
            options
                .UseSqlite(connectionString)
                .UseSeeding(
                    (context, _) =>
                    {
                        List<Customer> defaultCustomers = new()
                        {
                            new("09551232442", null) { FirstName = "Thorny", LastName = "Charper" },
                            new (null, "monkeydeefamily@gmail.com") { FirstName = "Anacon", LastName = "Hanroose" }
                        };

                        OnboardingEvent NewEvent = new()
                        {
                            EventName = "Grand Line Recruitment",
                            EventDate = new DateTime(1522, 2, 4)
                        };


                        context.Set<Customer>().AddRange(defaultCustomers);
                        context.Set<OnboardingEvent>().Add(NewEvent);
                        context.SaveChanges();

                    }
                )
        );
    }
}
