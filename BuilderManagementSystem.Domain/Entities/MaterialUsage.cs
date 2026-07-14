namespace BuilderManagementSystem.Domain.Entities;

public class MaterialUsage
{
    public int Id { get; set; }
    public int SiteId { get; set; }
    public string MaterialName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public DateTime DateUsed { get; set; }
}
