using System;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace api.infrastructure.efcore.configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.HasKey(c => c.PK_Customer);
        builder.Property(c => c.FirstName).IsRequired();
        builder.Property(c => c.LastName).IsRequired();
        builder.Property(c => c.Email).HasMaxLength(255);
        builder.Property(c => c.PhoneNumber).HasMaxLength(15);
        builder.HasMany(c => c.CustomerOnboards)
            .WithOne(co => co.CustomersNavigation)
            .HasForeignKey(co => co.FK_Customer)
            .OnDelete(DeleteBehavior.Cascade);

        builder.Property(c => c.PK_Customer).HasValueGenerator<Guid7ValueGenerator>();
    }
}
