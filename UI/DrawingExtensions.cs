namespace MicMonitorToggle;

internal static class DrawingExtensions
{
    public static void DrawRoundedRectangle(this Graphics g, Pen p, Rectangle r, int radius) { using var path = GlassCard.RoundRect(r, radius); g.DrawPath(p, path); }
    public static void DrawRoundedRectangle(this Graphics g, Pen p, RectangleF r, float radius)
    {
        float d = radius * 2; using var path = new GraphicsPath();
        path.AddArc(r.X, r.Y, d, d, 180, 90); path.AddArc(r.Right-d, r.Y, d, d, 270, 90);
        path.AddArc(r.Right-d, r.Bottom-d, d, d, 0, 90); path.AddArc(r.X, r.Bottom-d, d, d, 90, 90); path.CloseFigure(); g.DrawPath(p, path);
    }
}
