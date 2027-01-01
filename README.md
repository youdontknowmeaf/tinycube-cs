# tinycube-cs
A spiritual successor to tinycube-py, rewritting in C# with RayLib.

TinyCube (C#) aims to be a pixel engine for creating Minecraft-like games.
The engine is **NOT** finished, nor close to being finished. So this repo is primarily for me right now.
Expect a lot of changes if you decide to use it.
**Not Vibe-Coded**

# Dependencies
- Microsoft C#, [.NET 8.0](https://dotnet.microsoft.com/en-us/download/dotnet/8.0)
- [Raylib-cs](https://github.com/raylib-cs/raylib-cs)
- [rlImGui-cs](https://www.nuget.org/packages/rlImgui-cs)
- [ImGui.NET](https://www.nuget.org/packages/ImGui.NET)

# How to run
- Download .NET SDK (8.0<=) & .NET Runtime (8.0)
- Clone the repo
- Enter the folder with the files
- Open it with your terminal
- Run: ``dotnet run`` and it should automatically install all depencencies and run it
(Tested on: Ubuntu 26, Windows 11)

# Web version
The game also runs in the browser (WebAssembly, WebGL 2). Everything for it is in the `WebAssembly` folder.
- Install .NET SDK 10 and git, then run: ``dotnet workload install wasm-tools``
- Run: ``dotnet publish -c Release WebAssembly/tinycube-wasm.csproj`` (the first time it also downloads raylib and ImGui and compiles them)
- Put `WebAssembly/bin/Release/net10.0/publish/wwwroot` on any web server. Opening index.html straight from the disk won't work

No sounds or music there (Mojang's server doesn't let other websites download them), and settings are gone after you close the page.

# Explaining the engine
The engine works by wrapping Raylib's functions into helpers and adding things like texture management by myself so I don't want to call it just a wrapper.
- **World gen** > Makes hills out of perlin noise: stone with dirt and grass on top (or snow if it is high enough), lakes with sand around them, ores, gravel and lava in the stone, trees and bedrock on the bottom. It's all in WorldGen.cs, world.json changes how it looks (see below).
- **Face culling** > Only block faces that touch air are put in the mesh. Placing or destroying a block rebuilds its chunk.
- **Greedy meshing** > Neighbouring faces with the same texture are merged into one big rectangle with the texture repeating on it, so there is a lot less to draw.
- **Chunks** > The world is split into 16x16 chunks (as tall as the world), each with its own meshes, so changing a block doesn't rebuild everything. Chunks that are not on the screen are not drawn.
- **Player** > Raylib's Pro camera (UpdateCameraPro) + space/shift for alternating height. Creative flies, survival walks (gravity, collisions, space to jump or swim), you can switch it in the settings. Can move around, place and destroy blocks.
- **Textures** > All textures are loaded on start in a array called Map and checks their 'Loaded' bool to true. Missing ones are downloaded on start (see Textures below), without internet you get plain colors instead.
- **Blocks** > Blocks are just numbers in WorldData, the number is the block's position in Block.All. 69 means air. To add a block add a line there (Block.cs), and its texture in Texture.cs. Blocks can have a diffrent texture on each side, be see-through, fluid, fall like sand or be 2 crossed pictures like a sapling.
- **Mob** > The goofy Steve from the first Minecraft versions, he runs around, jumps and flails his arms. All of it is in Mob.cs, every Mob.InitMob() call adds one.
- **Menu and info class** > Menu is activated by pressing O and allows player to change current block. It also displays info from info class such as currently used license, list of programmers, etc.

That's about it for now, I want to add more textures and functions especially regarding player. I also want to add the ability to edit the game's/engine's settings with a .yaml/.toml/.json so creating games is easier + modding and user's customisation should be easier (no need to recompile). I try to make the engine as modular as possible so you can replace some files 'n' shit to kinda have modding support but I work on this in my free time so the progress goes like blood from nose lol.

# World properties
Set them on the title screen: Play uses them once, Save keeps them for the next start, Reset brings back the defaults (Save to keep them).
They are saved in `world.json` next to the executable (made on first start), you can also edit it by hand:
- **Seed** > The same number gives the same world. `null` = random one every time (the console shows which one you got)
- **Chunks** > Size of the world in chunks (16 blocks), 1 to 32. 8 = 128x128 blocks
- **Height** > 32 to 256
- **WaterLevel** > 0 = no water
- **SnowHeight** > Grass is replaced with snow from here up
- **TreesPerChunk** > 0 to 50
- **HillSize** > Bigger = wider and smoother hills, 8 to 1000
- **Superflat** > `true` = just flat grass, only Chunks and Height matter then

# FAQ
- **Where do the textures come from?**
- Bundling official minecraft textures is illegal, so just like ClassiCube the game downloads them from Mojang's server on first start. If you hate them you can make your own texture pack (scroll down).
- **Why dotnet 8?**
- I started using .NET 8 when I was starting out with C# so it was just kinda installed on my system, also dotnet runtime is backward compatible.

# Textures
On start the game looks for these files in the `txt` folder next to the executable. The ones that are missing are taken out of Minecraft Classic 0.30, downloaded from Mojang's official server, and saved there so it only happens once:
- grass.png, grass_side.png, dirt.png, stone.png, cobblestone.png, bedrock.png
- planks.png, log.png, log_top.png, leaves.png, sapling.png
- sand.png, gravel.png, gold_ore.png, iron_ore.png, coal_ore.png
- water.png, lava.png
- bricks.png
- snow.png (white wool, classic has no snow)
- mob_steve.png (skin of the mob, 64x32)
- crosshair.png

Files that already exist are never overwritten, so to use your own textures just put your 16x16 images there with the same names. To get the classic ones back delete them.

The downloaded textures are intellectual property of Mojang/Microsoft and distribution of them is illegal, so do NOT share the `txt` folder (or a build with it inside) after they were downloaded.

To avoid copyright strikes from daddy MS the game automaticly pulls the official .jar for the textures on runtime so I dont package anything. [Here](https://minecraft.fandom.com/wiki/Terrain.png) is a inspiration you can use for your own texture packs. Put them in txt/!

I condone making your own 16x16 textures!
