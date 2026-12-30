using tinycube;

// World gen: solid bottom, no unknown blocks
public static class WorldGenTest {
	public static void Run() {
		WorldGen.Generate();
		for(int x = 0; x < WorldManage.Size; x++)
		for(int z = 0; z < WorldManage.Size; z++) {
			if (WorldManage.WorldData[x, 0, z] != Block.Bedrock) throw new Exception($"no bedrock at {x}, {z}");
			for(int y = 0; y < WorldManage.Height; y++)
				if (WorldManage.WorldData[x, y, z] != WorldManage.Air && WorldManage.GetBlock(x, y, z) == null)
					throw new Exception($"unknown block at {x}, {y}, {z}");
		}
		Console.WriteLine("OK world gen");
	}
}
