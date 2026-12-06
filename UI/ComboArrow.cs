namespace MicMonitorToggle;

internal sealed class ComboArrow : Control
{
    private readonly Action _open;
    public ComboArrow(Action open)
    {
        _open = open;
        SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        Cursor = Cursors.Hand; TabStop = false;
        Click += (_, _) => _open();
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        e.Graphics.Clear(Color.FromArgb(38, 32, 49));
        using var divider = new Pen(Color.FromArgb(75, 220, 207, 255));
        e.Graphics.DrawLine(divider, 0, 5, 0, Height - 6);
        using var arrow = new Pen(Palette.Muted, 1.8f);
        e.Graphics.DrawLines(arrow, [new PointF(8, 14), new PointF(12, 18), new PointF(16, 14)]);
    }
}
