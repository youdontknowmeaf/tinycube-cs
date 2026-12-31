using System.Text;
using Raylib_cs;
using tinycube;

// Audio: own files are never overwritten (nothing is missing, so no internet needed),
// and every file in music that can be played ends up in the playlist
public static class AudioTest {
	public static void Run() {
		Directory.SetCurrentDirectory(AppContext.BaseDirectory);
		string[] files = { "sfx/break_block.ogg", "sfx/place_block.ogg", "music/key.ogg", "music/oxygene.ogg" };
		Directory.CreateDirectory("sfx");
		Directory.CreateDirectory("music");
		foreach (string file in files) File.WriteAllText(file, "my own sound");
		File.WriteAllBytes("music/mine.wav", Silence());

		Audio.Init();
		bool ready = Raylib.IsAudioDeviceReady();
		int tracks = Audio.Playlist.Length;
		Audio.PlayPlaylist();
		Audio.Uninit();

		foreach (string file in files)
			if (File.ReadAllText(file) != "my own sound") throw new Exception($"{file} was overwritten");
		if (tracks != (ready ? 1 : 0)) throw new Exception($"playlist should only have mine.wav, got {tracks} tracks");
		foreach (string file in files.Append("music/mine.wav")) File.Delete(file);
		Console.WriteLine("OK audio");
	}

	// 0.1 s of a .wav file
	private static byte[] Silence() {
		var stream = new MemoryStream();
		var wav = new BinaryWriter(stream);
		wav.Write(Encoding.ASCII.GetBytes("RIFF")); wav.Write(36 + 8820); wav.Write(Encoding.ASCII.GetBytes("WAVEfmt "));
		wav.Write(16); wav.Write((short)1); wav.Write((short)1); wav.Write(44100); wav.Write(88200); wav.Write((short)2); wav.Write((short)16);
		wav.Write(Encoding.ASCII.GetBytes("data")); wav.Write(8820); wav.Write(new byte[8820]);
		return stream.ToArray();
	}
}
