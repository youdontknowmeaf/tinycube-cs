// Run: dotnet run --project tests
// Checks how many faces are left after culling, doesn't open a window.
using System.Numerics;
using tinycube;

// Area (1 = one block's face) and the number of rectangles it is made of
(int area, int rects) Faces() {
	float area = 0;
	int rects = 0;
	for(int x = 0; x < WorldManage.Size; x += Chunk.Size)
	for(int z = 0; z < WorldManage.Size; z += Chunk.Size)
	foreach (var v in new Chunk(x, z).VisibleFaces().Values)
	for(int i = 0; i < v.Count; i += 6, rects++)
		area += Vector3.Distance(v[i].pos, v[i + 1].pos) * Vector3.Distance(v[i + 1].pos, v[i + 2].pos);
	return ((int)MathF.Round(area), rects);
}

void Check(string name, int area, int rects) {
	var got = Faces();
	if (got != (area, rects)) throw new Exception($"{name}: expected {(area, rects)}, got {got}");
	Console.WriteLine($"OK {name}");
}

void Fill(int min_x, int max_x, byte id) {
	for(int x = min_x; x <= max_x; x++)
	for(int y = 0; y < 3; y++)
	for(int z = 0; z < 3; z++)
		WorldManage.WorldData[x, y, z] = id;
}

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

void Clear() {
	for(int x = 0; x < WorldManage.Size; x++)
	for(int y = 0; y < WorldManage.Height; y++)
	for(int z = 0; z < WorldManage.Size; z++)
		WorldManage.WorldData[x, y, z] = WorldManage.Air;
}

// See-through blocks: leaves don't hide stone, stone hides leaves, 2 waters hide each other
Clear();
WorldManage.WorldData[5, 5, 5] = Block.Stone;
WorldManage.WorldData[6, 5, 5] = Block.Leaves;
Check("stone next to leaves", 11, 11);
Clear();
WorldManage.WorldData[5, 5, 5] = WorldManage.WorldData[6, 5, 5] = Block.Water;
Check("2 waters", 10, 6);

// Falling: sand and gravel on it land in order, stone above stays
Clear();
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

// World gen: solid bottom, no unknown blocks
WorldGen.Generate();
for(int x = 0; x < WorldManage.Size; x++)
for(int z = 0; z < WorldManage.Size; z++) {
	if (WorldManage.WorldData[x, 0, z] != Block.Bedrock) throw new Exception($"no bedrock at {x}, {z}");
	for(int y = 0; y < WorldManage.Height; y++)
		if (WorldManage.WorldData[x, y, z] != WorldManage.Air && WorldManage.GetBlock(x, y, z) == null)
			throw new Exception($"unknown block at {x}, {y}, {z}");
}
Console.WriteLine("OK world gen");

// Inventory: counts only in survival, never below 0
Settings.Gamemode = true;
Player.CountBlock(Block.Cobblestone, 1);
if (Player.Inventory[Block.Cobblestone] != 0) throw new Exception("creative should not count blocks");
Settings.Gamemode = false;
Player.CountBlock(Block.Cobblestone, 1);
if (Player.Inventory[Block.Cobblestone] != 1) throw new Exception("broken block was not counted");
Player.CountBlock(Block.Cobblestone, -1);
Player.CountBlock(Block.Cobblestone, -1);
if (Player.Inventory[Block.Cobblestone] != 0) throw new Exception("inventory went below 0");
Console.WriteLine("OK inventory");

// Mobs: run around without ending up inside of blocks or below the world
for(int i = 0; i < 20; i++) {
	var mob = new Mob();
	Vector3 start = mob.Pos;
	float moved = 0;
	for(int tick = 0; tick < 2000; tick++) {
		mob.Tick();
		moved = MathF.Max(moved, Vector3.Distance(start, mob.Pos));
		if (Player.Collides(mob.Pos + new Vector3(0, Info.eye_height, 0)) || mob.Pos.Y < -20)
			throw new Exception($"mob is stuck at {mob.Pos}");
	}
	if (moved < 1) throw new Exception("mob doesn't move");
}
Console.WriteLine("OK mobs");

// Lolcat: only on when lolcat.json says so, broken files are the same as no file
string lolcat = Path.Combine(AppContext.BaseDirectory, "lolcat.json");
File.Delete(lolcat);
if (Lolcat.Load()) throw new Exception("lolcat is on without the file");
foreach (var (json, on) in new[] { ("{\"GHikwh782hh\": true}", true), ("{\"GHikwh782hh\": false}", false), ("{}", false), ("meow", false) }) {
	File.WriteAllText(lolcat, json);
	if (Lolcat.Load() != on) throw new Exception($"lolcat should be {on} with {json}");
}
File.WriteAllText(lolcat, "{\"GHikwh782hh\": true}");
Mob.InitMob();
Lolcat.GHikwh782hh = false;
Mob.InitMob();
File.Delete(lolcat);
Console.WriteLine("OK lolcat");

// Settings: files from before FPS and tmp_FOV were renamed in the code still load, and are saved with the same keys
string settings = Path.Combine(AppContext.BaseDirectory, "settings.json");
File.WriteAllText(settings, "{\"VSync\": true, \"FPS\": 77, \"tmp_FOV\": 60, \"FpsLimit\": false, \"Creative\": false}");
Settings.Load();
if (!Settings.Vsync || Settings.Fps != 77 || Settings.tmp_fov != 60 || Settings.fps_limit || Settings.Gamemode)
	throw new Exception("settings.json was not loaded right");
Settings.Save();
string saved = File.ReadAllText(settings);
if (!saved.Contains("\"FPS\": 77") || !saved.Contains("\"tmp_FOV\": 60")) throw new Exception($"settings.json keys changed: {saved}");
File.Delete(settings);
Console.WriteLine("OK settings");
