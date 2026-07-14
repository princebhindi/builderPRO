namespace BuilderManagementSystem.Domain.Entities;

public class MaterialItem
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty; // e.g., Cement, Steel, Bricks
    public string Unit { get; set; } = string.Empty; // e.g., Bags, Tons, Pieces
    public decimal CurrentStock { get; set; }
    public decimal MinimumStockLevel { get; set; } // For Low Stock Alert
}
