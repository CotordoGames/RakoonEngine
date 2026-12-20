using Raylib_cs;
using System;
using System.Collections.Generic;
using System.Text;

public static class AssetManager
{
    static readonly Dictionary<string, Texture2D> textures = new();

    public static Texture2D Texture(string path)
    {
        if(!textures.TryGetValue(path, out var tex))
            textures[path] = tex = Raylib.LoadTexture(Path.Combine("assets", path));
        return tex;
    }

    public static void UnloadAll()
    {
        foreach(var t in textures.Values) Raylib.UnloadTexture(t);
        textures.Clear();
    }
}