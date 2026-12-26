using Raylib_cs;
using System.IO.Compression;
using System.Security.Cryptography;

namespace tinycube;

public static class Texture {
	public static Texture2D[] map = new Texture2D[69]; // max txts for testing
	private static bool[] loaded = new bool[69];
	public static String[] atlas = new String[70];
	public static Texture2D crosshair;

	public static int CurrentBlock = 0;
	
	// Minecraft Classic 0.30 straight from Mojang's server, so we don't have to bundle their textures
	private const string JarUrl = "https://launcher.mojang.com/v1/objects/54622801f5ef1bcc1549a842c5b04cb5d5583005/client.jar";
	private const string JarSha1 = "54622801F5EF1BCC1549A842C5B04CB5D5583005";

	// Our file, where it is in the jar and which 16x16 tile of that image it is
	private static readonly (string file, string source, int x, int y)[] Classic = {
		("./txt/grass.png", "terrain.png", 0, 0),
		("./txt/cobblestone.png", "terrain.png", 0, 1),
		("./txt/planks.png", "terrain.png", 4, 0),
		("./txt/bricks.png", "terrain.png", 7, 0),
		("./txt/snow.png", "terrain.png", 15, 4), // white wool, classic has no snow
		("./txt/crosshair.png", "gui/icons.png", 0, 0),
	};

	// Gets textures that are missing from txt, never touches the ones that are already there
	private static void DownloadMissing() {
		var missing = Classic.Where(t => !File.Exists(t.file)).ToList();
		if (missing.Count == 0) return;
		try {
			Console.WriteLine("[Texture] Downloading classic textures from Mojang...");
			using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
			byte[] data = http.GetByteArrayAsync(JarUrl).GetAwaiter().GetResult();
			if (Convert.ToHexString(SHA1.HashData(data)) != JarSha1)
				throw new InvalidDataException("downloaded file is not the one we expected");

			using var jar = new ZipArchive(new MemoryStream(data));
			Directory.CreateDirectory("./txt");
			foreach (var (file, source, x, y) in missing) {
				using var png = new MemoryStream();
				using (var entry = jar.GetEntry(source)!.Open()) entry.CopyTo(png);
				Image image = Raylib.LoadImageFromMemory(".png", png.ToArray());
				Raylib.ImageCrop(ref image, new Rectangle(x * 16, y * 16, 16, 16));
				if (source == "gui/icons.png") { // tiny and white, you wouldn't see it on our sky
					Raylib.ImageColorTint(ref image, Color.Black);
					Raylib.ImageResizeNN(ref image, 96, 96);
				}
				Raylib.ExportImage(image, file);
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
		crosshair = Raylib.LoadTexture("./txt/crosshair.png");
		
		// txts
		atlas[69] = "NIL";
		map[0] = Raylib.LoadTexture("./txt/grass.png"); loaded[0] = true;
		atlas[0] = "Grass";
		map[1] = Raylib.LoadTexture("./txt/cobblestone.png"); loaded[1] = true;
		atlas[1] = "Stone";
		map[2] = Raylib.LoadTexture("./txt/planks.png"); loaded[2] = true;
		atlas[2] = "Planks";
		map[3] = Raylib.LoadTexture("./txt/bricks.png"); loaded[3] = true;
		atlas[3] = "Bricks";
		map[4] = Raylib.LoadTexture("./txt/snow.png"); loaded[4] = true;
		atlas[4] = "Snow";

		// No texture = black block, so use plain colors when there is nothing better
		Color[] plain = { Color.Green, Color.Gray, Color.Beige, Color.Maroon, Color.LightGray };
		for(int i = 0; i < plain.Length; i++) {
			if (map[i].Id != 0) continue;
			Image image = Raylib.GenImageChecked(16, 16, 8, 8, plain[i], Raylib.ColorBrightness(plain[i], -0.1f));
			map[i] = Raylib.LoadTextureFromImage(image);
			Raylib.UnloadImage(image);
		}
	}

	public static void Uninit() {
		for(int i = 0; i < map.Length; i++)
			if (loaded[i])
				Raylib.UnloadTexture(map[i]);
		
		Raylib.UnloadTexture(crosshair);
	}
}
