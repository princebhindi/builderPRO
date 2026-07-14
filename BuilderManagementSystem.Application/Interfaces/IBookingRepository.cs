using BuilderManagementSystem.Domain.Entities;
using BuilderManagementSystem.Application.DTOs;

namespace BuilderManagementSystem.Application.Interfaces;

public interface IBookingRepository
{
    Task<Client> CreateClientAsync(Client client);
    Task<Flat> CreateFlatAsync(Flat flat);
    Task<Booking> BookFlatAsync(Booking booking);
    Task<Installment> CreateInstallmentAsync(Installment installment);
    Task<Receipt> ProcessPaymentAsync(int bookingId, int installmentId, decimal amountPaid, string paymentMethod, string referenceNumber);
    Task<BookingSummaryDto?> GetBookingSummaryAsync(int bookingId);
    Task<Receipt?> GetReceiptByIdAsync(int receiptId);
    Task<decimal> GetTotalIncomeAsync();
    Task<Booking?> UpdateBookingAsync(int id, Booking booking);
    Task<bool> DeleteBookingAsync(int id);
}
