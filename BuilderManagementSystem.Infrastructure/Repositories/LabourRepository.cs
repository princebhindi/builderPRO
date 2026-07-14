using BuilderManagementSystem.Application.Interfaces;
using BuilderManagementSystem.Domain.Entities;
using BuilderManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BuilderManagementSystem.Infrastructure.Repositories;

public class LabourRepository : ILabourRepository
{
    private readonly ApplicationDbContext _context;
    public LabourRepository(ApplicationDbContext context) { _context = context; }

    public async Task<Contractor> CreateContractorAsync(Contractor contractor)
    {
        _context.Contractors.Add(contractor);
        await _context.SaveChangesAsync();
        return contractor;
    }

    public async Task<Worker> CreateWorkerAsync(Worker worker)
    {
        _context.Workers.Add(worker);
        await _context.SaveChangesAsync();
        return worker;
    }

    public async Task<Attendance> MarkAttendanceAsync(Attendance attendance)
    {
        _context.Attendances.Add(attendance);
        await _context.SaveChangesAsync();
        return attendance;
    }

    public async Task<IEnumerable<Attendance>> GetAttendanceByWorkerAsync(int workerId, DateTime startDate, DateTime endDate)
    {
        return await _context.Attendances
            .Where(a => a.WorkerId == workerId && a.Date >= startDate && a.Date <= endDate)
            .ToListAsync();
    }

    public async Task<Worker?> GetWorkerByIdAsync(int workerId)
    {
        return await _context.Workers.FindAsync(workerId);
    }

    public async Task<int> GetTotalWorkersAsync()
    {
        return await _context.Workers.CountAsync();
    }

    public async Task<Worker?> UpdateWorkerAsync(int id, Worker worker)
    {
        var w = await _context.Workers.FindAsync(id);
        if (w == null) return null;
        w.Name = worker.Name;
        w.ContractorId = worker.ContractorId;
        w.DailyWageRate = worker.DailyWageRate;
        w.WorkerType = worker.WorkerType;
        await _context.SaveChangesAsync();
        return w;
    }

    public async Task<bool> DeleteWorkerAsync(int id)
    {
        var w = await _context.Workers.FindAsync(id);
        if (w == null) return false;
        _context.Workers.Remove(w);
        await _context.SaveChangesAsync();
        return true;
    }
}
