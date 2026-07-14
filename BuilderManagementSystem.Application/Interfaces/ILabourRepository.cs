using BuilderManagementSystem.Domain.Entities;

namespace BuilderManagementSystem.Application.Interfaces;

public interface ILabourRepository
{
    Task<Contractor> CreateContractorAsync(Contractor contractor);
    Task<Worker> CreateWorkerAsync(Worker worker);
    Task<Attendance> MarkAttendanceAsync(Attendance attendance);
    Task<IEnumerable<Attendance>> GetAttendanceByWorkerAsync(int workerId, DateTime startDate, DateTime endDate);
    Task<Worker?> GetWorkerByIdAsync(int workerId);
    Task<int> GetTotalWorkersAsync();
    Task<Worker?> UpdateWorkerAsync(int id, Worker worker);
    Task<bool> DeleteWorkerAsync(int id);
}
