using System;
using System.Collections.Generic;
using UnityEngine;

// The rock the hanging side of the city above the clouds stands on and hangs from (docs/design/studies/city-from-ground/quarters/peak/), as a solid and not a height map: how far inside the rock or out in the air any place lies. A wall that faces south with a prow at its west end, broken along flat beds and upright cracks; three ledges at 4, 12 and 24 m, a hollow under a brow one can live in, a cleft from top to bottom, two pinnacles that stand off the wall, a stair hewn through the prow, and nothing below. Up is measured from 2,225 m over the sea. No seed: every number is written here.
public static class PeakRock
{
    public const float LiftHigh = 4f, MarketHigh = 12f, HollowHigh = 14f, LipHigh = 20f, HomesHigh = 24f, CleftAt = 118f, CleftHalf = 3.4f, CleftBack = 121f, WestAt = 40f, TunnelHigh = 2.25f;

    public readonly struct Ledge
    {
        public readonly float from, to, level, front, back, head;

        public Ledge(float from, float to, float level, float front, float back, float head)
        {
            this.from = from;
            this.to = to;
            this.level = level;
            this.front = front;
            this.back = back;
            this.head = head;
        }
    }

    public static readonly Ledge LiftLedge = new(146f, 169f, LiftHigh, 88.6f, 100.5f, 7.5f), MarketLedge = new(83f, 113f, MarketHigh, 89.5f, 100f, 7f), HomesLedge = new(70f, 133f, HomesHigh, 89.8f, 101.4f, 15f), HollowLedge = new(56.5f, 82f, HollowHigh, 93.4f, 110.6f, 6.2f);
    public static readonly Ledge[] Ledges = { LiftLedge, MarketLedge, HomesLedge, HollowLedge };

    public readonly struct Pinnacle
    {
        public readonly Vector2 at;
        public readonly float top, round;

        public Pinnacle(Vector2 at, float top, float round)
        {
            this.at = at;
            this.top = top;
            this.round = round;
        }
    }

    public static readonly Pinnacle Near = new(new Vector2(100f, 62.5f), 17f, 5.4f), Far = new(new Vector2(60f, 70f), 27f, 4.6f);

    public static readonly Vector3[] Stair = { new(58.5f, HollowHigh, 104.6f), new(56.2f, HollowHigh, 104.6f), new(49.4f, 17.8f, 104.9f), new(48.4f, 17.8f, 106.2f), new(48.4f, LipHigh, 110f), new(47.4f, LipHigh, 111.2f), new(36f, LipHigh, 111.2f) };
    public static readonly float[] StairHalf = { 1f, 0.72f, 0.66f, 0.7f, 0.48f, 0.62f, 1.1f };

    static readonly (float x, float z)[] Line = { (-60f, 96f), (30f, 97f), (62f, 100.5f), (84f, 95.5f), (104f, 98f), (118f, 100f), (135f, 95f), (154f, 97.5f), (180f, 96f), (215f, 108f), (290f, 118f), (420f, 150f) };

    static float Smooth(float v)
    {
        v = Mathf.Clamp01(v);
        return v * v * (3f - 2f * v);
    }

    static float Hash(int x, int y, int z, int salt)
    {
        unchecked
        {
            uint h = (uint)(x * 374761393 + y * 668265263 + z * 1274126177 + salt * 974634777);
            h = (h ^ h >> 13) * 1274126177u;
            h = (h ^ h >> 16) * 2246822519u;
            return ((h ^ h >> 15) & 0xffffff) / 8388607.5f - 1f;
        }
    }

