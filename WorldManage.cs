using Raylib_cs;
using System.Numerics;

namespace tinycube;
public static class WorldManage { 
	public static readonly int Chunks = WorldProperties.Current.Chunks; // per side
	public static readonly int Size = Chunks * Chunk.Size; // X and Z
	public static readonly int Height = WorldProperties.Current.Height;
	public const byte Air = 69;

	public static byte[,,] WorldData = new byte[Size, Height, Size];
	private static Chunk[,] chunks = new Chunk[Chunks, Chunks];

	public static void InitWorld() {
		WorldGen.Generate();
		Chunk.Init();
		Audio.Init();
		for(int x = 0; x < Chunks; x++)
		for(int z = 0; z < Chunks; z++) {
			chunks[x, z] = new Chunk(x * Chunk.Size, z * Chunk.Size);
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
			chunk?.Unload(); // null when you exit from the title screen
		Audio.Uninit();
	}

	public static bool InWorld(int x, int y, int z) {
		return x >= 0 && x < Size && y >= 0 && y < Height && z >= 0 && z < Size;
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
		int y = Height;
		while (y > 0 && WorldData[x, y - 1, z] == Air) y--;
		return y;
	}

	// Drops sand and gravel at y and right above it, straight to the bottom like in 0.0.14a
	public static void Fall(int x, int y, int z) {
		for(int from = y; from < Height; from++) {
			if (GetBlock(x, from, z) is not { Falls: true }) {
				if (from == y) continue; // could be a hole that was just dug
				return;
			}
			int to = from;
			while (to > 0 && !IsSolid(x, to - 1, z)) to--;
			if (to == from) continue;
			WorldData[x, to, z] = WorldData[x, from, z];
			WorldData[x, from, z] = Air;
		}
	}

	public static void SetBlock(int x, int y, int z, int id) {
		if (!InWorld(x, y, z)) return;
		WorldData[x, y, z] = (byte)id;
		if (id == Air) Audio.PlayBreak(); else Audio.PlayPlace();
		Fall(x, y, z);
		int cx = x / Chunk.Size, cz = z / Chunk.Size;
		chunks[cx, cz].Rebuild();
		// A block on the chunk's edge also changes faces of the chunk next to it
		int inx = x % Chunk.Size, inz = z % Chunk.Size;
		if (inx == 0 && cx > 0) chunks[cx - 1, cz].Rebuild();
		if (inx == Chunk.Size - 1 && cx < Chunks - 1) chunks[cx + 1, cz].Rebuild();
		if (inz == 0 && cz > 0) chunks[cx, cz - 1].Rebuild();
		if (inz == Chunk.Size - 1 && cz < Chunks - 1) chunks[cx, cz + 1].Rebuild();
	}
}
