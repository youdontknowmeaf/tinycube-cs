/*
Owner: Hekate_
Written by: Hekate_ and Claude (Nmac) (50/50)
Desc:
A collection or user-modifiable variables (dependency of Menu.cs)
*/

using System.Text.Json;
using System.Text.Json.Serialization;
using Raylib_cs;

namespace tinycube;

public static class Settings
{
    public static bool Vsync { get; set; } = false;
    public static bool Fullscreen { get; set; } = false;
    public static int Fps { get; set; } = max_fps;
    public static bool fps_limit { get; set; } = true;
    public static bool Gamemode { get; set; } = true; // true = creative, false = survival
    public static bool Cheats { get; set; } = false; // not saved
    
    public static float tmp_fov { get; set; } = 45.0f;

    public const int max_fps = 1024;
    public const float min_fov = 1.0f, max_fov = 110.0f;
    
    private static readonly string settings_file = "settings.json";

    private static readonly JsonSerializerOptions json_options = new()
    {
        WriteIndented = true
    };

    private static string GetSettingsPath()
    {
        Directory.SetCurrentDirectory(AppContext.BaseDirectory);
        return Path.Combine(AppContext.BaseDirectory, settings_file);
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
            var data = JsonSerializer.Deserialize<SettingsData>(json, json_options);
            if (data is null) return;

            Vsync = data.VSync;
            Fullscreen = data.Fullscreen;
            Fps = Math.Clamp(data.Fps, 1, max_fps);
            fps_limit = data.FpsLimit;
            Gamemode = data.Creative;
            tmp_fov = Math.Clamp(data.tmp_fov, min_fov, max_fov);
            Player.Fov = tmp_fov;
            Player.Camera.FovY = tmp_fov;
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
            var data = new SettingsData(Vsync, Fullscreen, Fps, tmp_fov, fps_limit, Gamemode);
            string json = JsonSerializer.Serialize(data, json_options);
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
        Raylib.SetTargetFPS(fps_limit ? Fps : 0); // 0 = no limit
        Player.Fov = tmp_fov;
        Player.Camera.FovY = tmp_fov;
    }
    
    public static void ToggleFullscreen()
    {
        if (Fullscreen)
        {
            Raylib.SetWindowState(ConfigFlags.FullscreenMode);
        }
        else
        {
            Raylib.ClearWindowState(ConfigFlags.FullscreenMode);
        }
    }
    
    public static void ToggleVSync() {
        if (Vsync)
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
    
    private record SettingsData(bool VSync = false, bool Fullscreen = false, [property: JsonPropertyName("FPS")] int Fps = max_fps, [property: JsonPropertyName("tmp_FOV")] float tmp_fov = 45.0f, bool FpsLimit = true, bool Creative = true);
}