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
    public string Cursor = "&";

    public MenuDrawable(List<MenuButton> buttons, float spacing, float xStep)
    {
        Buttons = buttons;
        Spacing = spacing;
        XStep = xStep;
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

            Vector2 p = new Vector2(position.X + XStep * i, position.Y + Spacing * i);
            Raylib.DrawTextEx(Engine.Rakoon, text, Vector2.Round(p), 10f, 0f, tint);
        }
    }
}