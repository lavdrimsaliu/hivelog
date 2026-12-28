# HiveLog: User Guide

## 1. Start the program

You need Windows 10 or 11.

**With Visual Studio 2022 or newer** (workload ".NET desktop development"):

1. Open `HiveLog.sln`.
2. Right-click `HiveLog.App` and choose **Set as Startup Project**.
3. Press **F5**.

**With the command line** (needs the .NET 9 SDK):

```
dotnet run --project src/HiveLog.App
```

The database is created automatically on the first start.

## 2. First start

The program is empty at first. Press **Load sample data** to look around with an invented example, or start with your own first apiary.

![First start](images/first-start.png)

## 3. Dashboard

![Dashboard](images/dashboard.png)

- **Top row:** active hives, honey of this year, hives that need attention, and recent inspections.
- **Chart:** honey by month. Move the mouse over a column to see its exact value.
- **When to open the hives:** choose an apiary to see its forecast. "Yes, good day" means at least 15 °C, less than 1 mm of rain and wind up to 25 km/h.
- **Hives that need attention:** double-click a row to open the journal of that hive.

## 4. Apiaries

![Apiaries](images/apiaries.png)

**Add an apiary**

1. Press **Add**.
2. Enter a name and the nearest town as location.
3. Press **Find coordinates**. Latitude and longitude are filled in. You can also type them yourself.
4. Press **Save**.

![Apiary window](images/apiary-form.png)

**Edit:** double-click the row, or select it and press **Edit**.

**Delete:** select the row, press **Delete** and confirm. All hives of this apiary and their records are deleted too.

## 5. Hives

![Hives](images/hives.png)

**Add a hive**

1. Press **Add**.
2. Enter a short, unique code such as `V-01`, and choose the apiary and the hive type.
3. Enter the queen year and the installation date, then press **Save**.

If something is missing or wrong, the window stays open and says what to correct:

![Validation message](images/hive-error.png)

**Find hives**

- Type in **Search**. The table updates by itself.
- Combine it with **Apiary**, **Status** and **Only hives that need attention**.
- Click a column header to sort, and click again to reverse the order.
- **Clear filters** shows everything again.

![Filtered hives](images/hives-filtered.png)

If a hive was sold or lost, change its **Status** instead of deleting it. Its history then stays in the reports.

## 6. Journal of a hive

Select a hive and press **Open journal**, or double-click the hive.

![Journal](images/journal.png)

Choose **Inspections**, **Harvests** or **Treatments** at the top. **Add**, **Edit** and **Delete** work on the table you see.

| Record | What to enter |
|---|---|
| Inspection | Frames covered with bees, whether you saw the queen, and the mite count if you made a test |
| Harvest | Honey type and weight in kg (`12.5` and `12,5` both work) |
| Treatment | Product and its waiting time in days. Known products suggest a number; always check the label |

**Waiting time:** HiveLog does not accept a harvest while a treatment is still active.

![Waiting time](images/waiting-time.png)

## 7. Reports

![Reports](images/reports.png)

1. Choose a **Year**.
2. Choose **Compare by** apiary or honey type for the chart on the right.
3. Press **Save as TXT** for a readable report, or **Save as CSV** for a table that opens in Excel.

## 8. Backup & data

![Backup and data](images/data.png)

- **Export backup** saves everything to one JSON file.
- **Import backup** replaces all current data with a backup file. The file is checked first, and a wrong file changes nothing. Your current data is also saved to the data folder as `before-import-….json`.
- **Load sample data** replaces all current data with the example.
- **Open data folder** shows where your files are.

## 9. Dark theme and help

**Dark theme** at the bottom left changes the colours. **Help & about** explains all rules inside the program.

![Dark theme](images/dark-theme.png)

## 10. If something goes wrong

| Message | What to do |
|---|---|
| "No forecast. Please check the internet connection." | Everything else still works. Open the dashboard again when you are online |
| "The file could not be read or written." | Close the file in Excel, or choose another folder |
| "This is not a valid HiveLog backup file." | Choose a file that was made with **Export backup** |
| "The database could not be opened" | Choose **Yes** to start with a new database. The old file is kept, and you can import a backup |
