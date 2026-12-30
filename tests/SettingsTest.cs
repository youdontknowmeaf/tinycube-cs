using tinycube;

// Settings: loads files with the keys FPS and tmp_FOV, and saves them with the same keys
public static class SettingsTest {
	public static void Run() {
		string settings = Path.Combine(AppContext.BaseDirectory, "settings.json");
		File.WriteAllText(settings, "{\"VSync\": true, \"FPS\": 77, \"tmp_FOV\": 60, \"FpsLimit\": false, \"Creative\": false}");
		Settings.Load();
		if (!Settings.Vsync || Settings.FPS != 77 || Settings.tmp_fov != 60 || Settings.fps_limit || Settings.Gamemode)
			throw new Exception("settings.json was not loaded right");
		Settings.Save();
		string saved = File.ReadAllText(settings);
		if (!saved.Contains("\"FPS\": 77") || !saved.Contains("\"tmp_FOV\": 60")) throw new Exception($"settings.json keys changed: {saved}");
		File.Delete(settings);
		Console.WriteLine("OK settings");
	}
}
