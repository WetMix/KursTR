using DocumentGenerator.Web.Models;

namespace DocumentGenerator.Web.Strategies;

public class EmailGenerationStrategy : IDocumentGenerationStrategy
{
    public string Generate(DocumentTemplate template, Recipient recipient,
        IReadOnlyDictionary<string, string>? additionalValues = null)
    {
        var body = new StandardTextGenerationStrategy()
            .Generate(template, recipient, additionalValues);

        return $"Кому: {recipient.Email}{Environment.NewLine}" +
               $"Тема: {template.Name}{Environment.NewLine}{Environment.NewLine}" +
               body;
    }
}
