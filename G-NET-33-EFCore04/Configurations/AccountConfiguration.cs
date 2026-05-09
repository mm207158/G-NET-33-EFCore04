
using G_NET_33_EFCore04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankEFCore.Configurations;

public class AccountConfiguration : IEntityTypeConfiguration<Account>
{
    public void Configure(EntityTypeBuilder<Account> builder)
    {
        builder.ToTable("Accounts");

        builder.HasKey(a => a.Id);

        builder.Property(a => a.AccountNumber)
            .IsRequired()
            .HasMaxLength(30);

        builder.HasIndex(a => a.AccountNumber)
            .IsUnique();

        builder.Property(a => a.AccountType)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(a => a.OpeningDate)
            .IsRequired();

        builder.Property(a => a.CurrentBalance)
            .HasColumnType("decimal(15,2)")
            .HasDefaultValue(0m);

       
        builder.HasOne(a => a.Branch)
            .WithMany(b => b.Accounts)
            .HasForeignKey(a => a.BranchId)
            .OnDelete(DeleteBehavior.Restrict);
    }
}
