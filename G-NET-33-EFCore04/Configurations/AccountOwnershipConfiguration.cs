
using G_NET_33_EFCore04.Enums;
using G_NET_33_EFCore04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankEFCore.Configurations;

public class AccountOwnershipConfiguration : IEntityTypeConfiguration<CustomerAccount>
{
    public void Configure(EntityTypeBuilder<CustomerAccount> builder)
    {
        builder.ToTable("AccountOwnerships");

        builder.HasKey(o => o.OwnershipId);

        // Composite unique — one customer per account once
        builder.HasIndex(o => new { o.AccountId, o.CustomerId })
            .IsUnique();

        builder.Property(o => o.OwnershipStartDate)
            .IsRequired();

        builder.Property(o => o.OwnershipType)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(o => o.Status)
            .IsRequired()
            .HasConversion<string>()
            .HasDefaultValue(OwnerShipStatus.Active);

        builder.HasOne(o => o.Account)
            .WithMany(a => a.CustomerAccounts)
            .HasForeignKey(o => o.AccountId)
            .OnDelete(DeleteBehavior.Cascade);

        builder.HasOne(o => o.Customer)
            .WithMany(c => c.CustomerAccounts)
            .HasForeignKey(o => o.CustomerId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
