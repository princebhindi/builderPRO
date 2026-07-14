using BuilderManagementSystem.Application.DTOs;
using BuilderManagementSystem.Application.Interfaces;
using BuilderManagementSystem.Domain.Entities;
using BuilderManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BuilderManagementSystem.Infrastructure.Repositories;

public class BookingRepository : IBookingRepository
{
    private readonly ApplicationDbContext _context;
    public BookingRepository(ApplicationDbContext context) { _context = context; }

    public async Task<Client> CreateClientAsync(Client client)
    {
        _context.Clients.Add(client);
        await _context.SaveChangesAsync();
        return client;
    }

    public async Task<Flat> CreateFlatAsync(Flat flat)
    {
        _context.Flats.Add(flat);
        await _context.SaveChangesAsync();
        return flat;
    }

    public async Task<Booking> BookFlatAsync(Booking booking)
    {
        _context.Bookings.Add(booking);
        var flat = await _context.Flats.FindAsync(booking.FlatId);
        if (flat != null) {
            flat.Status = "Booked";
        }
        await _context.SaveChangesAsync();
        return booking;
    }

    public async Task<Installment> CreateInstallmentAsync(Installment installment)
    {
        _context.Installments.Add(installment);
        await _context.SaveChangesAsync();
        return installment;
    }

    public async Task<Receipt> ProcessPaymentAsync(int bookingId, int installmentId, decimal amountPaid, string paymentMethod, string referenceNumber)
    {
        var receipt = new Receipt
        {
            BookingId = bookingId,
            InstallmentId = installmentId,
            AmountReceived = amountPaid,
            DateReceived = DateTime.UtcNow,
            PaymentMethod = paymentMethod,
            ReferenceNumber = referenceNumber
        };
        _context.Receipts.Add(receipt);
        
        var installment = await _context.Installments.FindAsync(installmentId);
        if (installment != null)
        {
            installment.AmountPaid += amountPaid;
            if (installment.AmountPaid >= installment.AmountDue)
                installment.Status = "Paid";
        }

        var booking = await _context.Bookings.FindAsync(bookingId);
        if (booking != null)
        {
            booking.TotalPaid += amountPaid;
            booking.PendingAmount -= amountPaid;
        }

        await _context.SaveChangesAsync();
        return receipt;
    }

    public async Task<BookingSummaryDto?> GetBookingSummaryAsync(int bookingId)
    {
        var booking = await _context.Bookings.FindAsync(bookingId);
        if (booking == null) return null;
        var client = await _context.Clients.FindAsync(booking.ClientId);
        var flat = await _context.Flats.FindAsync(booking.FlatId);
        var installments = await _context.Installments.Where(i => i.BookingId == bookingId).ToListAsync();
        var receipts = await _context.Receipts.Where(r => r.BookingId == bookingId).ToListAsync();

        return new BookingSummaryDto
        {
            BookingId = booking.Id,
            ClientName = client?.Name ?? string.Empty,
            FlatNumber = flat?.FlatNumber ?? string.Empty,
            AgreedPrice = booking.AgreedPrice,
            TotalPaid = booking.TotalPaid,
            PendingAmount = booking.PendingAmount
        };
    }

    public async Task<Receipt?> GetReceiptByIdAsync(int receiptId)
    {
        return await _context.Receipts.FindAsync(receiptId);
    }

    public async Task<decimal> GetTotalIncomeAsync()
    {
        return await _context.Bookings.SumAsync(b => b.TotalPaid);
    }

    public async Task<Booking?> UpdateBookingAsync(int id, Booking booking)
    {
        var b = await _context.Bookings.FindAsync(id);
        if (b == null) return null;
        b.AgreedPrice = booking.AgreedPrice;
        b.BookingAmount = booking.BookingAmount;
        b.TotalPaid = booking.TotalPaid;
        b.PendingAmount = booking.PendingAmount;
        b.Status = booking.Status;
        await _context.SaveChangesAsync();
        return b;
    }

    public async Task<bool> DeleteBookingAsync(int id)
    {
        var b = await _context.Bookings.FindAsync(id);
        if (b == null) return false;
        _context.Bookings.Remove(b);
        await _context.SaveChangesAsync();
        return true;
    }
}
