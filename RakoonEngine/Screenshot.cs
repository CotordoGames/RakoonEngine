using Raylib_cs;
using System.Diagnostics;
using System.Numerics;

public static class Screenshot
{
    static readonly string Folder = Path.Combine(AppContext.BaseDirectory, "screenshots");

    const float FlashTime = 0.25f, MessageTime = 2f;
    static float flashLeft, messageLeft;
    static string message = "";

    public static unsafe void Capture(Texture2D target, int scale = 4)
    {
        Image image = Raylib.LoadImageFromTexture(target);
        Raylib.ImageFlipVertical(&image);
        Raylib.ImageFormat(&image, PixelFormat.UncompressedR5G6B5);
        Raylib.ImageResizeNN(&image, image.Width * scale, image.Height * scale);

        Directory.CreateDirectory(Folder);
        string path = Path.Combine(Folder, $"screenshot_{DateTime.Now:yyyy-MM-dd-HH-mm-ss-fff}.png");
        bool saved = Raylib.ExportImage(image, path);
        Raylib.UnloadImage(image);

        message = saved ? "Screenshot saved" : "Screenshot failed";
        messageLeft = MessageTime;
        flashLeft = saved ? FlashTime : 0;
        EngineDebug.Log($"{message}: {path}");
    }

    public static void OpenFolder()
    {
        try
        {
            Directory.CreateDirectory(Folder);
            Process.Start(new ProcessStartInfo(Folder) { UseShellExecute = true });
        }
        catch(Exception ex)
        {
            EngineDebug.Log($"Couldn't open {Folder}: {ex.Message}");
        }
    }

    public static void DrawFeedback()
    {
        float dt = Math.Min(Raylib.GetFrameTime(), 1f / 30f);

        if(flashLeft > 0)
        {
            Raylib.DrawRectangle(0, 0, Raylib.GetScreenWidth(), Raylib.GetScreenHeight(), Raylib.Fade(Color.White, flashLeft / FlashTime));
            flashLeft -= dt;
        }

        if(messageLeft > 0)
        {
            float alpha = Math.Min(messageLeft / 0.5f, 1f);
            Vector2 pos = new Vector2(16, Raylib.GetScreenHeight() - 46);

            Raylib.DrawTextEx(Engine.Rakoon, message, pos + new Vector2(3, 3), 30, 1, Raylib.Fade(Color.Black, alpha));
            Raylib.DrawTextEx(Engine.Rakoon, message, pos, 30, 1, Raylib.Fade(Color.White, alpha));
            messageLeft -= dt;
        }
    }
}