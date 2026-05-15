using InventoryManagement.Api.Features.StockMovements.Models;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace InventoryManagement.Api.Infrastructure.Persistence.Configurations;

public class StockMovementConfiguration : IEntityTypeConfiguration<StockMovement>
{
    public void Configure(EntityTypeBuilder<StockMovement> builder)
    {
        builder.HasKey(m => m.Id);
        builder.Property(m => m.Id).ValueGeneratedOnAdd();

        builder.Property(m => m.Type).HasConversion<string>().IsRequired();
        builder.Property(m => m.Quantity).IsRequired();
        builder.Property(m => m.Reason).IsRequired().HasMaxLength(500);
        builder.Property(m => m.Timestamp).IsRequired();
    }
}
