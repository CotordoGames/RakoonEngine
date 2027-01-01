using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;
using System.Numerics;

public static class BackgroundRenderer
{
    //draw the bgs
    public static void Draw(Room level, List<Texture2D> textures, Rectangle cameraView, int screenW, int screenH)
    {
        if (!DebugFlags.DrawBackground) return;

        //loop through all the textures
        for (int i = 0; i < textures.Count; i++)
        {
            float speed = level.BGSpeeds[i];
            Vector2 offset = level.BGOffsets[i];
            var tex = textures[i];
            

            //where the bg sits on screen
            float originX = MathF.Round(offset.X - cameraView.X * speed);
            float originY = MathF.Round(offset.Y - cameraView.Y * speed);

            //whether it should tile
            bool tileX = tex.Width < screenW;
            bool tileY = tex.Height < screenH;

            if (tex.Width < screenW)
            {
                for (float x = -Mod(-originX, tex.Width); x < screenW; x += tex.Width)
                    DrawColumn(tex, x, originY, screenH);
            } //tile sideways
            else DrawColumn(tex, originX, originY, screenH);
        }
    }

    static void DrawColumn(Texture2D tex, float x, float originY, int screenH)
    {
        if(tex.Height < screenH)
        {
            for (float y = -Mod(-originY, tex.Height); y < screenH; y += tex.Height)
                Raylib.DrawTextureV(tex, new Vector2(x, y), Color.White);
        } //tile down
        else Raylib.DrawTextureV(tex, new Vector2(x, originY), Color.White);
    }

    static float Mod(float a, float b) => ((a % b) + b) % b;
}