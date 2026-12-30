using System.Numerics;
using tinycube;

// Mobs: run around without ending up inside of blocks or below the world
public static class MobTest {
	public static void Run() {
		WorldGen.Generate(); // they need something to run on
		for(int i = 0; i < 20; i++) {
			var mob = new Mob();
			Vector3 start = mob.Pos;
			float moved = 0;
			for(int tick = 0; tick < 2000; tick++) {
				mob.Tick();
				moved = MathF.Max(moved, Vector3.Distance(start, mob.Pos));
				if (Player.Collides(mob.Pos + new Vector3(0, Player.eye_height, 0)) || mob.Pos.Y < -20)
					throw new Exception($"mob is stuck at {mob.Pos}");
			}
			if (moved < 1) throw new Exception("mob doesn't move");
		}
		Console.WriteLine("OK mobs");
	}
}
