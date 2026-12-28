# HiveLog: Code Explanation

## 1. Structure

```
src/HiveLog.Core          no reference to Windows Forms
  Models/                 Apiary, Hive, Inspection, Harvest, Treatment
  Rules/                  validation errors, waiting time rule, warnings
  Data/                   Database, HiveLogContext, Migrations
  Services/               CRUD, statistics, reports, backup, weather, settings
  Dtos/                   flat rows for the tables, results for the charts
src/HiveLog.App
  MainForm                navigation and theme
  Pages/                  one UserControl per page, all inherit from PageBase
  Dialogs/                edit windows (inherit from EditForm) and JournalForm
  Controls/               RecordGrid, BarChart, StatTile, SortableBindingList
  Infrastructure/         Theme, ErrorReporter, ActionRunner, AppPaths, Option
tests/HiveLog.Tests       62 xUnit tests
```

## 2. Main classes

| Class | Responsibility |
|---|---|
| `Entity` | Base of all stored objects: `Id` and the abstract method `Validate` |
| `HiveRecord` | Base of `Inspection`, `Harvest` and `Treatment`: hive, date, notes |
| `Database` | Creates a context for each operation and runs it on a background thread |
| `HiveLogContext` | Entity Framework mapping, unique indexes, enums stored as text |
| `EntityService<T>` | Find, save and delete for any entity |
| `HiveService` | Search with filters, and the rules for hives |
| `RecordService<T>` | Records of one hive; `HarvestService` and `TreatmentService` add the waiting time rule |
| `HiveAdvisor` | Calculates the warnings of a hive |
| `BackupService` | JSON export and import |
| `WeatherService` | Calls the Open-Meteo web API |
| `EditForm` | Base of all edit windows: Save, Cancel and showing errors |
| `RecordGrid` | `DataGridView` with sorting, one look and an empty text |

## 3. Object-oriented ideas

**Inheritance and polymorphism.** Every model has its own `Validate`. `Harvest` first returns the errors of its base class and then adds its own:

```csharp
public override IEnumerable<ValidationError> Validate(DateOnly today)
{
    foreach (var error in base.Validate(today))
        yield return error;

    if (!Enum.IsDefined(HoneyType))
        yield return new(nameof(HoneyType), "Choose a honey type.");

    if (Kilograms is not (> 0 and <= MaxKilograms))
        yield return new(nameof(Kilograms), $"The weight must be more than 0 and at most {MaxKilograms} kg.");
}
```

**Template method.** Saving always follows the same steps. They are written once in `EntityService<T>`, and subclasses only override `CheckRules`:

```csharp
public Task SaveAsync(T entity) => Database.RunAsync(db =>
{
    var errors = entity.Validate(Today).ToList();      // 1. check the object itself
    if (errors.Count == 0)
        errors.AddRange(CheckRules(db, entity));       // 2. check against the database
    if (errors.Count > 0)
        throw new InvalidInputException(errors);       // 3. stop, nothing was saved

    if (entity.Id == 0) db.Add(entity);                // 4. insert or update
    else db.Update(entity);
    db.SaveChanges();
});
```

**Encapsulation.** Forms never see a `DbContext`. They only know the services, which they receive through `AppServices` in the constructor.

**Generics.** `JournalForm` shows three kinds of records but has only one add, one edit and one delete handler. `JournalSection<TRecord, TRow>` contains the difference.

## 4. Data handling

1. **Load.** A page calls a service, for example `HiveService.SearchAsync`. The service reads with LINQ and returns flat DTO rows such as `HiveRow`.
2. **Show.** `RecordGrid.ShowRows` puts them into a `SortableBindingList` and binds it to the table. Sorting and the selected row survive a refresh.
3. **Edit.** The page loads a fresh copy of the object and gives it to an edit window. If the user cancels, the table has not changed.
4. **Save.** The service validates and stores. Then the page loads its rows again.

Decisions worth knowing:

- **Short-lived contexts.** Each operation opens its own `HiveLogContext`. No old data stays in memory, and two operations never share a context, which EF Core does not allow.
- **Migrations.** `Database.Migrate()` creates the tables on the first start and can update them in later versions.
- **Text comparison in C#.** SQLite ignores upper and lower case only for A-Z. To make "šar" find "Šar", the text search runs in C#.
- **Safe files.** `SafeFile` writes to a temporary file and then renames it, so a crash cannot leave half a file.
- **Import is all or nothing.** The file is checked with the same rules as normal input. Then everything is replaced in one transaction.

## 5. Event-driven workflow

Example: the user types in the search box.

| Step | Event or method | What happens |
|---|---|---|
| 1 | `searchInput_TextChanged` | Restarts a 250 ms timer, so not every letter starts a search |
| 2 | `searchTimer_Tick` | Stops the timer and calls `SearchAsync` |
| 3 | `await services.Hives.SearchAsync(...)` | The query runs in the background; the window stays usable |
| 4 | back on the UI thread | If a newer search has started, the old result is thrown away |
| 5 | `hiveGrid.ShowRows(hives)` | The table shows the result |

Other events in use: `Load` (open the database), `CheckedChanged` (navigation), `SelectedIndexChanged` (filters, year), `Click`, `FormClosing` (save settings), `Paint` and `MouseMove` (chart), and two of our own: `RecordGrid.RowActivated` and `PageBase.StatusChanged`.

## 6. Keeping the window responsive

`Database.RunAsync` uses `Task.Run`, because the SQLite driver has no real asynchronous mode. `await` returns to the UI thread afterwards, so controls can be changed safely.

`ActionRunner` runs every button action. It ignores a second click while the first is running, shows the wait cursor, and turns exceptions into messages. When the user chooses another apiary, a `CancellationTokenSource` cancels the old weather request.

## 7. Errors

| Level | Example | Result |
|---|---|---|
| Wrong input | Empty hive code | `InvalidInputException`; the edit window marks the field |
| Expected problem | No internet, file open in Excel | A friendly message; the program continues |
| Damaged database | File cannot be opened | The user can start with a new file; the old one is kept |
| Unexpected | A programming mistake | `Application.ThreadException` shows a message and writes `errors.log` |

## 8. Tests

Run them with `dotnet test`. Each database test works with its own temporary file. The tests cover validation, the waiting time rule at its exact limits, warnings, search, statistics, damaged import files, and weather answers from a fake server. Some run with Macedonian number format to make sure that `41.9` never becomes `41,9` in a web address or CSV file.
