namespace BuilderManagementSystem.Domain.Entities;

public class InventoryTransaction
{
    public int Id { get; set; }
    public int MaterialItemId { get; set; }
    public decimal Quantity { get; set; }
    public string TransactionType { get; set; } = string.Empty; // "In" or "Out"
    public DateTime Date { get; set; }
    public int? SiteId { get; set; } // Applicable if TransactionType is "Out"
    public string Remarks { get; set; } = string.Empty;
}
