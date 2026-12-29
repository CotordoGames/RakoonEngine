using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;

public class IntroSequence
{
    const float FadeIn = 0.5f, Hold = 1.0f, FadeOut = 0.8f;
    const float Total = FadeIn + Hold + FadeOut;

    List<Texture2D> logos = new List<Texture2D>();
    int index = 0;
    float timer = 0f;
    public bool Done { get; private set; }

    public IntroSequence(params string[] logoPaths)
    {
        foreach (var path in logoPaths)
            logos.Add(Raylib.LoadTexture(path));
    }

    public void Update(float dt)
    {
        if (Done)
        { return; }

        timer += dt;

        bool skip = Raylib.IsKeyPressed(Engine.Config.Confirm) || Raylib.IsKeyPressed(Engine.Config.Skip);

        if(timer >= Total || skip)
        {
            index++;
            timer = 0f;
            if (index >= logos.Count) Done = true;
        }
    }

    float Alpha()
    {
        if (timer < FadeIn) return timer / FadeIn;
        if (timer < FadeIn + Hold) return 1f;
        return 1f - (timer - FadeIn - Hold) / FadeOut;
    }

    public void Draw()
    {
        Raylib.ClearBackground(Color.Black);
        if (Done) return;

        var tex = logos[index];
        byte a = (byte)(Math.Clamp(Alpha(), 0f, 1f) * 255);

        //centered automatically
        Vector2 pos = new Vector2(
                (Engine.Screen.Width - tex.Width) / 2,
                (Engine.Screen.Height - tex.Height) / 2
            );

        Raylib.DrawTextureV(tex, pos, new Color(RoundTo16(a), RoundTo16(a), RoundTo16(a), (byte)255));
    }

    static byte RoundTo16(byte value)
    {
        int rounded = (int)Math.Round(value / 16.0) * 16;
        return (byte)Math.Clamp(rounded, 0, 240);
    }

    public void Unload()
    {
        foreach (var t in logos) Raylib.UnloadTexture(t);
    }
}