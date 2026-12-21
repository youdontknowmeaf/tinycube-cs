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

# Explaining the engine
The engine works by wrapping Raylib's functions into helpers and adding things like texture management by myself so I don't want to call it just a wrapper.
- **World gen** > Places blocks from 0 to X/Y/Z and then runs a scan to find blocks that are invisible and hides them. (Aka. Entity culling)
- **Entity culling** > Scans nearby blocks to see if they are visible or not. If not - stops drawing them, if they are visible they are drawn. Simple but works.
- **Player** > Raylib's FPS camera + space/shift for alternating height. Can move around, place and destroy blocks.
- **Textures** > All textures are loaded on start in a array called map and checks their 'loaded' bool to true. (I plan to make the textures not mandatory)
- **Cubes** > Cubes are models. One model is loaded on start and reused for each cube with a diffrent texture. Cubes hold a number telling them which texture they are. eg. if their number is 0 - they will use map[0] or if their number is 1 their texture will be map[1].
- **Menu and info class** > Menu is activated by pressing F3 and allows player to change current block. It also displays info from info class such as currently used license, list of programmers, etc.

That's about it for now, I want to add more textures and functions especially regarding player. I also want to add the ability to edit the game's/engine's settings with a .yaml/.toml/.json so creating games is easier + modding and user's customisation should be easier (no need to recompile). I try to make the engine as modular as possible so you can replace some files 'n' shit to kinda have modding support but I work on this in my free time so the progress goes like blood from nose lol.

# FAQ
- **Why not use face culling?**
- I lack the intellectual ability to implement that.
- **Why no official minecraft textures like ClassiCube?**
- Bundling these is illegal, if you hate my handdrawn textures then you can make your own texture pack (scroll down).
- **Why dotnet 8?**
- I started using .NET 8 when I was starting out with C# so it was just kinda installed on my system, also dotnet runtime is backward compatible.

# Textures
To avoid copyright strikes from daddy MS I drew my own textures inspired by MC Classic textures. [Here](https://minecraft.fandom.com/wiki/Terrain.png) is where I got the inspiration. Particularily I based the following textures on:
- Grass - rd131655
- (Cobble)Stone - rd131655
- Planks - rd20090515
- Snow - Java 0.0.14a (Unused white texture)
- Bricks - Java 0.26

However I do NOT condone pulling the textures from internet as they are intellectual property of Mojang/Microsoft and distribution of them is illegal. However I condone making your own 16x16 textures!