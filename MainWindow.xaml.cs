using System.IO;
using System.Reflection;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Controls.Primitives;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;
using System.Windows.Threading;
using Microsoft.Win32;

namespace UfcMonsTrainer;

class AttrRow : INotifyPropertyChanged
{
    int value;
    bool loading;

    public string Name { get; }
    public int Index { get; }
    public event PropertyChangedEventHandler PropertyChanged;
    public event Action<int, byte> Edited;

    public AttrRow(int index, string name)
    {
        Index = index;
        Name = name;
        value = 1;
    }

    public int Value
    {
        get => value;
        set
        {
            int clamped = Math.Clamp(value, 1, 255);
            this.value = clamped;
            PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(Value)));
            if (!loading) Edited?.Invoke(Index, (byte)clamped);
        }
    }

    public void Load(int newValue)
    {
        loading = true;
        Value = newValue;
        loading = false;
    }
}

public partial class MainWindow : Window
{
    static readonly string[] AttrNames =
    {
        "Cardio", "Speed", "Strength", "Footwork",
        "Standing Strikes Off", "Standing Strikes Def",
        "Standing Kicks Off", "Standing Kicks Def",
        "Clinch Striking Off", "Clinch Striking Def",
        "Ground Striking Off", "Ground Striking Def",
        "Clinch Grappling Off", "Clinch Grappling Def",
        "Takedown Off", "Takedown Def",
        "Ground Top Grappling Off", "Ground Top Grappling Def",
        "Ground Bottom Grappling Off", "Ground Bottom Grappling Def",
        "Submissions Off", "Submissions Def"
    };

    readonly Game game = new();
    readonly FreezeActions actions;
    readonly FreezeMoney money;
    readonly AttributeBlock attrs;
    readonly ObservableCollection<AttrRow> rows = new();
    readonly DispatcherTimer timer;
    readonly Settings settings;
    bool creditShown;

    public MainWindow()
    {
        InitializeComponent();
        settings = Settings.Load();
        actions = new FreezeActions(game);
        money = new FreezeMoney(game);
        attrs = new AttributeBlock(game);

        for (int i = 0; i < AttrNames.Length; i++)
        {
            var row = new AttrRow(i, AttrNames[i]);
            row.Edited += (index, value) => attrs.Set(index, value);
            rows.Add(row);
        }
        AttrList.ItemsSource = rows;

        ApplyAccent(settings.Accent);
        DarkSlider.Value = settings.Darkness;
        Shade.Opacity = settings.Darkness;
        BuildThumbnails();

        timer = new DispatcherTimer { Interval = TimeSpan.FromMilliseconds(250) };
        timer.Tick += Tick;
        timer.Start();
    }

    protected override void OnClosed(EventArgs e)
    {
        TurnOffAll();
        base.OnClosed(e);
    }

    void Tab_Checked(object sender, RoutedEventArgs e)
    {
        if (SettingsPanel == null) return;
        string tab = (string)((RadioButton)sender).Tag;
        TrainerPanel.Visibility = tab == "Trainer" ? Visibility.Visible : Visibility.Collapsed;
        DevsPanel.Visibility = tab == "Devs" ? Visibility.Visible : Visibility.Collapsed;
        SettingsPanel.Visibility = tab == "Settings" ? Visibility.Visible : Visibility.Collapsed;
    }

    void Enable_Click(object sender, RoutedEventArgs e)
    {
        if (EnableToggle.IsChecked != true)
        {
            TurnOffAll();
            return;
        }

        if (!game.Attach())
        {
            EnableToggle.IsChecked = false;
            MessageBox.Show("UFC3MONS is not running. Start the game first, then try again.");
            return;
        }

        StatusText.Text = "Attached to ufc3-launcher-l1.exe";
        StatusDot.Fill = new SolidColorBrush(Color.FromRgb(0x3D, 0xDC, 0x84));
        if (!creditShown)
        {
            creditShown = true;
            MessageBox.Show("UFC3MONS Trainer\nMade by Tostika\nhttps://github.com/Tostika");
        }
    }

    bool Switch(ToggleButton toggle, Feature feature)
    {
        if (toggle.IsChecked != true)
        {
            feature.Disable();
            return false;
        }
        if (EnableToggle.IsChecked != true)
        {
            toggle.IsChecked = false;
            MessageBox.Show("Tick Enable first.");
            return false;
        }
        if (!feature.Enable())
        {
            toggle.IsChecked = false;
            MessageBox.Show("Could not find this spot in the game. The game build may be different from the one this trainer was made for.");
            return false;
        }
        return true;
    }

    void Actions_Click(object sender, RoutedEventArgs e)
    {
        Switch(ActionsToggle, actions);
    }

    void Money_Click(object sender, RoutedEventArgs e)
    {
        Switch(MoneyToggle, money);
    }

