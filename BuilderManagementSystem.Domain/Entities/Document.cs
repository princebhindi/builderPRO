namespace BuilderManagementSystem.Domain.Entities;

public class Document
{
    public int Id { get; set; }
    public string EntityType { get; set; } = string.Empty; // e.g., "Project", "Site", "Booking"
    public int EntityId { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty; // This will store the relative URL
    public string DocumentType { get; set; } = string.Empty; // e.g., "Blueprint", "SitePhoto", "Invoice"
    public DateTime UploadDate { get; set; }
}
