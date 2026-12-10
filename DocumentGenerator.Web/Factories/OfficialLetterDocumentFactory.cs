using DocumentGenerator.Web.Models;

namespace DocumentGenerator.Web.Factories;

public class OfficialLetterDocumentFactory : IDocumentFactory
{
    public string DocumentType => "OfficialLetter";

    public Document Create(string title, string content, int? recipientId) =>
        new OfficialLetterDocument
        {
            Title = title,
            Content = content,
            RecipientId = recipientId
        };
}
