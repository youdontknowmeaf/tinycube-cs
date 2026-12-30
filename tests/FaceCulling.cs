using System.Numerics;
using tinycube;

// Checks how many faces are left after culling
public static class FaceCulling {
	// Area (1 = one block's face) and the number of rectangles it is made of
	private static (int area, int rects) Faces() {
		float area = 0;
		int rects = 0;
		for(int x = 0; x < WorldManage.Size; x += Chunk.Size)
		for(int z = 0; z < WorldManage.Size; z += Chunk.Size)
		foreach (var v in new Chunk(x, z).VisibleFaces().Values)
		for(int i = 0; i < v.Count; i += 6, rects++)
			area += Vector3.Distance(v[i].pos, v[i + 1].pos) * Vector3.Distance(v[i + 1].pos, v[i + 2].pos);
		return ((int)MathF.Round(area), rects);
	}

	private static void Check(string name, int area, int rects) {
		var got = Faces();
		if (got != (area, rects)) throw new Exception($"{name}: expected {(area, rects)}, got {got}");
		Console.WriteLine($"OK {name}");
	}

	private static void Fill(int min_x, int max_x, byte id) {
		for(int x = min_x; x <= max_x; x++)
		for(int y = 0; y < 3; y++)
		for(int z = 0; z < 3; z++)
			WorldManage.WorldData[x, y, z] = id;
	}

	private static void Clear() {
		for(int x = 0; x < WorldManage.Size; x++)
		for(int y = 0; y < WorldManage.Height; y++)
		for(int z = 0; z < WorldManage.Size; z++)
			WorldManage.WorldData[x, y, z] = WorldManage.Air;
	}

	public static void Run() {
		Clear();
		Check("empty world", 0, 0);

		WorldManage.WorldData[Chunk.Size - 1, 5, 5] = 1;
		Check("single block", 6, 6);
		WorldManage.WorldData[Chunk.Size, 5, 5] = 0;
		Check("2 blocks touching across chunks", 10, 10);
		WorldManage.WorldData[Chunk.Size - 1, 5, 5] = WorldManage.WorldData[Chunk.Size, 5, 5] = WorldManage.Air;

		Fill(0, 2, 1);
		Check("3x3x3 cube at the world's edge", 54, 6);
		WorldManage.WorldData[1, 1, 1] = WorldManage.Air;
		Check("3x3x3 cube with a hole inside", 60, 12);

		// See-through blocks: leaves don't hide stone, stone hides leaves, 2 waters hide each other
		Clear();
		WorldManage.WorldData[5, 5, 5] = Block.Stone;
		WorldManage.WorldData[6, 5, 5] = Block.Leaves;
		Check("stone next to leaves", 11, 11);
		Clear();
		WorldManage.WorldData[5, 5, 5] = WorldManage.WorldData[6, 5, 5] = Block.Water;
		Check("2 waters", 10, 6);

		// Random mess, compared with counting faces one by one
		var random = new Random(1);
		for(int x = 0; x < WorldManage.Size; x++)
		for(int y = 0; y < WorldManage.Height; y++)
		for(int z = 0; z < WorldManage.Size; z++)
			WorldManage.WorldData[x, y, z] = (byte)(random.Next(2) == 0 ? WorldManage.Air : random.Next(2));
		int expected = 0;
		for(int x = 0; x < WorldManage.Size; x++)
		for(int y = 0; y < WorldManage.Height; y++)
		for(int z = 0; z < WorldManage.Size; z++)
			if (WorldManage.IsSolid(x, y, z))
				foreach (var (dx, dy, dz) in new[] { (1, 0, 0), (-1, 0, 0), (0, 1, 0), (0, -1, 0), (0, 0, 1), (0, 0, -1) })
					if (!WorldManage.IsSolid(x + dx, y + dy, z + dz)) expected++;
		if (Faces().area != expected) throw new Exception($"random world: expected {expected}, got {Faces().area}");
		Console.WriteLine("OK random world");
	}
}
