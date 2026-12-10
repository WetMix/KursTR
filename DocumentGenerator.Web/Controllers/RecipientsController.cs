using DocumentGenerator.Web.DAL;
using DocumentGenerator.Web.Models;
using DocumentGenerator.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace DocumentGenerator.Web.Controllers;

public class RecipientsController : Controller
{
    private readonly DocumentContext _context;

    public RecipientsController(DocumentContext context) => _context = context;

    public async Task<IActionResult> Index() =>
        View(await _context.Recipients.OrderBy(r => r.FullName).ToListAsync());

    [HttpGet]
    public IActionResult Create() => View(new CreateRecipientViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateRecipientViewModel model)
    {
        if (!ModelState.IsValid) return View(model);

        _context.Recipients.Add(new Recipient
        {
            FullName = model.FullName,
            Email = model.Email,
            Organization = model.Organization,
            AdditionalInfo = model.AdditionalInfo
        });

        await _context.SaveChangesAsync();
        TempData["Message"] = "Получатель добавлен.";
        return RedirectToAction(nameof(Index));
    }
}
