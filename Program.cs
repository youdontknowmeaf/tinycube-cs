/*
Owner: Hekate_
Written by: Hekate_ (98%)
Desc:
Example game using tinycube
~ for documentation check:
~ documentation.md (offline)
~ youdontknowmeaf.github.io/tinycube-cs/documentation (online)
~ Online docs support text based browsers
~ like lynx or w3m

TBD: write the fucking docs.
(My own website or github wiki?)
(Or just a .md/.docx)

Post scriptum:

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
		Raylib.InitWindow(1280, 720, Info.Name);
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
			if (!Menu.general_menu && !Menu.settings_menu) Player.Update();
			Action.ScanKeyQOL();
			Menu.general_menu = Action.ScanKeyMenu();
			Menu.settings_menu = Action.ScanKeySettings();
			Mob.Update();
			Raylib.BeginMode3D(Player.Camera);
				Mob.Draw();
				WorldManage.DrawWorld();
			Raylib.EndMode3D();

			Vector2 huj = Raylib.GetMousePosition();
			Raylib.DrawTexture(Texture.Crosshair,
			(int)huj.X - Texture.Crosshair.Width/2,
			(int)huj.Y - Texture.Crosshair.Height/2,
			Color.White);

			if (Menu.general_menu)
			{
				if (Settings.Gamemode || Settings.Cheats) Menu.GeneralMenuUpdate();
				else Menu.SurvivalMenuUpdate();
			}

			if (Menu.settings_menu) Menu.SettingsMenuUpdate();

			Raylib.DrawText($"Current block: {Texture.Atlas[Texture.current_block]}\nFPS: {Raylib.GetFPS()}{(Settings.Vsync ? " VSync ON" : Settings.FPS)}\n" +
			                $"Menus: 'O' - blocks select, 'P' - Settings\n" +
			                $"Gamemode: {(Settings.Gamemode ? "Creative" : "Survival")}\n" +
			                $"{(Settings.Cheats ? "Cheats activated\n" : "")}",
				10, 10, 
				Helper.GetFontSize(),
				Color.Black);
			Raylib.EndDrawing();
		}
		WorldManage.Unload();
		Texture.Uninit();
		Menu.Uninit();
		Raylib.CloseWindow();
	}
}