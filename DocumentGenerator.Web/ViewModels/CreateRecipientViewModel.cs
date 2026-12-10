using System.ComponentModel.DataAnnotations;

namespace DocumentGenerator.Web.ViewModels;

public class CreateRecipientViewModel
{
    [Required, StringLength(120)]
    [Display(Name = "ФИО")]
    public string FullName { get; set; } = string.Empty;

    [EmailAddress]
    [Display(Name = "Электронная почта")]
    public string Email { get; set; } = string.Empty;

    [Display(Name = "Организация")]
    public string Organization { get; set; } = string.Empty;

    [Display(Name = "Дополнительная информация")]
    public string AdditionalInfo { get; set; } = string.Empty;
}
