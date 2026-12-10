using DocumentGenerator.Web.DAL;
using DocumentGenerator.Web.Factories;
using DocumentGenerator.Web.Interfaces;
using DocumentGenerator.Web.Services;
using DocumentGenerator.Web.Strategies;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddControllersWithViews();
builder.Services.AddDbContext<DocumentContext>(options =>
    options.UseSqlite(builder.Configuration.GetConnectionString("DefaultConnection")
        ?? "Data Source=documents.db"));

builder.Services.AddScoped<IDocumentRepository, DocumentRepository>();
builder.Services.AddScoped<DocumentService>();
builder.Services.AddScoped<DocumentStatisticsService>();
builder.Services.AddScoped<DocumentGenerationService>();

builder.Services.AddScoped<IDocumentFactory, NotificationDocumentFactory>();
builder.Services.AddScoped<IDocumentFactory, InvitationDocumentFactory>();
builder.Services.AddScoped<IDocumentFactory, OfficialLetterDocumentFactory>();

builder.Services.AddScoped<IDocumentGenerationStrategy, StandardTextGenerationStrategy>();

var app = builder.Build();

using (var scope = app.Services.CreateScope())
{
    var context = scope.ServiceProvider.GetRequiredService<DocumentContext>();
    await DocumentInitializer.InitializeAsync(context);
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseRouting();
app.UseAuthorization();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

app.MapControllers();

app.Run();

public partial class Program { }
