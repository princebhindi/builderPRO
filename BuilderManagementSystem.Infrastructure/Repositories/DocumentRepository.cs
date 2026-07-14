using BuilderManagementSystem.Application.Interfaces;
using BuilderManagementSystem.Domain.Entities;
using BuilderManagementSystem.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace BuilderManagementSystem.Infrastructure.Repositories;

public class DocumentRepository : IDocumentRepository
{
    private readonly ApplicationDbContext _context;
    public DocumentRepository(ApplicationDbContext context) { _context = context; }

    public async Task<Document> AddDocumentAsync(Document document)
    {
        _context.Documents.Add(document);
        await _context.SaveChangesAsync();
        return document;
    }

    public async Task<IEnumerable<Document>> GetDocumentsByEntityAsync(string entityType, int entityId)
    {
        return await _context.Documents
            .Where(d => d.EntityType == entityType && d.EntityId == entityId)
            .ToListAsync();
    }

    public async Task<Document?> UpdateDocumentAsync(int id, Document document)
    {
        var d = await _context.Documents.FindAsync(id);
        if (d == null) return null;
        d.FileName = document.FileName;
        d.FilePath = document.FilePath;
        d.DocumentType = document.DocumentType;
        await _context.SaveChangesAsync();
        return d;
    }

    public async Task<bool> DeleteDocumentAsync(int id)
    {
        var d = await _context.Documents.FindAsync(id);
        if (d == null) return false;
        _context.Documents.Remove(d);
        await _context.SaveChangesAsync();
        return true;
    }
}
