using System.ComponentModel.DataAnnotations;

namespace DocumentGenerator.Web.Models;

public class DocumentTemplate
{
    public int Id { get; set; }

    [Required, StringLength(120)]
    public string Name { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    // Notification, Invitation или OfficialLetter
    [Required]
    public string DocumentType { get; set; } = "Notification";

    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
}
