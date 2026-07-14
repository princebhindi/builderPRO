using BuilderManagementSystem.Application.Interfaces;
using BuilderManagementSystem.Domain.Entities;
using BuilderManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BuilderManagementSystem.Infrastructure.Repositories;

public class SiteRepository : ISiteRepository
{
    private readonly ApplicationDbContext _context;

    public SiteRepository(ApplicationDbContext context)
    {
        _context = context;
    }

    public async Task<Site> CreateAsync(Site site)
    {
        _context.Sites.Add(site);
        await _context.SaveChangesAsync();
        return site;
    }

    public async Task<WorkProgress> AddWorkProgressAsync(WorkProgress progress)
    {
        _context.WorkProgresses.Add(progress);
        await _context.SaveChangesAsync();
        return progress;
    }

    public async Task<MaterialUsage> AddMaterialUsageAsync(MaterialUsage usage)
    {
        _context.MaterialUsages.Add(usage);
        await _context.SaveChangesAsync();
        return usage;
    }

    public async Task<IEnumerable<Site>> GetSitesByProjectIdAsync(int projectId)
    {
        return await _context.Sites.Where(s => s.ProjectId == projectId).ToListAsync();
    }

    public async Task<IEnumerable<Site>> GetAllSitesAsync()
    {
        return await _context.Sites.ToListAsync();
    }

    public async Task<Site?> UpdateSiteAsync(int id, Site site)
    {
        var existing = await _context.Sites.FindAsync(id);
        if (existing == null) return null;
        
        existing.Name = site.Name;
        existing.Location = site.Location;
        existing.SupervisorId = site.SupervisorId;
        
        await _context.SaveChangesAsync();
        return existing;
    }

    public async Task<bool> DeleteSiteAsync(int id)
    {
        var existing = await _context.Sites.FindAsync(id);
        if (existing == null) return false;
        
        _context.Sites.Remove(existing);
        await _context.SaveChangesAsync();
        return true;
    }
}
