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
		SetBootWorld(WorldProperties.Current);
	}
	
	public static void GeneralMenuUpdate() {
		UpdateFontScale();
		rlImGui.Begin();
		if (ImGui.Begin("TinyCube Menu")) {
			ImGui.Text("Menu:");
			ImGui.Separator();
			for(int id = 0; id < Block.All.Length; id++)
				ImGui.RadioButton(Block.All[id].Name, ref Texture.CurrentBlock, id);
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

	private static bool tmp_bm_worldflat = false;
	private static bool tmp_bm_randseed = true;
	private static int tmp_bm_seed = 0;
	private static bool tmp_bm_showadv = false;
	private static int tmp_bm_waterlevel = 18;
	private static int tmp_bm_snowlevel = 34;
	private static int tmp_bm_chunks = 8;
	private static int tmp_bm_height = 64;
	private static int tmp_bm_treesperchunk = 2;
	private static float tmp_bm_hillsize = 42.0f;

	// Puts these properties in the boot menu
	private static void SetBootWorld(WorldProperties p) {
		tmp_bm_worldflat = p.Superflat;
		tmp_bm_randseed = p.Seed == null;
		tmp_bm_seed = p.Seed ?? 0;
		tmp_bm_waterlevel = p.WaterLevel;
		tmp_bm_snowlevel = p.SnowHeight;
		tmp_bm_chunks = p.Chunks;
		tmp_bm_height = p.Height;
		tmp_bm_treesperchunk = p.TreesPerChunk;
		tmp_bm_hillsize = p.HillSize;
	}

	// What is set in the boot menu. Clamped because ctrl+click on a slider lets you type anything
	private static WorldProperties GetBootWorld() {
		return new WorldProperties(tmp_bm_randseed ? null : tmp_bm_seed, tmp_bm_chunks, tmp_bm_height, tmp_bm_waterlevel,
			tmp_bm_snowlevel, tmp_bm_treesperchunk, tmp_bm_hillsize, tmp_bm_worldflat).Clamped();
	}

	public static int BootMenu()
	{
		int result = -1;
		UpdateFontScale();
		rlImGui.Begin();
		if (ImGui.Begin($"TinyCube {Info.Version}"))
		{
			ImGui.Text("Welcome to TinyCube (C#)");
			ImGui.Text($"Version: {Info.Version}");
			ImGui.Separator();
			ImGui.Text("Game:");
			if(ImGui.RadioButton("Creative", Player.flying)) Player.flying = true;
			ImGui.SameLine();
			if(ImGui.RadioButton("Survival", !Player.flying)) Player.flying = false;
			ImGui.Text("World settings:");
			if(ImGui.RadioButton("Superflat world", tmp_bm_worldflat)) tmp_bm_worldflat = true;
			if(ImGui.RadioButton("Classic world", !tmp_bm_worldflat)) tmp_bm_worldflat = false;
			if (!tmp_bm_worldflat)
			{
				ImGui.Text("Seed:");
				if (ImGui.RadioButton("Random seed", tmp_bm_randseed)) tmp_bm_randseed = true;
				ImGui.SameLine();
				if (ImGui.RadioButton("Set seed", !tmp_bm_randseed)) tmp_bm_randseed = false;
				if (!tmp_bm_randseed) ImGui.InputInt("Seed", ref tmp_bm_seed);
			}

			ImGui.Separator();
				ImGui.Text("Advanced settings:");
				if(ImGui.RadioButton("Show", tmp_bm_showadv)) tmp_bm_showadv = true;
				ImGui.SameLine();
				if(ImGui.RadioButton("Hide", !tmp_bm_showadv)) tmp_bm_showadv = false;
				if (tmp_bm_showadv)
				{
					ImGui.InputInt("Water level", ref tmp_bm_waterlevel);
					ImGui.TextDisabled("Y at which water generates");
					ImGui.InputInt("Snow level", ref tmp_bm_snowlevel);
					ImGui.TextDisabled("Y at which grass turns into snow");
					ImGui.SliderInt("Chunks", ref tmp_bm_chunks, 1, 32);
					ImGui.TextDisabled("World size in chunks");
					ImGui.SliderInt("Height", ref tmp_bm_height, 32, 256);
					ImGui.TextDisabled("Max world height");
					ImGui.SliderInt("Trees per chunk", ref tmp_bm_treesperchunk, 0, 50);
					ImGui.TextDisabled("Ammount of trees per chunk (0 = no trees)");
					ImGui.SliderFloat("Hill size", ref tmp_bm_hillsize, 8.0f, 1000.0f);
					ImGui.TextDisabled("bigger = wider and smoother hills");
				}

				ImGui.Separator();

				if (ImGui.Button("Play"))
				{
					WorldProperties.Current = GetBootWorld();
					result = 1;
				}
				ImGui.SameLine();
				if (ImGui.Button("Save"))
				{
					GetBootWorld().Save();
					Settings.Save(); // gamemode
				}
				ImGui.SameLine();
				if (ImGui.Button("Reset"))
				{
					SetBootWorld(new WorldProperties());
					Player.flying = true;
				}
				ImGui.SameLine();
				if (ImGui.Button("Exit"))
				{

					result = 0;
				}
				
			
		} ImGui.End();
		rlImGui.End();
		return result;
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
