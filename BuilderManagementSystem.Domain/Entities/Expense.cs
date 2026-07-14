namespace BuilderManagementSystem.Domain.Entities;

public class Expense
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int? SiteId { get; set; } // Nullable, as some expenses might be project-wide
    public string ExpenseType { get; set; } = string.Empty; // "Material", "Labour", "Equipment", "Other"
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
}
