using System.Text.RegularExpressions;
using DocumentGenerator.Web.Models;

namespace DocumentGenerator.Web.Strategies;

public class StandardTextGenerationStrategy : IDocumentGenerationStrategy
{
    public string Generate(DocumentTemplate template, Recipient recipient,
        IReadOnlyDictionary<string, string>? additionalValues = null)
    {
        var result = template.Content
            .Replace("{{FullName}}", recipient.FullName, StringComparison.OrdinalIgnoreCase)
            .Replace("{{Email}}", recipient.Email, StringComparison.OrdinalIgnoreCase)
            .Replace("{{Organization}}", recipient.Organization, StringComparison.OrdinalIgnoreCase);

        if (additionalValues is not null)
        {
            foreach (var item in additionalValues)
                result = result.Replace("{{" + item.Key + "}}", item.Value,
                    StringComparison.OrdinalIgnoreCase);
        }

        return Regex.Replace(result, @"\{\{[^{}]+\}\}", string.Empty).Trim();
    }
}
