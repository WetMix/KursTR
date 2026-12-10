using DocumentGenerator.Web.Models;

namespace DocumentGenerator.Tests;

public class DocumentTests
{
    [Fact]
    public void DifferentDocumentTypes_ReturnDifferentTypeNames()
    {
        Document notification = new NotificationDocument();
        Document invitation = new InvitationDocument();
        Document letter = new OfficialLetterDocument();

        Assert.Equal("Уведомление", notification.GetDocumentType());
        Assert.Equal("Приглашение", invitation.GetDocumentType());
        Assert.Equal("Официальное письмо", letter.GetDocumentType());
    }

    [Fact]
    public void DocumentCollection_SupportsPolymorphism()
    {
        var documents = new List<Document>
        {
            new NotificationDocument { Title = "Уведомление", Content = "Текст" },
            new InvitationDocument { Title = "Приглашение", Content = "Приглашаем" },
            new OfficialLetterDocument { Title = "Письмо", Content = "Обращение" }
        };

        Assert.Equal(3, documents.Count);
        Assert.Equal(3, documents.Select(d => d.GetDocumentType()).Distinct().Count());
    }
}
