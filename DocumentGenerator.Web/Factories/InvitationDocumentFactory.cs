using DocumentGenerator.Web.Models;

namespace DocumentGenerator.Web.Factories;

public class InvitationDocumentFactory : IDocumentFactory
{
    public string DocumentType => "Invitation";

    public Document Create(string title, string content, int? recipientId) =>
        new InvitationDocument
        {
            Title = title,
            Content = content,
            RecipientId = recipientId
        };
}
