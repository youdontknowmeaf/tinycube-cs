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
    public static Music[] Playlist = Array.Empty<Music>(); // every file in the music folder

    public static float Volume = Settings.music_volume;
    
    // Constants lol
    public static int hit_block = 0;
    public static int place_block = 1;

    // Key and Oxygene from C418 are the best fucking tracks from Vol. Alpha ngl
    
    private static readonly (string name, string sha1)[] Classic = {
        ("break_block.ogg", "9c92f697142ae320584bf64c0d54381d59703528"), // dig/stone2.ogg
        ("place_block.ogg", "363545a76277e5e47538b2dd3a0d6aa4f7a87d34"), // dig/stone4.ogg
    };

    private static readonly (string name, string sha1)[] Music =
    {
<<<<<<< HEAD
        ("key.ogg", "cc1a80b6becfc6d6489c069f053d0a8adc71c339"), // music/nuance1.ogg
        ("oxygene.ogg", "78152dc42b036e0de7616e6e669ce5a81d17f82a"), // music/nuance2.ogg
=======
        ("key.whatevertheextensionis", "sha"),
        ("oxygene.whatevertheextensionis", "sha"),
>>>>>>> 7e45df4 (Added vol controls)
    };
    
    // This function is AI slop but I checked it personally
    private static void DownloadMissing(string folder, (string name, string sha1)[] files) {
        var missing = files.Where(s => !File.Exists($"{folder}/{s.name}")).ToList();
        if (missing.Count == 0) return;
        try {
            Console.WriteLine($"[Audio] Downloading classic {folder} from Mojang...");
            using var http = new HttpClient { Timeout = TimeSpan.FromSeconds(15) };
            foreach (var (name, sha1) in missing) {
                byte[] data = http.GetByteArrayAsync($"https://resources.download.minecraft.net/{sha1[..2]}/{sha1}").GetAwaiter().GetResult();
                if (!Convert.ToHexString(SHA1.HashData(data)).Equals(sha1, StringComparison.OrdinalIgnoreCase))
                    throw new InvalidDataException("downloaded file is not the one we expected");
                Directory.CreateDirectory(folder);
                File.WriteAllBytes($"{folder}/{name}", data);
            }
        }
        catch (Exception ex) { // no internet etc. The game is just silent, will try again on next start
            Console.Error.WriteLine($"[Audio] Failed to download {folder}: {ex.Message}");
        }
    }

    public static void Init()
    {
        DownloadMissing("sfx", Classic);
        DownloadMissing("music", Music);
        
        Raylib.InitAudioDevice();
        
        Directory.SetCurrentDirectory(AppContext.BaseDirectory);
        Sfx[hit_block] = Raylib.LoadSound("sfx/break_block.ogg");
        Sfx[place_block] = Raylib.LoadSound("sfx/place_block.ogg");
        
        LoadPlaylist();
    }

    // Everything in the music folder that raylib can play, sorted by name
    private static void LoadPlaylist()
    {
        if (!Raylib.IsAudioDeviceReady() || !Directory.Exists("music")) return;
        
        Playlist = Directory.GetFiles("music").Order().Select(Raylib.LoadMusicStream).Where(t => Raylib.IsMusicValid(t)).ToArray();
        for (int i = 0; i < Playlist.Length; i++)
            Playlist[i].Looping = false; // not in a foreach, that would only change a copy
        UpdateSound();
    }

    public static void PlaySfx(int s)
    {
        Raylib.PlaySound(Sfx[s]);
    }

    public static void UpdateSound()
    {
        Volume = Settings.music_volume;
        
        foreach (Music track in Playlist)
        {
            Music t = track;
            Raylib.SetMusicVolume(t, Volume);
        }
    }
    
    private static int playlist_index = -1; // nothing played yet

    // Call it every frame. Starts the first track, then the next one when a track ends
    public static void PlayPlaylist()
    {
        if (Playlist.Length == 0) return;
        
        if (playlist_index < 0 || !Raylib.IsMusicStreamPlaying(Playlist[playlist_index]))
        {
            playlist_index = (playlist_index + 1) % Playlist.Length;
            Raylib.PlayMusicStream(Playlist[playlist_index]);
        }
        Raylib.UpdateMusicStream(Playlist[playlist_index]);
    }

    
    public static void Uninit()
    {
        if (!Raylib.IsAudioDeviceReady()) return;
        
        if (Sfx == null) return;
        
        for (int i = 0; i < Sfx.Length; i++)
            Raylib.UnloadSound(Sfx[i]);
        
        for (int i = 0; i < Playlist.Length; i++)
            Raylib.UnloadMusicStream(Playlist[i]);
        
        Raylib.CloseAudioDevice();
    }
}