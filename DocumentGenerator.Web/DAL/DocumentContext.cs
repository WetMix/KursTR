using DocumentGenerator.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace DocumentGenerator.Web.DAL;

public class DocumentContext : DbContext
{
    public DocumentContext(DbContextOptions<DocumentContext> options) : base(options) { }

    public DbSet<Document> Documents => Set<Document>();
    public DbSet<Recipient> Recipients => Set<Recipient>();
    public DbSet<DocumentTemplate> DocumentTemplates => Set<DocumentTemplate>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<Document>()
            .HasDiscriminator<string>("DocumentKind")
            .HasValue<NotificationDocument>("Notification")
            .HasValue<InvitationDocument>("Invitation")
            .HasValue<OfficialLetterDocument>("OfficialLetter");

        modelBuilder.Entity<Recipient>()
            .HasMany(r => r.Documents)
            .WithOne(d => d.Recipient)
            .HasForeignKey(d => d.RecipientId)
            .OnDelete(DeleteBehavior.SetNull);
    }
}
