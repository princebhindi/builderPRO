using BuilderManagementSystem.Application.DTOs;
using BuilderManagementSystem.Application.Interfaces;
using BuilderManagementSystem.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BuilderManagementSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ExpensesController : ControllerBase
{
    private readonly IExpenseRepository _expenseRepository;

    public ExpensesController(IExpenseRepository expenseRepository)
    {
        _expenseRepository = expenseRepository;
    }

    [HttpPost]
    public async Task<IActionResult> AddExpense([FromBody] CreateExpenseDto dto)
    {
        var expense = new Expense
        {
            ProjectId = dto.ProjectId,
            SiteId = dto.SiteId,
            ExpenseType = dto.ExpenseType,
            Amount = dto.Amount,
            Date = dto.Date,
            Description = dto.Description
        };

        var created = await _expenseRepository.AddExpenseAsync(expense);
        
        var response = new ExpenseResponseDto
        {
            Id = created.Id,
            ProjectId = created.ProjectId,
            SiteId = created.SiteId,
            ExpenseType = created.ExpenseType,
            Amount = created.Amount,
            Date = created.Date,
            Description = created.Description
        };

        return Ok(response);
    }

    [HttpGet("project/{projectId}")]
    public async Task<IActionResult> GetExpensesByProject(int projectId)
    {
        var expenses = await _expenseRepository.GetExpensesByProjectIdAsync(projectId);
        
        var response = expenses.Select(e => new ExpenseResponseDto
        {
            Id = e.Id,
            ProjectId = e.ProjectId,
            SiteId = e.SiteId,
            ExpenseType = e.ExpenseType,
            Amount = e.Amount,
            Date = e.Date,
            Description = e.Description
        });

        return Ok(response);
    }

    [HttpGet("summary/{projectId}")]
    public async Task<IActionResult> GetProjectCostSummary(int projectId)
    {
        var summary = await _expenseRepository.GetProjectCostSummaryAsync(projectId);
        return Ok(summary);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateExpense(int id, [FromBody] CreateExpenseDto dto)
    {
        var expense = new Expense
        {
            ProjectId = dto.ProjectId,
            SiteId = dto.SiteId,
            ExpenseType = dto.ExpenseType,
            Amount = dto.Amount,
            Date = dto.Date,
            Description = dto.Description
        };

        var updated = await _expenseRepository.UpdateExpenseAsync(id, expense);
        if (updated == null) return NotFound("Expense not found");
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteExpense(int id)
    {
        var deleted = await _expenseRepository.DeleteExpenseAsync(id);
        if (!deleted) return NotFound("Expense not found");
        return NoContent();
    }
}
