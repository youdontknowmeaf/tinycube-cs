/*
Owner: Hekate_
Written by: Hekate_ (100%)
Desc:
Helpers/Wrappers, various
*/

using Raylib_cs;
using System.Numerics;

namespace tinycube;

public static class Helper
{
	public static bool should_quit = false;
	public static bool is_web_assembly = OperatingSystem.IsBrowser();
	public static void DrawBlock(float x, float y, float z, Color color) {
		Raylib.DrawCube(new Vector3(x + 0.5f, y + 0.5f, z + 0.5f), 1.0f, 1.0f, 1.0f, color);
	}
	
	public static void DrawOutline(float x, float y, float z, Color color) {
                Raylib.DrawCubeWires(new Vector3(x + 0.5f, y + 0.5f, z + 0.5f), 1.0f, 1.0f, 1.0f, color);
        }

	public static int GetFontSize()
	{
		return (int)(Math.Min(Raylib.GetScreenWidth(), Raylib.GetScreenHeight()) * 0.03f);
	}

	public static string GetOS()
	{
		if (OperatingSystem.IsAndroid())     return "Android"; // It needs to be before linux check
		if (OperatingSystem.IsMacCatalyst()) return "MacCatalyst"; // Needs to be before MacOS
		if (OperatingSystem.IsIOS())         return "iOS";         // Same as above
		if (OperatingSystem.IsTvOS())        return "tvOS";
		if (OperatingSystem.IsWatchOS())     return "watchOS";
		if (OperatingSystem.IsMacOS())       return "macOS";
		if (OperatingSystem.IsLinux())       return "Linux";
		if (OperatingSystem.IsWindows())     return "Windows";
		if (OperatingSystem.IsBrowser())     return "Browser";
		if (OperatingSystem.IsWasi())        return "WASI";

		return $"{(Lolcat.GHikwh782hh ? "What the fuck?" : "Unknown")}"; // fuck you.
	}
}

