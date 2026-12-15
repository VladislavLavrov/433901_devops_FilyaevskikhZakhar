# Оптимизация режимов ковшовой десульфурации чугуна

Учебное ASP.NET Core MVC приложение на C# для расчётной оценки ковшовой десульфурации. Интерфейс содержит форму исходных данных, блок результатов и журнал последних расчётов.

## Стек
- C# / ASP.NET Core MVC (.NET 8)
- Entity Framework Core 8
- PostgreSQL 16.1
- Docker / Docker Compose
- GitHub Actions (CI: restore + build)

## Что рассчитывает приложение
1. Массу серы, которую необходимо удалить, по массе чугуна и разнице начального/целевого содержания серы.
2. Степень десульфурации.
3. Ориентировочную потребность в реагенте с учётом чистоты и коэффициента использования.
4. Удельный расход реагента на тонну чугуна.

Формулы и коэффициенты в текущей версии являются упрощённой учебной моделью и не предназначены для реального технологического управления.

## Локальный запуск без Docker
Нужен .NET 8 SDK. Для полноценного сохранения истории запустите PostgreSQL и задайте строку подключения в `appsettings.json`.

```bash
dotnet restore
dotnet run
```

## Запуск приложения и PostgreSQL через Docker Compose
Из корневой папки проекта:

```bash
docker compose up --build
```

Откройте http://localhost:8080 . Остановка:

```bash
docker compose down
```

Для удаления также данных БД (осторожно, история будет удалена):

```bash
docker compose down -v
```

Таблица `calculation_records` создаётся приложением при старте, если PostgreSQL доступен.

## GitHub Actions
Workflow находится в `.github/workflows/ci.yml`. После отправки проекта в GitHub Actions автоматически выполняет восстановление NuGet-зависимостей и сборку проекта при push и pull request в ветки `main` или `master`.

## Структура
- `Controllers/` — MVC-контроллер
- `Models/` — входные данные, результат и запись истории
- `Services/` — расчётная логика
- `Data/` — контекст Entity Framework Core
- `Views/` — Razor-представления
- `Dockerfile`, `docker-compose.yml` — контейнеризация приложения и PostgreSQL
- `.github/workflows/ci.yml` — CI pipeline
