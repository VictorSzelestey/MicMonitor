namespace MicMonitorToggle;

internal sealed class SettingsForm : Form
{
    private readonly ComboBox _mic = new();
    private readonly ComboBox _cue = new();
    private readonly ComboBox _language = new();
    private readonly TextBox _custom = new();
    private readonly Label _settingsTitle = new();
    private readonly Label _languageLabel = new();
    private readonly Label _micLabel = new();
    private readonly Label _cueLabel = new();
    private readonly Button _browse;
    private readonly GlassButton _save;
    public AppSettings Result { get; private set; } = Program.Settings;
    private readonly List<MicrophoneItem> _devices = WindowsAudioListen.ListMicrophones();

    public SettingsForm()
    {
        Text = "Mic Monitor"; FormBorderStyle = FormBorderStyle.None; StartPosition = FormStartPosition.CenterParent;
        ClientSize = new Size(470, 500); BackColor = Palette.Base; ForeColor = Palette.Text; Font = new Font("Segoe UI Variable", 10f);
        Region = MonitorForm.CreateRoundedRegion(Width, Height, 24);
        var top = new GlassHeader { Dock = DockStyle.Top, Height = 66, BackColor = Color.Transparent };
        _settingsTitle.AutoSize = true; _settingsTitle.Location = new Point(26, 24); _settingsTitle.ForeColor = Palette.Muted; _settingsTitle.Font = new Font("Segoe UI Variable", 11f, FontStyle.Bold); _settingsTitle.BackColor = Color.Transparent;
        top.Controls.Add(_settingsTitle);
        var close = new Button { Text = "×", Location = new Point(420, 14), Size = new Size(34, 34), FlatStyle = FlatStyle.Flat, BackColor = Color.FromArgb(25, 21, 40), ForeColor = Palette.Muted, Font = new Font("Segoe UI Variable", 16f) };
        close.FlatAppearance.BorderSize=0; close.Click += (_,_) => Close(); top.Controls.Add(close);
        Controls.Add(top);

        var card = new GlassCard { Location = new Point(22, 78), Size = new Size(426, 330) };
        _languageLabel.AutoSize = true; _languageLabel.Location = new Point(20, 18); StyleField(_languageLabel); card.Controls.Add(_languageLabel);
        _language.DropDownStyle = ComboBoxStyle.DropDownList; _language.Location = new Point(20, 42); _language.Size = new Size(386, 34); StyleCombo(_language);
        _language.Items.AddRange(["English", "Magyar", "Русский", "Українська", "Polski", "Čeština"]);
        _language.SelectedIndex = Program.Settings.Language.ToLowerInvariant() switch { "hu" => 1, "ru" => 2, "uk" => 3, "pl" => 4, "cs" => 5, _ => 0 };
        _language.SelectedIndexChanged += (_, _) => ApplyLanguageToControls(); card.Controls.Add(_language);
        var languageArrow = new ComboArrow(() => _language.DroppedDown = true) { Location = new Point(382, 42), Size = new Size(24, 34) }; card.Controls.Add(languageArrow); languageArrow.BringToFront();

        _micLabel.AutoSize = true; _micLabel.Location = new Point(20, 88); StyleField(_micLabel); card.Controls.Add(_micLabel);
        _mic.DropDownStyle = ComboBoxStyle.DropDownList; _mic.Location = new Point(20, 112); _mic.Size = new Size(386, 34); StyleCombo(_mic);
        foreach (var d in _devices) _mic.Items.Add(d);
        int selected = _devices.FindIndex(d => d.Id == Program.Settings.MicrophoneId);
        if (selected < 0) selected = _devices.FindIndex(d => d.Name.Contains("Fifine K658", StringComparison.OrdinalIgnoreCase));
        if (selected >= 0) _mic.SelectedIndex = selected;
        card.Controls.Add(_mic);
        var microphoneArrow = new ComboArrow(() => _mic.DroppedDown = true) { Location = new Point(382, 112), Size = new Size(24, 34) }; card.Controls.Add(microphoneArrow); microphoneArrow.BringToFront();

        _cueLabel.AutoSize = true; _cueLabel.Location = new Point(20, 158); StyleField(_cueLabel); card.Controls.Add(_cueLabel);
        _cue.DropDownStyle = ComboBoxStyle.DropDownList; _cue.Location = new Point(20, 182); _cue.Size = new Size(386, 34); StyleCombo(_cue);
        _cue.Items.AddRange([LanguageText.Get("glassCue", SelectedLanguage), LanguageText.Get("noSound", SelectedLanguage), LanguageText.Get("customCue", SelectedLanguage)]);
        _cue.SelectedIndex = Program.Settings.CueMode switch { "off" => 1, "custom" => 2, _ => 0 };
        card.Controls.Add(_cue);
        var cueArrow = new ComboArrow(() => _cue.DroppedDown = true) { Location = new Point(382, 182), Size = new Size(24, 34) }; card.Controls.Add(cueArrow); cueArrow.BringToFront();
        _custom.Location = new Point(20, 238); _custom.Size = new Size(310, 31); _custom.Text = Program.Settings.CustomCuePath; _custom.BackColor=Color.FromArgb(38, 32, 49); _custom.ForeColor=Palette.Text; _custom.BorderStyle=BorderStyle.FixedSingle;
        _browse = Small(""); _browse.Location = new Point(338, 237); _browse.Size = new Size(68, 32);
        _browse.Click += (_,_) => { using var dialog = new OpenFileDialog { Filter="Audio files|*.wav;*.mp3|All files|*.*", CheckFileExists=true }; if (dialog.ShowDialog(this)==DialogResult.OK) _custom.Text=dialog.FileName; };
        card.Controls.AddRange([_custom,_browse]); _cue.SelectedIndexChanged += (_,_) => { bool custom = _cue.SelectedIndex==2; _custom.Enabled=_browse.Enabled=custom; };
        Controls.Add(card);
        _save = new GlassButton("") { Location = new Point(22, 430), Size = new Size(426, 48) };
        _save.Click += (_,_) =>
        {
            if (_mic.SelectedItem is not MicrophoneItem microphone) { MessageBox.Show(this,LanguageText.Get("selectMic", SelectedLanguage),"Mic Monitor"); return; }
            if (_cue.SelectedIndex==2 && !File.Exists(_custom.Text)) { MessageBox.Show(this,LanguageText.Get("chooseFile", SelectedLanguage),"Mic Monitor"); return; }
            Result = new AppSettings { MicrophoneId=microphone.Id, CueMode=_cue.SelectedIndex switch {1=>"off",2=>"custom",_=>"glass"}, CustomCuePath=_custom.Text.Trim(), Language=SelectedLanguage };
            DialogResult=DialogResult.OK; Close();
        };
        Controls.Add(_save);
        ApplyLanguageToControls();
    }

