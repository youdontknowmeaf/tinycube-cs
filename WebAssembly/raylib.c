// raylib for the web build in one file. The name matters, .NET looks for "raylib".
// The one that comes with Raylib-cs was compiled with a newer emscripten than .NET has,
// so it reads mouse movement and gamepads from wrong places in memory.

#define PLATFORM_WEB
#define GRAPHICS_API_OPENGL_ES3

// WindowShouldClose sleeps in the browser, and .NET can't do that (it would crash).
// We don't need it, main.js draws one frame at a time
#include <emscripten/emscripten.h>
#define emscripten_sleep(ms)

#include "rcore.c"
#undef RLGL_IMPLEMENTATION // rcore.c already has it, the rest only needs the header
#include "rshapes.c"
#include "rtextures.c"
#include "rtext.c"
#include "rmodels.c"
#include "raudio.c"
