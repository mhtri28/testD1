using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SM.Core.Entities;

namespace SM.Infrastructure.Configurations;

public class PaymentConfiguration : IEntityTypeConfiguration<Payment> {
  public void Configure(EntityTypeBuilder<Payment> builder) {
    builder.ToTable("Payments");

    builder.HasKey(p => p.Id);

    builder.Property(p => p.Amount)
      .HasPrecision(18, 2)
      .IsRequired();

    builder.Property(p => p.PaymentMethod)
      .HasConversion<string>()
      .IsRequired();

    builder.Property(p => p.Status)
      .HasConversion<string>()
      .IsRequired();

    builder.Property(p => p.PaymentDate);

    builder.Property(p => p.Url);

    builder.HasOne(p => p.Order)
      .WithMany(o => o.Payments)
      .HasForeignKey(p => p.OrderId)
      .OnDelete(DeleteBehavior.Restrict);
  }
}