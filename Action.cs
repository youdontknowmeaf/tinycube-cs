/*
Owner: Hekate_
Written by: Hekate_ (Primarily)
Desc:
Collection of actions related to scanning button presses, etc.
*/
using Raylib_cs;
using System.Numerics;

namespace tinycube;

public static class Action {

	private static bool EligibleForPlaceBlock()
	{
		if (Settings.Cheats || Settings.Gamemode) return true;
		if (!Settings.Gamemode && Player.Inventory[Texture.current_block] != 0) return true;
		return false;
	}
	
public static void ScanActions(int hit_x, int hit_y, int hit_z, int place_x, int place_y, int place_z) {
	if (Raylib.IsMouseButtonPressed(MouseButton.Left) && WorldManage.WorldData[hit_x, hit_y, hit_z] != Block.Bedrock) {
		Player.CountBlock(WorldManage.WorldData[hit_x, hit_y, hit_z], 1);
		WorldManage.SetBlock(hit_x, hit_y, hit_z, WorldManage.Air);
		Audio.PlaySfx(Audio.hit_block);
	}
	if (Raylib.IsMouseButtonPressed(MouseButton.Right) && WorldManage.InWorld(place_x, place_y, place_z) && EligibleForPlaceBlock()) {
		Player.CountBlock(Texture.current_block, -1);
		WorldManage.SetBlock(place_x, place_y, place_z, Texture.current_block);
		Audio.PlaySfx(Audio.place_block);
	}
}

public static void ScanKeysBlock() {
	if (Raylib.IsKeyPressed(KeyboardKey.One)) {
		Texture.current_block = 0;
	}
	if (Raylib.IsKeyPressed(KeyboardKey.Two)) {
		Texture.current_block = 1;
	}
}

// 1 if the first key is held, -1 if the second one, 0 if none or both
private static int Axis(KeyboardKey plus, KeyboardKey minus) {
	return (Raylib.IsKeyDown(plus) ? 1 : 0) - (Raylib.IsKeyDown(minus) ? 1 : 0);
}

// X - forward, Y - right, Z - up (only used when flying)
public static Vector3 ScanKeysMove() {
	return new Vector3(
		Axis(KeyboardKey.W, KeyboardKey.S),
		Axis(KeyboardKey.D, KeyboardKey.A),
		Axis(KeyboardKey.Space, KeyboardKey.LeftShift));
}

public static bool ScanKeyJump() {
	return Raylib.IsKeyDown(KeyboardKey.Space);
}

public static bool ScanKeyMenu()
{
	if (Raylib.IsKeyPressed(KeyboardKey.F3)) Settings.Cheats = !Settings.Cheats;
	
	if (Raylib.IsKeyPressed(KeyboardKey.O)) {
		bool next = !Menu.general_menu;
		if (next) {
			Menu.settings_menu = false;
			Raylib.EnableCursor();
		} else {
			Raylib.DisableCursor();
		}
		return next;
	}
	return Menu.general_menu;
}

public static void ScanKeyQOL() {
	if(Raylib.IsKeyPressed(KeyboardKey.F11)) {
		Settings.Fullscreen = !Settings.Fullscreen;
		Settings.Apply();
	}
}

public static bool ScanKeySettings()
{
	if (Raylib.IsKeyPressed(KeyboardKey.P))
	{
		bool next = !Menu.settings_menu;
		if (next)
		{
			Menu.general_menu = false;
			Raylib.EnableCursor();
		}
		else
		{
			Raylib.DisableCursor();
		}
		return next;
	}
	return Menu.settings_menu;
}
}
