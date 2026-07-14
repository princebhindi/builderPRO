using Microsoft.AspNetCore.Http;

namespace BuilderManagementSystem.Application.DTOs;

public class UploadDocumentDto
{
    public IFormFile File { get; set; } = null!;
    public string EntityType { get; set; } = string.Empty;
    public int EntityId { get; set; }
    public string DocumentType { get; set; } = string.Empty;
}

public class DocumentResponseDto
{
    public int Id { get; set; }
    public string FileName { get; set; } = string.Empty;
    public string FilePath { get; set; } = string.Empty;
    public string DocumentType { get; set; } = string.Empty;
    public DateTime UploadDate { get; set; }
}
