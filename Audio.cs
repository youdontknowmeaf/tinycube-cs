using Raylib_cs;
using System.Security.Cryptography;

namespace tinycube;

// Sounds of the game. WorldManage plays them when a block changes.
public static class Audio {
	private static Sound break_sound, place_sound;

	// Straight from Mojang's server like the textures, so we don't have to bundle their sounds.
	// Our file in sfx (without .wav) and the SHA1 of the original .ogg, which is also its address on the server
	private static readonly (string name, string sha1)[] Classic = {
		("break", "9c92f697142ae320584bf64c0d54381d59703528"), // dig/stone2.ogg
		("place", "363545a76277e5e47538b2dd3a0d6aa4f7a87d34"), // dig/stone4.ogg
	};

	private static string PathOf(string name) {
		return Path.Combine(AppContext.BaseDirectory, "sfx", $"{name}.wav");
	}

	// Gets sounds that are missing from sfx, never touches the ones that are already there
	public static void DownloadMissing() {
		var missing = Classic.Where(s => !File.Exists(PathOf(s.name))).ToList();
		if (missing.Count == 0) return;
		try {
			Console.WriteLine("[Audio] Downloading classic sounds from Mojang...");
			using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
			foreach (var (name, sha1) in missing) {
				byte[] data = http.GetByteArrayAsync($"https://resources.download.minecraft.net/{sha1[..2]}/{sha1}").GetAwaiter().GetResult();
				if (!Convert.ToHexString(SHA1.HashData(data)).Equals(sha1, StringComparison.OrdinalIgnoreCase))
					throw new InvalidDataException("downloaded file is not the one we expected");
				Directory.CreateDirectory(Path.GetDirectoryName(PathOf(name))!);
				Wave wave = Raylib.LoadWaveFromMemory(".ogg", data);
				bool saved = Raylib.ExportWave(wave, PathOf(name));
				Raylib.UnloadWave(wave);
				if (!saved) throw new IOException($"could not save {PathOf(name)}");
			}
		}
		catch (Exception ex) { // no internet etc. The game is just silent, will try again on next start
			Console.Error.WriteLine($"[Audio] Failed to download sounds: {ex.Message}");
		}
	}

	public static void Init() {
		DownloadMissing();
		Raylib.InitAudioDevice();
		if (!Raylib.IsAudioDeviceReady()) return; // no speakers, playing does nothing then
		break_sound = Raylib.LoadSound(PathOf("break"));
		place_sound = Raylib.LoadSound(PathOf("place"));
	}

	public static void PlayBreak() {
		Raylib.PlaySound(break_sound);
	}

	public static void PlayPlace() {
		Raylib.PlaySound(place_sound);
	}

	public static void Uninit() {
		if (!Raylib.IsAudioDeviceReady()) return; // also when you exit from the title screen
		Raylib.UnloadSound(break_sound);
		Raylib.UnloadSound(place_sound);
		Raylib.CloseAudioDevice();
	}
}
