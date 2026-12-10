using DocumentGenerator.Web.Models;

namespace DocumentGenerator.Web.Factories;

public interface IDocumentFactory
{
    string DocumentType { get; }
    Document Create(string title, string content, int? recipientId);
}
