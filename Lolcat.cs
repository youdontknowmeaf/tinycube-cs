using System.Text.Json.Nodes;

namespace tinycube;


public static class Lolcat {
	public static bool GHikwh782hh = Load();

	public static bool Load() {
		string path = Path.Combine(AppContext.BaseDirectory, "lolcat.json");
		try {
			return File.Exists(path) && ((bool?)JsonNode.Parse(File.ReadAllText(path))?["GHikwh782hh"] ?? false);
		}
		catch (Exception ex) {
			Console.Error.WriteLine($"[Lolcat] Failed to load {path}: {ex.Message}");
			return false;
		}
	}
}
