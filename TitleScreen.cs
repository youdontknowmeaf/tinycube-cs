/*
Owner: Hekate_
Written by: Hekate_ (I know nmac touched this file...)
Desc:
Boot/Title screen with initial world settings.
*/

using Raylib_cs;

namespace tinycube;

public class TitleScreen
{
	private const int exit_call = 0;
	private const int run_call = 1;
	
	private static int Status;
	public static bool done = false;


	private static bool Render()
	{
		Raylib.BeginDrawing();
		Raylib.ClearBackground(Color.Gray);
		Action.ScanEssentials();
		Raylib.DrawText($"{Info.Name} C#,\n{Info.Version} by {Info.Devs}\n{Info.Link}", 5, 5, Helper.GetFontSize(), Color.Black);
		Status = Menu.BootMenuUpdate();
		Raylib.EndDrawing();

		if (Status == run_call)
		{
			Raylib.DisableCursor();
			done = true;
			return true;
		}
		if (Status == exit_call)
		{
			Helper.should_quit = true;
			done = true;
			return true;
		}
		return false;
	}
	public static void Update()
	{
		if (!Helper.is_web_assembly)
		{
			Raylib.EnableCursor();
			while (!Raylib.WindowShouldClose())
				if (Render()) return;
			Helper.should_quit = true; // fallback incase something goes to shit
		}
		else if (!Raylib.WindowShouldClose())
		{
			Render();
		}
	}

}
