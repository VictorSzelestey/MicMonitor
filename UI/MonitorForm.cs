namespace MicMonitorToggle;

internal sealed class MonitorForm : Form
{
    private readonly Label _state = new();
    private readonly Label _device = new();
    private readonly Label _subtitle = new();
    private readonly Label _micCaption = new();
    private readonly Label _hint = new();
    private readonly LinkLabel _donationLink = new();
    private readonly GlassButton _toggle = new("Toggle monitoring");
    private readonly System.Windows.Forms.Timer _timer = new() { Interval = 1800 };
    private readonly NotifyIcon _tray;
    private bool _allowClose, _pgUpHeld;
    private IntPtr _hook;
    private readonly LowLevelKeyboardProc _hookProc;
    private readonly ContextMenuStrip _trayMenu = new();

    public MonitorForm(bool startHidden)
    {
        _hookProc = KeyboardProc;
        Text = "Mic Monitor";
        FormBorderStyle = FormBorderStyle.None;
        StartPosition = FormStartPosition.CenterScreen;
        ClientSize = new Size(480, 560);
        MinimumSize = new Size(440, 520);
        BackColor = Palette.Base;
        ForeColor = Palette.Text;
        Font = new Font("Segoe UI Variable", 10f);
        DoubleBuffered = true;
        Region = CreateRoundedRegion(ClientSize.Width, ClientSize.Height, 28);
        Resize += (_, _) => Region = CreateRoundedRegion(Width, Height, 28);

        var top = new GlassHeader { Dock = DockStyle.Top, Height = 68, BackColor = Color.Transparent };
        var logo = new IconBadge { Location = new Point(24, 16), Size = new Size(38, 38), BackColor = Color.Transparent };
        var appTitle = new Label { Text = "MIC MONITOR", Font = new Font("Segoe UI Variable", 10f, FontStyle.Bold), ForeColor = Palette.Muted, AutoSize = true, Location = new Point(74, 16), BackColor = Color.Transparent };
        _subtitle.Text = LanguageText.Get("live"); _subtitle.Font = new Font("Segoe UI Variable", 9f); _subtitle.ForeColor = Palette.Subtle; _subtitle.AutoSize = true; _subtitle.Location = new Point(74, 36); _subtitle.BackColor = Color.Transparent;
        var settings = SmallButton("⚙", "Settings", (_, _) => OpenSettings());
        settings.Location = new Point(374, 16);
        settings.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        var about = SmallButton("i", "About", (_, _) => new AboutForm { StartPosition = FormStartPosition.CenterParent }.ShowDialog(this));
        about.Location = new Point(422, 16);
        about.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        top.Controls.AddRange([logo, appTitle, _subtitle]);
        top.MouseDown += DragWindow;

        var card = new GlassCard { Location = new Point(24, 86), Size = new Size(432, 346), Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right };
        var micIcon = new IconBadge { Location = new Point(32, 30), Size = new Size(54, 54), BackColor = Color.Transparent };
        _micCaption.Text = LanguageText.Get("input"); _micCaption.AutoSize = true; _micCaption.Font = new Font("Segoe UI Variable", 8.5f, FontStyle.Bold); _micCaption.ForeColor = Palette.Subtle; _micCaption.Location = new Point(106, 31); _micCaption.BackColor = Color.Transparent;
        _device.Text = "Finding microphone…";
        _device.Location = new Point(106, 52); _device.Size = new Size(284, 28); _device.AutoEllipsis = true;
        _device.Font = new Font("Segoe UI Variable", 12f, FontStyle.Bold); _device.ForeColor = Palette.Text; _device.BackColor = Color.Transparent;

        var orb = new StatusOrb { Location = new Point(176, 112), Size = new Size(80, 80), BackColor = Color.Transparent };
        _state.Text = LanguageText.Get("checking"); _state.AutoSize = false; _state.TextAlign = ContentAlignment.MiddleCenter;
        _state.Location = new Point(24, 206); _state.Size = new Size(384, 30); _state.Font = new Font("Segoe UI Variable", 11f, FontStyle.Regular);
        _state.ForeColor = Palette.Text; _state.BackColor = Color.Transparent;
        _toggle.Location = new Point(58, 254); _toggle.Size = new Size(316, 56); _toggle.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        _toggle.Click += (_, _) => ToggleMonitoring();
        _hint.Text = LanguageText.Get("pgupHint"); _hint.AutoSize = false; _hint.TextAlign = ContentAlignment.MiddleCenter;
        _hint.Location = new Point(20, 320); _hint.Size = new Size(392, 20); _hint.Font = new Font("Segoe UI Variable", 9f); _hint.ForeColor = Palette.Subtle; _hint.BackColor = Color.Transparent;
        card.Controls.AddRange([micIcon, _micCaption, _device, orb, _state, _toggle, _hint]);

        var footer = new GlassCard { Location = new Point(24, 448), Size = new Size(432, 76), Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right };
        _donationLink.Text = LanguageText.Get("supportCreator"); _donationLink.AutoSize = true; _donationLink.Location = new Point(20, 24); _donationLink.LinkColor = Palette.Lilac; _donationLink.ActiveLinkColor = Palette.White; _donationLink.Font = new Font("Segoe UI Variable", 9f); _donationLink.BackColor = Color.Transparent;
        _donationLink.LinkClicked += (_, _) => OpenDonations();
        var footerAbout = new LinkLabel { Text = "Szelestey ↗", AutoSize = true, Location = new Point(332, 24), LinkColor = Palette.Lilac, ActiveLinkColor = Palette.White, Font = new Font("Segoe UI Variable", 9f), BackColor = Color.Transparent };
        footerAbout.LinkClicked += (_, _) => OpenProfile();
        footer.Controls.AddRange([_donationLink, footerAbout]);
        Controls.AddRange([top, card, footer, settings, about]);
        settings.BringToFront(); about.BringToFront();

        _trayMenu.Items.Add(LanguageText.Get("trayOpen"), null, (_, _) => RestoreFromTray());
        _trayMenu.Items.Add(LanguageText.Get("trayExit"), null, (_, _) => { _allowClose = true; Close(); });
        _tray = new NotifyIcon { Text = "Mic Monitor", Icon = Icon.ExtractAssociatedIcon(Application.ExecutablePath) ?? CreateAppIcon(), ContextMenuStrip = _trayMenu, Visible = true };
        _tray.DoubleClick += (_, _) => RestoreFromTray();
        Load += (_, _) =>
        {
            _hook = SetWindowsHookEx(13, _hookProc, GetModuleHandle(IntPtr.Zero), 0);
            ApplyLanguage();
            RefreshState();
            if (startHidden) HideToTray();
        };
        _timer.Tick += (_, _) => RefreshState();
        _timer.Start();
        FormClosing += (_, e) => { if (!_allowClose) { e.Cancel = true; HideToTray(); } };
        FormClosed += (_, _) => { _timer.Dispose(); AudioMonitor.Stop(); if (_hook != IntPtr.Zero) UnhookWindowsHookEx(_hook); _tray.Visible = false; _tray.Dispose(); _trayMenu.Dispose(); };
    }

