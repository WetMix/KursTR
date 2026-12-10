using DocumentGenerator.Web.Models;

namespace DocumentGenerator.Web.Strategies;

public interface IDocumentGenerationStrategy
{
    string Generate(DocumentTemplate template, Recipient recipient,
        IReadOnlyDictionary<string, string>? additionalValues = null);
}
