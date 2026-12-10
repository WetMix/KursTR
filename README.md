# DocumentGenerator

Курсовой проект по варианту 11: система формирования текстовых документов и материалов для рассылок.

## Технологии
- C# / ASP.NET Core MVC (.NET 8)
- Entity Framework Core / SQLite
- REST API
- xUnit / Moq

## Архитектура
- Models — предметная область и полиморфная иерархия документов
- DAL — контекст EF Core и репозиторий
- Services — бизнес-логика и статистика
- Factories — Factory Method для создания документов
- Strategies — Strategy для формирования текста
- Controllers / Views — MVC-интерфейс и REST API
- Tests — модульные тесты

## Запуск
```bash
dotnet restore
dotnet build
dotnet test
dotnet run --project DocumentGenerator.Web
```

Откройте URL, который будет указан в терминале.
REST API: `GET /api/documents`, `GET /api/documents/{id}`, `POST /api/documents`.
