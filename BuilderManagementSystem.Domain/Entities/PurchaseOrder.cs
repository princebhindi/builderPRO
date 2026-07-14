namespace BuilderManagementSystem.Domain.Entities;

public class PurchaseOrder
{
    public int Id { get; set; }
    public int SupplierId { get; set; }
    public int MaterialItemId { get; set; }
    public decimal Quantity { get; set; }
    public DateTime OrderDate { get; set; }
    public string Status { get; set; } = string.Empty; // "Pending", "Completed", "Cancelled"
}
