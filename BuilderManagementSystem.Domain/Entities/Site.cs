namespace BuilderManagementSystem.Domain.Entities;

public class Site
{
    public int Id { get; set; }
    public int ProjectId { get; set; }
    public int SupervisorId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Location { get; set; } = string.Empty;
}
