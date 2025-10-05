using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SM.Core.Entities;

namespace SM.Infrastructure.Configurations;

public class InventoryConfiguration : IEntityTypeConfiguration<Inventory> {
  public void Configure(EntityTypeBuilder<Inventory> builder) {
    builder.ToTable("Inventory");

    builder.HasKey(i => i.Id);

    builder.Property(i => i.Id)
      .ValueGeneratedOnAdd();

    builder.Property(i => i.ProductId)
      .IsRequired();

    builder.Property(i => i.Quantity)
      .IsRequired();

    builder.Property(i => i.UpdatedAt);

    builder.HasOne<Product>()
      .WithOne()
      .HasForeignKey<Inventory>(i => i.ProductId)
      .OnDelete(DeleteBehavior.Cascade);
  }
}