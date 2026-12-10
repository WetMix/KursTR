using System.ComponentModel.DataAnnotations;

namespace DocumentGenerator.Web.ViewModels;

public class CreateDocumentViewModel
{
    [Required, StringLength(150)]
    [Display(Name = "Название")]
    public string Title { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Текст документа")]
    public string Content { get; set; } = string.Empty;

    [Required]
    [Display(Name = "Тип документа")]
    public string DocumentType { get; set; } = "Notification";

    [Display(Name = "Получатель")]
    public int? RecipientId { get; set; }
}
