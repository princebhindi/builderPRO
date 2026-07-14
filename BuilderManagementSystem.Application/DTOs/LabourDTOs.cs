namespace BuilderManagementSystem.Application.DTOs;

public class CreateContractorDto
{
    public string Name { get; set; } = string.Empty;
    public string CompanyName { get; set; } = string.Empty;
    public string ContactInfo { get; set; } = string.Empty;
}

public class CreateWorkerDto
{
    public string Name { get; set; } = string.Empty;
    public int? ContractorId { get; set; }
    public decimal DailyWageRate { get; set; }
    public string WorkerType { get; set; } = string.Empty;
}

public class MarkAttendanceDto
{
    public int WorkerId { get; set; }
    public int SiteId { get; set; }
    public DateTime Date { get; set; }
    public string Status { get; set; } = string.Empty; // Present, Absent, HalfDay
}

public class WageCalculationResponseDto
{
    public int WorkerId { get; set; }
    public string WorkerName { get; set; } = string.Empty;
    public int TotalDaysPresent { get; set; }
    public decimal TotalHalfDays { get; set; }
    public decimal TotalWage { get; set; }
}
