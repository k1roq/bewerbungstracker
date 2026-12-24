# BewerbungsTracker (C# & SQLite)

A console-based job application tracker built with **C# (.NET 10)** and **SQLite (`Microsoft.Data.Sqlite`)**.  
Created as a practical tool to manage *Ausbildung* and *Praktikum* applications while practicing SQL, parameterized queries, and clean separation between database logic and UI.

## Features

- Create the SQLite database and `Applications` table automatically on startup (`CREATE TABLE IF NOT EXISTS`)
- Full CRUD operations (`Add`, `Show All`, `Update Status`, `Delete` with ID validation)
- Case-insensitive filtering by **Category** and **City** (`COLLATE NOCASE`)
- Partial search by **Company** name (`LIKE` with wildcard parameter binding and empty-input check)
- Status **Statistics** summary (`COUNT(*)`, `GROUP BY Status COLLATE NOCASE`, and total count)
- Parameterized SQL queries throughout to prevent SQL injection
- Null-safe reading (`IsDBNull`) for optional columns (`DateSent`, `City`)

## Project Structure

- `JobApplication.cs` — data model representing a single row in `Applications`
- `DatabaseService.cs` — SQLite data access layer (returns `List<JobApplication>`, `Dictionary<string, int>`, and `bool`; no `Console` calls)
- `Program.cs` — interactive console menu calling `DatabaseService`

## Getting Started

Prerequisites: [.NET 10 SDK](https://dotnet.microsoft.com/)

```powershell
dotnet restore
dotnet run
```

A local `bewerbungen.db` file is created automatically on first run. Personal `.db` and `.csv` files are excluded via `.gitignore`.

## Planned Next Steps

- Desktop UI using **WPF / XAML** on top of the existing `JobApplication` and `DatabaseService` classes
