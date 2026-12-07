# CinemaFinalProject

REST API для управління каталогом фільмів, жанрів та зображень, реалізований на **.NET 10** за принципами **Clean Architecture**.

## Технологічний стек

* **Runtime & Framework:** .NET 10, ASP.NET Core Web API
* **Архітектура:** Clean Architecture (`Domain`, `Application`, `Infrastructure`, `Api`)
* **CQRS & Валідація:** MediatR, FluentValidation (`ValidationBehavior` + `ValidationExceptionFilter`)
* **Функціональна обробка помилок:** LanguageExt (`Option<T>`, `Either<L, R>`)
* **База даних:** PostgreSQL 16, Entity Framework Core (`Npgsql`, `snake_case` naming convention, `jsonb`)
* **Документація API:** Swagger / OpenAPI (у середовищі `Development`)
* **Інтеграційне тестування:** xUnit, `WebApplicationFactory<Program>`, `Testcontainers.PostgreSql`

## Мапінг доменних сутностей

| Роль у специфікації | Сутність у проєкті | Таблиця в БД | Опис |
| :--- | :--- | :--- | :--- |
| Group entity | `Genre` (`GenreId`) | `genres` | Довідник жанрів, унікальна назва |
| Main entity | `Movie` (`MovieId`) | `movies` | Основна сутність фільму з повним CRUD |
| Value Object (`jsonb`) | `MovieDetails` | `movies.details` | Метадані фільму (`Director`, `Country`, `DurationMinutes`) |
| Join entity (M:N) | `MovieGenre` | `movie_genres` | Зв'язок між фільмами та жанрами (`Cascade` від `Movie`, `Restrict` від `Genre`) |
| Attachment entity | `MovieImage` (`MovieImageId`) | `movie_images` | Метадані завантажених зображень фільму |

## Структура рішення

```text
CinemaFinalProject/
├── src/
│   ├── Domain/          # Сутності, strongly-typed IDs, Value Objects
│   ├── Application/     # Команди, обробники, валідатори, інтерфейси, доменні винятки
│   ├── Infrastructure/  # EF Core DbContext, конфігурації, міграції, репозиторії, сервіси
│   └── Api/             # Контролери, DTO, мапінг помилок, налаштування DI та Swagger
└── tests/
    └── Api.Tests.Integration/  # Інтеграційні тести з Testcontainers (PostgreSQL)
```

## Ендпоінти API

| Метод | Маршрут | Опис | Коди відповідей |
| :--- | :--- | :--- | :--- |
| `POST` | `/genres` | Створити жанр | `200`, `400`, `409` |
| `GET` | `/genres/{genreId}` | Отримати жанр за ID | `200`, `404` |
| `GET` | `/movies` | Отримати список усіх фільмів із жанрами та зображеннями | `200` |
| `POST` | `/movies` | Створити фільм (із перевіркою жанрів та сповіщенням) | `200`, `400`, `404`, `409` |
| `PUT` | `/movies` | Оновити фільм та синхронізувати жанри в транзакції | `200`, `400`, `404`, `409` |
| `DELETE` | `/movies/{movieId}` | Видалити фільм та пов'язані записи | `200`, `404` |
| `POST` | `/movies/{movieId}/images` | Завантажити зображення фільму (`multipart/form-data`) | `200`, `400`, `404` |

## Запуск проєкту локально

### Передумови
* [.NET 10 SDK](https://dotnet.microsoft.com/)
* [Docker Desktop](https://www.docker.com/products/docker-desktop/)

### 1. Запуск PostgreSQL у Docker
```powershell
docker run --name cinema-postgres -e POSTGRES_USER=postgres -e POSTGRES_PASSWORD=postgres -e POSTGRES_DB=CinemaFinalDb -p 5432:5432 -d postgres:16
```

### 2. Запуск API
```powershell
dotnet run --project src/Api
```
Під час старту застосунок автоматично застосує міграції EF Core до `CinemaFinalDb`.

Swagger UI доступний за адресою: `http://localhost:<port>/swagger` (точний порт виводиться в консолі при старті).

## Запуск інтеграційних тестів

Переконайтеся, що **Docker Desktop** запущений — `Testcontainers` автоматично підніме тимчасовий контейнер `postgres:16-alpine` і видалить його після завершення тестів:

```powershell
dotnet test
```