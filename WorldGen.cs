using Raylib_cs;

namespace tinycube;

// Fills WorldManage.WorldData with a new world. Numbers you may want to change are in world.json
public static class WorldGen {
	private static readonly WorldProperties props = WorldProperties.Current;
	private static Random random = new Random();

	public static void Generate() {
		int seed = props.Seed ?? Random.Shared.Next();
		Console.WriteLine($"[World] Seed: {seed}");
		random = new Random(seed);

		if (props.Superflat) {
			Flat();
			return;
		}
		Terrain();
		int area = WorldManage.Chunks * WorldManage.Chunks;
		Veins(Block.coal_ore, area * 4);
		Veins(Block.iron_ore, area * 3);
		Veins(Block.Gravel, area * 2);
		Veins(Block.gold_ore, area);
		Veins(Block.Lava, area / 2);
		for(int i = 0; i < area * props.TreesPerChunk; i++)
			Tree(random.Next(2, WorldManage.Size - 2), random.Next(2, WorldManage.Size - 2));
	}

	// Bedrock, 2 dirt and grass
	private static void Flat() {
		for(int x = 0; x < WorldManage.Size; x++)
		for(int y = 0; y < WorldManage.Height; y++)
		for(int z = 0; z < WorldManage.Size; z++)
			WorldManage.WorldData[x, y, z] = y switch { 0 => Block.Bedrock, < 3 => Block.Dirt, 3 => Block.Grass, _ => WorldManage.Air };
	}

	// Hills made out of perlin noise
	private static void Terrain() {
		int size = WorldManage.Size;
		Image noise = Raylib.GenImagePerlinNoise(size, size, random.Next(10000), random.Next(10000), size / props.HillSize);
		for(int x = 0; x < size; x++)
		for(int z = 0; z < size; z++) {
			int top = Raylib.GetImageColor(noise, x, z).R * (WorldManage.Height - 16) / 255; // 16 blocks left to build above
			for(int y = 0; y < WorldManage.Height; y++)
				WorldManage.WorldData[x, y, z] = Layer(y, top);
		}
		Raylib.UnloadImage(noise);
	}

	private static byte Layer(int y, int top) {
		if (y == 0) return Block.Bedrock;
		if (y > top) return y <= props.WaterLevel ? Block.Water : WorldManage.Air;
		if (y < top - 3) return Block.Stone;
		if (top <= props.WaterLevel) return Block.Sand; // beaches and bottom of lakes
		if (y < top) return Block.Dirt;
		return top >= props.SnowHeight ? Block.Snow : Block.Grass;
	}

	// Blobs of 10 to 30 blocks inside of stone
	private static void Veins(byte id, int count) {
		for(int i = 0; i < count; i++) {
			int x = random.Next(WorldManage.Size), y = random.Next(WorldManage.Height), z = random.Next(WorldManage.Size);
			for(int left = random.Next(10, 31); left > 0; left--) {
				if (WorldManage.InWorld(x, y, z) && WorldManage.WorldData[x, y, z] == Block.Stone)
					WorldManage.WorldData[x, y, z] = id;
				switch (random.Next(3)) { // go to a random neighbour
					case 0: x += random.Next(2) * 2 - 1; break;
					case 1: y += random.Next(2) * 2 - 1; break;
					case 2: z += random.Next(2) * 2 - 1; break;
				}
			}
		}
	}

	private static void Tree(int x, int z) {
		int ground = WorldManage.GroundHeight(x, z);
		int height = random.Next(4, 7);
		if (ground == 0 || ground + height >= WorldManage.Height) return;
		if (WorldManage.WorldData[x, ground - 1, z] != Block.Grass) return;

		int top = ground + height;
		for(int y = top - 3; y <= top; y++) {
			int radius = y >= top - 1 ? 1 : 2;
			for(int dx = -radius; dx <= radius; dx++)
			for(int dz = -radius; dz <= radius; dz++) {
				bool corner = Math.Abs(dx) == radius && Math.Abs(dz) == radius;
				if (corner && (y == top || random.Next(2) == 0)) continue; // + shape on the top
				if (WorldManage.WorldData[x + dx, y, z + dz] == WorldManage.Air)
					WorldManage.WorldData[x + dx, y, z + dz] = Block.Leaves;
			}
		}
		for(int y = ground; y < top; y++)
			WorldManage.WorldData[x, y, z] = Block.Log;
		WorldManage.WorldData[x, ground - 1, z] = Block.Dirt;
	}
}
