using static System.Console;

namespace tinycube;
public static class WorldManage { 
	public const int CHUNKS = 4; // per side
	public const int SIZE = CHUNKS * Chunk.SIZE; // X and Z
	public const int HEIGHT = 64;
	public const int AIR = 69;

	public static int[,,] WorldData = new int[SIZE, HEIGHT, SIZE];
	private static Chunk[,] chunks = new Chunk[CHUNKS, CHUNKS];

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
		for(int x = 0; x < CHUNKS; x++)
		for(int z = 0; z < CHUNKS; z++) {
			chunks[x, z] = new Chunk(x * Chunk.SIZE, z * Chunk.SIZE);
			chunks[x, z].Rebuild();
		}
	}

	public static void DrawWorld() {
		foreach (Chunk chunk in chunks)
			chunk.Draw();
	}

	public static void Unload() {
		foreach (Chunk chunk in chunks)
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
		int cx = x / Chunk.SIZE, cz = z / Chunk.SIZE;
		chunks[cx, cz].Rebuild();
		// A block on the chunk's edge also changes faces of the chunk next to it
		int inx = x % Chunk.SIZE, inz = z % Chunk.SIZE;
		if (inx == 0 && cx > 0) chunks[cx - 1, cz].Rebuild();
		if (inx == Chunk.SIZE - 1 && cx < CHUNKS - 1) chunks[cx + 1, cz].Rebuild();
		if (inz == 0 && cz > 0) chunks[cx, cz - 1].Rebuild();
		if (inz == Chunk.SIZE - 1 && cz < CHUNKS - 1) chunks[cx, cz + 1].Rebuild();
	}
}
