namespace BuilderManagementSystem.Domain.Entities;

public class Client
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public string ContactInfo { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string DocumentId { get; set; } = string.Empty; // e.g. Aadhar, PAN
}
