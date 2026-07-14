using BuilderManagementSystem.Application.Interfaces;
using BuilderManagementSystem.Domain.Entities;
using BuilderManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BuilderManagementSystem.Infrastructure.Repositories;

public class MaterialRepository : IMaterialRepository
{
    private readonly ApplicationDbContext _context;
    public MaterialRepository(ApplicationDbContext context) { _context = context; }

    public async Task<Supplier> CreateSupplierAsync(Supplier supplier)
    {
        _context.Suppliers.Add(supplier);
        await _context.SaveChangesAsync();
        return supplier;
    }

    public async Task<MaterialItem> CreateMaterialItemAsync(MaterialItem item)
    {
        _context.MaterialItems.Add(item);
        await _context.SaveChangesAsync();
        return item;
    }

    public async Task<InventoryTransaction> AddTransactionAsync(InventoryTransaction transaction)
    {
        _context.InventoryTransactions.Add(transaction);
        await UpdateMaterialStockAsync(transaction.MaterialItemId, transaction.TransactionType == "In" ? transaction.Quantity : -transaction.Quantity);
        await _context.SaveChangesAsync();
        return transaction;
    }

    public async Task<PurchaseOrder> CreatePurchaseOrderAsync(PurchaseOrder order)
    {
        _context.PurchaseOrders.Add(order);
        await _context.SaveChangesAsync();
        return order;
    }

    public async Task<IEnumerable<MaterialItem>> GetLowStockItemsAsync()
    {
        return await _context.MaterialItems.Where(m => m.CurrentStock <= m.MinimumStockLevel).ToListAsync();
    }

    public async Task<MaterialItem?> GetMaterialByIdAsync(int id)
    {
        return await _context.MaterialItems.FindAsync(id);
    }

    public async Task UpdateMaterialStockAsync(int materialId, decimal quantityChange)
    {
        var item = await _context.MaterialItems.FindAsync(materialId);
        if (item != null)
        {
            item.CurrentStock += quantityChange;
        }
    }

    public async Task<MaterialItem?> UpdateMaterialAsync(int id, MaterialItem item)
    {
        var m = await _context.MaterialItems.FindAsync(id);
        if (m == null) return null;
        m.Name = item.Name;
        m.Unit = item.Unit;
        m.CurrentStock = item.CurrentStock;
        m.MinimumStockLevel = item.MinimumStockLevel;
        await _context.SaveChangesAsync();
        return m;
    }

    public async Task<bool> DeleteMaterialAsync(int id)
    {
        var m = await _context.MaterialItems.FindAsync(id);
        if (m == null) return false;
        _context.MaterialItems.Remove(m);
        await _context.SaveChangesAsync();
        return true;
    }
}
