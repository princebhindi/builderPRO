using BuilderManagementSystem.Application.DTOs;

namespace BuilderManagementSystem.Application.Interfaces;

public interface IDashboardService
{
    Task<DashboardSummaryDto> GetDashboardSummaryAsync();
}
