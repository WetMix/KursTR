namespace DocumentGenerator.Web.Models;

public class NotificationDocument : Document
{
    public string Priority { get; set; } = "Обычный";

    public override string GetDocumentType() => "Уведомление";
}
