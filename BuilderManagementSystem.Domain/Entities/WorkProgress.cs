namespace BuilderManagementSystem.Domain.Entities;

public class WorkProgress
{
    public int Id { get; set; }
    public int SiteId { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal CompletionPercentage { get; set; }
}
