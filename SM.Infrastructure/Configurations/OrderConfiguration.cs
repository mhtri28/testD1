using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SM.Core.Entities;

namespace SM.Infrastructure.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order> {
  public void Configure(EntityTypeBuilder<Order> builder) {
    builder.ToTable("Orders");

    builder.HasKey(o => o.Id);

    builder.Property(o => o.DiscountAmount)
      .HasPrecision(18, 2)
      .IsRequired();

    builder.Property(o => o.Status)
      .HasConversion<string>()
      .IsRequired();

    builder.Property(o => o.OrderDate);

    builder.HasMany(o => o.Items)
      .WithOne()
      .HasForeignKey(oi => oi.OrderId)
      .OnDelete(DeleteBehavior.Cascade);

    // Configure Customer navigation property
    builder.HasOne(o => o.Customer)
      .WithMany()
      .HasForeignKey(o => o.CustomerId)
      .OnDelete(DeleteBehavior.Restrict);

    // Configure User navigation property
    builder.HasOne(o => o.User)
      .WithMany()
      .HasForeignKey(o => o.UserId)
      .OnDelete(DeleteBehavior.Restrict);

    // Configure Promotion navigation property (optional relationship)
    builder.HasOne(o => o.Promotion)
      .WithMany()
      .HasForeignKey(o => o.PromoId)
      .OnDelete(DeleteBehavior.SetNull)
      .IsRequired(false);
  }
}