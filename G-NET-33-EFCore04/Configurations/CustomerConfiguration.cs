
using G_NET_33_EFCore04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankEFCore.Configurations;

public class CustomerConfiguration : IEntityTypeConfiguration<Customer>
{
    public void Configure(EntityTypeBuilder<Customer> builder)
    {
        builder.ToTable("Customers");

        builder.HasKey(c => c.Id);

        builder.Property(c => c.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(c => c.NationalId)
            .HasMaxLength(30);

        builder.HasIndex(c => c.NationalId)
            .IsUnique()
            .HasFilter("[NationalId] IS NOT NULL");

        builder.Property(c => c.Email)
            .HasMaxLength(150);

        builder.HasIndex(c => c.Email)
            .IsUnique()
            .HasFilter("[Email] IS NOT NULL");

        builder.Property(c => c.PhoneNumber)
            .HasMaxLength(20);

        builder.Property(c => c.CustomerType)
            .IsRequired()
            .HasConversion<string>();
    }
}
