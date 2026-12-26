// Run: dotnet run --project tests
// Checks how many faces are left after culling, doesn't open a window.
using tinycube;

int Faces() {
	int vertices = 0;
	for(int x = 0; x < WorldManage.SIZE; x += Chunk.SIZE)
	for(int z = 0; z < WorldManage.SIZE; z += Chunk.SIZE)
		vertices += new Chunk(x, z).VisibleFaces().Values.Sum(v => v.Count);
	return vertices / 6;
}

void Check(string name, int expected) {
	int got = Faces();
	if (got != expected) throw new Exception($"{name}: expected {expected} faces, got {got}");
	Console.WriteLine($"OK {name}");
}

void Fill(int minx, int maxx, int id) {
	for(int x = minx; x <= maxx; x++)
	for(int y = 0; y < 3; y++)
	for(int z = 0; z < 3; z++)
		WorldManage.WorldData[x, y, z] = id;
}

for(int x = 0; x < WorldManage.SIZE; x++)
for(int y = 0; y < WorldManage.HEIGHT; y++)
for(int z = 0; z < WorldManage.SIZE; z++)
	WorldManage.WorldData[x, y, z] = WorldManage.AIR;
Check("empty world", 0);

WorldManage.WorldData[Chunk.SIZE - 1, 5, 5] = 1;
Check("single block", 6);
WorldManage.WorldData[Chunk.SIZE, 5, 5] = 0;
Check("2 blocks touching across chunks", 10);
WorldManage.WorldData[Chunk.SIZE - 1, 5, 5] = WorldManage.WorldData[Chunk.SIZE, 5, 5] = WorldManage.AIR;

Fill(0, 2, 1);
Check("3x3x3 cube at the world's edge", 54);
WorldManage.WorldData[1, 1, 1] = WorldManage.AIR;
Check("3x3x3 cube with a hole inside", 60);
