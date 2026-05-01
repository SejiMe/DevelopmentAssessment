using System;
using Microsoft.EntityFrameworkCore;

namespace api.infrastructure;

public class CustomerDbContext : DbContext
{
    public DbSet<Customer> Customer {get; set;}
    public DbSet<CustomerOnboard> OnboardedCustomers {get;set;}
    public DbSet<OnboardingEvent> OnboardingEvent {get; set;}
    public CustomerDbContext(DbContextOptions<CustomerDbContext> options)
        : base(options)
    {
        
    }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ApplyConfigurationsFromAssembly(typeof(Program).Assembly);
        
        base.OnModelCreating(modelBuilder);
    }
}
