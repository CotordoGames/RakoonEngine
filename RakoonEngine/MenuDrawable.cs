using System;
using System.Collections.Generic;
using System.Numerics;
using System.Text;
using Raylib_cs;

public class MenuButton
{
    public string Label;
    public Action OnPress;

    public MenuButton(string label, Action onPress)
    {
        Label = label;
        OnPress = onPress;
    }
}

public class MenuDrawable : Drawable
{
    public List<MenuButton> Buttons;
    public float Spacing;
    public float XStep;
    public int Selected = 0;
    public string Cursor = "& ";
    bool outline;
    Color outlineColor;

    public MenuDrawable(List<MenuButton> buttons, float spacing, float xStep, bool outline, Color outlineColor)
    {
        Buttons = buttons;
        Spacing = spacing;
        XStep = xStep;
        this.outline = outline;
        this.outlineColor = outlineColor;
    }

    public override void Update(float deltaTime)
    {
        if (Buttons.Count == 0) return;

        if (Raylib.IsKeyPressed(Engine.Config.Down))
            Selected = (Selected + 1) % Buttons.Count;

        if(Raylib.IsKeyPressed(Engine.Config.Up))
            Selected = (Selected - 1 + Buttons.Count) % Buttons.Count;

        if (Raylib.IsKeyPressed(Engine.Config.Confirm))
            Buttons[Selected].OnPress?.Invoke();
    }

    public override void Draw(Vector2 position, Vector2 size, Color tint)
    {
        for(int i = 0; i < Buttons.Count; i++)
        {
            string text = Buttons[i].Label;
            if (i == Selected) text = $"{Cursor}{Buttons[i].Label}";

            Vector2 p = Selected == i ? new Vector2((position.X + XStep * i) - Raylib.MeasureTextEx(Engine.Rakoon, Cursor, 10f, 0f).X, position.Y + Spacing * i) : 
                new Vector2((position.X + XStep * i), position.Y + Spacing * i);

            Vector2 pos = Vector2.Round(p);

            if (outline)
            {
                Raylib.DrawTextEx(Engine.Rakoon, text, new Vector2(pos.X - 1, pos.Y), 10f, 0f, outlineColor);
                Raylib.DrawTextEx(Engine.Rakoon, text, new Vector2(pos.X + 1, pos.Y), 10f, 0f, outlineColor);
                Raylib.DrawTextEx(Engine.Rakoon, text, new Vector2(pos.X, pos.Y + 1), 10f, 0f, outlineColor);
                Raylib.DrawTextEx(Engine.Rakoon, text, new Vector2(pos.X, pos.Y - 1), 10f, 0f, outlineColor);
            }

            Raylib.DrawTextEx(Engine.Rakoon, text, pos, 10f, 0f, tint);
        }
    }
}