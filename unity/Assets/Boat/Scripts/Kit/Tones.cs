using UnityEngine;

// One table of tones, any colour a thing seen from afar may have (#1766): a tint a column and its brightness up the rows, so a face takes its colour by where on the table its corners lie and everything drawn by the table is one look and one draw. Its first rows are left to colours known by name (KitDrawn.PaletteU).
public static class Tones
{
    public const int Wide = 512, Named = 4, Stacks = 8, Rows = 31, High = Named + Stacks * Rows, Reds = 64, Greens = 64;
    public const float RedFrom = 0.18f, RedTo = 0.74f, GreenFrom = 0.14f, GreenTo = 0.68f, Curve = 2.2f;

    static float Bright(int row) => Mathf.Pow(row / (Rows - 1f), Curve);

    static Vector3 Tint(int column)
    {
        float r = Mathf.Lerp(RedFrom, RedTo, column % Reds / (Reds - 1f)), g = Mathf.Lerp(GreenFrom, GreenTo, column / Reds / (Greens - 1f)), b = Mathf.Max(0f, 1f - r - g);
        return new Vector3(r, g, b) / Mathf.Max(r, Mathf.Max(g, b));
    }

    public static Color32[] Pixels()
    {
        var pixels = new Color32[Wide * High];
        for (int i = 0; i < Wide * Named; i++) pixels[i] = new Color32(255, 255, 255, 255);
        for (int column = 0; column < Reds * Greens; column++)
        {
            var tint = Tint(column);
            for (int row = 0; row < Rows; row++)
            {
                float m = Bright(row);
                pixels[(Named + column / Wide * Rows + row) * Wide + column % Wide] = new Color(tint.x * m, tint.y * m, tint.z * m, 1f).gamma;
            }
        }
        return pixels;
    }

    public static Vector2 At(Vector3 light)
    {
        float most = Mathf.Clamp01(Mathf.Max(light.x, Mathf.Max(light.y, light.z))), all = Mathf.Max(1e-6f, light.x + light.y + light.z);
        int r = Mathf.RoundToInt(Mathf.InverseLerp(RedFrom, RedTo, light.x / all) * (Reds - 1f)), g = Mathf.RoundToInt(Mathf.InverseLerp(GreenFrom, GreenTo, light.y / all) * (Greens - 1f));
        int column = g * Reds + r, row = Mathf.Min(Rows - 2, (int)(Mathf.Pow(most, 1f / Curve) * (Rows - 1f)));
        while (row > 0 && Bright(row) > most) row--;
        while (row < Rows - 2 && Bright(row + 1) < most) row++;
        float up = row + Mathf.InverseLerp(Bright(row), Bright(row + 1), most);
        return new Vector2((column % Wide + 0.5f) / Wide, (Named + column / Wide * Rows + up + 0.5f) / High);
    }
}
