using DocumentGenerator.Web.Factories;
using DocumentGenerator.Web.Interfaces;
using DocumentGenerator.Web.Models;
using DocumentGenerator.Web.Services;
using Moq;

namespace DocumentGenerator.Tests;

public class DocumentServiceTests
{
    [Fact]
    public async Task CreateAsync_UsesMatchingFactoryAndSavesDocument()
    {
        var repository = new Mock<IDocumentRepository>();
        var factory = new Mock<IDocumentFactory>();

        factory.SetupGet(f => f.DocumentType).Returns("Notification");
        factory.Setup(f => f.Create("Test", "Text", 7))
            .Returns(new NotificationDocument { Title = "Test", Content = "Text", RecipientId = 7 });

        var service = new DocumentService(repository.Object, [factory.Object]);

        var result = await service.CreateAsync("Notification", "Test", "Text", 7);

        Assert.IsType<NotificationDocument>(result);
        repository.Verify(r => r.AddAsync(It.IsAny<Document>()), Times.Once);
    }

    [Fact]
    public async Task CreateAsync_UnknownType_ThrowsArgumentException()
    {
        var repository = new Mock<IDocumentRepository>();
        var service = new DocumentService(repository.Object, Array.Empty<IDocumentFactory>());

        await Assert.ThrowsAsync<ArgumentException>(() =>
            service.CreateAsync("Unknown", "Title", "Content", null));
    }
}
