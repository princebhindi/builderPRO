using BuilderManagementSystem.Domain.Entities;

namespace BuilderManagementSystem.Application.Interfaces;

public interface IProjectRepository
{
    Task<Project> CreateAsync(Project project);
    Task<IEnumerable<Project>> GetAllAsync();
    Task<Project?> GetByIdAsync(int id);
    Task<Project?> UpdateProjectAsync(int id, Project project);
    Task<bool> DeleteProjectAsync(int id);
}
