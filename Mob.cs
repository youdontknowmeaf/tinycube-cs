using Raylib_cs;
using System.Numerics;

namespace tinycube;

// The goofy Steve that runs around with flailing arms, from the first versions of Minecraft.
// Moves and animates like the original: 20 ticks a second, all speeds are in blocks per tick.
public class Mob {
	private const float tick_length = 1.0f / 20;
	private const float Pixel = 0.058333334f; // size of one skin pixel in blocks

	private static readonly List<Mob> All = new();
	private static readonly Random Random = new();
	private static float Unspent = 0.0f; // time that is not a full tick yet

	public Vector3 Pos; // feet
	private Vector3 old_pos, Speed;
	private float Rot = Rand() * MathF.Tau, Turning;
	private readonly float time_offset = Rand() * 1000; // so they don't move in sync

	// Boxes of the body in pixels, Y goes down. Pivot = the point it rotates around, u and v = place on the skin
	private static readonly (Vector3 pivot, Vector3 min, Vector3 size, int u, int v)[] Parts = {
		(new(0, 0, 0),   new(-4, -8, -4), new(8, 8, 8),  0, 0),   // head
		(new(0, 0, 0),   new(-4, 0, -2),  new(8, 12, 4), 16, 16), // body
		(new(-5, 2, 0),  new(-3, -2, -2), new(4, 12, 4), 40, 16), // arms
		(new(5, 2, 0),   new(-1, -2, -2), new(4, 12, 4), 40, 16),
		(new(-2, 12, 0), new(-2, 0, -2),  new(4, 12, 4), 0, 16),  // legs
		(new(2, 12, 0),  new(-2, 0, -2),  new(4, 12, 4), 0, 16),
	};

	private static float Rand() {
		return Random.NextSingle();
	}

	public Mob(int? x = null, int? y = null, int? z = null) {
		Spawn(x, y, z);
	}

	// Adds one Steve to the world, call it again for more of them
	public static void InitMob(int? X = null, int? Y = null, int? Z = null) {
		var mob = new Mob(X, Y, Z);
		All.Add(mob);
		Console.WriteLine($"Initialised {(Lolcat.GHikwh782hh ? "retarded Steve" : "mob object")} at {mob.Pos.X:0}, {mob.Pos.Y:0}, {mob.Pos.Z:0}");
	}

	// Near the middle of the world by default, that's where the player starts
	private void Spawn(int? x = null, int? y = null, int? z = null) {
		int sx = x ?? WorldManage.Size / 2 + Random.Next(-5, 6);
		int sz = z ?? WorldManage.Size / 2 + Random.Next(-5, 6);
		int sy = y ?? WorldManage.GroundHeight(sx, sz);
		Pos = old_pos = new Vector3(sx + 0.5f, sy + 0.001f, sz + 0.5f);
		Speed = Vector3.Zero;
	}

	// He is as big as the player, but Player.Collides wants the eyes and not the feet
	private static bool Collides(Vector3 feet) {
		return Player.Collides(feet + new Vector3(0, Player.eye_height, 0));
	}

	public static void Update() {
		Unspent += MathF.Min(Raylib.GetFrameTime(), 0.25f);
		for(; Unspent >= tick_length; Unspent -= tick_length)
			foreach (Mob mob in All) mob.Tick();
	}

	public void Tick() {
		while (Collides(Pos)) Pos.Y++; // someone put a block on him
		old_pos = Pos;

		// Runs forward all the time, just turns and jumps randomly
		Turning = Turning * 0.99f + (Rand() - Rand()) * Rand() * Rand() * 0.08f;
		Rot += Turning;
		bool on_ground = Collides(Pos with { Y = Pos.Y - 0.01f });
		if (on_ground && Rand() < 0.08f) Speed.Y = 0.5f;
		Speed += new Vector3(MathF.Sin(Rot), 0, MathF.Cos(Rot)) * (on_ground ? 0.1f : 0.02f);
		Speed.Y = MathF.Max(Speed.Y - 0.08f, -0.9f); // under 1 block, so no falling through the floor

		Vector3 to = Pos + Speed;
		if (!Collides(Pos with { X = to.X })) Pos.X = to.X; else Speed.X = 0;
		if (!Collides(Pos with { Z = to.Z })) Pos.Z = to.Z; else Speed.Z = 0;
		if (!Collides(Pos with { Y = to.Y })) Pos.Y = to.Y;
		else {
			if (Speed.Y < 0) Pos.Y = MathF.Floor(Pos.Y) + 0.001f; // right on top of the block
			Speed.Y = 0;
		}

		float friction = on_ground ? 0.637f : 0.91f;
		Speed *= new Vector3(friction, 0.98f, friction);
		if (Pos.Y < -20.0f) Spawn(); // fell off the world
	}

