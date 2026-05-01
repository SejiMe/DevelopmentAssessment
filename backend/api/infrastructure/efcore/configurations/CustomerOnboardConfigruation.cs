using System;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace api.infrastructure.efcore.configurations;

public class CustomerOnboardConfigruation : IEntityTypeConfiguration<CustomerOnboard>
{
    public void Configure(EntityTypeBuilder<CustomerOnboard> builder)
    {
        builder.HasKey(co => co.PK_CustomerOnboard);

        builder.Property(co => co.PK_CustomerOnboard).HasValueGenerator<Guid7ValueGenerator>();
        builder.HasOne(co => co.CustomersNavigation)
        .WithMany(c => c.CustomerOnboards)
        .HasForeignKey(co => co.FK_Customer);

        builder.HasOne(co => co.OnboardingEventsNavigation)
        .WithMany(oe => oe.CustomerOnboards)
        .HasForeignKey(co => co.FK_OnboardingEvent);
    }
}
