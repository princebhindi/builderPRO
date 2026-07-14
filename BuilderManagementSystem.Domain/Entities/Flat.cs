namespace BuilderManagementSystem.Domain.Entities;

public class Flat
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public string FlatNumber { get; set; } = string.Empty;
    public int Floor { get; set; }
    public string BHK { get; set; } = string.Empty;
    public decimal AreaSqFt { get; set; }
    public decimal TotalPrice { get; set; }
    public string Status { get; set; } = "Available"; // Available, Booked, Sold
}
