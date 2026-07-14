using BuilderManagementSystem.Domain.Entities;

namespace BuilderManagementSystem.Application.Interfaces;

public interface IMaterialRepository
{
    Task<Supplier> CreateSupplierAsync(Supplier supplier);
    Task<MaterialItem> CreateMaterialItemAsync(MaterialItem item);
    Task<InventoryTransaction> AddTransactionAsync(InventoryTransaction transaction);
    Task<PurchaseOrder> CreatePurchaseOrderAsync(PurchaseOrder order);
    Task<IEnumerable<MaterialItem>> GetLowStockItemsAsync();
    Task<MaterialItem?> GetMaterialByIdAsync(int id);
    Task UpdateMaterialStockAsync(int materialId, decimal quantityChange);
    Task<MaterialItem?> UpdateMaterialAsync(int id, MaterialItem item);
    Task<bool> DeleteMaterialAsync(int id);
}
