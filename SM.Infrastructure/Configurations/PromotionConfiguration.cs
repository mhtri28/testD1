using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SM.Core.Entities;

namespace SM.Infrastructure.Configurations;

public class PromotionConfiguration : IEntityTypeConfiguration<Promotion> {
  public void Configure(EntityTypeBuilder<Promotion> builder) {
    builder.ToTable("Promotions");

    builder.HasKey(p => p.Id);
    builder.Property(p => p.Id)
      .ValueGeneratedOnAdd();

    builder.Property(p => p.PromoCode)
      .IsRequired()
      .HasMaxLength(50);

    builder.Property(p => p.Description)
      .HasMaxLength(255);

    builder.Property(p => p.DiscountValue)
      .HasPrecision(18, 2)
      .IsRequired();

    builder.Property(p => p.MinOrderAmount)
      .HasPrecision(18, 2);

    builder.Property(p => p.UsageLimit).IsRequired();
    builder.Property(p => p.UsedCount).IsRequired();

    builder.Property(p => p.DiscountType)
      .HasConversion<string>();

    builder.Property(p => p.Status)
      .HasConversion<string>();

    builder.Property(p => p.StartDate);

    builder.Property(p => p.EndDate);
  }
}