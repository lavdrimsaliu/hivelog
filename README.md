# HiveLog

A desktop journal for beekeepers: inspections, honey harvests and treatments for every hive, with warnings, weather advice and reports.

Visual Programming project (CE 409.2), International Balkan University. Lavdrim Saliu.

![Dashboard](docs/images/dashboard.png)

## Documents

- [Project overview](docs/PROJECT_OVERVIEW.md)
- [User guide](docs/USER_GUIDE.md) with screenshots
- [Code explanation](docs/CODE_EXPLANATION.md)

## Features

- Apiaries, hives, inspections, harvests and treatments with add, edit and delete
- Search, combined filters and sortable tables
- Warnings for overdue inspections, mites, old queens and weak colonies
- No harvest during the waiting time of a treatment
- Dashboard with chart and a five-day forecast (Open-Meteo)
- Yearly reports as TXT and CSV, full backup as JSON
- Light and dark theme

## Run

Needs Windows and the [.NET 9 SDK](https://dotnet.microsoft.com/download/dotnet/9.0) (included in current Visual Studio 2022 with the ".NET desktop development" workload).

```
dotnet run --project src/HiveLog.App
```

Or open `HiveLog.sln` in Visual Studio, set `HiveLog.App` as startup project and press F5. No database setup is needed. On the first start, choose **Load sample data** to try everything.

## Test

```
dotnet test
```

## Technology

C#, Windows Forms on .NET 9, Entity Framework Core 9, SQLite, xUnit. The data is stored in `%LOCALAPPDATA%\HiveLog`; set the environment variable `HIVELOG_DATA` to use another folder.
