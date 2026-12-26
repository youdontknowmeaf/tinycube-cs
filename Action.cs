using Raylib_cs;

namespace tinycube;

public static class Actions {

public static void scan_actions(int hitX, int hitY, int hitZ, int placeX, int placeY, int placeZ) {
	if (Raylib.IsMouseButtonPressed(MouseButton.Left))
		WorldManage.SetBlock(hitX, hitY, hitZ, WorldManage.AIR);
	if (Raylib.IsMouseButtonPressed(MouseButton.Right))
		WorldManage.SetBlock(placeX, placeY, placeZ, Texture.CurrentBlock);

	if (Raylib.IsKeyPressed(KeyboardKey.One)) {
		Texture.CurrentBlock = 0;
	}
	if (Raylib.IsKeyPressed(KeyboardKey.Two)) {
		Texture.CurrentBlock = 1;
	}

	}

public static bool scan_key_menu() {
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

public static bool scan_key_settings()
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
