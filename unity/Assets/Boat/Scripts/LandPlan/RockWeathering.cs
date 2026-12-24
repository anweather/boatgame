using System.Collections.Generic;
using UnityEngine;

// How an island's rocks look (B82): bare by their kind, stained as the made island's stone, and lichen over them, thickest high up and on a shore the weather comes over, thin in the lee and none in the splash, on the faces turned up and to the weather.
public static class RockWeathering
{
    public const float LichenEverywhere = 0.2f, LichenHighFrom = 0.45f, LichenHighFull = 0.75f, SplashTop = 1.2f, ShoreAbove = 2.5f, ShoreLooks = 40f, LeeRise = 4f, LeeTakes = 0.65f;

    internal static Vector3[] FlatNormals(Vector3[] verts)
    {
        var normals = new Vector3[verts.Length];
        for (int k = 0; k + 2 < verts.Length; k += 3)
        {
            var nrm = Vector3.Cross(verts[k + 1] - verts[k], verts[k + 2] - verts[k]).normalized;
            normals[k] = normals[k + 1] = normals[k + 2] = nrm;
        }
        return normals;
    }

    internal static Vector4[] Looks(IMadeGround ground, List<IslandRocks.Rock> rocks, int count)
    {
        var looks = new Vector4[count];
        foreach (var r in rocks)
        {
            var c = ground.Stone(r.kind).linear;
            var look = new Vector4(c.r, c.g, c.b, 1f);
            for (int k = 0; k < r.count; k++) looks[r.first + k] = look;
        }
        return looks;
    }

    internal static void Weathered(IslandPlan plan, IslandRocks.Made made, System.Func<Vector2, float> ground, float peak, Vector2 from)
    {
        made.lichen = new float[made.rocks.Count];
        made.bright = new float[made.rocks.Count];
        for (int k = 0; k < made.rocks.Count; k++)
        {
            var r = made.rocks[k];
            var at = new Vector2(r.at.x, r.at.z);
            float h = ground(at);
            bool seaUpwind = from != Vector2.zero && (ground(at + from * (ShoreLooks / 3f)) < 0f || ground(at + from * (ShoreLooks * 2f / 3f)) < 0f || ground(at + from * ShoreLooks) < 0f);
            float shelter = from == Vector2.zero ? 0f : Mathf.Max(ground(at + from * 6f), ground(at + from * 14f)) - h;
            made.lichen[k] = LichenOfPlace(h, peak, seaUpwind, shelter);
            made.bright[k] = BrightOfPlace(h, peak, seaUpwind, IslandRocks.U(plan, k, 41));
        }
    }

    public static float LichenOfPlace(float h, float peak, bool seaUpwind, float shelter)
    {
        float high = peak > 0f ? Smooth(LichenHighFrom * peak, LichenHighFull * peak, h) : 0f;
        float shore = seaUpwind ? Smooth(SplashTop, ShoreAbove, h) : 0f;
        return Mathf.Lerp(LichenEverywhere, 1f, Mathf.Max(high, shore)) * (1f - LeeTakes * Smooth(0f, LeeRise, shelter)) * Smooth(SplashTop * 0.5f, SplashTop, h);
    }

    public static float BrightOfPlace(float h, float peak, bool seaUpwind, float u) => Mathf.Clamp01((seaUpwind ? 0.5f : 0.1f) + (peak > 0f ? 0.15f * Smooth(LichenHighFrom * peak, peak, h) : 0f) + (u - 0.5f) * 0.2f);

    public static float LichenOnFace(float place, Vector3 normal, Vector2 from) => place * Mathf.Clamp01(0.8f * normal.y + 0.6f * Vector2.Dot(new Vector2(normal.x, normal.z), from) + 0.1f);

    static float Smooth(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    internal static Vector4[] Lichens(IslandRocks.Made made, Vector2 from)
    {
        var lichens = new Vector4[made.normals.Length];
        for (int i = 0; i < made.rocks.Count; i++)
        {
            var r = made.rocks[i];
            for (int k = 0; k < r.count; k++)
                lichens[r.first + k] = new Vector4(LichenOnFace(made.lichen[i], made.normals[r.first + k], from), made.bright[i], 0f, 0f);
        }
        return lichens;
    }

    internal static Color[] Colours(List<IslandRocks.Rock> rocks, int count)
    {
        var colors = new Color[count];
        foreach (var r in rocks)
        {
            float bare = r.kind == IslandRocks.Kind.Column || r.kind == IslandRocks.Kind.Block ? 0.97f : r.kind == IslandRocks.Kind.Outcrop ? 0.88f : r.kind == IslandRocks.Kind.Boulder ? 0.8f : r.kind == IslandRocks.Kind.Scree ? 0.92f : 0.82f;
            for (int k = 0; k < r.count; k++) colors[r.first + k] = new Color(0f, bare, 0f, 1f);
        }
        return colors;
    }
}
