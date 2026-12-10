using DocumentGenerator.Web.Models;
using Microsoft.EntityFrameworkCore;

namespace DocumentGenerator.Web.DAL;

public static class DocumentInitializer
{
    public static async Task InitializeAsync(DocumentContext context)
    {
        await context.Database.EnsureCreatedAsync();

        if (await context.Recipients.AnyAsync()) return;

        var recipients = new List<Recipient>
        {
            new() { FullName = "Иванов Иван Иванович", Email = "ivanov@example.com", Organization = "Учебная группа ИС-21" },
            new() { FullName = "Петрова Анна Сергеевна", Email = "petrova@example.com", Organization = "Учебная группа ИС-21" },
            new() { FullName = "Сидоров Алексей Павлович", Email = "sidorov@example.com", Organization = "ООО Пример" }
        };

        context.Recipients.AddRange(recipients);
        await context.SaveChangesAsync();

        context.Documents.AddRange(
            new NotificationDocument
            {
                Title = "Изменение расписания",
                Content = "Уважаемые студенты! Расписание занятий изменено.",
                RecipientId = recipients[0].Id,
                Priority = "Высокий"
            },
            new InvitationDocument
            {
                Title = "Приглашение на конференцию",
                Content = "Приглашаем принять участие в научной конференции.",
                RecipientId = recipients[1].Id,
                EventName = "Научная конференция",
                EventLocation = "Главный корпус"
            },
            new OfficialLetterDocument
            {
                Title = "Информационное письмо",
                Content = "Направляем информацию о сотрудничестве.",
                RecipientId = recipients[2].Id,
                OrganizationName = "ООО Пример",
                SenderName = "Организационный комитет",
                Position = "Руководитель"
            });

        context.DocumentTemplates.Add(new DocumentTemplate
        {
            Name = "Стандартное уведомление",
            DocumentType = "Notification",
            Content = "Уважаемый(ая) {{FullName}}! {{Message}}"
        });

        await context.SaveChangesAsync();
    }
}
