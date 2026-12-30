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
	public static void Main()
	{
		Settings.Init();
		Raylib.InitWindow(1280, 720, "TinyCube");
		// default cuz alot of people still use >1920x1080 displays
		// including me :-) (ThinkPad x230 btw)
		Settings.Apply();
		
		Raylib.SetWindowState(ConfigFlags.ResizableWindow);

		Texture.Init();
		
		Menu.Init();

		TitleScreen.Update();
		
		if (!Helper.should_quit) {
			WorldManage.InitWorld();
			Player.Init();
			Mob.InitMob();
		}
		
		while (!Raylib.WindowShouldClose() && !Helper.should_quit) {
			Raylib.BeginDrawing();
			Raylib.ClearBackground(Color.RayWhite);
			if (!Menu.generalmenu && !Menu.settingsmenu) Player.Update();
			Actions.ScanKeyQOL();
			Menu.generalmenu = Actions.ScanKeyMenu();
			Menu.settingsmenu = Actions.ScanKeySettings();
			Mob.Update();
			Raylib.BeginMode3D(Player.Camera);
				Mob.Draw();
				WorldManage.DrawWorld();
			Raylib.EndMode3D();

			Vector2 huj = Raylib.GetMousePosition();
			Raylib.DrawTexture(Texture.crosshair,
			(int)huj.X - Texture.crosshair.Width/2,
			(int)huj.Y - Texture.crosshair.Height/2,
			Color.White);

			if (Menu.generalmenu)
			{
				if (Settings.Gamemode || Settings.Cheats) Menu.GeneralMenuUpdate();
				else Menu.SurvivalMenuUpdate();
			}

			if (Menu.settingsmenu) Menu.SettingsMenuUpdate();

			Raylib.DrawText($"Current block: {Texture.atlas[Texture.CurrentBlock]}\nFPS: {Raylib.GetFPS()}\n" +
			                $"Menus: 'O' - blocks select, 'P' - Settings\n" +
			                $"Gamemode: {(Settings.Gamemode ? "Creative" : "Survival")}\n" +
			                $"{(Settings.Cheats ? "Cheats activated\n" : "")}",
				10, 10, 
				(int)(Math.Min(Raylib.GetScreenWidth(), Raylib.GetScreenHeight()) * 0.03f),
				Color.Black);
			Raylib.EndDrawing();
		}
		WorldManage.Unload();
		Texture.Uninit();
		Menu.Uninit();
		Raylib.CloseWindow();
	}
}
