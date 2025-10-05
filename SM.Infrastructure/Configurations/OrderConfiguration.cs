using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SM.Core.Entities;

namespace SM.Infrastructure.Configurations;

public class OrderConfiguration : IEntityTypeConfiguration<Order> {
  public void Configure(EntityTypeBuilder<Order> builder) {
    builder.ToTable("Orders");

    builder.HasKey(o => o.Id);
    builder.Property(o => o.Id)
      .ValueGeneratedOnAdd();

    builder.Property(o => o.TotalAmount)
      .HasPrecision(18, 2)
      .IsRequired();

    builder.Property(o => o.DiscountAmount)
      .HasPrecision(18, 2)
      .IsRequired();

    builder.Property(o => o.Status)
      .IsRequired();

    builder.Property(o => o.OrderDate);

    builder.HasMany(o => o.OrderItems)
      .WithOne()
      .HasForeignKey(oi => oi.OrderId)
      .OnDelete(DeleteBehavior.Cascade);

    builder.HasOne<Customer>()
      .WithMany()
      .HasForeignKey(o => o.CustomerId)
      .OnDelete(DeleteBehavior.Restrict);

    builder.HasOne<User>()
      .WithMany()
      .HasForeignKey(o => o.UserId)
      .OnDelete(DeleteBehavior.Restrict);
  }
}