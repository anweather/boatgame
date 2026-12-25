// The cave a raft rows into (#1761), by the seed: a tunnel melted along the water from a mouth in the ice wall's foot, a bend that shuts the daylight out, and an innermost room lying a few metres of ice from the crevasse beside it; water all the way, its walls scooped smooth. Metres, nought at the mouth, north inward.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class IceCave : IRockBody
{
    public const float Deep = 4.5f, PatchHalf = 30f, PatchTop = 19f, Lip = 1.3f;

    public readonly IceFront front;
    public readonly List<Vector2> line;
    public readonly float[] along;
    public readonly float mouthAt;
    readonly int seed;

    static readonly Vector2[] Through = { new(3f, -34f), new(0.5f, -12f), new(0f, 0f), new(2.5f, 14f), new(4.5f, 27f), new(1.5f, 39f), new(-7f, 49f), new(-13.5f, 61f), new(-14.6f, 74f), new(-13.4f, 87f) };

    public IceCave(IceFront front)
    {
        this.front = front;
        seed = front.seed;
        line = Shaping.Curve(Through.Select((p, k) => k < 4 ? p : p + new Vector2(U(1, k) - 0.5f, U(2, k) - 0.5f) * 1.6f).ToList(), false, 1f);
        along = new float[line.Count];
        for (int k = 1; k < line.Count; k++) along[k] = along[k - 1] + (line[k] - line[k - 1]).magnitude;
        mouthAt = along[Enumerable.Range(0, line.Count).OrderBy(k => line[k].sqrMagnitude).First()];
    }

    float U(int what, int k) => Seeded.Unit(seed, 17610 + what, k);

    public float Long => along[^1] - mouthAt + RoomHalf;

    public float RoomHalf => HalfAt(along[^1] - mouthAt);

    public float HalfAt(float s) => Shaping.Along(new[] { new Vector2(-40f, 5.6f), new Vector2(0f, 5.2f), new Vector2(16f, 4.1f), new Vector2(32f, 4.4f), new Vector2(48f, 3.3f), new Vector2(66f, 3.9f), new Vector2(79f, 8.8f), new Vector2(110f, 10f) }, s);

    public float RoofAt(float s) => Shaping.Along(new[] { new Vector2(-40f, 7f), new Vector2(0f, 6.4f), new Vector2(18f, 4.8f), new Vector2(34f, 5.6f), new Vector2(50f, 3.7f), new Vector2(66f, 4.4f), new Vector2(80f, 9.4f), new Vector2(110f, 10.5f) }, s);

    public (float s, float off, Vector2 on) Nearest(Vector2 p)
    {
        float best = float.MaxValue, s = 0f;
        Vector2 on = default;
        for (int k = 0; k + 1 < line.Count; k++)
        {
            Vector2 a = line[k], ab = line[k + 1] - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            var q = a + ab * t;
            float d = (p - q).sqrMagnitude;
            if (d >= best) continue;
            (best, on, s) = (d, q, Mathf.Lerp(along[k], along[k + 1], t) - mouthAt);
        }
        return (s, Mathf.Sqrt(best), on);
    }

    public Vector2 On(float s)
    {
        int k = 0;
        while (k + 2 < line.Count && along[k + 1] - mouthAt < s) k++;
        return Vector2.Lerp(line[k], line[k + 1], (s + mouthAt - along[k]) / (along[k + 1] - along[k]));
    }

    float Scoop(Vector3 p, float wide, int salt)
    {
        p /= wide;
        int x = Mathf.FloorToInt(p.x), y = Mathf.FloorToInt(p.y), z = Mathf.FloorToInt(p.z);
        float least = 9f;
        for (int k = 0; k < 27; k++)
        {
            int i = x + k % 3 - 1, j = y + k / 3 % 3 - 1, l = z + k / 9 - 1, id = i * 73 + l * 1931 + j * 40009;
            float dx = i + 0.15f + 0.7f * Seeded.Unit(seed, salt, id) - p.x, dy = j + 0.15f + 0.7f * Seeded.Unit(seed, salt + 1, id) - p.y, dz = l + 0.15f + 0.7f * Seeded.Unit(seed, salt + 2, id) - p.z;
            least = Mathf.Min(least, dx * dx + dy * dy + dz * dz);
        }
        return least;
    }

    float Tube(Vector3 p, bool fine)
    {
        var flat = new Vector2(p.x, p.z);
        var (s, off, _) = Nearest(flat);
        float half = HalfAt(s), roof = RoofAt(s) * (1f + 0.16f * RockNoise.At(s / 13f, 4f, seed));
        if (off > half + 6f || p.y > roof + 6f) return Mathf.Max(off - half, p.y - roof);
        float worn = half * (1f + 0.13f * Mathf.Exp(-(p.y - 0.2f) * (p.y - 0.2f) / 0.35f));
        float u = off / worn, v = p.y > 0f ? p.y / roof : p.y / -Deep;
        float r = Mathf.Pow(Mathf.Pow(u, 2.3f) + Mathf.Pow(v, 2.3f), 1f / 2.3f), least = Mathf.Min(half, p.y > 0f ? roof : Deep);
        float f = (r - 1f) * least + 0.55f * RockNoise.At(p.x / 6f + p.y / 9f, p.z / 6f - p.y / 7f, seed + 3) + 0.3f * RockNoise.At(p.x / 2.7f - p.y / 3f, p.z / 2.7f + p.y / 3.4f, seed + 4);
        return fine && Mathf.Abs(f) < 2f ? f + 0.34f * (Mathf.Min(Scoop(p, 1.9f, 17660), 0.55f) - 0.25f) : f;
    }

    public float Off(Vector3 p) => Off(p, true);

    float Off(Vector3 p, bool fine)
    {
        float wall = 0.75f * front.Before(p) + 0.05f * Shaping.Between(9f, 11f, p.y) + 0.3f * Shaping.Between(14.95f, 15.4f, Mathf.Abs(p.x)) * Shaping.Between(16f, 12f, p.z), byMouth = AtMouth(p);
        if (fine && byMouth > 0f && Mathf.Abs(wall) < 2f) wall += byMouth * (0.45f * RockNoise.At(p.x / 3.1f, p.y / 2.6f + p.z / 5f, seed + 5) + 0.3f * (Mathf.Min(Scoop(p, 1.6f, 17664), 0.55f) - 0.25f));
        float hollow = -Tube(p, fine);
        return Shaping.Most(wall, hollow, p.y > 0f ? Lip : 0.3f);
    }

    public float AtMouth(Vector3 p) => Shaping.Between(15.5f, 6f, Mathf.Abs(p.x)) * Shaping.Between(12.5f, 7.5f, p.y) * Shaping.Between(12f, 6f, Mathf.Abs(p.z));

    public float Hollow(Vector3 p) => -Tube(p, false);

    public bool Solid(Vector3 p) => Off(p) < 0f;

    public Vector3 Slope(Vector3 p)
    {
        const float e = 0.09f;
        return new Vector3(Off(p + Vector3.right * e) - Off(p - Vector3.right * e), Off(p + Vector3.up * e) - Off(p - Vector3.up * e), Off(p + Vector3.forward * e) - Off(p - Vector3.forward * e)).normalized;
    }

    public Vector3 Side(Vector3 rock, Vector3 air, Vector3 at) => Slope(at);

    public bool Near(Vector3 middle, float reach)
    {
        float f = Off(middle, false);
        return Mathf.Abs(f) < reach * 2.2f + 1.5f;
    }

    public void Grid(float step)
    {
    }

    public float Inward(Vector3 p) => Nearest(new Vector2(p.x, p.z)).s;
}
