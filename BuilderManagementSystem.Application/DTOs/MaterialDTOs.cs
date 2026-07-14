namespace BuilderManagementSystem.Application.DTOs;

public class CreateSupplierDto
{
    public string Name { get; set; } = string.Empty;
    public string ContactInfo { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
}

public class CreateMaterialItemDto
{
    public string Name { get; set; } = string.Empty;
    public string Unit { get; set; } = string.Empty;
    public decimal MinimumStockLevel { get; set; }
}

public class StockTransactionDto
{
    public int MaterialItemId { get; set; }
    public decimal Quantity { get; set; }
    public string TransactionType { get; set; } = string.Empty; // "In" or "Out"
    public int? SiteId { get; set; } // Required if "Out"
    public string Remarks { get; set; } = string.Empty;
}

public class CreatePurchaseOrderDto
{
    public int SupplierId { get; set; }
    public int MaterialItemId { get; set; }
    public decimal Quantity { get; set; }
}

public class LowStockAlertDto
{
    public int MaterialItemId { get; set; }
    public string Name { get; set; } = string.Empty;
    public decimal CurrentStock { get; set; }
    public decimal MinimumStockLevel { get; set; }
}
