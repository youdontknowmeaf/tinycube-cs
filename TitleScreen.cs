using System.Reflection.Metadata.Ecma335;
using Raylib_cs;

//tmp
using System;


namespace tinycube;

public class TitleScreen
{
	private static int EXIT_CALL = 0;
	private static int RUN_CALL = 1;
	private static int OTHER_CALL = 2;
	
	private static int status;
	
	public static void Update()
	{
		Raylib.EnableCursor();
		while (!Raylib.WindowShouldClose())
		{
			Raylib.BeginDrawing();
			Raylib.ClearBackground(Color.Gray);
			Raylib.DrawText($"TinyCube C#,\n{Info.Version} by {Info.Devs}\n{Info.Link}", 5, 5, Helper.GetFontSize(), Color.Black);
			status = Menu.BootMenu();
			Raylib.EndDrawing();

			if (status == RUN_CALL)
			{
				Raylib.DisableCursor();
				return;
			}
			if (status == EXIT_CALL)
			{
				Helper.should_quit = true;
				return;
			}
			if (status == OTHER_CALL)
				Console.Beep();
			// shit here 4 nmac
		}
	}

}