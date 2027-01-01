/*
Owner: Hekate_
Written by: Hekate_ (98%)
Desc:
ImGui graphical menus, functions, etc.
*/

using Raylib_cs;
using rlImGui_cs;
using ImGuiNET;
using System;

namespace tinycube;

public static class Menu {
	public static bool inventory_menu = false;
	public static bool settings_menu = false;

	private static int tmp_fps = Settings.FPS;
	private static bool tmp_vsync = Settings.Vsync;
	private static bool tmp_fullscreen = Settings.Fullscreen;

	private static bool fps_limit = Settings.fps_limit;

	private static float tmp_fov = Player.Fov;
		
	private static int last_w, last_h;

	public static void Init() {
		rlImGui.Setup(true);
		UpdateFontScale();
		Raylib.DisableCursor();
	}

	private static bool show_credits = false;
	public static void CreditsUpdate()
	{
		UpdateFontScale();
		rlImGui.Begin();
		if (ImGui.Begin("Credits"))
		{
			ImGui.Text("Credits:");
			ImGui.Separator();
			ImGui.Text($"Version: {Info.Version}");
			ImGui.Text($"Devs: {Info.Devs}");
			ImGui.Text($"Github: {Info.Github}");
			ImGui.Text($"Additional link: {Info.Link}");
			ImGui.Text($"License: {Info.License}");

			if (ImGui.Button("Quit")) show_credits = false;
		} ImGui.End();
		rlImGui.End();
	}
	
	public static void CreativeMenuUpdate() {
		UpdateFontScale();
		rlImGui.Begin();
		if (ImGui.Begin($"{Info.Name} Menu")) {
			ImGui.Text("Menu:");
			ImGui.Separator();
			for(int id = 0; id < Block.All.Length; id++)
				ImGui.RadioButton(Block.All[id].Name, ref Texture.current_block, id);
			ImGui.Separator();
			if (ImGui.Button("Credits")) show_credits = true;
		} ImGui.End();
		rlImGui.End();
	}

	private static string FunFov(float f)
	{
		if (f < 25)
			return $"{(Lolcat.GHikwh782hh ? "You disgust me" : "Partial blindness")}";
		if (f < 105)
			return f.ToString();
		else
			return "Quake pro";
	}

