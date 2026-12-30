using tinycube;

// Falling: sand and gravel on it land in order, stone above stays
public static class FallingTest {
	public static void Run() {
		for(int y = 0; y < WorldManage.Height; y++)
			WorldManage.WorldData[5, y, 5] = WorldManage.Air;
		WorldManage.WorldData[5, 0, 5] = Block.Stone;
		WorldManage.WorldData[5, 1, 5] = Block.Water;
		WorldManage.WorldData[5, 8, 5] = Block.Sand;
		WorldManage.WorldData[5, 9, 5] = Block.Gravel;
		WorldManage.WorldData[5, 10, 5] = Block.Stone;
		WorldManage.Fall(5, 7, 5); // like after digging a hole under them
		if (WorldManage.WorldData[5, 1, 5] != Block.Sand || WorldManage.WorldData[5, 2, 5] != Block.Gravel
			|| WorldManage.WorldData[5, 8, 5] != WorldManage.Air || WorldManage.WorldData[5, 9, 5] != WorldManage.Air
			|| WorldManage.WorldData[5, 10, 5] != Block.Stone) throw new Exception("falling is broken");
		Console.WriteLine("OK falling");
	}
}
