using Raylib_cs;
using System.Numerics;

namespace tinycube;

public static class Actions {

public static void scan_actions(int hitX, int hitY, int hitZ, int placeX, int placeY, int placeZ) {
	if (Raylib.IsMouseButtonPressed(MouseButton.Left)) {
                                OptimFuncs.WorldData[hitX, hitY, hitZ] = 69;
                                if (OptimFuncs.world[hitX, hitY, hitZ] != null) {
                                        OptimFuncs.world[hitX, hitY, hitZ].visible = false;
                                }
                                OptimFuncs.ScanNeighbours(hitX, hitY, hitZ, 64, 64, 64);
				OptimFuncs.world[hitX, hitY, hitZ] = null;
                        }
        if (Raylib.IsMouseButtonPressed(MouseButton.Right)) {
				if (placeX >= 0 && placeX < 64 && placeY >= 0 && placeY < 64 && placeZ >= 0 && placeZ < 64) {
					OptimFuncs.WorldData[placeX, placeY, placeZ] = Texture.CurrentBlock;
					if (OptimFuncs.world[placeX, placeY, placeZ] == null) {
						OptimFuncs.world[placeX, placeY, placeZ] = new Block(
								new Vector3(placeX, placeY, placeZ),
								OptimFuncs.WorldData[placeX, placeY, placeZ]);
						OptimFuncs.world[placeX, placeY, placeZ]!.Init();
					}
					OptimFuncs.world[placeX, placeY, placeZ]!.visible = true;
					OptimFuncs.ScanNeighbours(placeX, placeY, placeZ, 64, 64, 64);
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
