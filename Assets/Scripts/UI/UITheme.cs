using UnityEngine;

public static class UITheme
{
    public static readonly Color Panel  = new Color(0.08f, 0.10f, 0.12f, 0.92f);
    public static readonly Color Accent = new Color(0.20f, 0.65f, 0.90f, 1f);

    static Texture2D white;
    static Texture2D White
    {
        get
        {
            if (white == null)
            {
                white = new Texture2D(1, 1);
                white.SetPixel(0, 0, Color.white);
                white.Apply();
            }
            return white;
        }
    }

    public static void Fill(Rect r, Color c)
    {
        Color old = GUI.color;
        GUI.color = c;
        GUI.DrawTexture(r, White);
        GUI.color = old;
    }

    public static void DrawPanel(Rect r)
    {
        Fill(r, Panel);
        Fill(new Rect(r.x, r.y, r.width, 4), Accent);
    }

    public static Color StatusFill(string status)
    {
        if (status == "Critical") return new Color(0.80f, 0.15f, 0.15f, 0.95f);
        if (status == "Warning")  return new Color(0.85f, 0.62f, 0.05f, 0.95f);
        return new Color(0.10f, 0.45f, 0.30f, 0.95f);
    }
}