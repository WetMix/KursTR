using DocumentGenerator.Web.Factories;
using DocumentGenerator.Web.Interfaces;
using DocumentGenerator.Web.Models;

namespace DocumentGenerator.Web.Services;

public class DocumentService
{
    private readonly IDocumentRepository _repository;
    private readonly IEnumerable<IDocumentFactory> _factories;

    public DocumentService(IDocumentRepository repository, IEnumerable<IDocumentFactory> factories)
    {
        _repository = repository;
        _factories = factories;
    }

    public Task<List<Document>> GetAllAsync() => _repository.GetAllAsync();

    public Task<Document?> GetByIdAsync(int id) => _repository.GetByIdAsync(id);

    public async Task<Document> CreateAsync(string type, string title, string content, int? recipientId)
    {
        var factory = _factories.FirstOrDefault(f =>
            f.DocumentType.Equals(type, StringComparison.OrdinalIgnoreCase));

        if (factory is null)
            throw new ArgumentException($"Неизвестный тип документа: {type}", nameof(type));

        var document = factory.Create(title, content, recipientId);
        await _repository.AddAsync(document);
        return document;
    }

    public Task DeleteAsync(int id) => _repository.DeleteAsync(id);
}
