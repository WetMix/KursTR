namespace DocumentGenerator.Web.Models;

public class InvitationDocument : Document
{
    public string EventName { get; set; } = string.Empty;
    public DateTime? EventDate { get; set; }
    public string EventLocation { get; set; } = string.Empty;

    public override string GetDocumentType() => "Приглашение";
}
