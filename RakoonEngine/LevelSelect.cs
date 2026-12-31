using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using System.Text.Json;
using Raylib_cs;

public class LevelSelect
{
    MenuDrawable menu = null!;

    public LevelSelect() => Refresh();

    //rescan for levels on open
    public void Refresh()
    {
        var buttons = new List<MenuButton>();

        foreach(var level in Level.LoadAll())
        {
            string label = Progress.IsComplete(level.Id) ? $"{level.Name} (done)" : level.Name;
            buttons.Add(new MenuButton(label, () => RoomLoader.Load(level.RoomPath(level.FirstRoom))));
        }
        menu = new MenuDrawable(buttons, spacing: 12, xStep: 1, outline: false, outlineColor: Color.Black);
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