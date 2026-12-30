using tinycube;

// Audio: sounds that are already in sfx are never overwritten (nothing is missing, so no internet needed)
public static class AudioTest {
	public static void Run() {
		string sfx = Path.Combine(AppContext.BaseDirectory, "sfx");
		string[] files = { Path.Combine(sfx, "block_break.ogg"), Path.Combine(sfx, "block_place.ogg") };
		Directory.CreateDirectory(sfx);
		foreach (string file in files) File.WriteAllText(file, "my own sound");
		Audio.DownloadMissing();
		foreach (string file in files) {
			if (File.ReadAllText(file) != "my own sound") throw new Exception($"{file} was overwritten");
			File.Delete(file);
		}
		Console.WriteLine("OK audio");
	}
}
