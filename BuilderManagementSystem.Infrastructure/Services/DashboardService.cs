using BuilderManagementSystem.Application.DTOs;
using BuilderManagementSystem.Application.Interfaces;

namespace BuilderManagementSystem.Infrastructure.Services;

public class DashboardService : IDashboardService
{
    private readonly IProjectRepository _projectRepository;
    private readonly ILabourRepository _labourRepository;
    private readonly IExpenseRepository _expenseRepository;
    private readonly IBookingRepository _bookingRepository;

    public DashboardService(
        IProjectRepository projectRepository,
        ILabourRepository labourRepository,
        IExpenseRepository expenseRepository,
        IBookingRepository bookingRepository)
    {
        _projectRepository = projectRepository;
        _labourRepository = labourRepository;
        _expenseRepository = expenseRepository;
        _bookingRepository = bookingRepository;
    }

    public async Task<DashboardSummaryDto> GetDashboardSummaryAsync()
    {
        var projects = await _projectRepository.GetAllAsync();
        int totalProjects = projects.Count();

        int totalWorkers = await _labourRepository.GetTotalWorkersAsync();
        decimal totalExpenses = await _expenseRepository.GetTotalExpensesAsync();
        decimal totalIncome = await _bookingRepository.GetTotalIncomeAsync();

        return new DashboardSummaryDto
        {
            TotalProjects = totalProjects,
            TotalWorkers = totalWorkers,
            TotalExpenses = totalExpenses,
            TotalIncome = totalIncome
        };
    }
}
