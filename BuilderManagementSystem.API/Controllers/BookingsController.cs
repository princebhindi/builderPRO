using System.Text;
using BuilderManagementSystem.Application.DTOs;
using BuilderManagementSystem.Application.Interfaces;
using BuilderManagementSystem.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BuilderManagementSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class BookingsController : ControllerBase
{
    private readonly IBookingRepository _bookingRepository;

    public BookingsController(IBookingRepository bookingRepository)
    {
        _bookingRepository = bookingRepository;
    }

    [HttpPost("client")]
    public async Task<IActionResult> AddClient([FromBody] CreateClientDto dto)
    {
        var client = new Client
        {
            Name = dto.Name,
            ContactInfo = dto.ContactInfo,
            Address = dto.Address,
            DocumentId = dto.DocumentId
        };
        var created = await _bookingRepository.CreateClientAsync(client);
        return Ok(created);
    }

    [HttpPost("flat")]
    public async Task<IActionResult> AddFlat([FromBody] CreateFlatDto dto)
    {
        var flat = new Flat
        {
            ProjectId = dto.ProjectId,
            FlatNumber = dto.FlatNumber,
            Floor = dto.Floor,
            BHK = dto.BHK,
            AreaSqFt = dto.AreaSqFt,
            TotalPrice = dto.TotalPrice
        };
        var created = await _bookingRepository.CreateFlatAsync(flat);
        return Ok(created);
    }

    [HttpPost("book")]
    public async Task<IActionResult> BookFlat([FromBody] BookFlatDto dto)
    {
        var booking = new Booking
        {
            ClientId = dto.ClientId,
            FlatId = dto.FlatId,
            BookingDate = DateTime.UtcNow,
            AgreedPrice = dto.AgreedPrice,
            BookingAmount = dto.BookingAmount
        };
        var created = await _bookingRepository.BookFlatAsync(booking);
        return Ok(created);
    }

    [HttpPost("payment")]
    public async Task<IActionResult> ProcessPayment([FromBody] PayInstallmentDto dto)
    {
        var receipt = await _bookingRepository.ProcessPaymentAsync(dto.BookingId, dto.InstallmentId, dto.AmountPaid, dto.PaymentMethod, dto.ReferenceNumber);
        return Ok(receipt);
    }

    [HttpGet("summary/{bookingId}")]
    public async Task<IActionResult> GetBookingSummary(int bookingId)
    {
        var summary = await _bookingRepository.GetBookingSummaryAsync(bookingId);
        if (summary == null) return NotFound("Booking not found");
        return Ok(summary);
    }

    [HttpGet("receipt/{receiptId}/pdf")]
    public async Task<IActionResult> GenerateReceiptPdf(int receiptId)
    {
        var receipt = await _bookingRepository.GetReceiptByIdAsync(receiptId);
        if (receipt == null) return NotFound("Receipt not found");

        // Mock PDF Generation logic for now
        var content = $"RECEIPT\nReceipt ID: {receipt.Id}\nBooking ID: {receipt.BookingId}\nAmount Received: {receipt.AmountReceived}\nDate: {receipt.DateReceived}\nPayment Method: {receipt.PaymentMethod}\nRef: {receipt.ReferenceNumber}";
        var pdfBytes = Encoding.UTF8.GetBytes(content); // Pretending this is a generated PDF bytes

        return File(pdfBytes, "application/pdf", $"Receipt_{receipt.Id}.pdf");
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateBooking(int id, [FromBody] BookFlatDto dto)
    {
        var booking = new Booking
        {
            ClientId = dto.ClientId,
            FlatId = dto.FlatId,
            AgreedPrice = dto.AgreedPrice,
            BookingAmount = dto.BookingAmount
        };

        var updated = await _bookingRepository.UpdateBookingAsync(id, booking);
        if (updated == null) return NotFound("Booking not found");
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteBooking(int id)
    {
        var deleted = await _bookingRepository.DeleteBookingAsync(id);
        if (!deleted) return NotFound("Booking not found");
        return NoContent();
    }
}
