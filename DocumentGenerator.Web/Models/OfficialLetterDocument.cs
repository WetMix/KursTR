namespace DocumentGenerator.Web.Models;

public class OfficialLetterDocument : Document
{
    public string OrganizationName { get; set; } = string.Empty;
    public string SenderName { get; set; } = string.Empty;
    public string Position { get; set; } = string.Empty;

    public override string GetDocumentType() => "Официальное письмо";
}
