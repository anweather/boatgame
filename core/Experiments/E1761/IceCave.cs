// The cave a raft rows into (#1761), by the seed: a tunnel melted along the water from a mouth in the ice wall's foot, a bend that shuts the daylight out, and an innermost room lying a few metres of ice from the crevasse beside it; water all the way, its walls scooped smooth. Outside, the wall round the mouth is worn by the meltwater: an uneven brow over it, the foot undercut at the water, all of it easing into the wall the game draws. Metres, nought at the mouth, north inward.
using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

public sealed class IceCave : IRockBody
{
    public const float Deep = 4.5f, Lip = 1.3f, WornWest = -20f, WornEast = 27.5f;

    public const int WornRows = 5;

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

    public float HalfAt(float s) => Shaping.Along(new[] { new Vector2(-40f, 12f), new Vector2(-12f, 9.6f), new Vector2(-6f, 7.6f), new Vector2(0f, 5.5f), new Vector2(16f, 4.1f), new Vector2(32f, 4.4f), new Vector2(48f, 3.3f), new Vector2(66f, 3.9f), new Vector2(79f, 8.8f), new Vector2(110f, 10f) }, s);

    public float RoofAt(float s) => Shaping.Along(new[] { new Vector2(-40f, 10f), new Vector2(-11f, 9.2f), new Vector2(-5f, 8.4f), new Vector2(0f, 7.3f), new Vector2(18f, 4.8f), new Vector2(34f, 5.6f), new Vector2(50f, 3.7f), new Vector2(66f, 4.4f), new Vector2(80f, 9.4f), new Vector2(110f, 10.5f) }, s);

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
        float wall = 0.75f * (Outside(p, fine) - p.z), hollow = -Tube(p, fine);
        return Shaping.Most(wall, hollow, p.y > 0f ? Lip : 0.3f);
    }

    float FromMouth(Vector3 p) => Mathf.Sqrt(p.x * p.x + 1.7f * Mathf.Max(0f, p.y - 4f) * Mathf.Max(0f, p.y - 4f));

    static float WithinTheWorn(Vector3 p) => Shaping.Between(WornWest + 0.2f, WornWest + 6f, p.x) * Shaping.Between(WornEast - 0.3f, WornEast - 9f, p.x) * Shaping.Between(19.6f, 15.5f, p.y);

    public float Worn(Vector3 p) => WithinTheWorn(p) * Shaping.Between(p.y < 1.2f ? 27f : Mathf.Lerp(27f, 22f, (p.y - 1.2f) / 3f), 10f, FromMouth(p) + 5f * RockNoise.At(p.x / 6f, p.y / 5f, seed + 7) + Shaping.Between(1.6f, 0.7f, p.y) * (8f * RockNoise.At(p.x / 3.4f, p.z / 2.6f, seed + 15) + 5f * RockNoise.At(p.x / 1.3f, p.z / 1.2f, seed + 16)));

    public float AtMouth(Vector3 p) => WithinTheWorn(p) * Shaping.Between(18f, 5f, FromMouth(p) + 8f * RockNoise.At(p.x / 5f, p.y / 3.4f, seed + 8) + 3f * RockNoise.At(p.x / 1.7f, p.y / 1.5f, seed + 9)) * Shaping.Between(14f, 5f, p.z);

    public float Brow(float x) => 11.4f + 2.6f * RockNoise.At(x / 6.5f, 2f, seed + 10) + 1.2f * RockNoise.At(x / 2.3f, 6f, seed + 11);

    float Outside(Vector3 p, bool fine)
    {
        float game = front.Face(p.x, p.y), worn = Worn(p);
        if (worn <= 0f || Mathf.Abs(p.z - game) > 16f) return game;
        float over = p.y - Brow(p.x), melted = Shaping.Along(Profile, over < 0f ? 11.2f * p.y / Mathf.Max(1f, p.y - over) : 11.2f + over);
        melted += 0.9f * RockNoise.At(p.x / 5.5f, p.y / 6.5f, seed + 12);
        if (fine && Mathf.Abs(Mathf.Lerp(game, melted, worn) - p.z) < 3f)
        {
            float run = p.x / 1.5f + 0.7f * RockNoise.At(p.y / 3f, p.x / 9f, seed + 13);
            melted += 0.42f * RockNoise.At(p.x / 2.1f, p.y / 3.1f, seed + 5) + 0.38f * RockNoise.At(run, p.y / 14f, seed + 14) * Shaping.Between(6f, 11f, p.y);
            melted -= 1.1f * (Mathf.Min(Scoop(p, 3.6f, 17667), 0.6f) - 0.3f) + 0.45f * (Mathf.Min(Scoop(p, 1.7f, 17664), 0.55f) - 0.25f);
        }
        return Mathf.Lerp(game, melted, worn);
    }

    static readonly Vector2[] Profile = { new(-14f, -9f), new(-2f, -5.6f), new(-0.5f, -4.4f), new(0.35f, -3.1f), new(1.1f, -3.5f), new(2.2f, -5f), new(6f, -5.3f), new(9.6f, -5.6f), new(10.9f, -9.4f), new(11.9f, -10.8f), new(14.5f, -9f), new(20f, -5f) };

    public List<(Vector3 root, float wide, float tall)> Icicles()
    {
        var hung = new List<(Vector3, float, float)>();
        for (int k = 0; k < 46; k++)
        {
            float x = Mathf.Lerp(-9.5f, 11f, (k + U(30, k)) / 46f), low = 99f, at = 0f;
            if (U(31, k / 5) < 0.4f || U(32, k) < 0.35f) continue;
            for (float z = -13f; z < -3f; z += 0.2f)
            {
                float y = 16f;
                if (!Solid(new Vector3(x, y, z))) { while (y > 5f && !Solid(new Vector3(x, y, z))) y -= 0.15f; }
                while (y > 5f && Solid(new Vector3(x, y, z))) y -= 0.1f;
                if (y > 5f && y < low - 0.05f) (low, at) = (y, z);
            }
            if (low > 14f || !Solid(new Vector3(x, low + 0.35f, at))) continue;
            float tall = Mathf.Min(Mathf.Lerp(0.5f, 2.6f, U(33, k) * U(33, k)), low - 2.9f);
            hung.Add((new Vector3(x, low + 0.35f, at), 0.07f + 0.075f * tall, tall));
        }
        return hung;
    }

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