    public static float Noise(float x, float y, float z, int salt)
    {
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y), k = Mathf.FloorToInt(z);
        float u = Smooth(x - i), v = Smooth(y - j), w = Smooth(z - k);
        float Row(int b, int c) => Mathf.Lerp(Hash(i, b, c, salt), Hash(i + 1, b, c, salt), u);
        return Mathf.Lerp(Mathf.Lerp(Row(j, k), Row(j + 1, k), v), Mathf.Lerp(Row(j, k + 1), Row(j + 1, k + 1), v), w);
    }

    static float Block(float along, float up, float wide, float tall, float soft, int salt)
    {
        float v = up / tall;
        int bed = Mathf.FloorToInt(v);
        float Of(int b)
        {
            float u = along / wide + 0.5f * Hash(b, 3, 1, salt);
            int c = Mathf.FloorToInt(u);
            float f = u - c, over = Smooth((f - (1f - soft)) / soft);
            return Mathf.Lerp(Hash(c, b, 0, salt), Hash(c + 1, b, 0, salt), over);
        }
        return Mathf.Lerp(Of(bed), Of(bed + 1), Smooth((v - bed - (1f - soft)) / soft));
    }

    public static float Face(float x)
    {
        if (x <= Line[0].x) return Line[0].z;
        for (int i = 1; i < Line.Length; i++)
            if (x <= Line[i].x) return Mathf.Lerp(Line[i - 1].z, Line[i].z, Smooth((x - Line[i - 1].x) / (Line[i].x - Line[i - 1].x)));
        return Line[^1].z;
    }

    static float Leans(float y)
    {
        float over = Mathf.Max(0f, y - 40f), under = Mathf.Max(0f, -4f - y);
        return over * 0.3f + Mathf.Max(0f, y - 95f) * 0.35f + 12f * Smooth(under / 60f) + 12f * Smooth((under - 180f) / 240f) - 0.004f * under;
    }

    static float Broken(float along, float y, float across, bool plain)
    {
        float wide = 1f + Mathf.Clamp01((Mathf.Abs(y - 14f) - 45f) / 90f) * 2.2f, far = wide - 1f;
        float sum = 2.1f * Noise(along / 27f, y / 34f, 0f, 71) * wide + 1.2f * Noise(along / 11f, y / 15f, 0f, 72) * wide + far * (5f * Noise(along / 52f, y / 120f, 2f, 77) + 2.2f * Mathf.Abs(Noise(along / 24f, y / 210f, 5f, 78)));
        if (plain) return sum;
        float turned = y + 0.1f * along + 1.1f * Noise(along / 9f, y / 9f, 3f, 73), skewed = along + 0.18f * y + 1.3f * Noise(along / 8f, y / 6f, 7f, 74);
        sum += 1.7f * Block(skewed, turned, 12.5f * wide, 8.6f, 0.07f, 70) + 0.95f * Block(skewed + 5f, turned * 1.02f, 5.2f * wide, 3.3f, 0.09f, 75) + 0.36f * Block(skewed + 3f, turned * 1.03f, 1.9f, 1.15f, 0.14f, 76);
        float bed = turned / 9.4f, seam = Mathf.Abs(bed - Mathf.Floor(bed) - 0.5f) * 9.4f;
        sum += 1.1f * Smooth(1f - seam / 0.75f) * Mathf.Clamp01(0.6f + 1.4f * Noise(along / 21f, bed, 1f, 69));
        return sum + 0.14f * Noise(along / 0.9f, y / 0.55f, across / 0.9f, 79);
    }

    static float Rounded(float a, float b, float over)
    {
        float t = Mathf.Max(over - Mathf.Abs(a - b), 0f) / over;
        return Mathf.Min(a, b) - t * t * over * 0.25f;
    }

    static float Swollen(float a, float b, float over)
    {
        float t = Mathf.Max(over - Mathf.Abs(a - b), 0f) / over;
        return Mathf.Max(a, b) + t * t * over * 0.25f;
    }

    static float Calm(Vector3 p)
    {
        float most = 0f;
        foreach (var l in Ledges)
        {
            float up = p.y - l.level;
            most = Mathf.Max(most, Smooth((p.x - l.from + 3f) / 3f) * Smooth((l.to + 3f - p.x) / 3f) * Smooth((up + 1.6f) / 1.2f) * Smooth((4.6f - up) / 2f));
        }
        return most;
    }

    public static float Mass(Vector3 p, bool plain = false)
    {
        float lean = Leans(p.y), calm = plain ? 1f : 1f - 0.72f * Calm(p);
        float south = p.z - Face(p.x) - lean, west = p.x - WestAt - 0.9f * lean - 0.02f * (p.z - 100f);
        if (Mathf.Abs(south) < 16f || Mathf.Abs(p.y - 14f) > 60f) south += Broken(p.x, p.y, p.z, plain) * calm;
        if (Mathf.Abs(west) < 16f || Mathf.Abs(p.y - 14f) > 60f) west += Broken(p.z + 400f, p.y, p.x, plain) * (p.y > LipHigh - 1f && p.y < LipHigh + 5f && p.z > 104f && p.z < 118f ? 0.3f : 1f);
        float mass = Rounded(south, west, 5f), back = 330f + 116f * Smooth((p.y + 90f) / 60f) - 0.6f * Mathf.Max(0f, p.y) - p.z + 14f * Noise(p.x / 60f, p.y / 60f, 5f, 80);
        return Capped(p, Mathf.Min(mass, Mathf.Min(back, 395f - 0.4f * p.y - p.x + 14f * Noise(p.y / 60f, p.z / 60f, 3f, 80))));
    }

    public const float CapUnder = -48f;

    const float CapWest = -120f, CapSouth = 60f, CapWide = 620f, CapDeep = 460f, CapGrain = 1f;

    static readonly Lazy<float[]> caps = new(() =>
    {
        int n = (int)(CapWide / CapGrain) + 2, m = (int)(CapDeep / CapGrain) + 2;
        var all = new float[n * m];
        LowWork.For(0, m, j =>
        {
            for (int i = 0; i < n; i++) all[j * n + i] = CapOver(CapWest + i * CapGrain, CapSouth + j * CapGrain);
        });
        return all;
    });

    public static float CapAt(float x, float z)
    {
        int n = (int)(CapWide / CapGrain) + 2;
        float u = Mathf.Clamp((x - CapWest) / CapGrain, 0f, n - 1.001f), v = Mathf.Clamp((z - CapSouth) / CapGrain, 0f, CapDeep / CapGrain);
        int i = (int)u, k = (int)v * n + i;
        var all = caps.Value;
        return Mathf.Lerp(Mathf.Lerp(all[k], all[k + 1], u - i), Mathf.Lerp(all[k + n], all[k + n + 1], u - i), v - (int)v);
    }

    static float CapOver(float x, float z)
    {
        float cap = Mathf.Min(64f, 58f - 1.7f * Mathf.Max(0f, z - 126f) - 0.35f * Mathf.Max(0f, 60f - x) - 0.25f * Mathf.Max(0f, x - 190f));
        var at = new Vector2(x - PeakWays.CrownAt.x, z - PeakWays.CrownAt.z);
        foreach (var s in PeakCrown.Plan.stacks)
        {
            float down = s.terraces[0].level + 58f, past = Vector2.Distance(at, s.at) - s.round * (0.6f + 0.4f * s.stretch) - 0.0011f * down * down * Smooth((down - 26f) / 44f);
            cap = Mathf.Max(cap, s.name == PeakCrown.Sill ? 101.6f - 3.2f * Mathf.Max(0f, past - 2f) : 52f - 3.2f * Mathf.Max(0f, past));
        }
        return Mathf.Max(cap, CapUnder);
    }

    static float Capped(Vector3 p, float rock)
    {
        if (p.y < -70f || p.y < 35f && p.z < 126f || rock < -20f) return rock;
        float cap = CapAt(p.x, p.z), rough = 5f * Noise(p.x / 13f, p.z / 13f, 0f, 131) + 2f * Block(p.x, p.z, 6f, 6f, 0.2f, 132);
        cap += Mathf.Min(rough, Mathf.Lerp(7f, 0f, (cap - 52f) / 20f));
        if (p.z < 126f) cap = Mathf.Max(cap, 101.4f - 2.1f * Mathf.Max(0f, Mathf.Abs(p.x - 131f) - 19f + 5f * Noise(p.z / 9f, p.y / 14f, 2f, 133) + 2.5f * Block(p.z, p.y, 5f, 7f, 0.15f, 134)));
        return Mathf.Min(rock, (cap - p.y) * 0.32f);
    }

    static float Shelved(Vector3 p, float rock)
    {
        foreach (var l in Ledges)
        {
            float ends = Mathf.Min(p.x - l.from, l.to - p.x), rim = l.front + 0.8f * Noise(p.x / 5f, l.level, 0f, 81) + 0.4f * Block(p.x, 0f, 2.7f, 1f, 0.2f, 82) + 2.4f * (1f - Smooth(ends / 4f)), down = l.level - p.y;
            if (ends < -6f || down > 12f) continue;
            float under = p.z - rim - Mathf.Max(0f, down - 0.7f) * 1.15f - 0.5f * Block(p.x, p.y, 3.3f, 1.1f, 0.2f, 83);
            rock = Swollen(rock, Mathf.Min(Mathf.Min(under, 126f - p.z), Mathf.Min(down, ends + 1.5f)), down < 0.4f ? 0.01f : 1.6f);
        }
        return rock;
    }

    static float Hollowed(Vector3 p, float rock)
    {
        foreach (var l in Ledges)
        {
            float ends = Mathf.Min(p.x - l.from, l.to - p.x), up = p.y - l.level;
            if (ends < -5f || up > l.head + 8f || up < -2f) continue;
            bool under = l.level == HollowHigh;
            float into = l.back + 0.5f * Noise(p.x / 4f, p.y / 2.5f, 1f, 84) + 0.35f * Block(p.x, p.y, 2.9f, 1.3f, 0.2f, 85) - (under ? 4.5f * Mathf.Pow(Mathf.Clamp01(up / l.head), 2f) + 3f * (1f - Smooth(ends / 5f)) : 0f);
            float roof = l.head + 0.5f * Noise(p.x / 5f, p.z / 5f, 2f, 86) + (under ? -0.18f * Mathf.Max(0f, p.z - 100f) : 0f);
            float air = Mathf.Min(Mathf.Min(into - p.z, up), Mathf.Min(ends + 0.4f * Noise(p.y / 2f, p.z / 2f, 4f, 87), (roof - up) * (under ? 0.95f : 0.6f)));
            rock = Mathf.Min(rock, -air);
        }
        float lip = p.y - LipHigh, side = Mathf.Min(p.z - 105.6f, 117f - p.z);
        if (lip > -2f && lip < 9f && p.x < 50f) rock = Mathf.Min(rock, -Mathf.Min(Mathf.Min(42.6f + 0.3f * Noise(p.z / 3f, p.y / 2f, 0f, 88) - p.x, lip), Mathf.Min(side, (5.4f - lip) * 0.8f)));
        return rock;
    }

    static float LipShelf(Vector3 p, float rock)
    {
        float down = LipHigh - p.y, side = Mathf.Min(p.z - 104.4f, 118.2f - p.z);
        if (down > 10f || side < -4f || p.x > 52f) return rock;
        float under = p.x - 34.4f - 0.7f * Noise(p.z / 3f, 0f, 0f, 89) - Mathf.Max(0f, down - 0.8f) * 0.95f;
        return Swollen(rock, Mathf.Min(Mathf.Min(under, down), side), down < 0.4f ? 0.01f : 1.4f);
    }

    static float Cleft(Vector3 p, float rock)
    {
        float at = CleftAt + 0.9f * Noise(p.y / 14f, 0f, 0f, 91), deep = CleftBack - p.z, half = CleftHalf + 0.35f * Block(p.z, p.y, 3.1f, 2.3f, 0.2f, 92) + 0.4f * Noise(p.y / 9f, p.z / 7f, 0f, 93);
        half -= 1.1f * Smooth((-6f - p.y) / 20f) + Mathf.Max(0f, p.y - 44f) * 0.05f;
        return Mathf.Min(rock, -Mathf.Min(half - Mathf.Abs(p.x - at), deep + Mathf.Min(0f, 60f - p.y) * 0.4f));
    }

    static float Pillar(Vector3 p, Pinnacle o, int salt)
    {
        float down = o.top - p.y, x = p.x - o.at.x, z = p.z - o.at.y, d = Mathf.Sqrt(x * x + z * z);
        if (down < -3f || d > 60f) return -Mathf.Max(-down, d - 40f);
        float a = Mathf.Atan2(z, x), round = o.round + 0.1f * Mathf.Min(down, 12f) + 0.006f * Mathf.Max(0f, down - 12f) - 1.3f * Smooth((down - 3f) / 5f) * Smooth((14f - down) / 6f);
        round += 0.8f * Noise(a * 2f + 9f, p.y / 8f, 0f, salt) + 0.75f * Block(a * o.round, p.y, 3.4f, 4.6f, 0.1f, salt + 1) + 0.3f * Block(a * o.round, p.y, 1.7f, 1.2f, 0.14f, salt + 3);
        return Mathf.Min(down + 0.06f * Noise(p.x / 1.7f, p.z / 1.7f, 0f, salt + 2), round - d);
    }

    public static float OnStair(Vector3 p, out float floor, out float half)
    {
        float best = float.MaxValue;
        floor = half = 0f;
        for (int i = 1; i < Stair.Length; i++)
        {
            Vector3 a = Stair[i - 1], b = Stair[i];
            float dx = b.x - a.x, dz = b.z - a.z, t = Mathf.Clamp01(((p.x - a.x) * dx + (p.z - a.z) * dz) / (dx * dx + dz * dz)), ex = a.x + dx * t - p.x, ez = a.z + dz * t - p.z, d = Mathf.Sqrt(ex * ex + ez * ez);
            if (d >= best) continue;
            best = d;
            floor = Mathf.Lerp(a.y, b.y, t);
            half = Mathf.Lerp(StairHalf[i - 1], StairHalf[i], t);
        }
        return best;
    }

    static float Hewn(Vector3 p, float rock)
    {
        if (p.x < 34f || p.x > 60f || p.z < 100f || p.z > 115f || p.y < 12f || p.y > 26f) return rock;
        float d = OnStair(p, out float floor, out float half), up = p.y - floor, rough = 0.09f * Noise(p.x / 0.6f, p.y / 0.5f, p.z / 0.6f, 94);
        half += 0.12f - 0.25f * Smooth((up - 1.5f) / 0.8f);
        return Mathf.Min(rock, -Mathf.Min(half + rough - d, Mathf.Min(up + 0.35f, TunnelHigh + rough - up)));
    }

    public static float Rock(Vector3 p)
    {
        float rock = Mass(p);
        if (p.y > -20f && p.y < 60f && p.z > 80f && p.x > 28f && p.x < 180f)
        {
            rock = LipShelf(p, Shelved(p, rock));
            rock = Hewn(p, Hollowed(p, rock));
        }
        if (p.y > 2f && p.y < 31f && p.x > 42f && p.x < 184f && p.z > 86f && p.z < 114f) rock = Mathf.Min(rock, -Mathf.Max(PeakWays.Clear(p), PeakHanging.Housed(p)));
        if (p.y > 23f && p.y < 108f && p.x > 122f && p.x < 154f && p.z > 88f && p.z < 127f) rock = Mathf.Min(rock, -PeakWays.Clear(p));
        if (Mathf.Abs(p.x - CleftAt) < 12f && p.z < CleftBack + 8f) rock = Cleft(p, rock);
        return Mathf.Max(Mathf.Max(rock, CrownSolid.Rock(p - PeakWays.CrownAt)), Mathf.Max(Pillar(p, Near, 101), Pillar(p, Far, 111)));
    }

    public static float FaceAt(float x, float y, float from = 78f)
    {
        float z = from;
        for (int k = 0; k < 200 && z < 140f; k++)
        {
            float rock = Rock(new Vector3(x, y, z));
            if (rock > 0f) return z;
            z += Mathf.Clamp(-rock * 0.5f, 0.06f, 1.5f);
        }
        return z;
    }

    public static bool Meets(Vector3 from, Vector3 way, float far, out Vector3 at)
    {
        at = from;
        for (float d = 0f; d < far; d += 0.1f)
        {
            at = from + way * d;
            if (Rock(at) > 0f) return true;
        }
        return false;
    }

    public static Vector3 Out(Vector3 p, float e)
    {
        float x = Rock(p + Vector3.right * e) - Rock(p - Vector3.right * e), y = Rock(p + Vector3.up * e) - Rock(p - Vector3.up * e), z = Rock(p + Vector3.forward * e) - Rock(p - Vector3.forward * e);
        var way = new Vector3(-x, -y, -z);
        return way.sqrMagnitude > 1e-12f ? way.normalized : Vector3.up;
    }

    static readonly float[] Fars = { 0.8f, 2.4f, 6f, 14f };
    static readonly Vector3[] Rays = Around();

    static Vector3[] Around()
    {
        var all = new List<Vector3> { Vector3.up, Vector3.down };
        for (int ring = 0; ring < 3; ring++)
            for (int k = 0; k < 6; k++)
            {
                float a = Mathf.PI * (k + 0.5f * ring) / 3f, up = ring - 1f;
                all.Add(new Vector3(Mathf.Cos(a), 0.6f * up, Mathf.Sin(a)).normalized);
            }
        return all.ToArray();
    }

    public static float Open(Vector3 p, Vector3 way)
    {
        float sum = 0f, whole = 0f;
        foreach (var ray in Rays)
        {
            float faces = Vector3.Dot(ray, way) * (ray.y < 0f ? 0.6f : 1f);
            if (faces < 0.05f) continue;
            whole += faces;
            float clear = 1f;
            foreach (float far in Fars)
            {
                if (Rock(p + way * 0.2f + ray * far) <= 0f) continue;
                clear = far < 2f ? 0f : far < 5f ? 0.15f : 0.4f;
                break;
            }
            sum += faces * clear;
        }
        return whole > 0f ? sum / whole : 1f;
    }

    public const byte Wall = 0, Soil = 64, Gravel = 128, Cave = 255;

    public static Color32 Look(Vector3 p, Vector3 way)
    {
        float runs = Mathf.Clamp01(Noise(p.x / 3.2f, p.y / 34f, p.z / 3.2f, 121) * 1.9f - 0.6f), cleft = Smooth(1f - Mathf.Abs(p.x - CleftAt) / 5f) * Smooth((p.z - 97f) / 4f), cloud = Smooth((-430f - p.y) / 180f);
        float wet = Mathf.Max(Mathf.Max(0.55f * runs, 0.5f * cleft), 0.8f * cloud), tone = 0.5f + 0.5f * Noise(p.x / 7f, p.y / 2.2f, p.z / 7f, 122), open = Open(p, way);
        float d = OnStair(p, out float floor, out float half);
        bool hewn = d < half + 0.6f && Mathf.Abs(p.y - floor - 1f) < 2.2f && p.x > 41f && p.x < 57f;
        if (hewn) return new Color32(30, (byte)(int)(255f * tone), Wall, (byte)(int)(255f * open * 0.8f));
        bool top = way.y > 0.72f;
        float soil = 0f;
        if (top && p.y > HomesHigh - 1f && p.y < HomesHigh + 1f && p.x > 107f && p.x < 114.5f) soil = 0.95f;
        else if (top && CrownSolid.On(p - PeakWays.CrownAt)) soil = PeakDrawn.Green(new Vector2(p.x - PeakWays.CrownAt.x, p.z - PeakWays.CrownAt.z));
        else if (top && p.y > 40f) soil = 0.55f + 0.4f * Noise(p.x / 3f, p.z / 3f, 0f, 123);
        else if (top && p.y < -20f && p.y > -300f) soil = 0.5f + 0.4f * Noise(p.x / 6f, p.z / 6f, 0f, 124);
        if (soil > 0.3f) return new Color32((byte)(int)(255f * wet), (byte)(int)(255f * soil), Soil, (byte)(int)(255f * open));
        if (way.y > 0.8f) wet = Mathf.Max(wet * 0.4f, 0.1f);
        return new Color32((byte)(int)(255f * wet), (byte)(int)(255f * tone), Wall, (byte)(int)(255f * open));
    }
}
