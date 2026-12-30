using tinycube;

// Lolcat: only on when lolcat.json says so, broken files are the same as no file
public static class LolcatTest {
	public static void Run() {
		string lolcat = Path.Combine(AppContext.BaseDirectory, "lolcat.json");
		File.Delete(lolcat);
		if (Lolcat.Load()) throw new Exception("lolcat is on without the file");
		foreach (var (json, on) in new[] { ("{\"GHikwh782hh\": true}", true), ("{\"GHikwh782hh\": false}", false), ("{}", false), ("meow", false) }) {
			File.WriteAllText(lolcat, json);
			if (Lolcat.Load() != on) throw new Exception($"lolcat should be {on} with {json}");
		}
		File.WriteAllText(lolcat, "{\"GHikwh782hh\": true}");
		Mob.InitMob();
		Lolcat.GHikwh782hh = false;
		Mob.InitMob();
		File.Delete(lolcat);
		Console.WriteLine("OK lolcat");
	}
}
