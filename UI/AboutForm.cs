namespace MicMonitorToggle;

internal sealed class AboutForm : Form
{
    public AboutForm()
    {
        Text=LanguageText.Get("about"); FormBorderStyle=FormBorderStyle.None; ClientSize=new Size(400,270); BackColor=Palette.Base; ForeColor=Palette.Text;
        Region=MonitorForm.CreateRoundedRegion(Width,Height,24);
        Controls.Add(new IconBadge { Location=new Point(28,26),Size=new Size(52,52),BackColor=Color.Transparent });
        Controls.Add(new Label { Text="MIC MONITOR",Location=new Point(96,28),AutoSize=true,Font=new Font("Segoe UI Variable",14f,FontStyle.Bold),ForeColor=Palette.Text,BackColor=Color.Transparent });
        Controls.Add(new Label { Text=LanguageText.Get("aboutDesc"),Location=new Point(28,105),Size=new Size(340,48),Font=new Font("Segoe UI Variable",10f),ForeColor=Palette.Muted,BackColor=Color.Transparent });
        Controls.Add(new Label { Text=LanguageText.Get("createdBy"),Location=new Point(28,174),AutoSize=true,Font=new Font("Segoe UI Variable",8.5f),ForeColor=Palette.Subtle,BackColor=Color.Transparent });
        var link=new LinkLabel { Text="Szelestey ↗",Location=new Point(28,195),AutoSize=true,Font=new Font("Segoe UI Variable",10f,FontStyle.Bold),LinkColor=Palette.Lilac,ActiveLinkColor=Palette.White,BackColor=Color.Transparent };
        link.LinkClicked+=(_,_)=>Process.Start(new ProcessStartInfo("https://github.com/VictorSzelestey"){UseShellExecute=true}); Controls.Add(link);
        var close=new GlassButton(LanguageText.Get("done")) { Location=new Point(268,208),Size=new Size(100,38) }; close.Click+=(_,_)=>Close(); Controls.Add(close);
    }
    protected override void OnPaintBackground(PaintEventArgs e) { using var b=new LinearGradientBrush(ClientRectangle,Color.FromArgb(23,18,39),Color.FromArgb(10,10,20),45); e.Graphics.FillRectangle(b,ClientRectangle); }
    protected override void OnPaint(PaintEventArgs e) { base.OnPaint(e); using var p=new Pen(Color.FromArgb(42,255,255,255)); e.Graphics.DrawRoundedRectangle(p,new Rectangle(0,0,Width-1,Height-1),24); }
}
