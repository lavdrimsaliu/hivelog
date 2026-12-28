using System.ComponentModel;

namespace HiveLog.App.Controls;

/// <summary>
/// A BindingList that a DataGridView can sort. The standard BindingList does not support
/// sorting, so clicking a column header would do nothing.
/// </summary>
public class SortableBindingList<T>(IList<T> items) : BindingList<T>(items)
{
    private PropertyDescriptor? sortProperty;
    private ListSortDirection sortDirection;

    protected override bool SupportsSortingCore => true;
    protected override bool IsSortedCore => sortProperty is not null;
    protected override PropertyDescriptor? SortPropertyCore => sortProperty;
    protected override ListSortDirection SortDirectionCore => sortDirection;

    protected override void ApplySortCore(PropertyDescriptor property, ListSortDirection direction)
    {
        sortProperty = property;
        sortDirection = direction;

        var sorted = direction == ListSortDirection.Ascending
            ? Items.OrderBy(item => property.GetValue(item), Comparer<object?>.Default).ToList()
            : Items.OrderByDescending(item => property.GetValue(item), Comparer<object?>.Default).ToList();
        for (var i = 0; i < sorted.Count; i++)
            Items[i] = sorted[i];

        OnListChanged(new ListChangedEventArgs(ListChangedType.Reset, -1));
    }

    protected override void RemoveSortCore() => sortProperty = null;
}
