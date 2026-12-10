using DocumentGenerator.Web.Models;
using DocumentGenerator.Web.Services;

namespace DocumentGenerator.Tests;

public class DocumentStatisticsTests
{
    [Fact]
    public void Calculate_ReturnsAggregatedValuesForPolymorphicDocuments()
    {
        var documents = new List<Document>
        {
            new NotificationDocument { Content = "1234" },
            new InvitationDocument { Content = "123456" },
            new OfficialLetterDocument { Content = "12" }
        };

        var result = new DocumentStatisticsService().Calculate(documents);

        Assert.Equal(3, result.Count);
        Assert.Equal(12, result.TotalCharacters);
        Assert.Equal(4d, result.AverageCharacters);
        Assert.Equal(2, result.MinimumCharacters);
        Assert.Equal(6, result.MaximumCharacters);
    }

    [Fact]
    public void Calculate_EmptyCollection_ReturnsZeros()
    {
        var result = new DocumentStatisticsService().Calculate([]);

        Assert.Equal(0, result.Count);
        Assert.Equal(0, result.TotalCharacters);
        Assert.Equal(0, result.AverageCharacters);
    }
}
