using Raylib_cs;
using rlImGui_cs;
using ImGuiNET;

namespace tinycube;

public static class Menu {
	public static bool menu = false;
	
	public static void Init() {
		rlImGui.Setup(true);
		Raylib.DisableCursor();
	}
	
	public static void Update() {
		rlImGui.Begin();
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
		rlImGui.End();
	}
	
	public static void SetMenuFontSize(float shit) {
		var io = ImGui.GetIO();
		io.FontGlobalScale = shit;
	}

	public static void Uninit() {
		rlImGui.Shutdown();
	}
}
