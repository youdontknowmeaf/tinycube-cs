using Raylib_cs;
using System.Numerics;

namespace tinycube;
public static class WorldManage { 
	public const int CHUNKS = 8; // per side
	public const int SIZE = CHUNKS * Chunk.SIZE; // X and Z
	public const int HEIGHT = 64;
	public const byte AIR = 69;
	private const int SNOW_HEIGHT = 34;

	public static byte[,,] WorldData = new byte[SIZE, HEIGHT, SIZE];
	private static Chunk[,] chunks = new Chunk[CHUNKS, CHUNKS];

	// Makes hills out of perlin noise, diffrent ones on every start
	private static void Generate() {
		Image noise = Raylib.GenImagePerlinNoise(SIZE, SIZE, Random.Shared.Next(10000), Random.Shared.Next(10000), 3.0f);
		for(int x = 0; x < SIZE; x++)
		for(int z = 0; z < SIZE; z++) {
			int top = Raylib.GetImageColor(noise, x, z).R * (HEIGHT - 16) / 255; // 16 blocks left to build above
			for(int y = 0; y < HEIGHT; y++) {
				if (y > top)
					WorldData[x, y, z] = AIR;
				else if (y < top)
					WorldData[x, y, z] = 1;
				else
					WorldData[x, y, z] = (byte)(top >= SNOW_HEIGHT ? 4 : 0); // a neat layer of grass indeed
			}
		}
		Raylib.UnloadImage(noise);
	}

	public static void InitWorld() {
		Generate();
		Chunk.Init();
		for(int x = 0; x < CHUNKS; x++)
		for(int z = 0; z < CHUNKS; z++) {
			chunks[x, z] = new Chunk(x * Chunk.SIZE, z * Chunk.SIZE);
			chunks[x, z].Rebuild();
		}
	}

	public static void DrawWorld() {
		// Skip chunks that are not on the screen
		Matrix4x4 viewprojection = Rlgl.GetMatrixProjection() * Rlgl.GetMatrixModelview();
		foreach (Chunk chunk in chunks)
			if (chunk.Visible(viewprojection)) chunk.Draw(false);
		foreach (Chunk chunk in chunks)
			if (chunk.Visible(viewprojection)) chunk.Draw(true);
	}

	public static void Unload() {
		foreach (Chunk chunk in chunks)
			chunk.Unload();
	}

	public static bool InWorld(int x, int y, int z) {
		return x >= 0 && x < SIZE && y >= 0 && y < HEIGHT && z >= 0 && z < SIZE;
	}

	// What is there? null = air, everything outside of the world counts as air
	public static Block.Kind? GetBlock(int x, int y, int z) {
		if (!InWorld(x, y, z)) return null;
		int id = WorldData[x, y, z];
		return id < Block.All.Length ? Block.All[id] : null;
	}

	// Can't walk through it
	public static bool IsSolid(int x, int y, int z) {
		return GetBlock(x, y, z) is { Solid: true };
	}

	// Water or lava
	public static bool IsFluid(int x, int y, int z) {
		return GetBlock(x, y, z) is { Fluid: true };
	}

	// Y of the first free spot above all blocks
	public static int GroundHeight(int x, int z) {
		int y = HEIGHT;
		while (y > 0 && WorldData[x, y - 1, z] == AIR) y--;
		return y;
	}

	// Drops sand and gravel at y and right above it, straight to the bottom like in 0.0.14a
	public static void Fall(int x, int y, int z) {
		for(int from = y; from < HEIGHT; from++) {
			if (GetBlock(x, from, z) is not { Falls: true }) {
				if (from == y) continue; // could be a hole that was just dug
				return;
			}
			int to = from;
			while (to > 0 && !IsSolid(x, to - 1, z)) to--;
			if (to == from) continue;
			WorldData[x, to, z] = WorldData[x, from, z];
			WorldData[x, from, z] = AIR;
		}
	}

	public static void SetBlock(int x, int y, int z, int id) {
		if (!InWorld(x, y, z)) return;
		WorldData[x, y, z] = (byte)id;
		Fall(x, y, z);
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
