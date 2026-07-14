using BuilderManagementSystem.Application.DTOs;
using BuilderManagementSystem.Application.Interfaces;
using BuilderManagementSystem.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BuilderManagementSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class ProjectsController : ControllerBase
{
    private readonly IProjectRepository _projectRepository;

    public ProjectsController(IProjectRepository projectRepository)
    {
        _projectRepository = projectRepository;
    }

    [HttpPost]
    public async Task<IActionResult> CreateProject([FromBody] CreateProjectDto dto)
    {
        var project = new Project
        {
            Name = dto.Name,
            Location = dto.Location,
            Budget = dto.Budget,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Status = dto.Status
        };

        var createdProject = await _projectRepository.CreateAsync(project);

        var response = new ProjectResponseDto
        {
            Id = createdProject.Id,
            Name = createdProject.Name,
            Location = createdProject.Location,
            Budget = createdProject.Budget,
            StartDate = createdProject.StartDate,
            EndDate = createdProject.EndDate,
            Status = createdProject.Status.ToString()
        };

        return CreatedAtAction(nameof(GetProjectById), new { id = response.Id }, response);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllProjects()
    {
        var projects = await _projectRepository.GetAllAsync();
        
        var response = projects.Select(p => new ProjectResponseDto
        {
            Id = p.Id,
            Name = p.Name,
            Location = p.Location,
            Budget = p.Budget,
            StartDate = p.StartDate,
            EndDate = p.EndDate,
            Status = p.Status.ToString()
        });

        return Ok(response);
    }

    [HttpGet("{id}")]
    public async Task<IActionResult> GetProjectById(int id)
    {
        var project = await _projectRepository.GetByIdAsync(id);
        if (project == null) return NotFound();

        var response = new ProjectResponseDto
        {
            Id = project.Id,
            Name = project.Name,
            Location = project.Location,
            Budget = project.Budget,
            StartDate = project.StartDate,
            EndDate = project.EndDate,
            Status = project.Status.ToString()
        };

        return Ok(response);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateProject(int id, [FromBody] CreateProjectDto dto)
    {
        var project = new Project
        {
            Name = dto.Name,
            Location = dto.Location,
            Budget = dto.Budget,
            StartDate = dto.StartDate,
            EndDate = dto.EndDate,
            Status = dto.Status
        };

        var updated = await _projectRepository.UpdateProjectAsync(id, project);
        if (updated == null) return NotFound("Project not found");
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteProject(int id)
    {
        var deleted = await _projectRepository.DeleteProjectAsync(id);
        if (!deleted) return NotFound("Project not found");
        return NoContent();
    }
}
