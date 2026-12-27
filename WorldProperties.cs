using System.Text.Json;

namespace tinycube;

// Properties of the world, editable in world.json next to the executable. Used when the world is made (on start).
public record WorldProperties(
	int? Seed = null,          // the same seed = the same world, null = random one every time
	int Chunks = 8,            // size of the world in chunks (16 blocks), 1-32
	int Height = 64,           // 32-256
	int WaterLevel = 18,       // 0 = no water
	int SnowHeight = 34,       // grass is replaced with snow from here up
	int TreesPerChunk = 2,     // 0-50
	float HillSize = 42.0f,    // bigger = wider and smoother hills, 8-1000
	bool Superflat = false     // just flat grass, only Chunks and Height matter then
) {
	private const string FileName = "world.json";
	private static readonly JsonSerializerOptions JsonOptions = new() {
		WriteIndented = true,
		ReadCommentHandling = JsonCommentHandling.Skip,
		AllowTrailingCommas = true
	};

	public static readonly WorldProperties Current = Load();

	private static WorldProperties Load() {
		string path = Path.Combine(AppContext.BaseDirectory, FileName);
		try {
			if (!File.Exists(path)) {
				var defaults = new WorldProperties();
				File.WriteAllText(path, JsonSerializer.Serialize(defaults, JsonOptions));
				return defaults;
			}
			var data = JsonSerializer.Deserialize<WorldProperties>(File.ReadAllText(path), JsonOptions) ?? new();
			return data with {
				Chunks = Math.Clamp(data.Chunks, 1, 32),
				Height = Math.Clamp(data.Height, 32, 256),
				TreesPerChunk = Math.Clamp(data.TreesPerChunk, 0, 50),
				HillSize = Math.Clamp(data.HillSize, 8.0f, 1000.0f)
			};
		}
		catch (Exception ex) {
			Console.Error.WriteLine($"[World] Failed to load {path}, using defaults: {ex.Message}");
			return new();
		}
	}
}
