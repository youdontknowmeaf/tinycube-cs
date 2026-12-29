using Raylib_cs;
using System.Numerics;

namespace tinycube;

public static class Player {

public static float posx = 0.0f;
public static float posy = 10.0f;
public static float posz = 10.0f;
public static float FOV = 45.0f;
private static float targetx = 0;
private static float targety = 0;
private static float targetz = 0;
private static Vector2 MouseDelta = Raylib.GetMouseDelta();
public static Camera3D Camera; // Nvm
private static float cspeed = 2.0f; // up/down
private static float walkspeed = 5.4f;
private static float sensitivity = 0.17f; // degrees per pixel

public static bool cheats = false;

public static bool gamemode = true;

// How many of each block the player has, the index is the block's id: Inventory[Block.COBBLESTONE]
public static int[] Inventory = new int[Block.All.Length];
private static float vely = 0.0f; // falling/jumping speed
private static float gravity = 25.0f;
private static float jumpspeed = 8.0f; // a bit over 1 block high
private static float swimspeed = 3.0f;
private static float maxfall = 18.0f; // at the max frame time that is under 1 block, so no falling through the floor

// Player's body around the camera
private static Vector3 bodymin = new Vector3(-0.3f, -1.6f, -0.3f);
private static Vector3 bodymax = new Vector3(0.3f, 0.2f, 0.3f);

private static float reach = 10.0f; // self explanatory tbh
private static float raystep = 0.2f;

	public static void Init() {
		Raylib.DisableCursor();
		// Middle of the world, a bit above the ground
		posx = posz = WorldManage.SIZE / 2 + 0.5f;
		posy = WorldManage.GroundHeight(WorldManage.SIZE / 2, WorldManage.SIZE / 2) + 3;
		targety = posy;
		Camera = new Camera3D {
                        Position = new Vector3(posx, posy, posz), // pos
                        Target = new Vector3(targetx, targety, targetz), // look @
                        Up = new Vector3(0.0f, 1.0f, 0.0f),
                        FovY = FOV,
                        Projection = CameraProjection.Perspective
                };
	}

	// +1 when a block was broken, -1 when placed. Only survival counts and it never goes below 0
	public static void CountBlock(int id, int change) {
		if (!gamemode) Inventory[id] = Math.Max(0, Inventory[id] + change);
	}

	private static int Cell(float f) {
		return (int)MathF.Floor(f);
	}

	private static bool Collides(Vector3 pos) {
		Vector3 min = pos + bodymin, max = pos + bodymax;
		for(int x = Cell(min.X); x <= Cell(max.X); x++)
		for(int y = Cell(min.Y); y <= Cell(max.Y); y++)
		for(int z = Cell(min.Z); z <= Cell(max.Z); z++)
			if (WorldManage.IsSolid(x, y, z)) return true;
		return false;
	}

	private static bool StandsIn(int x, int y, int z) {
		Vector3 min = Camera.Position + bodymin, max = Camera.Position + bodymax;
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

		bool onground = Collides(pos with { Y = pos.Y - 0.01f });
		if (onground && Actions.ScanKeyJump()) vely = jumpspeed;
		vely = MathF.Max(vely - gravity * dt, -maxfall);

		if (WorldManage.IsFluid(Cell(pos.X), Cell(pos.Y + bodymin.Y), Cell(pos.Z))) {
			bool blocked = pos.X != to.X || pos.Z != to.Z;
			if (!Actions.ScanKeyJump()) vely = -swimspeed / 2; // sinking
			else vely = blocked ? jumpspeed : swimspeed; // the jump is for climbing out on the shore
		}

		float newy = pos.Y + vely * dt;
		if (!Collides(pos with { Y = newy })) {
			pos.Y = newy;
		} else {
			// Land right on top of the block, 0.001 so we don't touch it
			if (vely < 0) pos.Y = Cell(pos.Y + bodymin.Y) - bodymin.Y + 0.001f;
			vely = 0.0f;
		}
		MoveTo(pos);
		if (pos.Y < -20.0f) { // fell off the world
			vely = 0.0f;
			MoveTo(new Vector3(posx, WorldManage.GroundHeight((int)posx, (int)posz) + 3, posz));
		}
	}

	public static void Update() {
		MouseDelta = Raylib.GetMouseDelta();
		Actions.ScanKeysBlock();
		float dt = MathF.Min(Raylib.GetFrameTime(), 0.05f);
		Vector3 move = Actions.ScanKeysMove() * new Vector3(walkspeed, walkspeed, gamemode ? cspeed : 0.0f) * dt;
		Vector3 look = new Vector3(MouseDelta * sensitivity, 0.0f); // Z is the tilt, always 0
		if (gamemode) vely = 0.0f;
		else Unstuck();
		Vector3 oldpos = Camera.Position;
		Raylib.UpdateCameraPro(ref Camera, move, look, 0.0f);
		if (!gamemode) Walk(oldpos, Camera.Position, dt);

		Raylib.SetMousePosition(Raylib.GetScreenWidth()/2, Raylib.GetScreenHeight()/2);

		Ray ray = Raylib.GetMouseRay(Raylib.GetMousePosition(), Camera);
		
		Vector3 RayPos = ray.Position;
		Vector3 RayDir = Vector3.Normalize(ray.Direction);
		float traveled = 0.0f;
		bool hit = false;
		int hitX = 0, hitY = 0, hitZ = 0;
		int placeX = -1, placeY = -1, placeZ = -1;
		int lastX = -999, lastY = -999, lastZ = -999;

		while (traveled < reach) {
			int x = (int)MathF.Floor(RayPos.X);
			int y = (int)MathF.Floor(RayPos.Y);
			int z = (int)MathF.Floor(RayPos.Z);

			if (x != lastX || y != lastY || z != lastZ) {
				if (WorldManage.InWorld(x, y, z)) {
					if (WorldManage.GetBlock(x, y, z) is { Fluid: false }) {
						hit = true;
						hitX = x; hitY = y; hitZ = z;
						placeX = lastX; placeY = lastY; placeZ = lastZ;
						break;
					}
				} else {
					break;
			}
				lastX = x; lastY = y; lastZ = z;	
			}
			RayPos += RayDir * raystep;
			traveled += raystep;
		}

		if (hit) {
			// Don't let the player wall himself in, y -1 is outside of the world so nothing gets placed
			if (!gamemode && StandsIn(placeX, placeY, placeZ)) placeY = -1;
			Actions.ScanActions(hitX, hitY, hitZ, placeX, placeY, placeZ);
		}

		//Camera.Position = new Vector3(posx, posy, posz);
		//Camera.Target = new Vector3(targetx, targety, targetz);
	}
}
