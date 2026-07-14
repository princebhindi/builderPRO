using BuilderManagementSystem.Domain.Entities;

namespace BuilderManagementSystem.Application.Interfaces;

public interface ISiteRepository
{
    Task<Site> CreateAsync(Site site);
    Task<WorkProgress> AddWorkProgressAsync(WorkProgress progress);
    Task<MaterialUsage> AddMaterialUsageAsync(MaterialUsage usage);
    Task<IEnumerable<Site>> GetSitesByProjectIdAsync(int projectId);
    Task<IEnumerable<Site>> GetAllSitesAsync();
    Task<Site?> UpdateSiteAsync(int id, Site site);
    Task<bool> DeleteSiteAsync(int id);
}
