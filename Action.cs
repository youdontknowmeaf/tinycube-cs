using Raylib_cs;
using System.Numerics;

namespace tinycube;

public static class Actions {

public static void scan_actions(int hitX, int hitY, int hitZ, int placeX, int placeY, int placeZ) {
	if (Raylib.IsMouseButtonPressed(MouseButton.Left)) {
                                WorldManage.WorldData[hitX, hitY, hitZ] = 69;
                                if (WorldManage.world[hitX, hitY, hitZ] != null) {
                                        WorldManage.world[hitX, hitY, hitZ].visible = false;
                                }
                                WorldManage.ScanNeighbours(hitX, hitY, hitZ, 64, 64, 64);
				WorldManage.world[hitX, hitY, hitZ] = null;
                        }
        if (Raylib.IsMouseButtonPressed(MouseButton.Right)) {
				if (placeX >= 0 && placeX < 64 && placeY >= 0 && placeY < 64 && placeZ >= 0 && placeZ < 64) {
					WorldManage.WorldData[placeX, placeY, placeZ] = Texture.CurrentBlock;
					if (WorldManage.world[placeX, placeY, placeZ] == null) {
						WorldManage.world[placeX, placeY, placeZ] = new Block(
								new Vector3(placeX, placeY, placeZ),
								WorldManage.WorldData[placeX, placeY, placeZ]);
						WorldManage.world[placeX, placeY, placeZ]!.Init();
					}
					WorldManage.world[placeX, placeY, placeZ]!.visible = true;
					WorldManage.ScanNeighbours(placeX, placeY, placeZ, 64, 64, 64);
				}
                        }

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
