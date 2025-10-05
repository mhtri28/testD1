using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;
using SM.Core.Entities;

namespace SM.Infrastructure.Configurations;

public class SupplierConfiguration : IEntityTypeConfiguration<Supplier> {
  public void Configure(EntityTypeBuilder<Supplier> builder) {
    builder.ToTable("Suppliers");

    builder.HasKey(s => s.Id);

    builder.Property(s => s.Id)
      .ValueGeneratedOnAdd();

    builder.Property(s => s.Name)
      .IsRequired()
      .HasMaxLength(200);

    builder.Property(s => s.Phone)
      .HasMaxLength(20);

    builder.Property(s => s.Email)
      .HasMaxLength(100);

    builder.Property(s => s.Address)
      .HasMaxLength(255);
  }
}