namespace BuilderManagementSystem.Domain.Entities;

public class Worker
{
    public int Id { get; set; }
    public string Name { get; set; } = string.Empty;
    public int? ContractorId { get; set; } // Nullable if worker is direct
    public decimal DailyWageRate { get; set; }
    public string WorkerType { get; set; } = string.Empty; // e.g., Mason, Plumber, Helper
}
