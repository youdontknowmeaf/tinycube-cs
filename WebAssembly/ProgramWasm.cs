/*
Owner: Hekate_
Written by: Hekate_ (98%)
Desc:
Example BUT for wasm
*/

using Raylib_cs;
using System.Numerics;
using System.Runtime.InteropServices.JavaScript;
using System.Runtime.Versioning;

namespace tinycube.WebAssembly;

[SupportedOSPlatform("browser")]
public static partial class WasmProgram {
    private static bool world_initialized = false;
    private static bool closed = false;

    public static void Main()
    {
        //Settings.Init();
        Raylib.InitWindow(1280, 720, Info.Name);
        Raylib.SetExitKey(KeyboardKey.Null); // Escape unlocks pointer lock in browsers
        // default cuz alot of people still use >1920x1080 displays
        // including me :-) (ThinkPad x230 btw)
        Settings.Apply();

        //Raylib.SetWindowState(ConfigFlags.ResizableWindow);

        Texture.Init();
        //Audio.Init();

        Menu.Init();
        Raylib.EnableCursor();
    }

    [JSExport]
    public static void UpdateFrame()
    {
        if (closed) return;

        if (Raylib.WindowShouldClose() || Helper.should_quit)
        {
            Cleanup();
            return;
        }

        if (!TitleScreen.done)
        {
            TitleScreen.Update();
            if (!TitleScreen.done || Helper.should_quit) return;
        }

        if (!world_initialized)
        {
            WorldManage.InitWorld();
            Player.Init();
            world_initialized = true;
        }

        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.RayWhite);
        if (!Menu.inventory_menu && !Menu.settings_menu) Player.Update();
        Action.ScanEssentials();
        Mob.Update();
        //Audio.UpdateSound();
        //Audio.PlayPlaylist();
        Raylib.BeginMode3D(Player.Camera);
        Mob.Draw();
        WorldManage.DrawWorld();
        Raylib.EndMode3D();

        if (Texture.Crosshair.Id != 0)
        {
            Vector2 huj = Raylib.GetMousePosition();
            Raylib.DrawTexture(Texture.Crosshair,
                (int)huj.X - Texture.Crosshair.Width / 2,
                (int)huj.Y - Texture.Crosshair.Height / 2,
                Color.White);
        }

        Menu.UiUpdate();
        Menu.OverlayUpdate();
        Raylib.EndDrawing();
    }

    private static void Cleanup()
    {
        if (closed) return;
        closed = true;
        if (world_initialized) WorldManage.Unload();
        Texture.Uninit();
        //Audio.Uninit();
        Menu.Uninit();
        Raylib.CloseWindow();
    }
}
