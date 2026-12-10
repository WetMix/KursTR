using DocumentGenerator.Web.Interfaces;
using DocumentGenerator.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace DocumentGenerator.Web.DAL;

public class DocumentRepository : IDocumentRepository
{
    private readonly DocumentContext _context;

    public DocumentRepository(DocumentContext context) => _context = context;

    public Task<List<Document>> GetAllAsync() =>
        _context.Documents.Include(d => d.Recipient)
            .OrderByDescending(d => d.CreatedAt).ToListAsync();

    public Task<Document?> GetByIdAsync(int id) =>
        _context.Documents.Include(d => d.Recipient)
            .FirstOrDefaultAsync(d => d.Id == id);

    public async Task AddAsync(Document document)
    {
        _context.Documents.Add(document);
        await _context.SaveChangesAsync();
    }

    public async Task DeleteAsync(int id)
    {
        var document = await _context.Documents.FindAsync(id);
        if (document is null) return;

        _context.Documents.Remove(document);
        await _context.SaveChangesAsync();
    }
}
