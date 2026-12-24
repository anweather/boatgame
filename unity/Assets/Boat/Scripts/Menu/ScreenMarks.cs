using UnityEngine;

// What the menu's screens draw with (PauseMenu, HelmHud): the warm tint of what the game itself shows, a filled rectangle, a texture round a point, and a soft ring or disc made from numbers.
public static class ScreenMarks
{
    public static Color Warm(float alpha = 1f) => new(1f, 0.94f, 0.78f, alpha);

    public static Color Shade => new(0f, 0f, 0f, 0.45f);

    public static Rect Whole => new(0, 0, Screen.width, Screen.height);

    public static void Fill(Rect r, Color colour)
    {
        GUI.color = colour;
        GUI.DrawTexture(r, Texture2D.whiteTexture);
    }

    public static void Round(Vector2 middle, float size, Texture2D what) => GUI.DrawTexture(new Rect(middle.x - size * 0.5f, middle.y - size * 0.5f, size, size), what);

    public static Texture2D Ring(int n = 64) => Soft(n, 0.74f, 0.92f);

    public static Texture2D Disc(int n = 64) => Soft(n, -1f, 0.6f);

    static Texture2D Soft(int n, float inner, float outer)
    {
        var t = new Texture2D(n, n, TextureFormat.RGBA32, false) { hideFlags = HideFlags.DontSave, wrapMode = TextureWrapMode.Clamp };
        var px = new Color32[n * n];
        float soft = 3f / n;
        for (int y = 0; y < n; y++)
            for (int x = 0; x < n; x++)
            {
                float r = new Vector2(x + 0.5f - n * 0.5f, y + 0.5f - n * 0.5f).magnitude / (n * 0.5f);
                float a = Mathf.Clamp01((outer - r) / soft) * (inner < 0f ? 1f : Mathf.Clamp01((r - inner) / soft));
                px[y * n + x] = new Color(1f, 1f, 1f, a);
            }
        t.SetPixels32(px);
        t.Apply(false, true);
        return t;
    }
}
