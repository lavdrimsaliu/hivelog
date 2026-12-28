using System.ComponentModel;
using HiveLog.App.Infrastructure;

namespace HiveLog.App.Controls;

/// <summary>A box with one important number: caption, value and a short explanation.</summary>
public partial class StatTile : UserControl
{
    public StatTile() => InitializeComponent();

    [DefaultValue("")]
    public string Caption
    {
        get => captionLabel.Text;
        set => captionLabel.Text = value;
    }

    public void ShowValue(string value, string detail)
    {
        valueLabel.Text = value;
        detailLabel.Text = detail;
        AccessibleName = $"{Caption}: {value}, {detail}";
    }
}
