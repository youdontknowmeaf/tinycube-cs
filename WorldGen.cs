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
		int area = WorldManage.CHUNKS * WorldManage.CHUNKS;
		Veins(Block.COAL_ORE, area * 4);
		Veins(Block.IRON_ORE, area * 3);
		Veins(Block.GRAVEL, area * 2);
		Veins(Block.GOLD_ORE, area);
		Veins(Block.LAVA, area / 2);
		for(int i = 0; i < area * props.TreesPerChunk; i++)
			Tree(random.Next(2, WorldManage.SIZE - 2), random.Next(2, WorldManage.SIZE - 2));
	}

	// Bedrock, 2 dirt and grass
	private static void Flat() {
		for(int x = 0; x < WorldManage.SIZE; x++)
		for(int y = 0; y < WorldManage.HEIGHT; y++)
		for(int z = 0; z < WorldManage.SIZE; z++)
			WorldManage.WorldData[x, y, z] = y switch { 0 => Block.BEDROCK, < 3 => Block.DIRT, 3 => Block.GRASS, _ => WorldManage.AIR };
	}

	// Hills made out of perlin noise
	private static void Terrain() {
		int size = WorldManage.SIZE;
		Image noise = Raylib.GenImagePerlinNoise(size, size, random.Next(10000), random.Next(10000), size / props.HillSize);
		for(int x = 0; x < size; x++)
		for(int z = 0; z < size; z++) {
			int top = Raylib.GetImageColor(noise, x, z).R * (WorldManage.HEIGHT - 16) / 255; // 16 blocks left to build above
			for(int y = 0; y < WorldManage.HEIGHT; y++)
				WorldManage.WorldData[x, y, z] = Layer(y, top);
		}
		Raylib.UnloadImage(noise);
	}

	private static byte Layer(int y, int top) {
		if (y == 0) return Block.BEDROCK;
		if (y > top) return y <= props.WaterLevel ? Block.WATER : WorldManage.AIR;
		if (y < top - 3) return Block.STONE;
		if (top <= props.WaterLevel) return Block.SAND; // beaches and bottom of lakes
		if (y < top) return Block.DIRT;
		return top >= props.SnowHeight ? Block.SNOW : Block.GRASS;
	}

	// Blobs of 10 to 30 blocks inside of stone
	private static void Veins(byte id, int count) {
		for(int i = 0; i < count; i++) {
			int x = random.Next(WorldManage.SIZE), y = random.Next(WorldManage.HEIGHT), z = random.Next(WorldManage.SIZE);
			for(int left = random.Next(10, 31); left > 0; left--) {
				if (WorldManage.InWorld(x, y, z) && WorldManage.WorldData[x, y, z] == Block.STONE)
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
		if (ground == 0 || ground + height >= WorldManage.HEIGHT) return;
		if (WorldManage.WorldData[x, ground - 1, z] != Block.GRASS) return;

		int top = ground + height;
		for(int y = top - 3; y <= top; y++) {
			int radius = y >= top - 1 ? 1 : 2;
			for(int dx = -radius; dx <= radius; dx++)
			for(int dz = -radius; dz <= radius; dz++) {
				bool corner = Math.Abs(dx) == radius && Math.Abs(dz) == radius;
				if (corner && (y == top || random.Next(2) == 0)) continue; // + shape on the top
				if (WorldManage.WorldData[x + dx, y, z + dz] == WorldManage.AIR)
					WorldManage.WorldData[x + dx, y, z + dz] = Block.LEAVES;
			}
		}
		for(int y = ground; y < top; y++)
			WorldManage.WorldData[x, y, z] = Block.LOG;
		WorldManage.WorldData[x, ground - 1, z] = Block.DIRT;
	}
}
