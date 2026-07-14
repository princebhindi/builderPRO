using BuilderManagementSystem.Application.DTOs;
using BuilderManagementSystem.Application.Interfaces;
using BuilderManagementSystem.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BuilderManagementSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class MaterialsController : ControllerBase
{
    private readonly IMaterialRepository _materialRepository;

    public MaterialsController(IMaterialRepository materialRepository)
    {
        _materialRepository = materialRepository;
    }

    [HttpPost("supplier")]
    public async Task<IActionResult> AddSupplier([FromBody] CreateSupplierDto dto)
    {
        var supplier = new Supplier
        {
            Name = dto.Name,
            ContactInfo = dto.ContactInfo,
            Address = dto.Address
        };

        var created = await _materialRepository.CreateSupplierAsync(supplier);
        return Ok(created);
    }

    [HttpPost("item")]
    public async Task<IActionResult> AddMaterialItem([FromBody] CreateMaterialItemDto dto)
    {
        var item = new MaterialItem
        {
            Name = dto.Name,
            Unit = dto.Unit,
            MinimumStockLevel = dto.MinimumStockLevel
        };

        var created = await _materialRepository.CreateMaterialItemAsync(item);
        return Ok(created);
    }

    [HttpPost("transaction")]
    public async Task<IActionResult> AddStockTransaction([FromBody] StockTransactionDto dto)
    {
        var material = await _materialRepository.GetMaterialByIdAsync(dto.MaterialItemId);
        if (material == null) return NotFound("Material not found.");

        decimal quantityChange = dto.TransactionType.Equals("In", StringComparison.OrdinalIgnoreCase) 
            ? dto.Quantity 
            : -dto.Quantity;

        if (quantityChange < 0 && material.CurrentStock < Math.Abs(quantityChange))
        {
            return BadRequest("Insufficient stock for the requested transaction.");
        }

        var transaction = new InventoryTransaction
        {
            MaterialItemId = dto.MaterialItemId,
            Quantity = dto.Quantity,
            TransactionType = dto.TransactionType,
            SiteId = dto.SiteId,
            Remarks = dto.Remarks
        };

        await _materialRepository.AddTransactionAsync(transaction);
        await _materialRepository.UpdateMaterialStockAsync(material.Id, quantityChange);

        return Ok(new { Message = "Transaction completed", CurrentStock = material.CurrentStock + quantityChange });
    }

    [HttpPost("purchase-order")]
    public async Task<IActionResult> CreatePurchaseOrder([FromBody] CreatePurchaseOrderDto dto)
    {
        var order = new PurchaseOrder
        {
            SupplierId = dto.SupplierId,
            MaterialItemId = dto.MaterialItemId,
            Quantity = dto.Quantity
        };

        var created = await _materialRepository.CreatePurchaseOrderAsync(order);
        return Ok(created);
    }

    [HttpGet("low-stock")]
    public async Task<IActionResult> GetLowStockAlerts()
    {
        var items = await _materialRepository.GetLowStockItemsAsync();
        
        var alerts = items.Select(i => new LowStockAlertDto
        {
            MaterialItemId = i.Id,
            Name = i.Name,
            CurrentStock = i.CurrentStock,
            MinimumStockLevel = i.MinimumStockLevel
        });

        return Ok(alerts);
    }

    [HttpPut("item/{id}")]
    public async Task<IActionResult> UpdateMaterialItem(int id, [FromBody] CreateMaterialItemDto dto)
    {
        var item = new MaterialItem
        {
            Name = dto.Name,
            Unit = dto.Unit,
            MinimumStockLevel = dto.MinimumStockLevel
        };

        var updated = await _materialRepository.UpdateMaterialAsync(id, item);
        if (updated == null) return NotFound("Material not found");
        return Ok(updated);
    }

    [HttpDelete("item/{id}")]
    public async Task<IActionResult> DeleteMaterialItem(int id)
    {
        var deleted = await _materialRepository.DeleteMaterialAsync(id);
        if (!deleted) return NotFound("Material not found");
        return NoContent();
    }
}
