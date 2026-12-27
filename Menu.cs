using Raylib_cs;
using rlImGui_cs;
using ImGuiNET;

namespace tinycube;

public static class Menu {
	public static bool generalmenu = false;
	public static bool settingsmenu = false;

	private static int tmp_fps = Settings.FPS;
	private static bool tmp_vsync = Settings.vsync;
	private static bool tmp_fullscreen = Settings.fullscreen;

	private static bool fps_limit = Settings.fps_limit;

	private static float tmp_fov = Player.FOV;
		
	private static int lastW, lastH;

	public static void Init() {
		rlImGui.Setup(true);
		UpdateFontScale();
		Raylib.DisableCursor();
	}
	
	public static void GeneralMenuUpdate() {
		UpdateFontScale();
		rlImGui.Begin();
		if (ImGui.Begin("TinyCube Menu")) {
			ImGui.Text("Menu:");
			ImGui.Separator();
			ImGui.RadioButton("Grass", ref Texture.CurrentBlock, 0);
			ImGui.RadioButton("Stone", ref Texture.CurrentBlock, 1);
			ImGui.RadioButton("Planks", ref Texture.CurrentBlock, 2);
			ImGui.RadioButton("Bricks", ref Texture.CurrentBlock, 3);
			ImGui.RadioButton("Snow", ref Texture.CurrentBlock, 4);
			ImGui.Separator();
			ImGui.Text("Debug:");
			ImGui.Text($"Version: {Info.Version}");
			ImGui.Text($"Devs: {Info.Devs}");
			ImGui.Text($"Github: {Info.Github}");
			ImGui.Text($"Additional link: {Info.Link}");
			ImGui.Text($"License: {Info.License}");
		} ImGui.End();
		rlImGui.End();
	}

	private static string funfov(float f)
	{
		if (f < 25)
			return "Partial blindness";
		if (f < 105)
			return f.ToString();
		else
			return "Quake pro";
	}
	
	public static void SettingsMenuUpdate()
	{
		UpdateFontScale();
		rlImGui.Begin();
		if (ImGui.Begin("Prefferences")) {
			ImGui.Text("Settings:");
			ImGui.Separator();
			ImGui.Text("Game");
			ImGui.Separator();
			ImGui.Text("Field of view");
			ImGui.SliderFloat("FOV", ref tmp_fov, 1.0f, 110.0f, funfov(tmp_fov));
			ImGui.Text("Gamemode");
			if(ImGui.RadioButton("Creative", Player.flying)) Player.flying = true;
			ImGui.SameLine();
			if(ImGui.RadioButton("Survival", !Player.flying)) Player.flying = false;
			ImGui.Separator();
			ImGui.Text("Application");
			ImGui.Separator();
			ImGui.Text("VSync");
			if(ImGui.RadioButton("True", tmp_vsync)) tmp_vsync = true;
			ImGui.SameLine();
			if(ImGui.RadioButton("False", !tmp_vsync)) tmp_vsync = false;
			ImGui.Separator();
			ImGui.Text("Fullscreen");
			if(ImGui.RadioButton("Fullscreen", tmp_fullscreen)) tmp_fullscreen = true;
			ImGui.SameLine();
			if(ImGui.RadioButton("Windowed", !tmp_fullscreen)) tmp_fullscreen = false;
			ImGui.Separator();
			ImGui.Text("FPS:");
			if(ImGui.RadioButton("Unlimitted", !fps_limit)) fps_limit = false;
			ImGui.SameLine();
			if(ImGui.RadioButton("Capped", fps_limit)) fps_limit = true;
			if(fps_limit) ImGui.DragInt("FPS", ref tmp_fps, 1f, 1, 1024);
			ImGui.Separator();
			if (ImGui.Button("Save"))
			{
				Settings.vsync = tmp_vsync;
				Settings.fullscreen = tmp_fullscreen;
				Settings.FPS = tmp_fps;
				Settings.fps_limit = fps_limit;
				Settings.tmp_FOV = tmp_fov;
				Settings.Save();
			}
			ImGui.SameLine();
			if (ImGui.Button("Apply"))
			{
				Settings.vsync = tmp_vsync;
				Settings.fullscreen = tmp_fullscreen;
				Settings.FPS = tmp_fps;
				Settings.fps_limit = fps_limit;
				Settings.tmp_FOV = tmp_fov;
				Settings.Apply();
			} } ImGui.End();
		rlImGui.End();
	}
	
	private static void UpdateFontScale() {
		int w = Raylib.GetScreenWidth();
		int h = Raylib.GetScreenHeight();
		if (w == lastW && h == lastH) return;
		lastW = w;
		lastH = h;
		float targetPx = Math.Min(w, h) * 0.03f;
		SetMenuFontSize(Math.Clamp(targetPx / 13f, 1.0f, 3.0f));
	}

	public static void SetMenuFontSize(float shit) {
		var io = ImGui.GetIO();
		io.FontGlobalScale = shit;
	}

	public static void Uninit() {
		rlImGui.Shutdown();
	}
}
