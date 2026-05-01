using System;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace api.infrastructure.efcore.configurations;

public class OnboardingEventConfiguration : IEntityTypeConfiguration<OnboardingEvent>
{
    public void Configure(EntityTypeBuilder<OnboardingEvent> builder)
    {
        builder.HasKey(oe => oe.PK_OnboardingEvent);
        builder.Property(oe => oe.EventName).IsRequired().HasMaxLength(100);
        builder.Property(oe => oe.Description).HasMaxLength(500);
        
        builder.HasMany(oe => oe.CustomerOnboards)
            .WithOne(co => co.OnboardingEventsNavigation)
            .HasForeignKey(co => co.FK_OnboardingEvent)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(oe => oe.PK_OnboardingEvent).ValueGeneratedOnAdd();
    }
}
