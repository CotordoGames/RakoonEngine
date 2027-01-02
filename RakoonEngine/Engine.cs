using Raylib_cs;
using System;
using System.Numerics;


//technically a helper, but important the clean up program.cs, which i may rename to main.
public static class Engine
{
    public static ConfigSettings Config {  get; private set; } = new ConfigSettings();
    public static AudioManager Audio { get; private set; } = new AudioManager();
    public static VirtualScreen Screen { get; private set; } = null!;
    public static GameCamera Camera { get; private set; } = null!;
    public static Room Room { get; internal set; } = null!;
    public static Level Level {  get; internal set; } = null!;
    public static GameObject Player { get; set; } = null!;
    public static Font Rakoon { get; private set; }

    static readonly string configPath = UserData.PathTo("konfig.json");
    const string defaultConfigPath = "assets/persistantData/konfig.json";

    public static void Initialize(
        string windowTitle,
        int windowWidth, int windowHeight,
        int virtualWidth, int virtualHeight,
        string banksFolderPath,
        string fontPath,
        string portraitAtlasPath
        )
    {
        try
        {
            Console.ForegroundColor = ConsoleColor.Green;
            Console.Clear();
        }
        catch (IOException)
        {

        }

        //load the settings
        Config = ConfigSettings.LoadOrDefault(File.Exists(configPath) ? configPath : defaultConfigPath);

        int w = Config.WindowWidth > 0 ? Config.WindowWidth : windowWidth;
        int h = Config.WindowHeight > 0 ? Config.WindowHeight : windowHeight;

        //create the window and start up raylib in general
        ConfigFlags flags = ConfigFlags.ResizableWindow;
        if (Config.VSync) flags |= ConfigFlags.VSyncHint;
        Raylib.SetTraceLogLevel(TraceLogLevel.Warning);
        Raylib.SetConfigFlags(flags);
        Raylib.InitWindow(w, h, windowTitle);
        Raylib.SetTargetFPS(Config.LimitFPS && Config.FpsCount > 0 ? Config.FpsCount : 0); //deltatime proofed

        unsafe
        {
            Image icon = Raylib.LoadImage("assets/icon.png");
            Raylib.ImageFormat(&icon, PixelFormat.UncompressedR8G8B8A8);
            Raylib.SetWindowIcon(icon);
            Raylib.UnloadImage(icon);
        }

        Raylib.SetExitKey(KeyboardKey.Null);

        //initialize audio with the settings values and the banks path
        Audio.Initialize(banksFolderPath);
        Audio.SetMasterVolume(Config.MasterVolume);
        Audio.SetMusicVolume(Config.MusicVolume);
        Audio.SetSfxVolume(Config.SfxVolume);

        //toggle fullscreen if needed
        if (Config.StartFullScreen) Raylib.ToggleFullscreen();

        //create the game screen/canvas
        Screen = new VirtualScreen(virtualWidth, virtualHeight);

        //load dialogue related assets and create the DM
        Rakoon = Raylib.LoadFontEx(fontPath, 10, null, 0);
        Texture2D atlas = Raylib.LoadTexture(portraitAtlasPath);
        DialogueManager.Init(atlas);

        Camera = new GameCamera(virtualWidth, virtualHeight);
    }

    public static void Update()
    {
        Audio.Update();
        HandleInput();
        if(Raylib.IsWindowResized()) Screen.UpdateDimensions();
    }

    public static void Draw(Action drawGame, Action drawOverlay)
    {
        //low res shit
        Raylib.BeginTextureMode(Screen.Target);
        Raylib.ClearBackground(Color.Black);
        drawGame();
        Raylib.EndTextureMode();

        //full res
        Raylib.BeginDrawing();
        Raylib.ClearBackground(Color.Black);
        Raylib.DrawTexturePro(Screen.Target.Texture, Screen.SourceRect, Screen.DestRect, Vector2.Zero, 0f, Color.White);
        drawOverlay();
        Screenshot.DrawFeedback();
        Raylib.EndDrawing();
    }

    static void HandleInput()
    {
        //make the game fullscreen if F11 is pressed
        if (Raylib.IsKeyPressed(KeyboardKey.F11)) Raylib.ToggleFullscreen();

        //toggle debug
        if (Raylib.IsKeyPressed(KeyboardKey.F1)) DebugFlags.Enabled = !DebugFlags.Enabled;

        //draw overlay?
        if (DebugFlags.Enabled && Raylib.IsKeyPressed(KeyboardKey.F2)) DebugFlags.Overlay = !DebugFlags.Overlay;

        //draw text?
        if (DebugFlags.Enabled && Raylib.IsKeyPressed(KeyboardKey.F3)) DebugFlags.Text = !DebugFlags.Text;

        //draw zones?
        if (DebugFlags.Enabled && Raylib.IsKeyPressed(KeyboardKey.F4)) DebugFlags.CameraZones = !DebugFlags.CameraZones;

        //draw layer 1?
        if (DebugFlags.Enabled && Raylib.IsKeyPressed(KeyboardKey.One)) DebugFlags.DrawLayerOne = !DebugFlags.DrawLayerOne;

        //draw layer 2?
        if (DebugFlags.Enabled && Raylib.IsKeyPressed(KeyboardKey.Two)) DebugFlags.DrawLayerTwo = !DebugFlags.DrawLayerTwo;

        //draw grid?
        if(DebugFlags.Enabled && Raylib.IsKeyPressed(KeyboardKey.F5)) DebugFlags.DrawGrid = !DebugFlags.DrawGrid;

        //draw collisions?
        if (DebugFlags.Enabled && Raylib.IsKeyPressed(KeyboardKey.F6)) DebugFlags.DrawCollisions = !DebugFlags.DrawCollisions;

        //draw objects?
        if (DebugFlags.Enabled && Raylib.IsKeyPressed(KeyboardKey.Three)) DebugFlags.DrawObjects = !DebugFlags.DrawObjects;

        if (DebugFlags.Enabled && Raylib.IsKeyPressed(KeyboardKey.Zero)) DebugFlags.DrawBackground = !DebugFlags.DrawBackground;

        if (Raylib.IsKeyPressed(KeyboardKey.F9)) Screenshot.OpenFolder();

        if (Raylib.IsKeyPressed(KeyboardKey.F10)) Screenshot.Capture(Screen.Target.Texture);
    }

    public static void SaveConfig() => Config.Save(configPath);

    public static void ShutDown()
    {
        Audio.ShutDown();
        Screen.Unload();
        AssetManager.UnloadAll();
        Raylib.UnloadFont(Rakoon);
        Raylib.CloseWindow();
    }
}

public static class DebugFlags
{
    public static bool Enabled, Overlay, CameraZones, Text, DrawGrid;
    public static bool DrawLayerOne = true, DrawLayerTwo = true,
        DrawObjects = true, DrawBackground = true, DrawCollisions = true;
}

public class EngineDebug
{
    public static void Log(string message)
    {
        try
        {
            Console.WriteLine($"[ENGINE LOG]: {message}");
        }
        catch (IOException)
        {
            System.Diagnostics.Debug.WriteLine(message);
        }
    }
}

public static class Layers
{
    public const uint Default = 1, Player = 2, Enemy = 4;
}