	// Has to be called before the world is drawn, or he won't be visible through water
	public static void Draw() {
		Rlgl.SetTexture(Texture.Map[Texture.Find("mob_steve")].Id);
		Rlgl.Begin(DrawMode.Quads);
		Rlgl.Color4ub(255, 255, 255, 255);
		foreach (Mob mob in All) mob.DrawBody();
		Rlgl.End();
		Rlgl.SetTexture(0);
		Rlgl.DrawRenderBatchActive();
	}

	private void DrawBody() {
		float time = (float)(Raylib.GetTime() * 10 % 100000) + time_offset;
		float swing = MathF.Sin(time * 0.6662f);
		Vector3[] angles = {
			new(MathF.Sin(time) * 0.8f, MathF.Sin(time * 0.83f), 0),
			Vector3.Zero,
			new(-swing * 2, 0, MathF.Sin(time * 0.2312f) + 1),
			new(swing * 2, 0, MathF.Sin(time * 0.2812f) - 1),
			new(swing * 1.4f, 0, 0),
			new(-swing * 1.4f, 0, 0),
		};
		Matrix4x4 body = Matrix4x4.CreateRotationY(Rot + MathF.PI)
			* Matrix4x4.CreateTranslation(0, -MathF.Abs(swing) * 5 - 23, 0)
			* Matrix4x4.CreateScale(Pixel, -Pixel, Pixel)
			* Matrix4x4.CreateTranslation(Vector3.Lerp(old_pos, Pos, Unspent / tick_length));

		for(int i = 0; i < Parts.Length; i++) {
			var (pivot, min, size, u, v) = Parts[i];
			DrawBox(min, size, u, v, Matrix4x4.CreateRotationX(angles[i].X)
				* Matrix4x4.CreateRotationY(angles[i].Y)
				* Matrix4x4.CreateRotationZ(angles[i].Z)
				* Matrix4x4.CreateTranslation(pivot) * body);
		}
	}

	// Sides are laid out on the skin like an unfolded box
	private static void DrawBox(Vector3 min, Vector3 size, int u, int v, Matrix4x4 matrix) {
		float w = size.X, h = size.Y, d = size.Z;
		Vector3 P(int x, int y, int z) => Vector3.Transform(min + size * new Vector3(x, y, z), matrix);
		Vector3 a = P(0, 0, 0), b = P(1, 0, 0), c = P(1, 1, 0), e = P(0, 1, 0);     // front
		Vector3 a2 = P(0, 0, 1), b2 = P(1, 0, 1), c2 = P(1, 1, 1), e2 = P(0, 1, 1); // back
		DrawFace(b2, b, c, c2, u + d + w, v + d, d, h);
		DrawFace(a, a2, e2, e, u, v + d, d, h);
		DrawFace(b2, a2, a, b, u + d, v, w, d);
		DrawFace(c, e, e2, c2, u + d + w, v, w, d);
		DrawFace(b, a, e, c, u + d, v + d, w, h);
		DrawFace(a2, b2, c2, e2, u + d + w + d, v + d, w, h);
	}

	// Corners: top right, top left, bottom left, bottom right on the skin
	private static void DrawFace(Vector3 tr, Vector3 tl, Vector3 bl, Vector3 br, float u, float v, float w, float h) {
		Vertex(br, u + w, v + h);
		Vertex(bl, u, v + h);
		Vertex(tl, u, v);
		Vertex(tr, u + w, v);
	}

	private static void Vertex(Vector3 pos, float u, float v) {
		Rlgl.TexCoord2f(u / 64, v / 32); // the skin is 64x32
		Rlgl.Vertex3f(pos.X, pos.Y, pos.Z);
	}
}