    protected override void OnPaintBackground(PaintEventArgs e)
    {
        using var background = new LinearGradientBrush(ClientRectangle, Color.FromArgb(19, 17, 34), Color.FromArgb(8, 9, 18), 42f);
        e.Graphics.FillRectangle(background, ClientRectangle);
        using var glow = new SolidBrush(Color.FromArgb(24, 139, 94, 238));
        e.Graphics.FillEllipse(glow, Width - 240, -170, 390, 350);
        using var glow2 = new SolidBrush(Color.FromArgb(15, 71, 179, 255));
        e.Graphics.FillEllipse(glow2, -180, Height - 240, 340, 300);
    }

    private void OpenSettings()
    {
        using var form = new SettingsForm();
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            string previousDeviceId = Program.Settings.MicrophoneId;
            bool wasMonitoring = AudioMonitor.IsRunningFor(previousDeviceId) || WindowsAudioListen.GetListenState(previousDeviceId) == true;
            if (previousDeviceId != form.Result.MicrophoneId)
            {
                AudioMonitor.Stop(previousDeviceId);
                if (WindowsAudioListen.GetListenState(previousDeviceId) == true)
                    WindowsAudioListen.SetListenState(previousDeviceId, false);
            }
            Program.Settings = form.Result;
            Program.Settings.Save();
            if (wasMonitoring && previousDeviceId != Program.Settings.MicrophoneId)
                SetMonitoring(true);
            ApplyLanguage();
            RefreshState();
        }
    }

    private void ApplyLanguage()
    {
        _subtitle.Text = LanguageText.Get("live");
        _micCaption.Text = LanguageText.Get("input");
        _hint.Text = LanguageText.Get("pgupHint");
        _donationLink.Text = LanguageText.Get("supportCreator");
        _trayMenu.Items[0].Text = LanguageText.Get("trayOpen");
        _trayMenu.Items[1].Text = LanguageText.Get("trayExit");
    }

    private void ToggleMonitoring()
    {
        try
        {
            string id = Program.Settings.MicrophoneId;
            bool current = WindowsAudioListen.GetListenState(id) ?? AudioMonitor.IsRunningFor(id);
            SetMonitoring(!current);
        }
        catch (Exception) { _state.Text = LanguageText.Get("switchError"); }
    }

    private void SetMonitoring(bool enabled)
    {
        _toggle.Enabled = false;
        try
        {
            string id = Program.Settings.MicrophoneId;
            if (WindowsAudioListen.GetListenState(id) is null)
            {
                if (enabled) AudioMonitor.Start(id);
                else AudioMonitor.Stop(id);
            }
            else
            {
                AudioMonitor.Stop(id);
                WindowsAudioListen.SetListenState(id, enabled);
            }
            RefreshState();
            try { CuePlayer.Play(Program.Settings); }
        catch (Exception) { _state.Text = LanguageText.Get("cueError"); }
        }
        catch (Exception) { _state.Text = LanguageText.Get("updateError"); }
        finally { _toggle.Enabled = true; }
    }

    private void RefreshState()
    {
        try
        {
            var devices = WindowsAudioListen.ListMicrophones();
            var chosen = devices.FirstOrDefault(d => d.Id == Program.Settings.MicrophoneId)
                ?? devices.FirstOrDefault(d => d.Name.Contains("Fifine K658", StringComparison.OrdinalIgnoreCase))
                ?? devices.FirstOrDefault();
            if (chosen is null) { _device.Text = LanguageText.Get("noDevice"); _state.Text = LanguageText.Get("connectMic"); _toggle.Enabled = false; return; }
            if (Program.Settings.MicrophoneId != chosen.Id) { Program.Settings.MicrophoneId = chosen.Id; Program.Settings.Save(); }
            _device.Text = chosen.Name;
            bool active = WindowsAudioListen.GetListenState(chosen.Id) ?? AudioMonitor.IsRunningFor(chosen.Id);
            _state.Text = active ? LanguageText.Get("monitorOn") : LanguageText.Get("monitorOff");
            _toggle.Text = active ? LanguageText.Get("toggleOff") : LanguageText.Get("toggleOn");
            _toggle.Enabled = true; _toggle.IsOn = active;
        }
        catch { _state.Text = LanguageText.Get("readError"); _toggle.Enabled = false; }
    }

    private void OpenProfile()
    {
        Process.Start(new ProcessStartInfo("https://github.com/VictorSzelestey") { UseShellExecute = true });
    }

    private void OpenDonations()
    {
        Process.Start(new ProcessStartInfo("https://www.donationalerts.com/r/victorszelestey") { UseShellExecute = true });
    }

    private static Button SmallButton(string text, string hint, EventHandler action)
    {
        var button = new Button { Text = text, Size = new Size(38, 38), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(45, 37, 59), ForeColor = Palette.Text, Font = new Font("Segoe UI Variable", 13f), AccessibleName = hint, TabStop = true };
        button.FlatAppearance.BorderColor = Color.FromArgb(54, 255, 255, 255); button.FlatAppearance.BorderSize = 1;
        button.FlatAppearance.MouseOverBackColor = Color.FromArgb(74, 62, 94); button.Click += action; return button;
    }

    private void DragWindow(object? sender, MouseEventArgs e)
    {
        if (e.Button != MouseButtons.Left) return;
        ReleaseCapture(); SendMessage(Handle, 0xA1, (IntPtr)2, IntPtr.Zero);
    }
    private void HideToTray() { Hide(); ShowInTaskbar = false; }
    private void RestoreFromTray() { ShowInTaskbar = true; Show(); WindowState = FormWindowState.Normal; Activate(); }
    protected override void WndProc(ref Message m) { if (m.Msg == Program.ShowFromTrayMessage) { RestoreFromTray(); return; } base.WndProc(ref m); }

    private IntPtr KeyboardProc(int code, IntPtr wParam, IntPtr lParam)
    {
        if (code >= 0)
        {
            var data = Marshal.PtrToStructure<KeyboardHookData>(lParam);
            int message = wParam.ToInt32();
            if (data.VirtualKey == 0x21)
            {
                if (message is 0x0101 or 0x0105) { _pgUpHeld = false; return (IntPtr)1; }
                if (message is 0x0100 or 0x0104)
                {
                    if (!_pgUpHeld) { _pgUpHeld = true; try { BeginInvoke(new Action(ToggleMonitoring)); } catch (InvalidOperationException) { } }
                    return (IntPtr)1;
                }
            }
        }
        return CallNextHookEx(_hook, code, wParam, lParam);
    }

    internal static Region CreateRoundedRegion(int width, int height, int radius)
    {
        IntPtr handle = CreateRoundRectRgn(0, 0, width, height, radius * 2, radius * 2);
        try { return Region.FromHrgn(handle); } finally { DeleteObject(handle); }
    }
    private void ApplyAcrylic()
    {
        var data = new AccentPolicy { AccentState = 4, GradientColor = unchecked((int)0xD4110D1D) };
        IntPtr memory = Marshal.AllocHGlobal(Marshal.SizeOf<AccentPolicy>());
        try
        {
            Marshal.StructureToPtr(data, memory, false);
            var attribute = new WindowCompositionAttributeData { Attribute = 19, Data = memory, SizeOfData = Marshal.SizeOf<AccentPolicy>() };
            SetWindowCompositionAttribute(Handle, ref attribute);
        }
        catch { }
        finally { Marshal.FreeHGlobal(memory); }
    }

    private static Icon CreateAppIcon()
    {
        using var bitmap = new Bitmap(64, 64);
        using Graphics g = Graphics.FromImage(bitmap);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        using var background = new SolidBrush(Color.FromArgb(23, 18, 36));
        using var tile = GlassCard.RoundRect(new Rectangle(4, 4, 56, 56), 17);
        using var tileFill = new LinearGradientBrush(new Rectangle(4, 4, 56, 56), Color.FromArgb(64, 50, 93), Color.FromArgb(35, 29, 53), 45f);
        using var pen = new Pen(Color.FromArgb(212, 177, 255), 3f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
        g.Clear(Color.Transparent); g.FillPath(background, tile); g.FillPath(tileFill, tile);
        using var outline = new Pen(Color.FromArgb(140, 191, 157, 255), 1.4f); g.DrawPath(outline, tile);
        g.DrawRoundedRectangle(pen, new Rectangle(25, 14, 14, 25), 7);
        g.DrawArc(pen, 18, 19, 28, 27, 0, 180);
        g.DrawLine(pen, 32, 47, 32, 52); g.DrawLine(pen, 25, 54, 39, 54);
        IntPtr h = bitmap.GetHicon(); try { return (Icon)Icon.FromHandle(h).Clone(); } finally { DestroyIcon(h); }
    }
    private delegate IntPtr LowLevelKeyboardProc(int code, IntPtr wParam, IntPtr lParam);
    [StructLayout(LayoutKind.Sequential)] private struct KeyboardHookData { public uint VirtualKey, ScanCode, Flags, Time; public UIntPtr ExtraInfo; }
    [StructLayout(LayoutKind.Sequential)] private struct AccentPolicy { public int AccentState, AccentFlags, GradientColor, AnimationId; }
    [StructLayout(LayoutKind.Sequential)] private struct WindowCompositionAttributeData { public int Attribute; public IntPtr Data; public int SizeOfData; }
    [DllImport("user32.dll", SetLastError = true)] private static extern IntPtr SetWindowsHookEx(int id, LowLevelKeyboardProc callback, IntPtr module, uint thread);
    [DllImport("user32.dll", SetLastError = true)] private static extern bool UnhookWindowsHookEx(IntPtr hook);
    [DllImport("user32.dll")] private static extern IntPtr CallNextHookEx(IntPtr hook, int code, IntPtr wParam, IntPtr lParam);
    [DllImport("kernel32.dll", CharSet = CharSet.Auto)] private static extern IntPtr GetModuleHandle(IntPtr name);
    [DllImport("user32.dll")] private static extern bool ReleaseCapture();
    [DllImport("user32.dll", CharSet = CharSet.Auto)] private static extern IntPtr SendMessage(IntPtr hwnd, int msg, IntPtr wParam, IntPtr lParam);
    [DllImport("user32.dll")] private static extern int SetWindowCompositionAttribute(IntPtr hwnd, ref WindowCompositionAttributeData data);
    [DllImport("gdi32.dll")] private static extern IntPtr CreateRoundRectRgn(int left, int top, int right, int bottom, int width, int height);
    [DllImport("gdi32.dll")] private static extern bool DeleteObject(IntPtr handle);
    [DllImport("user32.dll")] private static extern bool DestroyIcon(IntPtr handle);
}
