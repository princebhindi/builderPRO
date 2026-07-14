namespace BuilderManagementSystem.Domain.Entities;

public class Contractor
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string ContactInfo { get; set; } = string.Empty;
}
