using tinycube;

// Audio: sounds that are already in snd are never overwritten (nothing is missing, so no internet needed)
public static class AudioTest {
	public static void Run() {
		string snd = Path.Combine(AppContext.BaseDirectory, "snd");
		string[] files = { Path.Combine(snd, "block_break.ogg"), Path.Combine(snd, "block_place.ogg") };
		Directory.CreateDirectory(snd);
		foreach (string file in files) File.WriteAllText(file, "my own sound");
		Audio.DownloadMissing();
		foreach (string file in files) {
			if (File.ReadAllText(file) != "my own sound") throw new Exception($"{file} was overwritten");
			File.Delete(file);
		}
		Console.WriteLine("OK audio");
	}
}
