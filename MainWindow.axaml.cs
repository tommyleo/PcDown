using System.Globalization;
using Avalonia.Controls;
using Avalonia.Layout;
using Avalonia.Threading;
using Avalonia.Media;
namespace PcDown;
public partial class MainWindow : Window
{
    readonly Settings _s = Settings.Load();
    readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(1) };
    DateTime? _target;
    bool _warned;
    string? _sel;
    Window? _warnWin;

    public MainWindow()
    {
        InitializeComponent();
        Title += $" - Release {typeof(MainWindow).Assembly.GetName().Version?.ToString(3)}";
        RefreshList();
        WarnMin.Value = _s.WarningMinutes;
        WarnMin.ValueChanged += (_, _) => { _s.WarningMinutes = (int)(WarnMin.Value ?? 10); _s.Save(); };
        AddBtn.Click += (_, _) => AddTime();
        RemoveBtn.Click += (_, _) => { if (_sel is string t) { _s.Times.Remove(t); _s.Save(); RefreshList(); } };
        StartBtn.Click += (_, _) => Start();
        StopBtn.Click += (_, _) => Stop();
        _timer.Tick += (_, _) => Tick();
        var clock = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        clock.Tick += (_, _) => ClockText.Text = DateTime.Now.ToString("HH:mm:ss");
        ClockText.Text = DateTime.Now.ToString("HH:mm:ss"); clock.Start();
        PlusBtn.Click += (_, _) => Shift(TimeSpan.FromHours(1));
        PlusMinBtn.Click += (_, _) => Shift(TimeSpan.FromMinutes(1));
        MinusMinBtn.Click += (_, _) => Shift(TimeSpan.FromMinutes(-1));
        MinusBtn.Click += (_, _) => Shift(TimeSpan.FromHours(-1));
    }

    void RefreshList()
    {
        _sel = _s.LastSelected is { } l && _s.Times.Contains(l) ? l : null;
        TimesGrid.Children.Clear();
        var times = _s.Times.OrderBy(t => t).ToList();
        for (int i = 0; i < 10; i++)
        {
            var b = new Button { Content = i < times.Count ? times[i] : "--:--", IsEnabled = i < times.Count };
            b.Classes.Add("slot");
            if (i < times.Count)
            {
                var t = times[i];
                if (t == _sel) b.Classes.Add("sel");
                b.Click += (_, _) => { _s.LastSelected = t; _s.Save(); RefreshList(); };
            }
            TimesGrid.Children.Add(b);
        }
        UpdateStartBtn();
    }

    void UpdateStartBtn() => StartBtn.IsEnabled = _target is null && _sel is string;

    void AddTime()
    {
        ErrorText.Text = "";
        if (!TimeOnly.TryParseExact(NewTime.Text?.Trim(), "H:mm", CultureInfo.InvariantCulture, DateTimeStyles.None, out var t))
        { ErrorText.Text = "Formato non valido (HH:MM)"; return; }
        if (_s.Times.Count >= 10) { ErrorText.Text = "Massimo 10 orari"; return; }
        var str = t.ToString("HH:mm");
        if (!_s.Times.Contains(str)) { _s.Times.Add(str); _s.Save(); }
        NewTime.Text = ""; RefreshList();
    }

    void Start()
    {
        ErrorText.Text = "";
        if (_sel is not string sel) { ErrorText.Text = "Seleziona un orario"; return; }
        var t = TimeOnly.ParseExact(sel, "HH:mm", CultureInfo.InvariantCulture);
        var target = DateTime.Today.Add(t.ToTimeSpan());
        if (target <= DateTime.Now) target = target.AddDays(1);
        _target = target; _warned = false;
        ShowTarget();
        StartBtn.IsEnabled = false; StopBtn.IsEnabled = PlusBtn.IsEnabled = MinusBtn.IsEnabled = PlusMinBtn.IsEnabled = MinusMinBtn.IsEnabled = true;
        _timer.Start(); KeepAwake.On(); Tick();
    }

    void ShowTarget()
    {
        TargetLabel.Text = _target!.Value.Date == DateTime.Today ? "Spegnimento alle" : "Spegnimento domani alle";
        TargetText.Text = $"{_target:HH:mm}";
    }

    void Shift(TimeSpan delta)
    {
        if (_target is null) return;
        var t = _target.Value + delta;
        if (t <= DateTime.Now.AddMinutes(1)) { ErrorText.Text = "Orario troppo vicino"; return; }
        ErrorText.Text = ""; _target = t;
        _warned = t - DateTime.Now <= TimeSpan.FromMinutes(_s.WarningMinutes) && _warned;
        ShowTarget(); Tick();
    }

    void Stop()
    {
        _timer.Stop(); KeepAwake.Off(); _target = null;
        TargetText.Text = "--:--"; TargetLabel.Text = "Nessuno spegnimento attivo"; CountdownText.Text = "--:--:--";
        UpdateStartBtn(); StopBtn.IsEnabled = PlusBtn.IsEnabled = MinusBtn.IsEnabled = PlusMinBtn.IsEnabled = MinusMinBtn.IsEnabled = false;
    }

    void Tick()
    {
        if (_target is null) return;
        var left = _target.Value - DateTime.Now;
        if (left <= TimeSpan.Zero) { _warnWin?.Close(); Stop(); Shutdown.Execute(); return; }
        CountdownText.Text = $"{(int)left.TotalHours:00}:{left.Minutes:00}:{left.Seconds:00}";
        if (!_warned && left <= TimeSpan.FromMinutes(_s.WarningMinutes))
        { _warned = true; ShowWarning(); }
    }

    void ShowWarning()
    {
        var w = new Window { Title = "Avviso spegnimento", WindowState = WindowState.FullScreen, Topmost = true,
            SystemDecorations = SystemDecorations.None, Background = new SolidColorBrush(Color.Parse("#E6101820")), FontSize = 28 };
        var ok = new Button { Content = "OK, ho capito", Padding = new(30, 14) };
        var cancel = new Button { Content = "Annulla spegnimento", Padding = new(30, 14) };
        ok.Click += (_, _) => w.Close();
        cancel.Click += (_, _) => { Stop(); w.Close(); };
        w.Content = new StackPanel { Spacing = 30, HorizontalAlignment = HorizontalAlignment.Center, VerticalAlignment = VerticalAlignment.Center, Children = {
            new TextBlock { Text = "🔔 Spegnimento imminente", FontSize = 56, FontWeight = FontWeight.Bold, Foreground = Brushes.Gold, HorizontalAlignment = HorizontalAlignment.Center },
            new TextBlock { Text = $"Il PC si spegnerà alle {_target:HH:mm}", FontSize = 72, FontWeight = FontWeight.Bold, Foreground = Brushes.DeepSkyBlue, HorizontalAlignment = HorizontalAlignment.Center },
            new TextBlock { Text = $"tra circa {_s.WarningMinutes} minuti. Salva il tuo lavoro.", Foreground = Brushes.White, HorizontalAlignment = HorizontalAlignment.Center },
            new StackPanel { Orientation = Orientation.Horizontal, Spacing = 20, HorizontalAlignment = HorizontalAlignment.Center, Children = { ok, cancel } } } };
        w.Closed += (_, _) => _warnWin = null;
        _warnWin = w;
        Bell.Play();
        w.ShowDialog(this);
    }
}
