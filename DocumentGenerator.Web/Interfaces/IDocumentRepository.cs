using DocumentGenerator.Web.Models;

namespace DocumentGenerator.Web.Interfaces;

public interface IDocumentRepository
{
    Task<List<Document>> GetAllAsync();
    Task<Document?> GetByIdAsync(int id);
    Task AddAsync(Document document);
    Task DeleteAsync(int id);
}
