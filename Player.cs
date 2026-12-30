using Raylib_cs;
using System.Numerics;

namespace tinycube;

public static class Player {

public static float pos_x = 0.0f;
public static float pos_y = 10.0f;
public static float pos_z = 10.0f;
public static float Fov = 45.0f;
private static float target_x = 0;
private static float target_y = 0;
private static float target_z = 0;
private static Vector2 mouse_delta = Raylib.GetMouseDelta();
public static Camera3D Camera; // Nvm
private static float c_speed = 2.0f; // up/down
private static float walk_speed = 5.4f;
private static float Sensitivity = 0.17f; // degrees per pixel


// How many of each block the player has, the index is the block's id: Inventory[Block.Cobblestone]
public static int[] Inventory = new int[Block.All.Length];
private static float vel_y = 0.0f; // falling/jumping speed
private static float Gravity = 25.0f;
private static float jump_speed = 8.0f; // a bit over 1 block high
private static float swim_speed = 3.0f;
private static float max_fall = 18.0f; // at the max frame time that is under 1 block, so no falling through the floor

// Player's body around the camera
public const float eye_height = 1.6f; // above the feet, mobs have the same
private static Vector3 body_min = new Vector3(-0.3f, -eye_height, -0.3f);
private static Vector3 body_max = new Vector3(0.3f, 0.2f, 0.3f);

private static float Reach = 10.0f; // self explanatory tbh
private static float ray_step = 0.2f;

	public static void Init() {
		Raylib.DisableCursor();
		// Middle of the world, a bit above the ground
		pos_x = pos_z = WorldManage.Size / 2 + 0.5f;
		pos_y = WorldManage.GroundHeight(WorldManage.Size / 2, WorldManage.Size / 2) + 3;
		target_y = pos_y;
		Camera = new Camera3D {
                        Position = new Vector3(pos_x, pos_y, pos_z), // pos
                        Target = new Vector3(target_x, target_y, target_z), // look @
                        Up = new Vector3(0.0f, 1.0f, 0.0f),
                        FovY = Fov,
                        Projection = CameraProjection.Perspective
                };
	}

	// +1 when a block was broken, -1 when placed. Only survival counts and it never goes below 0
	public static void CountBlock(int id, int change) {
		if (!Settings.Gamemode) Inventory[id] = Math.Max(0, Inventory[id] + change);
	}

	private static int Cell(float f) {
		return (int)MathF.Floor(f);
	}

	public static bool Collides(Vector3 pos) {
		Vector3 min = pos + body_min, max = pos + body_max;
		for(int x = Cell(min.X); x <= Cell(max.X); x++)
		for(int y = Cell(min.Y); y <= Cell(max.Y); y++)
		for(int z = Cell(min.Z); z <= Cell(max.Z); z++)
			if (WorldManage.IsSolid(x, y, z)) return true;
		return false;
	}

	private static bool StandsIn(int x, int y, int z) {
		Vector3 min = Camera.Position + body_min, max = Camera.Position + body_max;
		return x >= Cell(min.X) && x <= Cell(max.X)
			&& y >= Cell(min.Y) && y <= Cell(max.Y)
			&& z >= Cell(min.Z) && z <= Cell(max.Z);
	}

	// Moves the camera without changing where it looks
	private static void MoveTo(Vector3 pos) {
		Camera.Target += pos - Camera.Position;
		Camera.Position = pos;
	}

	// Pushes the player up when he is inside of a block (you can fly in them but not walk)
	private static void Unstuck() {
		while (Collides(Camera.Position))
			MoveTo(Camera.Position + Vector3.UnitY);
	}

