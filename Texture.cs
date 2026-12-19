using Raylib_cs;
using System.Numerics;

namespace tinycube;

public static class Texture {
	public static Texture2D[] map = new Texture2D[69]; // max txts for testing
	private static bool[] loaded = new bool[69];
	public static String[] atlas = new String[70];
	public static Texture2D crosshair;

	public static int CurrentBlock = 0;
	
	public static void Init() {
Directory.SetCurrentDirectory(AppContext.BaseDirectory); //fix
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
	}

	public static void Uninit() {
		for(int i = 0; i < map.Length; i++)
			if (loaded[i])
				Raylib.UnloadTexture(map[i]);
		
		Raylib.UnloadTexture(crosshair);
	}
}
