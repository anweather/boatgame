using System.Collections.Generic;
using UnityEngine;

// The light a building is judged in when its shape from afar is painted (#1766): the sun from many ways, and the sky, and what the kit's shader makes of them on a facing (Light) and as a gleam toward an eye (Gloss).
public static class AfarLight
{
    public const int Few = 12;
    public const float Matt = 0.96f;
    static readonly Vector3 Sun = new(1.6f, 1.46f, 1.2f), Over = new(0.342f, 0.448f, 0.604f), Beside = new(0.263f, 0.274f, 0.263f), Under = new(0.1f, 0.09f, 0.073f);

    public static readonly Vector3 Sheen = new Vector3(0.263f, 0.274f, 0.263f) * ((1f - Matt) * 0.5f);

    static readonly (float up, int around, float turned)[] sunFrom = { (22f, 5, 0.5f), (45f, 5, 0.5f), (70f, 2, 0.5f), (33f, 8, 0f) };
    static readonly Vector3[] suns = Made();

    public static int Suns => suns.Length;

    static Vector3[] Made()
    {
        var all = new List<Vector3>();
        foreach (var (up, count, turned) in sunFrom)
            for (int k = 0; k < count; k++) all.Add(Way(360f * (k + turned) / count, up));
        return all.ToArray();
    }

    public static Vector3 Way(float round, float up)
    {
        float a = round * Mathf.Deg2Rad, b = up * Mathf.Deg2Rad;
        return new Vector3(Mathf.Sin(a) * Mathf.Cos(b), Mathf.Sin(b), Mathf.Cos(a) * Mathf.Cos(b));
    }

    public static Vector3 Sky(Vector3 n) => n.y >= 0f ? Vector3.Lerp(Beside, Over, n.y) : Vector3.Lerp(Beside, Under, -n.y);

    public static Vector3 Light(int sun, Vector3 n) => (Sky(n) + Sun * Mathf.Max(0f, Vector3.Dot(n, suns[sun]))) * Matt;

    public static Vector3 Gloss(int sun, Vector3 n, Vector3 toward, float smooth, bool sunned)
    {
        float faces = Mathf.Clamp01(Vector3.Dot(n, toward)), rough = (1f - smooth) * (1f - smooth), rough2 = rough * rough;
        var gleam = Sky(n * (2f * Vector3.Dot(n, toward)) - toward) * ((1f - Matt + smooth * Mathf.Pow(1f - faces, 4f)) / (rough2 + 1f));
        float lit = sunned ? Vector3.Dot(n, suns[sun]) : 0f;
        if (lit <= 0f) return gleam;
        var half = (suns[sun] + toward).normalized;
        float nh = Mathf.Clamp01(Vector3.Dot(n, half)), lh = Vector3.Dot(suns[sun], half), sharp = nh * nh * (rough2 - 1f) + 1f;
        return gleam + Sun * (lit * (1f - Matt) * rough2 / (sharp * sharp * Mathf.Max(0.1f, lh * lh) * (rough * 4f + 2f)));
    }

    public static Vector3 Times(Vector3 a, Vector3 b) => new(a.x * b.x, a.y * b.y, a.z * b.z);

    public static float Bright(Vector3 c) => 0.2126f * c.x + 0.7152f * c.y + 0.0722f * c.z;
}
