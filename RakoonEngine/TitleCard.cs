using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public static class TitleCard
{
    const float FadeTime = 0.4f, HoldTime = 2f, Total = FadeTime * 2 + HoldTime;

    static Texture2D logo;
    static string name = "";
    static float timer = Total;

    public static void Show(Level level)
    {
        string path = Path.Combine("levels", level.Id, "title.png");
        logo = AssetManager.Texture(path);
        name = level.Name;
        timer = 0f;
    }

    public static void Update(float dt) => timer = MathF.Min(Total, timer + MathF.Min(dt, 1f/30f));

    public static void Draw()
    {
        if (timer >= Total) return;

        float alpha = Math.Clamp(MathF.Min(timer, Total - timer) / FadeTime, 0f, 1f);
        float slide = (1f - alpha) * -8f;
        Color tint = Raylib.Fade(Color.White, alpha);

        Vector2 size = logo.Id != 0
            ? new Vector2(logo.Width, logo.Height)
            : Raylib.MeasureTextEx(Engine.Rakoon, name, 20f, 0f);
        Vector2 pos = Vector2.Round(new Vector2((Engine.Screen.Width) / 2, 32 + slide));

        if (logo.Id != 0) Raylib.DrawTextureV(logo, pos, tint);
        else Raylib.DrawTextEx(Engine.Rakoon, name, pos, 20f, 0f, tint);
    }
}