using DocumentGenerator.Web.DAL;
using DocumentGenerator.Web.Models;
using DocumentGenerator.Web.Strategies;
using Microsoft.EntityFrameworkCore;

namespace DocumentGenerator.Web.Services;

public class DocumentGenerationService
{
    private readonly DocumentContext _context;
    private readonly IDocumentGenerationStrategy _strategy;

    public DocumentGenerationService(DocumentContext context, IDocumentGenerationStrategy strategy)
    {
        _context = context;
        _strategy = strategy;
    }

    public async Task<string?> GenerateAsync(int templateId, int recipientId,
        IReadOnlyDictionary<string, string>? additionalValues = null)
    {
        var template = await _context.DocumentTemplates.FindAsync(templateId);
        var recipient = await _context.Recipients.FirstOrDefaultAsync(r => r.Id == recipientId);

        if (template is null || recipient is null) return null;

        return _strategy.Generate(template, recipient, additionalValues);
    }
}
