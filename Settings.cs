using System.IO;
using System.Text.Json;

namespace UfcMonsTrainer;

class Settings
{
    public string Background { get; set; } = "";
    public string Accent { get; set; } = "#D4141C";
    public double Darkness { get; set; } = 0.7;

    static string Dir => System.IO.Path.Combine(
        Environment.GetFolderPath(Environment.SpecialFolder.ApplicationData), "UFC3MONS Trainer");

    static string FilePath => System.IO.Path.Combine(Dir, "settings.json");

    public static Settings Load()
    {
        try
        {
            return JsonSerializer.Deserialize<Settings>(File.ReadAllText(FilePath)) ?? new Settings();
        }
        catch
        {
            return new Settings();
        }
    }

    public void Save()
    {
        try
        {
            Directory.CreateDirectory(Dir);
            File.WriteAllText(FilePath, JsonSerializer.Serialize(this));
        }
        catch
        {
        }
    }
}
