using Microsoft.AspNetCore.Http;

namespace BuilderManagementSystem.Application.Interfaces;

public interface IFileService
{
    Task<string> SaveFileAsync(IFormFile file, string subFolder);
}