	// Every axis is separate so you slide on walls instead of getting stuck
	private static void Walk(Vector3 from, Vector3 to, float dt) {
		Vector3 pos = from;
		if (!Collides(pos with { X = to.X })) pos.X = to.X;
		if (!Collides(pos with { Z = to.Z })) pos.Z = to.Z;

		bool on_ground = Collides(pos with { Y = pos.Y - 0.01f });
		if (on_ground && Action.ScanKeyJump()) vel_y = jump_speed;
		vel_y = MathF.Max(vel_y - Gravity * dt, -max_fall);

		if (WorldManage.IsFluid(Cell(pos.X), Cell(pos.Y + body_min.Y), Cell(pos.Z))) {
			bool blocked = pos.X != to.X || pos.Z != to.Z;
			if (!Action.ScanKeyJump()) vel_y = -swim_speed / 2; // sinking
			else vel_y = blocked ? jump_speed : swim_speed; // the jump is for climbing out on the shore
		}

		float new_y = pos.Y + vel_y * dt;
		if (!Collides(pos with { Y = new_y })) {
			pos.Y = new_y;
		} else {
			// Land right on top of the block, 0.001 so we don't touch it
			if (vel_y < 0) pos.Y = Cell(pos.Y + body_min.Y) - body_min.Y + 0.001f;
			vel_y = 0.0f;
		}
		MoveTo(pos);
		if (pos.Y < -20.0f) { // fell off the world
			vel_y = 0.0f;
			MoveTo(new Vector3(pos_x, WorldManage.GroundHeight((int)pos_x, (int)pos_z) + 3, pos_z));
		}
	}

	public static void Update() {
		mouse_delta = Raylib.GetMouseDelta();
		Action.ScanKeysBlock();
		float dt = MathF.Min(Raylib.GetFrameTime(), 0.05f);
		Vector3 move = Action.ScanKeysMove() * new Vector3(walk_speed, walk_speed, Settings.Gamemode ? c_speed : 0.0f) * dt;
		Vector3 look = new Vector3(mouse_delta * Sensitivity, 0.0f); // Z is the tilt, always 0
		if (Settings.Gamemode) vel_y = 0.0f;
		else Unstuck();
		Vector3 old_pos = Camera.Position;
		Raylib.UpdateCameraPro(ref Camera, move, look, 0.0f);
		if (!Settings.Gamemode) Walk(old_pos, Camera.Position, dt);

		Raylib.SetMousePosition(Raylib.GetScreenWidth()/2, Raylib.GetScreenHeight()/2);

		Ray ray = Raylib.GetMouseRay(Raylib.GetMousePosition(), Camera);
		
		Vector3 ray_pos = ray.Position;
		Vector3 ray_dir = Vector3.Normalize(ray.Direction);
		float traveled = 0.0f;
		bool hit = false;
		int hit_x = 0, hit_y = 0, hit_z = 0;
		int place_x = -1, place_y = -1, place_z = -1;
		int last_x = -999, last_y = -999, last_z = -999;

		while (traveled < Reach) {
			int x = (int)MathF.Floor(ray_pos.X);
			int y = (int)MathF.Floor(ray_pos.Y);
			int z = (int)MathF.Floor(ray_pos.Z);

			if (x != last_x || y != last_y || z != last_z) {
				if (WorldManage.InWorld(x, y, z)) {
					if (WorldManage.GetBlock(x, y, z) is { Fluid: false }) {
						hit = true;
						hit_x = x; hit_y = y; hit_z = z;
						place_x = last_x; place_y = last_y; place_z = last_z;
						break;
					}
				} else {
					break;
			}
				last_x = x; last_y = y; last_z = z;	
			}
			ray_pos += ray_dir * ray_step;
			traveled += ray_step;
		}

		if (hit) {
			// Don't let the player wall himself in, y -1 is outside of the world so nothing gets placed
			if (!Settings.Gamemode && StandsIn(place_x, place_y, place_z)) place_y = -1;
			Action.ScanActions(hit_x, hit_y, hit_z, place_x, place_y, place_z);
		}

		//Camera.Position = new Vector3(pos_x, pos_y, pos_z);
		//Camera.Target = new Vector3(target_x, target_y, target_z);
	}
}
