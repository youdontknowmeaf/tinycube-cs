using Raylib_cs;
using System;

namespace tinycube;

public class Audio
{
    // My old textures approach for now
    public static Sound[] Sfx = new Sound[3];
    
    // Constants lol
    public static int hit_block = 0;
    public static int place_block = 1;

    public static void Init()
    {
        Raylib.InitAudioDevice();
        
        Directory.SetCurrentDirectory(AppContext.BaseDirectory);
        Sfx[hit_block] = Raylib.LoadSound("sfx/break.wav");
        Sfx[place_block] = Raylib.LoadSound("sfx/place.wav");
    }

    public static void PlaySfx(int s)
    {
        Raylib.PlaySound(Sfx[s]);
    }
    
    public static void Uninit()
    {
        if (Sfx == null) return;
        
        for (int i = 0; i < Sfx.Length; i++)
        {
            Raylib.UnloadSound(Sfx[i]);
        }
    }
}