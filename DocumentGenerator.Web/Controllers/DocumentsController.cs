using DocumentGenerator.Web.DAL;
using DocumentGenerator.Web.Services;
using DocumentGenerator.Web.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace DocumentGenerator.Web.Controllers;

public class DocumentsController : Controller
{
    private readonly DocumentService _documents;
    private readonly DocumentContext _context;

    public DocumentsController(DocumentService documents, DocumentContext context)
    {
        _documents = documents;
        _context = context;
    }

    public async Task<IActionResult> Index()
    {
        return View(await _documents.GetAllAsync());
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        await LoadRecipientsAsync();
        return View(new CreateDocumentViewModel());
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateDocumentViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await LoadRecipientsAsync();
            return View(model);
        }

        await _documents.CreateAsync(model.DocumentType, model.Title, model.Content, model.RecipientId);
        TempData["Message"] = "Документ успешно создан.";
        return RedirectToAction(nameof(Index));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Delete(int id)
    {
        await _documents.DeleteAsync(id);
        return RedirectToAction(nameof(Index));
    }

    private async Task LoadRecipientsAsync()
    {
        ViewBag.Recipients = new SelectList(
            await _context.Recipients.OrderBy(r => r.FullName).ToListAsync(),
            "Id", "FullName");
    }
}
