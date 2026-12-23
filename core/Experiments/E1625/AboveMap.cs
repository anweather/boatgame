// A hand-shaped island from above (#1625): its colours lit from the north-west with its woods, water and vault as raw bytes, north up, 1.1 m a pixel, and its places, ways and streams as JSON beside them, for tools/make/by-hand.py to letter.
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text.Json;
using System.Threading.Tasks;
using UnityEngine;

public static class AboveMap
{
    public const int Across = 1600;
    public const float Pixel = 1.1f;
    static readonly Vector3 Light = new Vector3(-0.55f, 0.62f, 0.56f).normalized;

    public static void Write(SongIsland land, string folder)
    {
        Directory.CreateDirectory(folder);
        const int n = Across;
        var rgb = new byte[n * n * 3];
        Parallel.For(0, n, row =>
        {
            for (int i = 0; i < n; i++)
            {
                var c = Seen(land, new Vector2(i + 0.5f - n * 0.5f, n * 0.5f - row - 0.5f) * Pixel);
                for (int k = 0; k < 3; k++) rgb[(row * n + i) * 3 + k] = (byte)(255f * Mathf.LinearToGammaSpace(Mathf.Clamp01(k == 0 ? c.r : k == 1 ? c.g : c.b)));
            }
        });
        File.WriteAllBytes(Path.Combine(folder, "above.rgb"), rgb);
        float[] P(Vector2 p) => new[] { p.x, p.y };
        File.WriteAllText(Path.Combine(folder, "above.json"), JsonSerializer.Serialize(new
        {
            name = land.Name, cells = n, cell = Pixel, home = land.HomeBearing,
            landing = P(land.Landing), camp = P(land.Camp), village = P(land.Village), growing = P(land.Growing), high = P(land.High), ship = P(land.Anchorage),
            heights = new { high = land.Surface(land.High), top = land.Size().highest, land = land.Size().land },
            ways = land.ways.Select(w => new { w.name, w.minutes, line = w.line.Select(P).ToArray() }).ToArray(),
            falls = land.falls.Select(f => new { lip = P(f.lip), foot = P(f.foot), drop = f.top - f.bottom }).ToArray(),
        }));
    }

    static Color Seen(SongIsland land, Vector2 p)
    {
        float h = land.Height(p);
        bool vault = land.Vaulted(p, out _, out float over);
        if (!vault && land.WaterOff(p) < 0f && h > -0.5f) return new Color(0.1f, 0.3f, 0.36f);
        var look = Looks.At(land, p);
        if (!vault && h < 0f)
        {
            var deep = new Color(0.008f, 0.05f, 0.13f);
            float seen = Mathf.Exp(h * 0.24f);
            return new Color(Mathf.Lerp(deep.r, look.soft.r * 0.35f, seen * seen), Mathf.Lerp(deep.g, look.soft.g * 0.9f, seen), Mathf.Lerp(deep.b, look.soft.b * 1.1f, seen));
        }
        float reach = 2f;
        float S(Vector2 q) => land.Surface(q);
        var normal = new Vector3(S(p - new Vector2(reach, 0f)) - S(p + new Vector2(reach, 0f)), 2f * reach, S(p - new Vector2(0f, reach)) - S(p + new Vector2(0f, reach))).normalized;
        float slope = land.Slope(p), stone = vault ? 1f : look.stone;
        var c = Color.Lerp(look.soft, land.Stone, stone);
        float wood = vault ? 0f : Mathf.Max(land.Wood(p, h, slope), 0.8f * land.Palms(p, h, slope));
        float tree = Shaping.Between(0.42f, 0.3f, Crown(p)) * Shaping.Between(0.15f, 0.6f, wood) * (land.WayOff(p) > 4f ? 1f : 0f);
        c = Color.Lerp(c, new Color(0.03f, 0.075f, 0.014f) * (0.7f + 0.9f * Shaping.Unit((int)(p.x / 7f), (int)(p.y / 7f), 77)), 0.85f * tree);
        float lit = 0.35f + 1.25f * Mathf.Max(0f, Vector3.Dot(normal, Light)) * (vault ? 1f : land.Open(p));
        return c * lit;
    }

    static float Crown(Vector2 p)
    {
        const float Apart = 7f;
        int i = Mathf.FloorToInt(p.x / Apart), j = Mathf.FloorToInt(p.y / Apart);
        float near = 9f;
        for (int dj = -1; dj <= 1; dj++)
            for (int di = -1; di <= 1; di++)
            {
                var at = new Vector2(i + di + 0.2f + 0.6f * Shaping.Unit(i + di, j + dj, 78), j + dj + 0.2f + 0.6f * Shaping.Unit(i + di, j + dj, 79)) * Apart;
                near = Mathf.Min(near, (p - at).magnitude / Apart);
            }
        return near;
    }
}