	public static void OverlayUpdate()
	{
		Raylib.DrawText($"Current block: {Texture.Atlas[Texture.current_block]}\n" +
		                $"FPS: {Raylib.GetFPS()} {(Settings.Vsync ? "/ VSync ON" : $"/ {(!Settings.fps_limit ? "Unlimited" : Settings.FPS)}")}\n" +
		                $"Menus: 'O' - blocks select, 'P' - Settings\n" +
		                $"Gamemode: {(Settings.Gamemode ? "Creative" : "Survival")}\n" +
		                $"{(Settings.Cheats ? "Cheats activated\n" : "")}" +
		                $"{$"System: {Helper.GetOS()}"}" +
		                $"{(Helper.is_web_assembly ? (Lolcat.GHikwh782hh ? "No sounds? No bitches? >:-)\nEsc free your cursor (cuh)\n" : "ESC to free cursor\n") : "")}"
			,
			10, 10, 
			Helper.GetFontSize(),
			Color.Black);
	}

	private static float tmp_vol = Audio.Volume;
	public static void SettingsMenuUpdate()
	{
		UpdateFontScale();
		rlImGui.Begin();
		if (ImGui.Begin("Preferences")) {
			ImGui.Text("Settings:");
			ImGui.Separator();
			ImGui.Text("Game");
			ImGui.Separator();
			ImGui.Text("Field of view");
			ImGui.SliderFloat("FOV", ref tmp_fov, Settings.min_fov, Settings.max_fov, FunFov(tmp_fov));
			ImGui.Text("Gamemode");
			if(ImGui.RadioButton("Creative", Settings.Gamemode)) Settings.Gamemode = true;
			ImGui.SameLine();
			if(ImGui.RadioButton("Survival", !Settings.Gamemode)) Settings.Gamemode = false;
			ImGui.Separator();
			ImGui.Text("Application");
			ImGui.Separator();
			ImGui.Text("VSync");
			if(ImGui.RadioButton("True", tmp_vsync)) tmp_vsync = true;
			ImGui.SameLine();
			if(ImGui.RadioButton("False", !tmp_vsync)) tmp_vsync = false;
			ImGui.Text("Fullscreen");
			if(ImGui.RadioButton("Fullscreen", tmp_fullscreen)) tmp_fullscreen = true;
			ImGui.SameLine();
			if(ImGui.RadioButton("Windowed", !tmp_fullscreen)) tmp_fullscreen = false;
			ImGui.Separator();
			ImGui.Text("FPS:");
			if(ImGui.RadioButton("Unlimitted", !fps_limit)) fps_limit = false;
			ImGui.SameLine();
			if(ImGui.RadioButton("Capped", fps_limit)) fps_limit = true;
			if(fps_limit) ImGui.DragInt("FPS", ref tmp_fps, 1f, 1, Settings.max_fps);
			ImGui.Separator();
			ImGui.Text("Music");
			ImGui.Separator();
			ImGui.SliderFloat("Volume", ref tmp_vol, 0.01f, 1.0f, "%.2f");
			ImGui.Separator();
			if (ImGui.Button("Save"))
			{
				Settings.Vsync = tmp_vsync;
				Settings.Fullscreen = tmp_fullscreen;
				Settings.FPS = tmp_fps;
				Settings.fps_limit = fps_limit;
				Settings.tmp_fov = tmp_fov;
				Settings.music_volume = tmp_vol;
				Settings.Save();
			}
			ImGui.SameLine();
			if (ImGui.Button("Apply"))
			{
				Settings.Vsync = tmp_vsync;
				Settings.Fullscreen = tmp_fullscreen;
				Settings.FPS = tmp_fps;
				Settings.fps_limit = fps_limit;
				Settings.tmp_fov = tmp_fov;
				Settings.music_volume = tmp_vol;
				Settings.Apply();
			} } ImGui.End();
		rlImGui.End();
	}
	
	private static bool show_advanced = false;

	public static int BootMenuUpdate()
	{
		int result = -1;
		WorldProperties world = WorldProperties.Current;
		UpdateFontScale();
		rlImGui.Begin();
		if (ImGui.Begin($"{Info.Name} {Info.Version}"))
		{
			ImGui.Text($"Welcome to {Info.Name} (C#)");
			ImGui.Text($"Version: {Info.Version}");
			ImGui.Separator();
			ImGui.Text("Game:");
			if(ImGui.RadioButton("Creative", Settings.Gamemode)) Settings.Gamemode = true;
			ImGui.SameLine();
			if(ImGui.RadioButton("Survival", !Settings.Gamemode)) Settings.Gamemode = false;
			ImGui.Text("World settings:");
			if(ImGui.RadioButton("Superflat world", world.Superflat)) world.Superflat = true;
			if(ImGui.RadioButton("Classic world", !world.Superflat)) world.Superflat = false;
			if (!world.Superflat)
			{
				ImGui.Text("Seed:");
				if (ImGui.RadioButton("Random seed", world.Seed == null)) world.Seed = null;
				ImGui.SameLine();
				if (ImGui.RadioButton("Set seed", world.Seed != null)) world.Seed ??= 0;
				if (world.Seed is int seed && ImGui.InputInt("Seed", ref seed)) world.Seed = seed;
			}

			ImGui.Separator();
				ImGui.Text("Advanced settings:");
				if(ImGui.RadioButton("Show", show_advanced)) show_advanced = true;
				ImGui.SameLine();
				if(ImGui.RadioButton("Hide", !show_advanced)) show_advanced = false;
				if (show_advanced)
				{
					ImGui.InputInt("Water level", ref world.WaterLevel);
					ImGui.TextDisabled("Y at which water generates");
					ImGui.InputInt("Snow level", ref world.SnowHeight);
					ImGui.TextDisabled("Y at which grass turns into snow");
					ImGui.SliderInt("Chunks", ref world.Chunks, 1, 32);
					ImGui.TextDisabled("World size in chunks");
					ImGui.SliderInt("Height", ref world.Height, 32, 256);
					ImGui.TextDisabled("Max world height");
					ImGui.SliderInt("Trees per chunk", ref world.TreesPerChunk, 0, 50);
					ImGui.TextDisabled("Ammount of trees per chunk (0 = no trees)");
					ImGui.SliderFloat("Hill size", ref world.HillSize, 8.0f, 1000.0f);
					ImGui.TextDisabled("bigger = wider and smoother hills");
				}

				ImGui.Separator();

				if (ImGui.Button("Play"))
				{
					WorldProperties.Current = world.Clamped();
					result = 1;
				}
				ImGui.SameLine();
				if (ImGui.Button("Save"))
				{
					world.Clamped().Save();
					Settings.Save(); // gamemode
				}
				ImGui.SameLine();
				if (ImGui.Button("Reset"))
				{
					WorldProperties.Current = new WorldProperties();
					Settings.Gamemode = true;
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

	public static void SurvivalMenuUpdate()
	{
		UpdateFontScale();
		rlImGui.Begin();
		if (ImGui.Begin("Inventory"))
		{
			for (int i = Player.Inventory.Length - 1; i >= 0; i--)
			{
				if (Player.Inventory[i] > 0)
				{
					ImGui.RadioButton($"{Texture.Atlas[i]}: {Player.Inventory[i]}", ref Texture.current_block, i);
				}
			}
		}
		ImGui.End();
		rlImGui.End();
	}

	public static void UiUpdate()
	{
		if (show_credits) CreditsUpdate();
		else if (settings_menu) SettingsMenuUpdate();
		else if (inventory_menu)
		{
			if (Settings.Gamemode || Settings.Cheats) CreativeMenuUpdate();
			else SurvivalMenuUpdate();
		}
		
		
		inventory_menu = Action.ScanKeyMenu();
		settings_menu = Action.ScanKeySettings();
	}

	private static void UpdateFontScale() {
		int w = Raylib.GetScreenWidth();
		int h = Raylib.GetScreenHeight();
		if (w == last_w && h == last_h) return;
		last_w = w;
		last_h = h;
		float target_px = Math.Min(w, h) * 0.03f;
		SetMenuFontSize(Math.Clamp(target_px / 13f, 1.0f, 3.0f));
	}

	public static void SetMenuFontSize(float shit) {
		var io = ImGui.GetIO();
		io.FontGlobalScale = shit;
	}

	public static void Uninit() {
		rlImGui.Shutdown();
	}
}
