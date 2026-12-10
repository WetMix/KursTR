using System.ComponentModel.DataAnnotations;
using System.Text.Json.Serialization;
namespace DocumentGenerator.Web.Models;

public class Recipient
{
    public int Id { get; set; }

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
    [JsonIgnore]
    public List<Document> Documents { get; set; } = [];
}
