using System.Text.Json;
using Raylib_cs;

namespace tinycube;

public static class Settings
{
    public static bool vsync { get; set; } = false;
    public static bool fullscreen { get; set; } = false;
    public static int FPS { get; set;} = 1024;
    
    private static readonly string SettingsFile = "settings.json";

    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        WriteIndented = true
    };

    private static string GetSettingsPath()
    {
        Directory.SetCurrentDirectory(AppContext.BaseDirectory);
        return Path.Combine(AppContext.BaseDirectory, SettingsFile);
    }

    public static void Load()
    {
        string path = GetSettingsPath();
        if (!File.Exists(path))
        {
            Save();
            return;
        }

        try
        {
            string json = File.ReadAllText(path);
            var data = JsonSerializer.Deserialize<SettingsData>(json, JsonOptions);
            if (data is null) return;

            vsync = data.VSync;
            fullscreen = data.Fullscreen;
            FPS = Math.Clamp(data.FPS, 0, 1024);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[Settings] Failed to load {path}: {ex.Message}");
        }
    }

    public static void Save()
    {
        string path = GetSettingsPath();
        try
        {
            var data = new SettingsData(vsync, fullscreen, FPS);
            string json = JsonSerializer.Serialize(data, JsonOptions);
            File.WriteAllText(path, json);
        }
        catch (Exception ex)
        {
            Console.Error.WriteLine($"[Settings] Failed to save {path}: {ex.Message}");
        }
    }

    public static void Apply()
    {
        ToggleFullscreen();
        ToggleVSync();
        Raylib.SetTargetFPS(FPS);
    }
    
    public static void ToggleFullscreen()
    {
        if (fullscreen)
        {
            Raylib.SetWindowState(ConfigFlags.FullscreenMode);
        }
        else
        {
            Raylib.ClearWindowState(ConfigFlags.FullscreenMode);
        }
    }
    
    public static void ToggleVSync() {
        if (vsync)
        {
            Raylib.SetWindowState(ConfigFlags.VSyncHint);
        }
        else 
        {
            Raylib.ClearWindowState(ConfigFlags.VSyncHint);
        }
    }

    public static void Init()
    {
        Directory.SetCurrentDirectory(AppContext.BaseDirectory);
        Load();
    }
    
    private record SettingsData(bool VSync = false, bool Fullscreen = false, int FPS = 1024);
}