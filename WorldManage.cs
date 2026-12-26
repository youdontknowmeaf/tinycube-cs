using static System.Console;

namespace tinycube;
public static class WorldManage { 
	public const int SIZE = 64; // X and Z
	public const int HEIGHT = 64;
	public const int AIR = 69;

	public static int[,,] WorldData = new int[SIZE, HEIGHT, SIZE];
	private static Chunk chunk = new Chunk(0, 0);

	public static void InitWorld(int maxx, int maxy, int maxz) {
		if (maxx > SIZE || maxy > HEIGHT || maxz > SIZE) {
			WriteLine($"WORLD SIZE TOO BIG!\nMax world size: {SIZE}x{HEIGHT}x{SIZE}");
			return;
		}
		for(int x = 0; x < SIZE; x++)
		for(int y = 0; y < HEIGHT; y++)
		for(int z = 0; z < SIZE; z++) {
			if (x >= maxx || y >= maxy || z >= maxz)
				WorldData[x, y, z] = AIR;
			else if (y > maxy -2) // a neat layer of grass indeed
				WorldData[x, y, z] = 0;
			else
				WorldData[x, y, z] = 1;
		}
		Chunk.Init();
		chunk.Rebuild();
	}

	public static void DrawWorld() {
		chunk.Draw();
	}

	public static void Unload() {
		chunk.Unload();
	}

	public static bool InWorld(int x, int y, int z) {
		return x >= 0 && x < SIZE && y >= 0 && y < HEIGHT && z >= 0 && z < SIZE;
	}

	// Everything outside of the world counts as air
	public static bool IsSolid(int x, int y, int z) {
		return InWorld(x, y, z) && WorldData[x, y, z] != AIR;
	}

	public static void SetBlock(int x, int y, int z, int id) {
		if (!InWorld(x, y, z)) return;
		WorldData[x, y, z] = id;
		chunk.Rebuild();
	}
}