    private string SelectedLanguage => _language.SelectedIndex switch { 1 => "hu", 2 => "ru", 3 => "uk", 4 => "pl", 5 => "cs", _ => "en" };
    private void ApplyLanguageToControls()
    {
        string lang = SelectedLanguage;
        _settingsTitle.Text = LanguageText.Get("settings", lang);
        _languageLabel.Text = LanguageText.Get("language", lang);
        _micLabel.Text = LanguageText.Get("microphone", lang);
        _cueLabel.Text = LanguageText.Get("switchSound", lang);
        int selectedCue = _cue.SelectedIndex;
        _cue.Items.Clear();
        _cue.Items.AddRange([LanguageText.Get("glassCue", lang), LanguageText.Get("noSound", lang), LanguageText.Get("customCue", lang)]);
        _cue.SelectedIndex = selectedCue < 0 ? 0 : selectedCue;
        _browse.Text = LanguageText.Get("browse", lang);
        _save.Text = LanguageText.Get("save", lang);
        Text = LanguageText.Get("settings", lang);
    }

    private static void StyleField(Label label) { label.Font = new Font("Segoe UI Variable",8.5f,FontStyle.Bold); label.ForeColor=Palette.Subtle; label.BackColor=Color.Transparent; }
    private static void StyleCombo(ComboBox c)
    {
        c.FlatStyle = FlatStyle.Flat; c.DrawMode = DrawMode.OwnerDrawFixed; c.ItemHeight = 28;
        c.BackColor = Color.FromArgb(38, 32, 49); c.ForeColor = Palette.Text; c.Font = new Font("Segoe UI Variable", 10f);
        c.DrawItem += (_, e) =>
        {
            if (e.Index < 0) return;
            bool selected = (e.State & DrawItemState.Selected) != 0;
            Color background = selected ? Color.FromArgb(91, 62, 145) : Color.FromArgb(38, 32, 49);
            using var brush = new SolidBrush(background);
            e.Graphics.FillRectangle(brush, e.Bounds);
            TextRenderer.DrawText(e.Graphics, c.GetItemText(c.Items[e.Index]), c.Font,
                Rectangle.Inflate(e.Bounds, -9, 0), Palette.Text,
                TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        };
    }
    private static Button Small(string text) { var b=new Button {Text=text,FlatStyle=FlatStyle.Flat,BackColor=Color.FromArgb(46,38,61),ForeColor=Palette.Text,Font=new Font("Segoe UI Variable",9f)}; b.FlatAppearance.BorderColor=Color.FromArgb(82,73,99); return b; }
    protected override void OnPaintBackground(PaintEventArgs e) { using var b=new LinearGradientBrush(ClientRectangle,Color.FromArgb(22,18,40),Color.FromArgb(10,10,19),45); e.Graphics.FillRectangle(b,ClientRectangle); }
    protected override void OnPaint(PaintEventArgs e) { base.OnPaint(e); using var p=new Pen(Color.FromArgb(40,255,255,255)); e.Graphics.DrawRoundedRectangle(p,new Rectangle(0,0,Width-1,Height-1),24); }
}
