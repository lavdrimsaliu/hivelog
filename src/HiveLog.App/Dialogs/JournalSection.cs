using HiveLog.App.Controls;
using HiveLog.Core.Dtos;
using HiveLog.Core.Models;
using HiveLog.Core.Services;

namespace HiveLog.App.Dialogs;

/// <summary>
/// One of the three tables in the journal window. The window works only with this base class
/// and does not need to know which kind of record is shown.
/// </summary>
public abstract class JournalSection
{
    public abstract Task ShowRowsAsync(RecordGrid grid, int hiveId);
    public abstract EditForm CreateAddForm(int hiveId);
    public abstract Task<EditForm?> CreateEditFormAsync(int recordId);
    public abstract Task DeleteAsync(int recordId);
}

public class JournalSection<TRecord, TRow>(
    RecordService<TRecord> service,
    Func<TRecord, TRow> toRow,
    Func<TRecord, EditForm> createForm) : JournalSection
    where TRecord : HiveRecord, new()
    where TRow : RecordRow
{
    public override async Task ShowRowsAsync(RecordGrid grid, int hiveId) =>
        grid.ShowRows((await service.GetForHiveAsync(hiveId)).Select(toRow).ToList());

    public override EditForm CreateAddForm(int hiveId) =>
        createForm(new TRecord { HiveId = hiveId, Date = DateOnly.FromDateTime(DateTime.Today) });

    public override async Task<EditForm?> CreateEditFormAsync(int recordId) =>
        await service.FindAsync(recordId) is { } record ? createForm(record) : null;

    public override Task DeleteAsync(int recordId) => service.DeleteAsync(recordId);
}
