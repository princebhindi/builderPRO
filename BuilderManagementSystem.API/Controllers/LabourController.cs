using BuilderManagementSystem.Application.DTOs;
using BuilderManagementSystem.Application.Interfaces;
using BuilderManagementSystem.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BuilderManagementSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class LabourController : ControllerBase
{
    private readonly ILabourRepository _labourRepository;

    public LabourController(ILabourRepository labourRepository)
    {
        _labourRepository = labourRepository;
    }

    [HttpPost("contractor")]
    public async Task<IActionResult> CreateContractor([FromBody] CreateContractorDto dto)
    {
        var contractor = new Contractor
        {
            Name = dto.Name,
            CompanyName = dto.CompanyName,
            ContactInfo = dto.ContactInfo
        };

        var created = await _labourRepository.CreateContractorAsync(contractor);
        return Ok(created);
    }

    [HttpPost("worker")]
    public async Task<IActionResult> CreateWorker([FromBody] CreateWorkerDto dto)
    {
        var worker = new Worker
        {
            Name = dto.Name,
            ContractorId = dto.ContractorId,
            DailyWageRate = dto.DailyWageRate,
            WorkerType = dto.WorkerType
        };

        var created = await _labourRepository.CreateWorkerAsync(worker);
        return Ok(created);
    }

    [HttpPost("attendance")]
    public async Task<IActionResult> MarkAttendance([FromBody] MarkAttendanceDto dto)
    {
        var attendance = new Attendance
        {
            WorkerId = dto.WorkerId,
            SiteId = dto.SiteId,
            Date = dto.Date,
            Status = dto.Status
        };

        var created = await _labourRepository.MarkAttendanceAsync(attendance);
        return Ok(created);
    }

    [HttpGet("wages/{workerId}")]
    public async Task<IActionResult> CalculateWages(int workerId, [FromQuery] DateTime startDate, [FromQuery] DateTime endDate)
    {
        var worker = await _labourRepository.GetWorkerByIdAsync(workerId);
        if (worker == null) return NotFound("Worker not found");

        var attendances = await _labourRepository.GetAttendanceByWorkerAsync(workerId, startDate, endDate);

        int fullDays = attendances.Count(a => a.Status.Equals("Present", StringComparison.OrdinalIgnoreCase));
        int halfDays = attendances.Count(a => a.Status.Equals("HalfDay", StringComparison.OrdinalIgnoreCase));

        decimal totalWage = (fullDays * worker.DailyWageRate) + (halfDays * (worker.DailyWageRate / 2));

        var response = new WageCalculationResponseDto
        {
            WorkerId = worker.Id,
            WorkerName = worker.Name,
            TotalDaysPresent = fullDays,
            TotalHalfDays = halfDays,
            TotalWage = totalWage
        };

        return Ok(response);
    }

    [HttpPut("worker/{id}")]
    public async Task<IActionResult> UpdateWorker(int id, [FromBody] CreateWorkerDto dto)
    {
        var worker = new Worker
        {
            Name = dto.Name,
            ContractorId = dto.ContractorId,
            DailyWageRate = dto.DailyWageRate,
            WorkerType = dto.WorkerType
        };

        var updated = await _labourRepository.UpdateWorkerAsync(id, worker);
        if (updated == null) return NotFound("Worker not found");
        return Ok(updated);
    }

    [HttpDelete("worker/{id}")]
    public async Task<IActionResult> DeleteWorker(int id)
    {
        var deleted = await _labourRepository.DeleteWorkerAsync(id);
        if (!deleted) return NotFound("Worker not found");
        return NoContent();
    }
}
