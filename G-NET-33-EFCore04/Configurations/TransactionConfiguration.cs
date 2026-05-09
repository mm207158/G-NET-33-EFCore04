
using G_NET_33_EFCore04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankEFCore.Configurations;

public class TransactionConfiguration : IEntityTypeConfiguration<Transaction>
{
    public void Configure(EntityTypeBuilder<Transaction> builder)
    {
        builder.ToTable("Transactions");

        builder.HasKey(t => t.TransactionId);

        builder.Property(t => t.TransactionNumber)
            .IsRequired()
            .HasMaxLength(40);

        builder.HasIndex(t => t.TransactionNumber)
            .IsUnique();

        builder.Property(t => t.TransactionDate)
            .IsRequired();

        builder.Property(t => t.Amount)
            .HasColumnType("decimal(15,2)")
            .IsRequired();

        builder.ToTable(t => t.HasCheckConstraint("CK_Transaction_Amount", "[Amount] > 0"));

        builder.Property(t => t.TransactionType)
            .IsRequired()
            .HasConversion<string>();

        builder.Property(t => t.Description)
            .HasMaxLength(255);

        builder.HasOne(t => t.Account)
            .WithMany(a => a.Transactions)
            .HasForeignKey(t => t.AccountId)
            .OnDelete(DeleteBehavior.Cascade);
    }
}
