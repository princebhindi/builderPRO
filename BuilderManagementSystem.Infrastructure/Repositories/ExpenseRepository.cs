using BuilderManagementSystem.Application.DTOs;
using BuilderManagementSystem.Application.Interfaces;
using BuilderManagementSystem.Domain.Entities;
using BuilderManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BuilderManagementSystem.Infrastructure.Repositories;

public class ExpenseRepository : IExpenseRepository
{
    private readonly ApplicationDbContext _context;
    public ExpenseRepository(ApplicationDbContext context) { _context = context; }

    public async Task<Expense> AddExpenseAsync(Expense expense)
    {
        _context.Expenses.Add(expense);
        await _context.SaveChangesAsync();
        return expense;
    }

    public async Task<IEnumerable<Expense>> GetExpensesByProjectIdAsync(int projectId)
    {
        return await _context.Expenses.Where(e => e.ProjectId == projectId).ToListAsync();
    }

    public async Task<ProjectCostSummaryDto> GetProjectCostSummaryAsync(int projectId)
    {
        var expenses = await _context.Expenses.Where(e => e.ProjectId == projectId).ToListAsync();
        return new ProjectCostSummaryDto
        {
            TotalMaterialExpense = expenses.Where(e => e.ExpenseType == "Material").Sum(e => e.Amount),
            TotalLabourExpense = expenses.Where(e => e.ExpenseType == "Labour").Sum(e => e.Amount),
            TotalEquipmentExpense = expenses.Where(e => e.ExpenseType == "Equipment").Sum(e => e.Amount),
            TotalProjectCost = expenses.Sum(e => e.Amount)
        };
    }

    public async Task<decimal> GetTotalExpensesAsync()
    {
        return await _context.Expenses.SumAsync(e => e.Amount);
    }

    public async Task<Expense?> UpdateExpenseAsync(int id, Expense expense)
    {
        var ex = await _context.Expenses.FindAsync(id);
        if (ex == null) return null;
        ex.ExpenseType = expense.ExpenseType;
        ex.Amount = expense.Amount;
        ex.Date = expense.Date;
        ex.Description = expense.Description;
        await _context.SaveChangesAsync();
        return ex;
    }

    public async Task<bool> DeleteExpenseAsync(int id)
    {
        var ex = await _context.Expenses.FindAsync(id);
        if (ex == null) return false;
        _context.Expenses.Remove(ex);
        await _context.SaveChangesAsync();
        return true;
    }
}
