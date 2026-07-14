using BuilderManagementSystem.Domain.Entities;

namespace BuilderManagementSystem.Application.Interfaces;

public interface IDocumentRepository
{
    Task<Document> AddDocumentAsync(Document document);
    Task<IEnumerable<Document>> GetDocumentsByEntityAsync(string entityType, int entityId);
    Task<Document?> UpdateDocumentAsync(int id, Document document);
    Task<bool> DeleteDocumentAsync(int id);
}
