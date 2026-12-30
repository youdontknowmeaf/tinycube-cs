/*
Owner: Hekate_
Written by: Hekate_ (I know nmac touched this file...)
Desc:
Boot/Title screen with initial world settings.
*/

using System.Reflection.Metadata.Ecma335;
using Raylib_cs;

namespace tinycube;

public class TitleScreen
{
	private const int exit_call = 0;
	private const int run_call = 1;
	
	private static int Status;
	
	public static void Update()
	{
		Raylib.EnableCursor();
		while (!Raylib.WindowShouldClose())
		{
			Raylib.BeginDrawing();
			Raylib.ClearBackground(Color.Gray);
			Action.ScanKeyQOL();
			Raylib.DrawText($"{Info.Name} C#,\n{Info.Version} by {Info.Devs}\n{Info.Link}", 5, 5, Helper.GetFontSize(), Color.Black);
			Status = Menu.BootMenuUpdate();
			Raylib.EndDrawing();

			if (Status == run_call)
			{
				Raylib.DisableCursor();
				return;
			}
			if (Status == exit_call)
			{
				Helper.should_quit = true;
				return;
			}
		}
		Helper.should_quit = true; // fallback incase something goes to shit
	}

}
