// Native part of the web build: all of cimgui in one file. The name matters, .NET looks for "cimgui".

// C# calls these with just a string, but in C they take printf arguments and wasm crashes
// when the two don't match. So the originals get renamed and replaced at the bottom.
#define igText igText_printf
#define igTextDisabled igTextDisabled_printf
#define igTextWrapped igTextWrapped_printf
#define igTextColored igTextColored_printf
#define igBulletText igBulletText_printf
#define igLabelText igLabelText_printf
#define igSetTooltip igSetTooltip_printf
#define igSetItemTooltip igSetItemTooltip_printf

// Normally always 64-bit, but for C# it is a pointer and those are 32-bit here
#define ImTextureID unsigned int

#include "imgui/imgui.cpp"
#include "imgui/imgui_draw.cpp"
#include "imgui/imgui_tables.cpp"
#include "imgui/imgui_widgets.cpp"
#include "imgui/imgui_demo.cpp"
#include <cimgui.cpp> // cimgui's own, not this file

#undef igText
#undef igTextDisabled
#undef igTextWrapped
#undef igTextColored
#undef igBulletText
#undef igLabelText
#undef igSetTooltip
#undef igSetItemTooltip

extern "C" {
void igText(const char* text) { ImGui::Text("%s", text); }
void igTextDisabled(const char* text) { ImGui::TextDisabled("%s", text); }
void igTextWrapped(const char* text) { ImGui::TextWrapped("%s", text); }
void igTextColored(ImVec4 color, const char* text) { ImGui::TextColored(color, "%s", text); }
void igBulletText(const char* text) { ImGui::BulletText("%s", text); }
void igLabelText(const char* label, const char* text) { ImGui::LabelText(label, "%s", text); }
void igSetTooltip(const char* text) { ImGui::SetTooltip("%s", text); }
void igSetItemTooltip(const char* text) { ImGui::SetItemTooltip("%s", text); }
}
