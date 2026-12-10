using DocumentGenerator.Web.DAL;
using DocumentGenerator.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace DocumentGenerator.Tests;

public class DocumentContextTests
{
    [Fact]
    public async Task Context_CanStoreDifferentDocumentSubclasses()
    {
        var options = new DbContextOptionsBuilder<DocumentContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        await using var context = new DocumentContext(options);
        context.Documents.AddRange(
            new NotificationDocument { Title = "Notice", Content = "A" },
            new InvitationDocument { Title = "Invite", Content = "B" },
            new OfficialLetterDocument { Title = "Letter", Content = "C" });

        await context.SaveChangesAsync();

        var documents = await context.Documents.ToListAsync();

        Assert.Equal(3, documents.Count);
        Assert.Contains(documents, d => d is NotificationDocument);
        Assert.Contains(documents, d => d is InvitationDocument);
        Assert.Contains(documents, d => d is OfficialLetterDocument);
    }
}
