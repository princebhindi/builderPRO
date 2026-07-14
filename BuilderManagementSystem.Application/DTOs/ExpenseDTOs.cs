namespace BuilderManagementSystem.Application.DTOs;

public class CreateExpenseDto
{
    public int ProjectId { get; set; }
    public int? SiteId { get; set; }
    public string ExpenseType { get; set; } = string.Empty; // "Material", "Labour", "Equipment", "Other"
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
}

public class ExpenseResponseDto
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int? SiteId { get; set; }
    public string ExpenseType { get; set; } = string.Empty;
    public decimal Amount { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
}

public class ProjectCostSummaryDto
{
    public int ProjectId { get; set; }
    public decimal TotalMaterialExpense { get; set; }
    public decimal TotalLabourExpense { get; set; }
    public decimal TotalEquipmentExpense { get; set; }
    public decimal TotalOtherExpense { get; set; }
    public decimal TotalProjectCost { get; set; }
}
