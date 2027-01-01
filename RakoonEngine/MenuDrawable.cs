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
    public int MaxVisible = 5;
    bool outline;
    Color outlineColor;
    string move;

    public MenuDrawable(List<MenuButton> buttons, float spacing, float xStep, bool outline, Color outlineColor, string move = "cursor_move")
    {
        Buttons = buttons;
        Spacing = spacing;
        XStep = xStep;
        this.outline = outline;
        this.outlineColor = outlineColor;
        this.move = move;
    }

    public override void Update(float deltaTime)
    {
        if (Buttons.Count == 0) return;

        if (Raylib.IsKeyPressed(Engine.Config.Down))
        {
            Engine.Audio.PlayOneShot(move);
            Selected = (Selected + 1) % Buttons.Count;
        }

        if (Raylib.IsKeyPressed(Engine.Config.Up))
        {
            Engine.Audio.PlayOneShot(move);
            Selected = (Selected - 1 + Buttons.Count) % Buttons.Count;
        }

        if (Raylib.IsKeyPressed(Engine.Config.Confirm))
            Buttons[Selected].OnPress?.Invoke();
    }

    public override void Draw(Vector2 position, Vector2 size, Color tint)
    {
        int first = Math.Clamp(Selected - MaxVisible / 2, 0, Math.Max(0, Buttons.Count - MaxVisible));

        for(int i = first; i < Math.Min(Buttons.Count, first + MaxVisible); i++)
        {
            int row = i - first;
            string text = Buttons[i].Label;
            float x = position.X + XStep * row;

            if (i == Selected)
            {
                text = $"{Cursor}{text}";
                x -= Raylib.MeasureTextEx(Engine.Rakoon, Cursor, 10f, 0f).X;
            }

            Vector2 pos = Vector2.Round(new Vector2(x, position.Y + Spacing * row));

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