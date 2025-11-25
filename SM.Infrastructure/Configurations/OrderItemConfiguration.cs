using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SM.Core.Entities;

namespace SM.Infrastructure.Configurations;

public class OrderItemConfiguration : IEntityTypeConfiguration<OrderItem> {
  public void Configure(EntityTypeBuilder<OrderItem> builder) {
    builder.ToTable("OrderItems");

    builder.HasKey(oi => oi.Id);

    builder.Property(oi => oi.Price)
      .HasPrecision(18, 2)
      .IsRequired();

    builder.Property(oi => oi.Quantity)
      .IsRequired();

    // Configure Product navigation property
    builder.HasOne(oi => oi.Product)
      .WithMany()
      .HasForeignKey(oi => oi.ProductId)
      .OnDelete(DeleteBehavior.Restrict);
  }
}