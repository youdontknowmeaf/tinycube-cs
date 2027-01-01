/*
Owner: Hekate_
Written by: Claude (nmac) (Primarily), Hekate_ (base)
Desc:
Textures initialisation and atlas
*/

using Raylib_cs;
using System.IO.Compression;
using System.Security.Cryptography;

namespace tinycube;

public static class Texture {
	public static Texture2D[] Map = new Texture2D[69]; // max txts for testing
	private static bool[] Loaded = new bool[69];
	public static String[] Atlas = new String[70];
	public static Texture2D Crosshair;

	public static int current_block = 0;
	
	// Minecraft Classic 0.30 straight from Mojang's server, so we don't have to bundle their textures
	private const string jar_url = "https://launcher.mojang.com/v1/objects/54622801f5ef1bcc1549a842c5b04cb5d5583005/client.jar";
	private const string jar_sha1 = "54622801F5EF1BCC1549A842C5B04CB5D5583005";

	// Our file in txt (without .png), where it is in the jar, which 16x16 tile of that image it is
	// and a plain color for when there is no file. Position on this list = position in Map
	private static readonly (string name, string source, int x, int y, Color plain)[] Classic = {
		("grass", "terrain.png", 0, 0, Color.Green),
		("cobblestone", "terrain.png", 0, 1, Color.Gray),
		("planks", "terrain.png", 4, 0, Color.Beige),
		("bricks", "terrain.png", 7, 0, Color.Maroon),
		("snow", "terrain.png", 15, 4, Color.LightGray), // white wool, classic has no snow
		("stone", "terrain.png", 1, 0, Color.Gray),
		("dirt", "terrain.png", 2, 0, Color.Brown),
		("grass_side", "terrain.png", 3, 0, Color.Brown),
		("sapling", "terrain.png", 15, 0, Color.Lime),
		("bedrock", "terrain.png", 1, 1, Color.DarkGray),
		("water", "terrain.png", 14, 0, Color.Blue),
		("lava", "terrain.png", 14, 1, Color.Orange),
		("sand", "terrain.png", 2, 1, Color.Yellow),
		("gravel", "terrain.png", 3, 1, Color.Gray),
		("gold_ore", "terrain.png", 0, 2, Color.Gold),
		("iron_ore", "terrain.png", 1, 2, Color.Pink),
		("coal_ore", "terrain.png", 2, 2, Color.DarkGray),
		("log", "terrain.png", 4, 1, Color.DarkBrown),
		("log_top", "terrain.png", 5, 1, Color.Beige),
		("leaves", "terrain.png", 6, 1, Color.DarkGreen),
		("mob_steve", "char.png", 0, 0, Color.Beige), // skin of Mob.cs, the whole image and not a tile
		("crosshair", "gui/icons.png", 0, 0, Color.Black), // has to be last, it's not a block
	};

	private static string PathOf(string name) {
		return $"./txt/{name}.png";
	}

	// Position in Map
	public static byte Find(string name) {
		int i = Array.FindIndex(Classic, t => t.name == name);
		if (i < 0) throw new ArgumentException($"There is no texture called {name} in Texture.cs");
		return (byte)i;
	}

	// Browsers can't wait for a download inside of Init, so the web version calls this before it
	private static byte[]? jar_data;
	public static async Task DownloadJar() {
		try {
			using var http = new HttpClient();
			jar_data = await http.GetByteArrayAsync(jar_url);
		}
		catch (Exception ex) {
			Console.Error.WriteLine($"[Texture] Failed to download textures: {ex.Message}");
		}
	}

	// Gets textures that are missing from txt, never touches the ones that are already there
	private static void DownloadMissing() {
		var missing = Classic.Where(t => !File.Exists(PathOf(t.name))).ToList();
		if (missing.Count == 0) return;
		try {
			Console.WriteLine("[Texture] Downloading classic textures from Mojang...");
			using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
			byte[] data = jar_data ?? http.GetByteArrayAsync(jar_url).GetAwaiter().GetResult();
			if (Convert.ToHexString(SHA1.HashData(data)) != jar_sha1)
				throw new InvalidDataException("downloaded file is not the one we expected");

			using var jar = new ZipArchive(new MemoryStream(data));
			Directory.CreateDirectory("./txt");
			foreach (var (name, source, x, y, _) in missing) {
				using var png = new MemoryStream();
				using (var entry = jar.GetEntry(source)!.Open()) entry.CopyTo(png);
				Image image = Raylib.LoadImageFromMemory(".png", png.ToArray());
				if (source != "char.png") Raylib.ImageCrop(ref image, new Rectangle(x * 16, y * 16, 16, 16));
				if (source == "gui/icons.png") { // tiny and white, you wouldn't see it on our sky
					Raylib.ImageColorTint(ref image, Color.Black);
					Raylib.ImageResizeNN(ref image, 96, 96);
				}
				Raylib.ExportImage(image, PathOf(name));
				Raylib.UnloadImage(image);
			}
		}
		catch (Exception ex) { // no internet etc. The game still works, will try again on next start
			Console.Error.WriteLine($"[Texture] Failed to download textures: {ex.Message}");
		}
	}

	public static void Init() {
Directory.SetCurrentDirectory(AppContext.BaseDirectory); //fix
		DownloadMissing();
		// crosshair n other useless shit will go here.
		Crosshair = Raylib.LoadTexture(PathOf("crosshair"));
		
		// txts
		Atlas[69] = "NIL";
		for(int i = 0; i < Block.All.Length; i++)
			Atlas[i] = Block.All[i].Name;
		for(int i = 0; i < Classic.Length - 1; i++) {
			Map[i] = Raylib.LoadTexture(PathOf(Classic[i].name)); Loaded[i] = true;
			if (Map[i].Id != 0) continue;
			// No texture = black block, so use a plain color when there is nothing better
			Color plain = Classic[i].plain;
			Image image = Raylib.GenImageChecked(16, 16, 8, 8, plain, Raylib.ColorBrightness(plain, -0.1f));
			Map[i] = Raylib.LoadTextureFromImage(image);
			Raylib.UnloadImage(image);
		}
	}

	public static void Uninit() {
		for(int i = 0; i < Map.Length; i++)
			if (Loaded[i])
				Raylib.UnloadTexture(Map[i]);
		
		Raylib.UnloadTexture(Crosshair);
	}
}
