using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SM.Core.Entities;

namespace SM.Infrastructure.Configurations;

public class ProductConfiguration : IEntityTypeConfiguration<Product> {
  public void Configure(EntityTypeBuilder<Product> builder) {
    builder.ToTable("Products");

    builder.HasKey(p => p.Id);

    builder.Property(p => p.ProductName)
      .IsRequired()
      .HasMaxLength(200);

    builder.Property(p => p.Url)
      .IsRequired();

    builder.Property(p => p.Price)
      .HasPrecision(18, 2)
      .IsRequired();

    builder.Property(p => p.Unit)
      .IsRequired()
      .HasMaxLength(50);

    builder.Property(p => p.Barcode)
      .HasMaxLength(100);

    builder.Property(p => p.Quantity)
      .IsRequired()
      .HasDefaultValue(0);

    builder.Property(p => p.CreatedAt);

    builder.HasOne<Category>()
      .WithMany()
      .HasForeignKey(p => p.CategoryId)
      .OnDelete(DeleteBehavior.Restrict);

    builder.HasOne<Supplier>()
      .WithMany()
      .HasForeignKey(p => p.SupplierId)
      .OnDelete(DeleteBehavior.Restrict);
  }
}