namespace BuilderManagementSystem.Application.DTOs;

public class CreateSiteDto
{
    public int ProjectId { get; set; }
    public int SupervisorId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
}

public class CreateWorkProgressDto
{
    public int SiteId { get; set; }
    public DateTime Date { get; set; }
    public string Description { get; set; } = string.Empty;
    public decimal CompletionPercentage { get; set; }
}

public class CreateMaterialUsageDto
{
    public int SiteId { get; set; }
    public string MaterialName { get; set; } = string.Empty;
    public decimal Quantity { get; set; }
    public DateTime DateUsed { get; set; }
}
