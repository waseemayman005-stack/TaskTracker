# TaskTracker

TaskTracker is a simple task management API built using C# and ASP.NET Core Web API.

## Features

- Get all tasks.
- Get a task by ID.
- Add a new task.
- Update a task.
- Delete a task.
- Store tasks using SQLite database.

## Technologies Used

- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQLite
- Swagger

## How to Run

1. Open the solution in Visual Studio 2022.
2. Set `TaskTrackerr.Api` as the startup project.
3. Run the project.
4. Open Swagger to test the API.

## API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Tasks` | Get all tasks |
| GET | `/api/Tasks/{id}` | Get task by ID |
| POST | `/api/Tasks` | Add a new task |
| PUT | `/api/Tasks/{id}` | Update a task |
| DELETE | `/api/Tasks/{id}` | Delete a task |

## Database

The project uses SQLite with Entity Framework Core to store tasks. Data remains saved after restarting the application.