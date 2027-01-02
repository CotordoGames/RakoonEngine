using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public interface ISpawnAnchor { string AnchorId { get; } }

public static class RoomLoader
{
    public static string CurrentRoom = "";
    public static Tileset Tileset = null!;
    public static readonly List<Texture2D> Backgrounds = new();
    public static event Action<Room>? RoomLoaded;

    public static void Load(string folder, string? anchorId = null)
    {
        string levelId = Path.GetFileName(Path.GetDirectoryName(folder))!;
        bool newLevel = Engine.Level?.Id != levelId;
        if(Engine.Level?.Id != levelId) Engine.Level = Level.Load(levelId);

        ObjectManager.ClearWorld();
        ObjectManager.AddObject(Engine.Player);

        var level = LevelManager.LoadAndSpawn(folder);
        Engine.Room = level;
        CurrentRoom = folder;

        if (Tileset != null) Raylib.UnloadTexture(Tileset.Texture);
        Tileset = new Tileset(Path.Combine("assets/tilesets", level.Tileset, "tm.png"), 8);
        LoadBackgrounds(level);
        

        Engine.Audio.PlayBGM(level.BGMusic);

        Vector2 spawn = level.SpawnPoint;
        if(anchorId != null)
        {
            var anchor = level.LevelObjects.Find(o => o is ISpawnAnchor a && a.AnchorId == anchorId);
            if (anchor != null) spawn = anchor.Position;
        }

        Engine.Player.Position = spawn;
        Engine.Player.Velocity = Vector2.Zero;
        Engine.Camera.SetLevelBounds(level.Width, level.Height, Tileset.TileSize);
        Engine.Camera.SnapToTarget();

        bool firstRoom = Path.GetFileName(folder) == Engine.Level.FirstRoom;
        if (firstRoom && (newLevel || !LevelManager.Transitioning)) TitleCard.Show(Engine.Level);

        RoomLoaded?.Invoke(level);

        GC.Collect(); //clean slate, prevents a cleanup during gameplay, in other words, dont screw up the player :)
    }

    const float FadeSpeed = 5.0f;

    public static void UpdateTransition(float dt)
    {
        if(!LevelManager.Transitioning) return;
        dt = MathF.Min(dt, 1f / 30f);

        #region fading in/out logic
        if (!LevelManager.FadingIn)
        {
            Engine.Player.CanMove = false;
            LevelManager.Fade = MathF.Min(1f, LevelManager.Fade + FadeSpeed * dt);

            if(LevelManager.Fade >= 1.0f)
            {
                Load(Engine.Level.RoomPath(LevelManager.PendingRoom!), LevelManager.PendingTargetDoorId);
                LevelManager.PendingRoom = null;
                LevelManager.FadingIn = true;
            }
        }
        else
        {
            LevelManager.Fade -= FadeSpeed * dt;

            if(LevelManager.Fade <= 0.0f)
            {
                LevelManager.Fade = 0.0f;
                LevelManager.Transitioning = false;
                LevelManager.FadingIn = false;
                LevelManager.CanEnterDoor = true;
            }
        }
        #endregion
    }

    static void LoadBackgrounds(Room level)
    {
        foreach (var tex in Backgrounds) Raylib.UnloadTexture(tex);
        Backgrounds.Clear();

        foreach(var img in level.BGImages)
        {
            var tex = Raylib.LoadTexture(Path.Combine("assets", "backgrounds", img));
            if (tex.Width == 0) throw new FileNotFoundException($"that background image doesnt FUCKING exist vro </3. '{img}'");
            Backgrounds.Add(tex);
        }
    }
}