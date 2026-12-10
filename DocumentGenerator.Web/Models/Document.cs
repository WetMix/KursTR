using System.ComponentModel.DataAnnotations;

namespace DocumentGenerator.Web.Models;

public abstract class Document
{
    public int Id { get; set; }

    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

    public int? RecipientId { get; set; }

    public Recipient? Recipient { get; set; }

    public abstract string GetDocumentType();
}
