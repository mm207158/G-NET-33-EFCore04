
using G_NET_33_EFCore04.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace BankEFCore.Configurations;

public class BranchConfiguration : IEntityTypeConfiguration<Branch>
{
    public void Configure(EntityTypeBuilder<Branch> builder)
    {
        builder.ToTable("Branches");

        builder.HasKey(b => b.Id);

        builder.Property(b => b.Name)
            .IsRequired()
            .HasMaxLength(100);

        builder.Property(b => b.BranchCode)
            .IsRequired()
            .HasMaxLength(20);

        builder.HasIndex(b => b.BranchCode)
            .IsUnique();

        builder.Property(b => b.Address)
            .IsRequired();

        builder.Property(b => b.PhoneNumber)
            .HasMaxLength(20);

        
        builder.HasOne(b => b.Manager)
            .WithOne(m => m.Branch)
            .HasForeignKey<Branch>(b => b.ManagerId)
            .OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(b => b.ManagerId)
            .IsUnique();
    }
}
