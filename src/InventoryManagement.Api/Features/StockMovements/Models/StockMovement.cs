using InventoryManagement.Api.Features.Products.Models;

namespace InventoryManagement.Api.Features.StockMovements.Models;

public enum MovementType { Inbound, Outbound }

public class StockMovement
{
    public Guid Id { get; set; }
    public Guid ProductId { get; set; }
    public Product Product { get; set; } = default!;
    public MovementType Type { get; set; }
    public int Quantity { get; set; }
    public string Reason { get; set; } = default!;
    public DateTime Timestamp { get; set; }
}
