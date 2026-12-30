using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using Raylib_cs;

public class LevelSelect
{
    MenuDrawable menu = null!;

    public LevelSelect() => Refresh();

    //rescan for levels on open
    public void Refresh()
    {
        var buttons = Directory.GetDirectories("assets/levels")
            .OrderBy(dir => dir)
            .Select(dir => new MenuButton(Path.GetFileName(dir), () => RoomLoader.Load(dir)))
            .ToList();

        menu = new MenuDrawable(buttons, spacing: 12, xStep: 0, outline: false, outlineColor: Color.Black);
        menu.MaxVisible = 12;
    }

    public void Update(float dt) => menu.Update(dt);

    public void Draw()
    {
        Raylib.ClearBackground(Color.Black);

        float width = Raylib.MeasureTextEx(Engine.Rakoon, "level select", 10f, 0f).X;
        Vector2 titlePos = Vector2.Round(new Vector2((Engine.Screen.Width - width) / 2, 8));
        Raylib.DrawTextEx(Engine.Rakoon, "level select", titlePos, 10f, 0f, Color.White);

        menu.Draw(new Vector2(24, 28), Vector2.Zero, Color.White);
    }
}