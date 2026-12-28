using System.Text.Json;

namespace tinycube;

// Properties of the world, editable on the title screen or in world.json next to the executable. Used when the world is made (after Play).
// Fields and not properties, so menus can edit them directly: ImGui.InputInt("Height", ref WorldProperties.Current.Height)
public record WorldProperties {
	public int? Seed = null;          // the same seed = the same world, null = random one every time
	public int Chunks = 8;            // size of the world in chunks (16 blocks), 1-32
	public int Height = 64;           // 32-256
	public int WaterLevel = 18;       // 0 = no water
	public int SnowHeight = 34;       // grass is replaced with snow from here up
	public int TreesPerChunk = 2;     // 0-50
	public float HillSize = 42.0f;    // bigger = wider and smoother hills, 8-1000
	public bool Superflat = false;    // just flat grass, only Chunks and Height matter then

	private const string FileName = "world.json";
	private static readonly JsonSerializerOptions JsonOptions = new() {
		WriteIndented = true,
		IncludeFields = true,
		ReadCommentHandling = JsonCommentHandling.Skip,
		AllowTrailingCommas = true
	};

	// Change it only before the world is made, WorldManage reads its size once
	public static WorldProperties Current = Load();

	// Ctrl+click on a slider lets you type anything, and so does world.json
	public WorldProperties Clamped() {
		return this with {
			Chunks = Math.Clamp(Chunks, 1, 32),
			Height = Math.Clamp(Height, 32, 256),
			TreesPerChunk = Math.Clamp(TreesPerChunk, 0, 50),
			HillSize = Math.Clamp(HillSize, 8.0f, 1000.0f)
		};
	}

	public void Save() {
		string path = Path.Combine(AppContext.BaseDirectory, FileName);
		try {
			File.WriteAllText(path, JsonSerializer.Serialize(this, JsonOptions));
		}
		catch (Exception ex) {
			Console.Error.WriteLine($"[World] Failed to save {path}: {ex.Message}");
		}
	}

	private static WorldProperties Load() {
		string path = Path.Combine(AppContext.BaseDirectory, FileName);
		try {
			if (!File.Exists(path)) {
				var defaults = new WorldProperties();
				defaults.Save();
				return defaults;
			}
			var data = JsonSerializer.Deserialize<WorldProperties>(File.ReadAllText(path), JsonOptions) ?? new();
			return data.Clamped();
		}
		catch (Exception ex) {
			Console.Error.WriteLine($"[World] Failed to load {path}, using defaults: {ex.Message}");
			return new();
		}
	}
}
