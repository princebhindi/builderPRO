namespace BuilderManagementSystem.Application.DTOs;

public class CreateClientDto
{
    public string Name { get; set; } = string.Empty;
    public string ContactInfo { get; set; } = string.Empty;
    public string Address { get; set; } = string.Empty;
    public string DocumentId { get; set; } = string.Empty;
}

public class CreateFlatDto
{
    public int ProjectId { get; set; }
    public string FlatNumber { get; set; } = string.Empty;
    public int Floor { get; set; }
    public string BHK { get; set; } = string.Empty;
    public decimal AreaSqFt { get; set; }
    public decimal TotalPrice { get; set; }
}

public class BookFlatDto
{
    public int ClientId { get; set; }
    public int FlatId { get; set; }
    public decimal AgreedPrice { get; set; }
    public decimal BookingAmount { get; set; }
}

public class PayInstallmentDto
{
    public int BookingId { get; set; }
    public int InstallmentId { get; set; }
    public decimal AmountPaid { get; set; }
    public string PaymentMethod { get; set; } = string.Empty;
    public string ReferenceNumber { get; set; } = string.Empty;
}

public class BookingSummaryDto
{
    public int BookingId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public string FlatNumber { get; set; } = string.Empty;
    public decimal AgreedPrice { get; set; }
    public decimal TotalPaid { get; set; }
    public decimal PendingAmount { get; set; }
}
