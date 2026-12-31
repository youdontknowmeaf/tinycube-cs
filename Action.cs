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
	if (Raylib.IsMouseButtonPressed(Bindings.break_block)
	    && WorldManage.WorldData[hit_x, hit_y, hit_z] != Block.Bedrock) {
		Player.CountBlock(WorldManage.WorldData[hit_x, hit_y, hit_z], 1);
		WorldManage.SetBlock(hit_x, hit_y, hit_z, WorldManage.Air);
		Audio.PlaySfx(Audio.hit_block);
	}
	if (Raylib.IsMouseButtonPressed(Bindings.place_block)
	    && WorldManage.InWorld(place_x, place_y, place_z) && EligibleForPlaceBlock()) {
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
		Axis(Bindings.go_forward, Bindings.go_backward),
		Axis(Bindings.go_right, Bindings.go_left),
		Axis(Bindings.go_up, Bindings.go_down));
}

public static bool ScanKeyJump() {
	return Raylib.IsKeyDown(Bindings.jump);
}

public static bool ScanKeyMenu()
{
	if (Raylib.IsKeyPressed(Bindings.cheat_key)) Settings.Cheats = !Settings.Cheats;
	
	if (Raylib.IsKeyPressed(Bindings.blocks_menu)) {
		bool next = !Menu.inventory_menu;
		if (next) {
			Menu.settings_menu = false;
			Raylib.EnableCursor();
		} else {
			Raylib.DisableCursor();
		}
		return next;
	}
	return Menu.inventory_menu;
}

public static void ScanEssentials() {
	if(Raylib.IsKeyPressed(Bindings.fullscreen)) {
		Settings.Fullscreen = !Settings.Fullscreen;
		Settings.Apply();
	}
	if(Raylib.IsKeyPressed(Bindings.summon_mob))
		Mob.InitMob((int)Player.Camera.Position.X, (int)Player.Camera.Position.Y, (int)Player.Camera.Position.Z);
}

public static bool ScanKeySettings()
{
	if (Raylib.IsKeyPressed(Bindings.settings_menu))
	{
		bool next = !Menu.settings_menu;
		if (next)
		{
			Menu.inventory_menu = false;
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
