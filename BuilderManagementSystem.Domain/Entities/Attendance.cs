namespace BuilderManagementSystem.Domain.Entities;

public class Attendance
{
    public int Id { get; set; }
    public int WorkerId { get; set; }
    public int SiteId { get; set; }
    public DateTime Date { get; set; }
    public string Status { get; set; } = string.Empty; // Present, Absent, HalfDay
}
