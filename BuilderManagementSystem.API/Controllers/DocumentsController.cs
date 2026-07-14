using BuilderManagementSystem.Application.DTOs;
using BuilderManagementSystem.Application.Interfaces;
using BuilderManagementSystem.Domain.Entities;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace BuilderManagementSystem.API.Controllers;

[Route("api/[controller]")]
[ApiController]
[Authorize]
public class DocumentsController : ControllerBase
{
    private readonly IFileService _fileService;
    private readonly IDocumentRepository _documentRepository;

    public DocumentsController(IFileService fileService, IDocumentRepository documentRepository)
    {
        _fileService = fileService;
        _documentRepository = documentRepository;
    }

    [HttpPost("upload")]
    public async Task<IActionResult> UploadDocument([FromForm] UploadDocumentDto dto)
    {
        if (dto.File == null || dto.File.Length == 0)
        {
            return BadRequest("No file uploaded.");
        }

        // Determine subfolder based on document type
        string subFolder = dto.DocumentType.ToLower() switch
        {
            "blueprint" => "blueprints",
            "sitephoto" => "sitephotos",
            "invoice" => "invoices",
            _ => "misc"
        };

        // Save file physically to server
        string fileUrl = await _fileService.SaveFileAsync(dto.File, subFolder);

        // Save record in DB
        var document = new Document
        {
            EntityType = dto.EntityType,
            EntityId = dto.EntityId,
            DocumentType = dto.DocumentType,
            FileName = dto.File.FileName,
            FilePath = fileUrl
        };

        var created = await _documentRepository.AddDocumentAsync(document);

        return Ok(new DocumentResponseDto
        {
            Id = created.Id,
            FileName = created.FileName,
            FilePath = created.FilePath,
            DocumentType = created.DocumentType,
            UploadDate = created.UploadDate
        });
    }

    [HttpGet("{entityType}/{entityId}")]
    public async Task<IActionResult> GetDocuments(string entityType, int entityId)
    {
        var documents = await _documentRepository.GetDocumentsByEntityAsync(entityType, entityId);
        var response = documents.Select(d => new DocumentResponseDto
        {
            Id = d.Id,
            FileName = d.FileName,
            FilePath = d.FilePath,
            DocumentType = d.DocumentType,
            UploadDate = d.UploadDate
        });
        
        return Ok(response);
    }

    [HttpPut("{id}")]
    public async Task<IActionResult> UpdateDocument(int id, [FromBody] UploadDocumentDto dto)
    {
        var document = new Document
        {
            EntityType = dto.EntityType,
            EntityId = dto.EntityId,
            DocumentType = dto.DocumentType
        };

        var updated = await _documentRepository.UpdateDocumentAsync(id, document);
        if (updated == null) return NotFound("Document not found");
        return Ok(updated);
    }

    [HttpDelete("{id}")]
    public async Task<IActionResult> DeleteDocument(int id)
    {
        var deleted = await _documentRepository.DeleteDocumentAsync(id);
        if (!deleted) return NotFound("Document not found");
        return NoContent();
    }
}
