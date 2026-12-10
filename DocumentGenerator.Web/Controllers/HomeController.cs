using DocumentGenerator.Web.DAL;
using DocumentGenerator.Web.Services;
using DocumentGenerator.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DocumentGenerator.Web.Controllers;

public class HomeController : Controller
{
    private readonly DocumentContext _context;
    private readonly DocumentStatisticsService _statistics;

    public HomeController(DocumentContext context, DocumentStatisticsService statistics)
    {
        _context = context;
        _statistics = statistics;
    }

    public async Task<IActionResult> Index()
    {
        var documents = await _context.Documents
            .OrderByDescending(d => d.CreatedAt)
            .ToListAsync();

        var model = new HomeViewModel
        {
            Statistics = _statistics.Calculate(documents),
            RecentDocuments = documents.Take(5).ToList()
        };

        return View(model);
    }
}
