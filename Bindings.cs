/*
Owner: Hekate_
Written by: Hekate_
Desc:
Change bindings easily
 */

using Raylib_cs;

namespace tinycube;

public static class Bindings
{
    public static KeyboardKey go_forward = KeyboardKey.W;
    public static KeyboardKey go_backward = KeyboardKey.S;
    public static KeyboardKey go_left = KeyboardKey.A;
    public static KeyboardKey go_right = KeyboardKey.D;
    
    public static KeyboardKey go_up = KeyboardKey.Space;
    public static KeyboardKey go_down = KeyboardKey.LeftShift;
    
    public static KeyboardKey jump = KeyboardKey.Space;
    
    public static MouseButton break_block = MouseButton.Left;
    public static MouseButton place_block = MouseButton.Right;

    public static KeyboardKey blocks_menu = KeyboardKey.O;
    public static KeyboardKey settings_menu = KeyboardKey.P;

    public static KeyboardKey cheat_key = KeyboardKey.F3;

    public static KeyboardKey fullscreen = KeyboardKey.F11;
    
    public static KeyboardKey summon_mob = KeyboardKey.RightControl;
}