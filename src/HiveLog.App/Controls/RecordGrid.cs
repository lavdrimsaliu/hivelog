using System.ComponentModel;
using HiveLog.App.Infrastructure;
using HiveLog.Core.Dtos;

namespace HiveLog.App.Controls;

/// <summary>
/// The read-only table used on every page. It adds to DataGridView: sorting, one common look,
/// a text when there is nothing to show, and remembering the selected row after a refresh.
/// </summary>
public class RecordGrid : DataGridView, IThemed
{
    private static readonly string[] WideColumns = ["Notes", "Warnings", "Advice"];

    public RecordGrid()
    {
        DoubleBuffered = true; // Prevents flickering while scrolling.
        ReadOnly = true;
        AllowUserToAddRows = false;
        AllowUserToDeleteRows = false;
        AllowUserToResizeRows = false;
        MultiSelect = false;
        RowHeadersVisible = false;
        SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        BorderStyle = BorderStyle.None;
        CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        EnableHeadersVisualStyles = false;
        StandardTab = true; // The Tab key leaves the table instead of walking through every cell.
    }

    /// <summary>The user double-clicked a row or pressed Enter on it.</summary>
    public event EventHandler? RowActivated;

    /// <summary>Shown in the middle of the table when it has no rows.</summary>
    [DefaultValue("")]
    public string EmptyText { get; set; } = "";

    [DefaultValue(true)]
    public bool AllowSorting { get; set; } = true;

    /// <summary>Database id of the selected row, or null when nothing is selected.</summary>
    [Browsable(false)]
    public int? SelectedId => (CurrentRow?.DataBoundItem as ITableRow)?.Id;

    /// <summary>Shows new rows and keeps the sorting and the selected row of the user.</summary>
    public void ShowRows<T>(IReadOnlyList<T> rows)
    {
        var previousId = SelectedId;
        var sortedColumn = SortedColumn?.Name;
        var sortDirection = SortOrder == SortOrder.Descending ? ListSortDirection.Descending : ListSortDirection.Ascending;

        DataSource = new SortableBindingList<T>(rows.ToList());
        foreach (DataGridViewColumn column in Columns)
            FormatColumn(column);
        SetColumnWidths();

        if (sortedColumn is not null && Columns[sortedColumn] is { } columnToSort)
            Sort(columnToSort, sortDirection);
        SelectRow(previousId);
        if (SelectedId is null)
            ClearSelection(); // These rows are only for reading, so do not highlight one.
        Invalidate();
    }

    private void FormatColumn(DataGridViewColumn column)
    {
        column.SortMode = AllowSorting ? DataGridViewColumnSortMode.Automatic : DataGridViewColumnSortMode.NotSortable;

        var type = Nullable.GetUnderlyingType(column.ValueType!) ?? column.ValueType;
        if (type == typeof(double))
            column.DefaultCellStyle.Format = "0.0";
        else if (type == typeof(DateOnly))
            column.DefaultCellStyle.Format = "dd.MM.yyyy";

        if (type == typeof(double) || type == typeof(int))
        {
            column.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            column.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        }
    }

    /// <summary>Columns are as wide as their content, and the text column takes the rest of the space.</summary>
    private void SetColumnWidths()
    {
        if (!Columns.Cast<DataGridViewColumn>().Any(IsWide))
            return; // Without a text column all columns share the space equally.
        foreach (DataGridViewColumn column in Columns)
        {
            column.MinimumWidth = LogicalToDeviceUnits(IsWide(column) ? 120 : 50);
            column.AutoSizeMode = IsWide(column) ? DataGridViewAutoSizeColumnMode.Fill : DataGridViewAutoSizeColumnMode.AllCells;
        }
    }

    private static bool IsWide(DataGridViewColumn column) => WideColumns.Contains(column.Name);

    private void SelectRow(int? id)
    {
        var row = Rows.Cast<DataGridViewRow>().FirstOrDefault(r => (r.DataBoundItem as ITableRow)?.Id == id && id is not null);
        if (row is not null)
            CurrentCell = row.Cells.Cast<DataGridViewCell>().First(cell => cell.Visible);
    }

    protected override void OnCellDoubleClick(DataGridViewCellEventArgs e)
    {
        base.OnCellDoubleClick(e);
        if (e.RowIndex >= 0) // -1 is the header.
            RowActivated?.Invoke(this, EventArgs.Empty);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter && CurrentRow is not null)
        {
            e.Handled = true;
            RowActivated?.Invoke(this, EventArgs.Empty);
            return;
        }
        base.OnKeyDown(e);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        if (RowCount == 0 && EmptyText != "")
            TextRenderer.DrawText(e.Graphics, EmptyText, Font, ClientRectangle, Theme.Current.MutedText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
    }

    public void ApplyTheme(Palette palette)
    {
        BackgroundColor = palette.Surface;
        GridColor = palette.Border;
        ColumnHeadersHeight = LogicalToDeviceUnits(34);
        RowTemplate.Height = LogicalToDeviceUnits(30);

        DefaultCellStyle.BackColor = palette.Surface;
        DefaultCellStyle.ForeColor = palette.Text;
        DefaultCellStyle.SelectionBackColor = palette.Selection;
        DefaultCellStyle.SelectionForeColor = palette.Text;
        DefaultCellStyle.Padding = new Padding(LogicalToDeviceUnits(4), 0, LogicalToDeviceUnits(4), 0);

        ColumnHeadersDefaultCellStyle.BackColor = palette.Surface;
        ColumnHeadersDefaultCellStyle.SelectionBackColor = palette.Surface;
        ColumnHeadersDefaultCellStyle.ForeColor = palette.MutedText;
        ColumnHeadersDefaultCellStyle.SelectionForeColor = palette.MutedText;
        ColumnHeadersDefaultCellStyle.Padding = DefaultCellStyle.Padding;
        ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
    }
}
