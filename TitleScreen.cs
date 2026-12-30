using System.Reflection.Metadata.Ecma335;
using Raylib_cs;

namespace tinycube;

public class TitleScreen
{
	private const int EXIT_CALL = 0;
	private const int RUN_CALL = 1;
	
	private static int Status;
	
	public static void Update()
	{
		Raylib.EnableCursor();
		while (!Raylib.WindowShouldClose())
		{
			Raylib.BeginDrawing();
			Raylib.ClearBackground(Color.Gray);
			Action.ScanKeyQOL();
			Raylib.DrawText($"{Info.NAME} C#,\n{Info.Version} by {Info.Devs}\n{Info.Link}", 5, 5, Helper.GetFontSize(), Color.Black);
			Status = Menu.BootMenuUpdate();
			Raylib.EndDrawing();

			if (Status == RUN_CALL)
			{
				Raylib.DisableCursor();
				return;
			}
			if (Status == EXIT_CALL)
			{
				Helper.should_quit = true;
				return;
			}
		}
		Helper.should_quit = true; // window closed
	}

}
