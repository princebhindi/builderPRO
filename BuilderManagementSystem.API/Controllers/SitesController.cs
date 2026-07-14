using BuilderManagementSystem.Application.DTOs;
using BuilderManagementSystem.Application.Interfaces;
using BuilderManagementSystem.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BuilderManagementSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class SitesController : ControllerBase
{
    private readonly ISiteRepository _siteRepository;

    public SitesController(ISiteRepository siteRepository)
    {
        _siteRepository = siteRepository;
    }

    [HttpPost]
    public async Task<IActionResult> CreateSite([FromBody] CreateSiteDto dto)
    {
        var site = new Site
        {
            ProjectId = dto.ProjectId,
            SupervisorId = dto.SupervisorId,
            Name = dto.Name,
            Location = dto.Location
        };

        var created = await _siteRepository.CreateAsync(site);
        return Ok(created);
    }

    [HttpGet("project/{projectId}")]
    public async Task<IActionResult> GetSitesByProject(int projectId)
    {
        var sites = await _siteRepository.GetSitesByProjectIdAsync(projectId);
        return Ok(sites);
    }

    [HttpGet]
    public async Task<IActionResult> GetAllSites()
    {
        var sites = await _siteRepository.GetAllSitesAsync();
        return Ok(sites);
    }

    [HttpPost("progress")]
    public async Task<IActionResult> AddWorkProgress([FromBody] CreateWorkProgressDto dto)
    {
        var progress = new WorkProgress
        {
            SiteId = dto.SiteId,
            Date = dto.Date,
            Description = dto.Description,
            CompletionPercentage = dto.CompletionPercentage
        };

        var created = await _siteRepository.AddWorkProgressAsync(progress);
        return Ok(created);
    }

    [HttpPost("material")]
    public async Task<IActionResult> AddMaterialUsage([FromBody] CreateMaterialUsageDto dto)
    {
        var usage = new MaterialUsage
        {
            SiteId = dto.SiteId,
            MaterialName = dto.MaterialName,
            Quantity = dto.Quantity,
            DateUsed = dto.DateUsed
        };

        var created = await _siteRepository.AddMaterialUsageAsync(usage);
        return Ok(created);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateSite(int id, [FromBody] CreateSiteDto dto)
    {
        var site = new Site
        {
            ProjectId = dto.ProjectId,
            SupervisorId = dto.SupervisorId,
            Name = dto.Name,
            Location = dto.Location
        };

        var updated = await _siteRepository.UpdateSiteAsync(id, site);
        if (updated == null) return NotFound("Site not found");
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteSite(int id)
    {
        var deleted = await _siteRepository.DeleteSiteAsync(id);
        if (!deleted) return NotFound("Site not found");
        return NoContent();
    }
}
