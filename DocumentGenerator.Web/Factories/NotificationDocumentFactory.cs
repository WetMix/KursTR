using DocumentGenerator.Web.Models;

namespace DocumentGenerator.Web.Factories;

public class NotificationDocumentFactory : IDocumentFactory
{
    public string DocumentType => "Notification";

    public Document Create(string title, string content, int? recipientId) =>
        new NotificationDocument
        {
            Title = title,
            Content = content,
            RecipientId = recipientId
        };
}
