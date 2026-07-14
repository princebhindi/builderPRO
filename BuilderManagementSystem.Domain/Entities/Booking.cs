namespace BuilderManagementSystem.Domain.Entities;

public class Booking
{
    public int Id { get; set; }
    public int ClientId { get; set; }
    public int FlatId { get; set; }
    public DateTime BookingDate { get; set; }
    public decimal AgreedPrice { get; set; }
    public decimal BookingAmount { get; set; }
    public decimal TotalPaid { get; set; }
    public decimal PendingAmount { get; set; }
    public string Status { get; set; } = "Active"; // Active, Cancelled, Completed
}
