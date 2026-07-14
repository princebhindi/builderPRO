namespace BuilderManagementSystem.Domain.Entities;

public class Receipt
{
    public int Id { get; set; }
    public int BookingId { get; set; }
    public int? InstallmentId { get; set; }
    public decimal AmountReceived { get; set; }
    public DateTime DateReceived { get; set; }
    public string PaymentMethod { get; set; } = string.Empty; // Cash, Bank Transfer, Cheque
    public string ReferenceNumber { get; set; } = string.Empty;
}
