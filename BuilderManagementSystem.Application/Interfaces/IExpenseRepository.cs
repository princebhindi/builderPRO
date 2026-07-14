using BuilderManagementSystem.Domain.Entities;
using BuilderManagementSystem.Application.DTOs;

namespace BuilderManagementSystem.Application.Interfaces;

public interface IExpenseRepository
{
    Task<Expense> AddExpenseAsync(Expense expense);
    Task<IEnumerable<Expense>> GetExpensesByProjectIdAsync(int projectId);
    Task<ProjectCostSummaryDto> GetProjectCostSummaryAsync(int projectId);
    Task<decimal> GetTotalExpensesAsync();
    Task<Expense?> UpdateExpenseAsync(int id, Expense expense);
    Task<bool> DeleteExpenseAsync(int id);
}
