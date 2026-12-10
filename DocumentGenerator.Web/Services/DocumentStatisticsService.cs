using DocumentGenerator.Web.Models;

namespace DocumentGenerator.Web.Services;

public record DocumentStatistics(
    int Count,
    int TotalCharacters,
    double AverageCharacters,
    int MinimumCharacters,
    int MaximumCharacters);

public class DocumentStatisticsService
{
    public DocumentStatistics Calculate(IEnumerable<Document> documents)
    {
        var lengths = documents.Select(d => d.Content?.Length ?? 0).ToList();

        if (lengths.Count == 0)
            return new DocumentStatistics(0, 0, 0, 0, 0);

        return new DocumentStatistics(
            Count: lengths.Count,
            TotalCharacters: lengths.Sum(),
            AverageCharacters: lengths.Average(),
            MinimumCharacters: lengths.Min(),
            MaximumCharacters: lengths.Max());
    }
}
