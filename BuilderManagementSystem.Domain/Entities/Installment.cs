namespace BuilderManagementSystem.Domain.Entities;

public class Installment
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public decimal AmountDue { get; set; }
    public DateTime DueDate { get; set; }
    public decimal AmountPaid { get; set; }
    public DateTime? PaidDate { get; set; }
    public string Status { get; set; } = "Pending"; // Pending, Paid, Partial
}
