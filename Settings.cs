using System.Text.Json;
using Raylib_cs;

namespace tinycube;

public static class Settings
{
    public static bool vsync { get; set; } = false;
    public static bool fullscreen { get; set; } = false;
    public static int FPS { get; set; } = Info.MAX_FPS;
    public static bool fps_limit { get; set; } = true;
    public static bool Gamemode { get; set; } = true; // true = creative, false = survival
    public static bool Cheats { get; set; } = false; // not saved
    
    public static float tmp_FOV { get; set; } = 45.0f;
    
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
            FPS = Math.Clamp(data.FPS, 1, Info.MAX_FPS);
            fps_limit = data.FpsLimit;
            Gamemode = data.Creative;
            tmp_FOV = Math.Clamp(data.tmp_FOV, Info.MIN_FOV, Info.MAX_FOV);
            Player.FOV = tmp_FOV;
            Player.Camera.FovY = tmp_FOV;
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
            var data = new SettingsData(vsync, fullscreen, FPS, tmp_FOV, fps_limit, Gamemode);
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
        Raylib.SetTargetFPS(fps_limit ? FPS : 0); // 0 = no limit
        Player.FOV = tmp_FOV;
        Player.Camera.FovY = tmp_FOV;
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
    
    private record SettingsData(bool VSync = false, bool Fullscreen = false, int FPS = Info.MAX_FPS, float tmp_FOV = 45.0f, bool FpsLimit = true, bool Creative = true);
}