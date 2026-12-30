/*
Owner: Hekate_
Written by: Hekate_
Desc:
Initialize and play audio files
 */
using Raylib_cs;
using System.Security.Cryptography;

namespace tinycube;

public class Audio
{
    // My old textures approach for now
    public static Sound[] Sfx = new Sound[3];
    
    // Constants lol
    public static int hit_block = 0;
    public static int place_block = 1;
    
    private static readonly (string name, string sha1)[] Classic = {
        ("break_block.ogg", "9c92f697142ae320584bf64c0d54381d59703528"), // dig/stone2.ogg
        ("place_block.ogg", "363545a76277e5e47538b2dd3a0d6aa4f7a87d34"), // dig/stone4.ogg
    };
    
    // This function is AI slop but I checked it personally
    private static void DownloadMissing() {
        var missing = Classic.Where(s => !File.Exists($"sfx/{s.name}")).ToList();
        if (missing.Count == 0) return;
        try {
            Console.WriteLine("[Audio] Downloading classic sounds from Mojang...");
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
            foreach (var (name, sha1) in missing) {
                byte[] data = http.GetByteArrayAsync($"https://resources.download.minecraft.net/{sha1[..2]}/{sha1}").GetAwaiter().GetResult();
                if (!Convert.ToHexString(SHA1.HashData(data)).Equals(sha1, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("downloaded file is not the one we expected");
                Directory.CreateDirectory(Path.GetDirectoryName($"sfx/{name}")!);
                File.WriteAllBytes($"sfx/{name}", data);
            }
        }
        catch (Exception ex) { // no internet etc. The game is just silent, will try again on next start
            Console.Error.WriteLine($"[Audio] Failed to download sounds: {ex.Message}");
        }
    }

    public static void Init()
    {
        DownloadMissing();
        
        Raylib.InitAudioDevice();
        
        Directory.SetCurrentDirectory(AppContext.BaseDirectory);
        Sfx[hit_block] = Raylib.LoadSound("sfx/break_block.ogg");
        Sfx[place_block] = Raylib.LoadSound("sfx/place_block.ogg");
    }

    public static void PlaySfx(int s)
    {
        Raylib.PlaySound(Sfx[s]);
    }
    
    public static void Uninit()
    {
        if (!Raylib.IsAudioDeviceReady()) return;
        
        if (Sfx == null) return;
        
        for (int i = 0; i < Sfx.Length; i++)
        {
            Raylib.UnloadSound(Sfx[i]);
        }
        
        Raylib.CloseAudioDevice();
    }
}