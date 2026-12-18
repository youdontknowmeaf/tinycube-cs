using Raylib_cs;
using System.Numerics;

namespace tinycube;

public static class Program {
	private const int WORLD_SIZE = 10;
	public static void Main() {
		
		Raylib.InitWindow(1280, 720, "TinyCube");
		//Raylib.InitWindow(1920, 1080, "TinyCube");
		//Raylib.InitWindow(2200, 1500, "Tinycube");
		Raylib.SetTargetFPS(1024);
		
		Raylib.SetWindowState(ConfigFlags.ResizableWindow);

		Texture.Init();
		Block.InitDefaultCubeModel();
		
		Menu.Init();
		Menu.SetMenuFontSize(1.5f);

		OptimFuncs.InitWorld(WORLD_SIZE, WORLD_SIZE, WORLD_SIZE);
		OptimFuncs.ScanAllWorld(WORLD_SIZE, WORLD_SIZE, WORLD_SIZE);
		Player.Init();

		while (!Raylib.WindowShouldClose()) {
			Raylib.BeginDrawing();
			Raylib.ClearBackground(Color.RayWhite);
			if (!Menu.menu) Player.Update();
			Menu.menu = Actions.scan_key_menu();
			Raylib.BeginMode3D(Player.Camera);
				// OptimFuncs.DrawWorld(128, 128, 128);
OptimFuncs.DrawWorld(OptimFuncs.world.GetLength(0), OptimFuncs.world.GetLength(1), OptimFuncs.world.GetLength(2)); // tmp fix proposed by smn

				Render.DrawOutline(0.0f, 0.0f, 0.0f, Color.DarkGray);
				Raylib.DrawGrid(WORLD_SIZE, 1.0f);

			Raylib.EndMode3D();

			Vector2 huj = Raylib.GetMousePosition();
			Raylib.DrawTexture(Texture.crosshair,
			(int)huj.X - Texture.crosshair.Width/2,
			(int)huj.Y - Texture.crosshair.Height/2,
			Color.White);
						
			if(Menu.menu) Menu.Update();

			Raylib.DrawText($"Current block: {Texture.atlas[Texture.CurrentBlock]}",
				10, 10, 
				(int)(Math.Min(Raylib.GetScreenWidth(), Raylib.GetScreenHeight()) * 0.03f),
				Color.Black);
			Raylib.DrawFPS(10, 30);
			Raylib.EndDrawing();
		}
                Block.Unload();
		Texture.Uninit();
		Menu.Uninit();
		Raylib.CloseWindow();
	}
}
