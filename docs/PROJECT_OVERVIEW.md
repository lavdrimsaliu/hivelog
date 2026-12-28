# HiveLog: Project Overview

**Course:** Visual Programming (CE 409.2), International Balkan University<br>
**Student:** Lavdrim Saliu (individual project)<br>
**Technology:** C#, Windows Forms on .NET 9, Entity Framework Core 9, SQLite<br>
**Repository:** <https://github.com/lavdrimsaliu/hivelog>

## 1. Purpose

A beekeeper with more than a few hives has to remember a lot: when each hive was last opened, whether the queen was seen, how many mites were found, which medicine was given and when honey may be taken again. On paper this gets lost, and a mistake can cost a colony or put medicine into honey.

HiveLog is a desktop journal for this work. It stores the history of every hive and uses it to answer three questions:

1. **Which hives need me next?** The program checks simple beekeeping rules and lists the hives with a problem.
2. **When can I open them?** A weather forecast for each location says which days are warm, dry and calm enough.
3. **How much honey did I get?** Charts and reports show it by month, apiary, honey type and hive.

## 2. Main features

| Area | What the user can do |
|---|---|
| Dashboard | See key numbers, a honey chart, five days of weather advice, and the hives that need attention |
| Apiaries | Add, view, edit and delete places, and find their coordinates by town name |
| Hives | Add, view, edit and delete hives; search by text; filter by apiary, status or "needs attention"; sort by any column |
| Journal | Keep inspections, harvests and treatments for each hive |
| Reports | Compare a year by month, apiary, honey type and hive; save the report as TXT or CSV |
| Backup & data | Export all data to JSON, import it again, or load sample data |
| Help & about | Read short instructions and the rules behind the warnings |
| Everywhere | Switch between a light and a dark theme; the choice and the window size are remembered |

![Dashboard](images/dashboard.png)

## 3. What makes it different from a simple list program

- **It checks a real safety rule.** A harvest is refused while the waiting time of a mite treatment is running. The rule also works the other way round: a treatment cannot be entered so that it covers an existing harvest.
- **It gives advice.** Warnings are calculated from the records, for example "Mites at 3.7%, treat now".
- **It uses live data.** The forecast and the town search come from the free Open-Meteo web service. Without internet, everything else keeps working.

## 4. System description

The solution has three projects. The interface may use the services, and the services may use the data layer, but never the other way round. `HiveLog.Core` does not even reference Windows Forms, so the compiler enforces this separation.

![Layers](images/architecture.svg)

| Project | Content |
|---|---|
| `src/HiveLog.Core` | Models, rules, database and services |
| `src/HiveLog.App` | Windows, dialogs, own controls and themes |
| `tests/HiveLog.Tests` | 62 automatic tests for the core |

### Data model

One apiary has many hives, and one hive has many inspections, harvests and treatments. Deleting a parent also deletes what belongs to it (cascade delete), after the user has confirmed.

![Data model](images/data-model.svg)

The database is one SQLite file in `%LOCALAPPDATA%\HiveLog`. SQLite was chosen because it needs no server, so the program starts on any Windows computer without setup.

## 5. Course requirements

| Requirement | Where to find it |
|---|---|
| Main form and at least 2 more | `MainForm`, 6 pages, 5 edit windows and the journal window |
| Navigation | Buttons on the left of the main window |
| Database with ORM | Entity Framework Core with SQLite and migrations |
| Create, read, update, delete | Apiaries, hives, inspections, harvests, treatments |
| Search, filtering, sorting | Hives page; every table with a sortable header |
| Data display | `DataGridView` (as `RecordGrid`) and an own chart control |
| Validation with friendly messages | Red text and `ErrorProvider` marks in every edit window |
| Error handling | `try/catch` at each action, plus a global handler as safety net |
| Export and import | JSON backup, CSV and TXT reports |
| Help/About | Help & about page |
| Asynchronous operations | All database, file and web access |

## 6. Limits

- One user on one computer. There is no login and no synchronisation.
- The limits for warnings (for example 3 mites per 100 bees) are common rules of thumb. They do not replace a veterinarian.
- The sample data is invented.
