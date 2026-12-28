using System.ComponentModel;
using System.Drawing.Drawing2D;
using HiveLog.App.Infrastructure;
using HiveLog.Core.Dtos;

namespace HiveLog.App.Controls;

/// <summary>A column chart painted by hand with GDI+. Shows the exact value when the mouse is over a column.</summary>
public class BarChart : Control, IThemed
{
    private const int GridLines = 4;

    private readonly ToolTip toolTip = new();
    private IReadOnlyList<ChartPoint> points = [];
    private int hoveredIndex = -1;

    public BarChart()
    {
        DoubleBuffered = true;
        ResizeRedraw = true;
    }

    [DefaultValue("")]
    public string Title { get; set; } = "";

    [DefaultValue("")]
    public string Unit { get; set; } = "";

    public void ShowPoints(IReadOnlyList<ChartPoint> newPoints)
    {
        points = newPoints;
        hoveredIndex = -1;
        // Screen readers cannot see the picture, so they get the same content as text.
        AccessibleRole = AccessibleRole.Chart;
        AccessibleName = $"{Title}: " + string.Join(", ", points.Select(Describe));
        Invalidate();
    }

    public void ApplyTheme(Palette palette)
    {
        BackColor = palette.Surface;
        ForeColor = palette.Text;
        Invalidate();
    }

    private string Describe(ChartPoint point) => $"{point.Label} {point.Value:0.0} {Unit}";

    /// <summary>The area between the axes.</summary>
    private Rectangle PlotArea => Rectangle.FromLTRB(
        LogicalToDeviceUnits(52), LogicalToDeviceUnits(56),
        Width - LogicalToDeviceUnits(16), Height - LogicalToDeviceUnits(34));

    /// <summary>The full-height strip that belongs to one column. It is also the hover area.</summary>
    private RectangleF SlotAt(int index)
    {
        var width = PlotArea.Width / (float)points.Count;
        return new RectangleF(PlotArea.Left + index * width, PlotArea.Top, width, PlotArea.Height);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);
        var palette = Theme.Current;
        var plot = PlotArea;
        using var titleFont = new Font(Font, FontStyle.Bold);
        TextRenderer.DrawText(e.Graphics, Title, titleFont,
            new Point(LogicalToDeviceUnits(12), LogicalToDeviceUnits(12)), palette.Text);

        if (plot.Width <= 0 || plot.Height <= 0)
            return;
        if (points.Count == 0 || points.All(p => p.Value <= 0))
        {
            TextRenderer.DrawText(e.Graphics, "No honey harvested in this period.", Font, plot, palette.MutedText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.WordBreak);
            return;
        }

        var highest = points.Max(p => p.Value);
        var axisEnd = RoundUp(highest / GridLines) * GridLines;
        DrawGrid(e.Graphics, plot, axisEnd, palette);
        for (var i = 0; i < points.Count; i++)
            DrawColumn(e.Graphics, i, axisEnd, showValue: points[i].Value == highest, palette);
    }

    private void DrawGrid(Graphics graphics, Rectangle plot, double axisEnd, Palette palette)
    {
        using var pen = new Pen(palette.Border);
        for (var line = 0; line <= GridLines; line++)
        {
            var y = plot.Bottom - plot.Height * line / GridLines;
            graphics.DrawLine(pen, plot.Left, y, plot.Right, y);
            var label = new Rectangle(0, y - Font.Height / 2, plot.Left - LogicalToDeviceUnits(6), Font.Height);
            TextRenderer.DrawText(graphics, $"{axisEnd * line / GridLines:0.##}", Font, label, palette.MutedText,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter);
        }
    }

    private void DrawColumn(Graphics graphics, int index, double axisEnd, bool showValue, Palette palette)
    {
        var slot = SlotAt(index);
        var width = Math.Min(LogicalToDeviceUnits(24), slot.Width * 0.7f);
        var height = (float)(points[index].Value / axisEnd * slot.Height);
        var column = new RectangleF(slot.Left + (slot.Width - width) / 2, slot.Bottom - height, width, height);

        if (height >= 1)
        {
            using var brush = new SolidBrush(index == hoveredIndex ? palette.Accent : palette.Bar);
            using var shape = RoundedTop(column, Math.Min(LogicalToDeviceUnits(4), height));
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.FillPath(brush, shape);
        }

        var label = Rectangle.Round(new RectangleF(slot.Left, slot.Bottom + LogicalToDeviceUnits(6), slot.Width, Font.Height));
        TextRenderer.DrawText(graphics, points[index].Label, Font, label, palette.MutedText,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPadding);

        if (showValue) // Only the highest column gets a number. The others show it on hover.
        {
            var text = $"{points[index].Value:0.0}";
            var size = TextRenderer.MeasureText(text, Font);
            TextRenderer.DrawText(graphics, text, Font,
                new Point((int)(slot.Left + (slot.Width - size.Width) / 2), (int)column.Top - size.Height), palette.Text);
        }
    }

    private static GraphicsPath RoundedTop(RectangleF box, float radius)
    {
        var path = new GraphicsPath();
        path.AddArc(box.Left, box.Top, radius * 2, radius * 2, 180, 90);
        path.AddArc(box.Right - radius * 2, box.Top, radius * 2, radius * 2, 270, 90);
        path.AddLine(box.Right, box.Bottom, box.Left, box.Bottom);
        path.CloseFigure();
        return path;
    }

    /// <summary>Rounds up to 1, 2, 2.5, 5 or 10 times a power of ten, so the axis has easy numbers.</summary>
    private static double RoundUp(double value)
    {
        var power = Math.Pow(10, Math.Floor(Math.Log10(value)));
        return new[] { 1, 2, 2.5, 5, 10 }.First(step => step * power >= value * 0.999999) * power;
    }

    protected override void OnMouseMove(MouseEventArgs e)
    {
        base.OnMouseMove(e);
        var index = Enumerable.Range(0, points.Count).FirstOrDefault(i => SlotAt(i).Contains(e.Location), -1);
        if (index == hoveredIndex)
            return;
        hoveredIndex = index;
        toolTip.SetToolTip(this, index < 0 ? null : Describe(points[index]));
        Invalidate();
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        base.OnMouseLeave(e);
        hoveredIndex = -1;
        Invalidate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
            toolTip.Dispose();
        base.Dispose(disposing);
    }
}
