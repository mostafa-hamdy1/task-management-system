# Task Management System

A task management application built with **ASP.NET Core (.NET 8)**, **Entity Framework Core** and **SQL Server**.
It exposes a REST **Web API** for CRUD operations on tasks, and an **MVC** web app whose views consume that API.

The main goal of the project is to demonstrate **Clean Architecture**, the **Repository pattern**, a **Service layer** and **Dependency Injection**.

---

## Architecture

The solution is split into separate layers. Each layer depends only on the layers shown in the table.

| Project | Responsibility | Depends on |
|---|---|---|
| `TaskManagement.Core` | Entities, interfaces (`ITaskRepository`, `ITaskService`), custom exceptions | nothing |
| `TaskManagement.Infrastructure` | EF Core `AppDbContext`, entity configuration, `TaskRepository`, migrations | Core |
| `TaskManagement.Service` | Business logic and validation (`TaskService`) | Core |
| `TaskManagement.Api` | REST controllers, DI setup, CORS, Swagger | Core, Infrastructure, Service |
| `TaskManagement.Mvc` | Razor views that call the API over HTTP (`HttpClient`) | none (HTTP only) |

```
 MVC (Views) --HTTP--> API (Controllers) --> Service --> Repository --> SQL Server
                                  \______ all depend on Core (entities + interfaces) ______/
```

### Request flow
1. A user action in an MVC view calls the API through a typed `HttpClient` (`TaskApiClient`).
2. `TasksController` receives the request and calls `ITaskService`.
3. `TaskService` applies business rules and calls `ITaskRepository`.
4. `TaskRepository` talks to the database through EF Core.

---

## Task entity

| Property | Type | Notes |
|---|---|---|
| `Id` | int | Primary key |
| `Title` | string | Required, max length 100 |
| `Description` | string | Optional, max length 500 |
| `IsCompleted` | bool | Status of the task |
| `CreatedAt` | DateTime | Default value: current date |
| `DueDate` | DateTime | Optional |

---

## Business rules (Service layer)

- `Title` must not be empty.
- `DueDate`, when provided, **must be in the future**. Otherwise a `ValidationException` is thrown and the API returns **400 Bad Request** with the message.
- `CreatedAt` is set by the service when a task is created.
- Update and delete return "not found" when the task does not exist.

---

## API endpoints

Base route: `api/tasks`

| Method | Route | Description | Status codes |
|---|---|---|---|
| GET | `/api/tasks?isCompleted=&sortByDueDate=` | List tasks, with optional filter and sort | 200 |
| GET | `/api/tasks/{id}` | Get a task by id | 200, 404 |
| POST | `/api/tasks` | Create a task | 201, 400 |
| PUT | `/api/tasks/{id}` | Update a task | 204, 400, 404 |
| DELETE | `/api/tasks/{id}` | Delete a task | 204, 404 |

### Query parameters for `GET /api/tasks`
- `isCompleted` (`true` / `false`): filter tasks by completion status.
- `sortByDueDate` (`true`): sort tasks by `DueDate`.

### Example request body (POST / PUT)
```json
{
  "title": "Prepare report",
  "description": "Quarterly report",
  "isCompleted": false,
  "dueDate": "2027-01-15T10:00:00"
}
```

Swagger UI documents and tests all endpoints.

---

## MVC application

Views available under the **Tasks** link in the navbar:

- **Index**: list of tasks with a completion filter and a sort option
- **Create**, **Edit**, **Details**, **Delete**

Validation errors returned by the API (for example a past due date) are shown on the form.

---

## Features

- Full CRUD for tasks
- Filter tasks by `IsCompleted`
- Sort tasks by `DueDate`
- Clean Architecture with separate layers
- Repository pattern and Service layer
- Dependency Injection (repositories and services registered in the DI container, injected through constructors)
- EF Core Code First with migrations and Fluent API configuration
- Swagger documentation
- MVC views consuming the API

---

## Getting started

### Prerequisites
- .NET 8 SDK
- Visual Studio 2022 (or later) with the ASP.NET workload
- SQL Server LocalDB (installed with Visual Studio) or any SQL Server instance

### 1. Configure the database
The connection string is in `TaskManagement.Api/appsettings.json`:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=TaskManagementDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

Change `Server=` if you use a different SQL Server instance.

### 2. Create the database
In **Package Manager Console**, set:
- **Default project:** `TaskManagement.Infrastructure`
- **Startup project:** `TaskManagement.Api`

```powershell
Update-Database
```

(The `InitialCreate` migration is already included in `TaskManagement.Infrastructure/Migrations`.)

### 3. Run both projects
The MVC app needs the API to be running.

1. Right-click the solution, choose **Configure Startup Projects**, then **Multiple startup projects**.
2. Set `TaskManagement.Api` and `TaskManagement.Mvc` to **Start**.
3. Press **F5**.

| Application | URL |
|---|---|
| API (Swagger) | `https://localhost:7177/swagger` |
| MVC | `https://localhost:7205/Tasks` |

If your API runs on a different port, update `ApiBaseUrl` in `TaskManagement.Mvc/appsettings.json`.

---

## Technologies

- ASP.NET Core Web API and MVC (.NET 8)
- Entity Framework Core 8 (SQL Server)
- Swagger / OpenAPI
- Bootstrap (MVC views)
