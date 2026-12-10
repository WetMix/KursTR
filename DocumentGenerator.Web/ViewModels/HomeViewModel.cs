using DocumentGenerator.Web.Models;
using DocumentGenerator.Web.Services;

namespace DocumentGenerator.Web.ViewModels;

public class HomeViewModel
{
    public DocumentStatistics Statistics { get; set; } = new(0, 0, 0, 0, 0);
    public List<Document> RecentDocuments { get; set; } = [];
}
