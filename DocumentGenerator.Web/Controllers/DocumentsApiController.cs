using DocumentGenerator.Web.Services;
using Microsoft.AspNetCore.Mvc;
using System.ComponentModel.DataAnnotations;

namespace DocumentGenerator.Web.Controllers;

[ApiController]
[Route("api/documents")]
public class DocumentsApiController : ControllerBase
{
    private readonly DocumentService _documents;

    public DocumentsApiController(DocumentService documents) => _documents = documents;

    [HttpGet]
    public async Task<IActionResult> GetAll() => Ok(await _documents.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var document = await _documents.GetByIdAsync(id);
        return document is null ? NotFound() : Ok(document);
    }

    [HttpPost]
    public async Task<IActionResult> Create([FromBody] CreateDocumentRequest request)
    {
        var document = await _documents.CreateAsync(
            request.DocumentType, request.Title, request.Content, request.RecipientId);

        return CreatedAtAction(nameof(GetById), new { id = document.Id }, document);
    }
}

public class CreateDocumentRequest
{
    [Required]
    public string DocumentType { get; set; } = "Notification";

    [Required, StringLength(150)]
    public string Title { get; set; } = string.Empty;

    [Required]
    public string Content { get; set; } = string.Empty;

    public int? RecipientId { get; set; }
}
