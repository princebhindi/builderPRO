using BuilderManagementSystem.Application.Interfaces;
using BuilderManagementSystem.Domain.Entities;
using BuilderManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BuilderManagementSystem.Infrastructure.Repositories;

public class ProjectRepository : IProjectRepository
{
    private readonly ApplicationDbContext _context;

    public ProjectRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Project> CreateAsync(Project project)
    {
        _context.Projects.Add(project);
        await _context.SaveChangesAsync();
        return project;
    }

    public async Task<IEnumerable<Project>> GetAllAsync()
    {
        return await _context.Projects.ToListAsync();
    }

    public async Task<Project?> GetByIdAsync(int id)
    {
        return await _context.Projects.FindAsync(id);
    }

    public async Task<Project?> UpdateProjectAsync(int id, Project project)
    {
        var existing = await _context.Projects.FindAsync(id);
        if (existing == null) return null;
        
        existing.Name = project.Name;
        existing.Location = project.Location;
        existing.Budget = project.Budget;
        existing.StartDate = project.StartDate;
        existing.EndDate = project.EndDate;
        existing.Status = project.Status;
        
        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteProjectAsync(int id)
    {
        var existing = await _context.Projects.FindAsync(id);
        if (existing == null) return false;
        
        _context.Projects.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}
