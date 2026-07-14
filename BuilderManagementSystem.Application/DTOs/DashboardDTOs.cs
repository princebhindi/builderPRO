namespace BuilderManagementSystem.Application.DTOs;

public class DashboardSummaryDto
{
    public int TotalProjects { get; set; }
    public int TotalWorkers { get; set; }
    public decimal TotalExpenses { get; set; }
    public decimal TotalIncome { get; set; }
    public decimal ProfitOrLoss => TotalIncome - TotalExpenses;
    public string FinancialStatus => ProfitOrLoss >= 0 ? "Profit" : "Loss";
}