    void Attr_Click(object sender, RoutedEventArgs e)
    {
        if (!Switch(AttrToggle, attrs))
            AttrStatus.Text = "";
    }

    void Amount_Checked(object sender, RoutedEventArgs e)
    {
        if (money == null) return;
        money.Target = uint.Parse((string)((RadioButton)sender).Tag);
    }

    void MaxAll_Click(object sender, RoutedEventArgs e)
    {
        ApplyToAll(255);
    }

    void SetAll_Click(object sender, RoutedEventArgs e)
    {
        int value = int.TryParse(SetAllBox.Text, out int parsed) ? Math.Clamp(parsed, 1, 255) : 100;
        SetAllBox.Text = value.ToString();
        ApplyToAll(value);
    }

    void ApplyToAll(int value)
    {
        if (!attrs.HasAnchor)
        {
            MessageBox.Show("Turn on Attributes and open the Attributes menu in game first.");
            return;
        }
        attrs.SetAll((byte)value);
    }

    void AttrBox_KeyDown(object sender, KeyEventArgs e)
    {
        if (e.Key != Key.Enter) return;
        var box = (TextBox)sender;
        box.GetBindingExpression(TextBox.TextProperty)?.UpdateSource();
        Keyboard.ClearFocus();
    }

    void Tick(object sender, EventArgs e)
    {
        if (game.Attached && !game.Alive())
        {
            TurnOffAll();
            return;
        }
        if (!attrs.On) return;

        var data = attrs.ReadAll();
        if (data == null)
        {
            AttrStatus.Text = "Open the Attributes menu in game and scroll once.";
            return;
        }
        AttrStatus.Text = "";
        for (int i = 0; i < data.Length; i++)
        {
            if (data[i] == 0)
            {
                attrs.Set(i, 1);
                data[i] = 1;
            }
            if (!AttrList.IsKeyboardFocusWithin) rows[i].Load(data[i]);
        }
    }

    void TurnOffAll()
    {
        if (game.Attached)
        {
            actions.Disable();
            money.Disable();
            attrs.Disable();
            game.Detach();
        }
        ActionsToggle.IsChecked = false;
        MoneyToggle.IsChecked = false;
        AttrToggle.IsChecked = false;
        EnableToggle.IsChecked = false;
        AttrStatus.Text = "";
        StatusText.Text = "Not attached";
        StatusDot.Fill = new SolidColorBrush(Color.FromRgb(0x6B, 0x73, 0x80));
    }

    static BitmapImage LoadImage(string key, int decodeWidth = 0)
    {
        using var stream = Assembly.GetExecutingAssembly().GetManifestResourceStream(key);
        var image = new BitmapImage();
        image.BeginInit();
        image.CacheOption = BitmapCacheOption.OnLoad;
        image.StreamSource = stream;
        if (decodeWidth > 0) image.DecodePixelWidth = decodeWidth;
        image.EndInit();
        image.Freeze();
        return image;
    }

    static List<string> GetBackgrounds()
    {
        return Assembly.GetExecutingAssembly().GetManifestResourceNames()
            .Where(n => n.StartsWith("Backgrounds.", StringComparison.OrdinalIgnoreCase) &&
                        n.EndsWith(".jpg", StringComparison.OrdinalIgnoreCase))
            .OrderBy(n => n, StringComparer.OrdinalIgnoreCase)
            .ToList();
    }

    void BuildThumbnails()
    {
        var files = GetBackgrounds();
        foreach (var file in files)
        {
            var thumb = new Button
            {
                Width = 120,
                Height = 68,
                Margin = new Thickness(0, 0, 8, 8),
                Padding = new Thickness(0),
                Tag = file,
                Cursor = Cursors.Hand,
                Content = new Image { Source = LoadImage(file, 240), Stretch = Stretch.UniformToFill }
            };
            thumb.Click += (s, e) => SetBackground((string)((Button)s).Tag);
            ThumbPanel.Children.Add(thumb);
        }

        string start = files.Contains(settings.Background) ? settings.Background : files.FirstOrDefault();
        if (start != null) Bg.Source = LoadImage(start);
    }

    void SetBackground(string file)
    {
        Bg.Source = LoadImage(file);
        settings.Background = file;
        settings.Save();
    }

    void Dark_Changed(object sender, RoutedPropertyChangedEventArgs<double> e)
    {
        if (Shade == null || settings == null) return;
        Shade.Opacity = e.NewValue;
        settings.Darkness = e.NewValue;
        settings.Save();
    }

    void Accent_Click(object sender, RoutedEventArgs e)
    {
        string hex = (string)((Button)sender).Tag;
        ApplyAccent(hex);
        settings.Accent = hex;
        settings.Save();
    }

    void ApplyAccent(string hex)
    {
        Resources["Accent"] = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
    }
}
