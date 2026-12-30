using Raylib_cs;
using System.Numerics;

namespace tinycube;

public static class Actions {

	private static bool EligibleForPlaceBlock()
	{
		if (Settings.Cheats || Settings.Gamemode) return true;
		if (!Settings.Gamemode && Player.Inventory[Texture.CurrentBlock] != 0) return true;
		return false;
	}
	
public static void ScanActions(int hitX, int hitY, int hitZ, int placeX, int placeY, int placeZ) {
	if (Raylib.IsMouseButtonPressed(MouseButton.Left) && WorldManage.WorldData[hitX, hitY, hitZ] != Block.BEDROCK) {
		Player.CountBlock(WorldManage.WorldData[hitX, hitY, hitZ], 1);
		WorldManage.SetBlock(hitX, hitY, hitZ, WorldManage.AIR);
	}
	if (Raylib.IsMouseButtonPressed(MouseButton.Right) && WorldManage.InWorld(placeX, placeY, placeZ) && EligibleForPlaceBlock()) {
		Player.CountBlock(Texture.CurrentBlock, -1);
		WorldManage.SetBlock(placeX, placeY, placeZ, Texture.CurrentBlock);
	}
}

public static void ScanKeysBlock() {
	if (Raylib.IsKeyPressed(KeyboardKey.One)) {
		Texture.CurrentBlock = 0;
	}
	if (Raylib.IsKeyPressed(KeyboardKey.Two)) {
		Texture.CurrentBlock = 1;
	}
}

// 1 if the first key is held, -1 if the second one, 0 if none or both
private static int axis(KeyboardKey plus, KeyboardKey minus) {
	return (Raylib.IsKeyDown(plus) ? 1 : 0) - (Raylib.IsKeyDown(minus) ? 1 : 0);
}

// X - forward, Y - right, Z - up (only used when flying)
public static Vector3 ScanKeysMove() {
	return new Vector3(
		axis(KeyboardKey.W, KeyboardKey.S),
		axis(KeyboardKey.D, KeyboardKey.A),
		axis(KeyboardKey.Space, KeyboardKey.LeftShift));
}

public static bool ScanKeyJump() {
	return Raylib.IsKeyDown(KeyboardKey.Space);
}

public static bool ScanKeyMenu()
{
	if (Raylib.IsKeyPressed(KeyboardKey.F3)) Settings.Cheats = !Settings.Cheats;
	
	if (Raylib.IsKeyPressed(KeyboardKey.O)) {
		bool next = !Menu.generalmenu;
		if (next) {
			Menu.settingsmenu = false;
			Raylib.EnableCursor();
		} else {
			Raylib.DisableCursor();
		}
		return next;
	}
	return Menu.generalmenu;
}

public static void ScanKeyQOL() {
	if(Raylib.IsKeyPressed(KeyboardKey.F11)) {
		Settings.fullscreen = !Settings.fullscreen;
		Settings.Apply();
	}
}

public static bool ScanKeySettings()
{
	if (Raylib.IsKeyPressed(KeyboardKey.P))
	{
		bool next = !Menu.settingsmenu;
		if (next)
		{
			Menu.generalmenu = false;
			Raylib.EnableCursor();
		}
		else
		{
			Raylib.DisableCursor();
		}
		return next;
	}
	return Menu.settingsmenu;
}
}
