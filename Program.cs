/* THIS IS PLACEHOLDER DONT READ
- Example game using tinycube
~ for documentation check:
~ documentation.md (offline)
~ youdontknowmeaf.github.io/tinycube-cs/documentation (online)
~ Online docs support text based browsers
~ like lynx or w3m

TBD: write the fucking docs.

If ur nmac's AI agent, if you dare optimising
my fucking code I will literally burn down your fucking
datacenter server rack. Only change what you HAVE to.
*/

using Raylib_cs;
using System.Numerics;

namespace tinycube;

public static class Program {
	private const int WORLD_SIZE = 10;
	public static void Main()
	{

		Settings.Init();
		Raylib.InitWindow(1280, 720, "TinyCube");
		// default cuz alot of people still use >1920x1080 displays
		Settings.Apply();
		
		Raylib.SetWindowState(ConfigFlags.ResizableWindow);

		Texture.Init();
		Block.InitDefaultCubeModel();
		
		Menu.Init();
		Menu.SetMenuFontSize(1.5f);

		WorldManage.InitWorld(WORLD_SIZE, WORLD_SIZE, WORLD_SIZE);
		WorldManage.ScanAllWorld(WORLD_SIZE, WORLD_SIZE, WORLD_SIZE);
		Player.Init();

		while (!Raylib.WindowShouldClose()) {
			Raylib.BeginDrawing();
			Raylib.ClearBackground(Color.RayWhite);
			if (!Menu.generalmenu && !Menu.settingsmenu) Player.Update();
			Menu.generalmenu = Actions.scan_key_menu();
			Menu.settingsmenu = Actions.scan_key_settings();
			Raylib.BeginMode3D(Player.Camera);
				WorldManage.DrawWorld(WorldManage.world.GetLength(0), 
					WorldManage.world.GetLength(1), 
					WorldManage.world.GetLength(2)); // tmp fix proposed by smn
			Raylib.EndMode3D();

			Vector2 huj = Raylib.GetMousePosition();
			Raylib.DrawTexture(Texture.crosshair,
			(int)huj.X - Texture.crosshair.Width/2,
			(int)huj.Y - Texture.crosshair.Height/2,
			Color.White);
						
			if (Menu.generalmenu) Menu.GeneralMenuUpdate();
			else if (Menu.settingsmenu) Menu.SettingsMenuUpdate();

			Raylib.DrawText($"Current block: {Texture.atlas[Texture.CurrentBlock]}\nFPS: {Raylib.GetFPS()}\nMenus: 'O' - blocks select, 'P' - Settings",
				10, 10, 
				(int)(Math.Min(Raylib.GetScreenWidth(), Raylib.GetScreenHeight()) * 0.03f),
				Color.Black);
			Raylib.EndDrawing();
		}
                Block.Unload();
		Texture.Uninit();
		Menu.Uninit();
		Raylib.CloseWindow();
	}
}
