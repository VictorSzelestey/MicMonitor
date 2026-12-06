namespace MicMonitorToggle;

internal sealed class GlassCard : Panel
{
    public GlassCard()
    {
        DoubleBuffered = true;
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        BackColor = Color.Transparent;
    }
    protected override void OnPaintBackground(PaintEventArgs e)
    {
        base.OnPaintBackground(e);
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(0, 0, Width - 1, Height - 1);
        using var path = RoundRect(rect, 24);
        using var fill = new LinearGradientBrush(rect, Color.FromArgb(43, 255, 255, 255), Color.FromArgb(17, 255, 255, 255), 90f);
        using var border = new Pen(Color.FromArgb(70, 255, 255, 255));
        e.Graphics.FillPath(fill, path); e.Graphics.DrawPath(border, path);
        using var sheen = new Pen(Color.FromArgb(32, 255, 255, 255));
        e.Graphics.DrawLine(sheen, 28, 2, Width - 30, 2);
    }
    internal static GraphicsPath RoundRect(Rectangle r, int radius)
    {
        var p = new GraphicsPath(); int d = radius * 2;
        p.AddArc(r.X, r.Y, d, d, 180, 90); p.AddArc(r.Right - d, r.Y, d, d, 270, 90);
        p.AddArc(r.Right - d, r.Bottom - d, d, d, 0, 90); p.AddArc(r.X, r.Bottom - d, d, d, 90, 90); p.CloseFigure(); return p;
    }
}

internal sealed class GlassHeader : Panel
{
    public GlassHeader() => SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint, true);
}

internal sealed class GlassButton : Button
{
    public bool IsOn { get; set; }
    public GlassButton(string text)
    {
        SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
        Text = text; FlatStyle = FlatStyle.Flat; UseVisualStyleBackColor = false; BackColor = Color.Transparent; ForeColor = Palette.Text;
        Font = new Font("Segoe UI Variable", 11f, FontStyle.Bold); FlatAppearance.BorderSize = 0; Cursor = Cursors.Hand;
        Resize += (_, _) => UpdateShape();
    }
    private void UpdateShape()
    {
        if (Width < 2 || Height < 2) return;
        using var shape = GlassCard.RoundRect(new Rectangle(0, 0, Width, Height), Math.Min(18, Height / 2));
        Region = new Region(shape);
    }
    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var rect = new Rectangle(1, 1, Width - 3, Height - 3);
        using var path = GlassCard.RoundRect(rect, Math.Min(18, Height / 2));
        Color c1 = IsOn ? Color.FromArgb(111, 66, 177) : Color.FromArgb(113, 81, 209);
        Color c2 = IsOn ? Color.FromArgb(67, 55, 126) : Color.FromArgb(66, 91, 178);
        using var fill = new LinearGradientBrush(rect, c1, c2, 0f);
        using var border = new Pen(Color.FromArgb(130, 206, 170, 255));
        e.Graphics.FillPath(fill, path); e.Graphics.DrawPath(border, path);
        TextRenderer.DrawText(e.Graphics, Text, Font, rect, ForeColor, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
    }
}

internal sealed class IconBadge : Control
{
    public IconBadge() => SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var r = new Rectangle(1, 1, Width - 3, Height - 3);
        using var bg = new LinearGradientBrush(r, Color.FromArgb(90, 120, 74, 210), Color.FromArgb(55, 56, 121, 190), 45f);
        using var path = GlassCard.RoundRect(r, Math.Min(16, Width / 3));
        using var outline = new Pen(Color.FromArgb(95, 220, 195, 255));
        e.Graphics.FillPath(bg, path); e.Graphics.DrawPath(outline, path);
        float s = Math.Min(Width, Height) / 38f;
        using var p = new Pen(Color.FromArgb(240, 238, 255), Math.Max(1.7f, 2f * s));
        e.Graphics.DrawRoundedRectangle(p, new RectangleF(Width*.39f, Height*.19f, Width*.22f, Height*.43f), Width*.11f);
        e.Graphics.DrawArc(p, Width*.27f, Height*.31f, Width*.46f, Height*.43f, 0, 180);
        e.Graphics.DrawLine(p, Width*.5f, Height*.75f, Width*.5f, Height*.84f);
        e.Graphics.DrawLine(p, Width*.39f, Height*.86f, Width*.61f, Height*.86f);
    }
}

internal sealed class StatusOrb : Control
{
    public StatusOrb() => SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var r = new Rectangle(3, 3, Width-7, Height-7);
        using var glow = new SolidBrush(Color.FromArgb(35, 171, 114, 255)); e.Graphics.FillEllipse(glow, r);
        r.Inflate(-8, -8);
        using var fill = new LinearGradientBrush(r, Color.FromArgb(85, 140, 108, 215), Color.FromArgb(40, 56, 104, 170), 45f);
        using var outline = new Pen(Color.FromArgb(110, 228, 205, 255)); e.Graphics.FillEllipse(fill, r); e.Graphics.DrawEllipse(outline, r);
        using var pen = new Pen(Palette.Lilac, 3f);
        e.Graphics.DrawRoundedRectangle(pen, new RectangleF(Width*.42f, Height*.28f, Width*.16f, Height*.35f), Width*.08f);
        e.Graphics.DrawArc(pen, Width*.32f, Height*.37f, Width*.36f, Height*.3f, 0, 180);
        e.Graphics.DrawLine(pen, Width*.5f, Height*.68f, Width*.5f, Height*.77f);
        e.Graphics.DrawLine(pen, Width*.41f, Height*.78f, Width*.59f, Height*.78f);
    }
}

internal sealed class StatusDot : Control
{
    public StatusDot() => SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.UserPaint | ControlStyles.OptimizedDoubleBuffer, true);
    protected override void OnPaint(PaintEventArgs e) { e.Graphics.SmoothingMode = SmoothingMode.AntiAlias; using var b = new SolidBrush(Palette.Lilac); e.Graphics.FillEllipse(b, 1, 1, Width-3, Height-3); }
}
