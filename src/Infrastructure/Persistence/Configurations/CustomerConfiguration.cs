using CleanArchitecture.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace CleanArchitecture.Infrastructure.Persistence.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");
        builder.HasKey(c => c.Id);

        builder.Property(c => c.FullName).IsRequired().HasMaxLength(200);

        // Mapped as an owned type (not HasConversion) so LINQ predicates that reach into
        // Email.Value - e.g. `c.Email.Value == x` or `.Contains(term)` - translate to SQL;
        // a scalar HasConversion only translates whole-property comparisons, not member access.
        builder.OwnsOne(c => c.Email, email =>
        {
            email.Property(e => e.Value).HasColumnName("Email").HasMaxLength(256).IsRequired();
            email.HasIndex(e => e.Value).IsUnique();
        });
        builder.Navigation(c => c.Email).IsRequired();

        builder.Property(c => c.Phone).HasMaxLength(30);
        builder.Property(c => c.Address).HasMaxLength(500);

        builder.Property(c => c.CreatedBy).HasMaxLength(100);
        builder.Property(c => c.UpdatedBy).HasMaxLength(100);

        builder.Ignore(c => c.DomainEvents);
    }
}
