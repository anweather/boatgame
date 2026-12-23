// The two walls the experiment is tried on (#1661), each as the game's own ground gives it: 180 m of the Evening Door's inner wall with the foot of its arch, and home's bare south face. The height map is read smoothly (its points are 2 m apart), turned into a distance from the stone, and the arch's hollow taken out; what may not fall (the arch, the ends of the piece) is spared. Four eyes a place, the same for every state.
using System;
using UnityEngine;

public readonly struct Eye
{
    public readonly string name;
    public readonly Vector3 at, look;
    public readonly float lens;

    public Eye(string name, Vector3 at, Vector3 look, float lens)
    {
        this.name = name;
        this.at = at;
        this.look = look;
        this.lens = lens;
    }
}

public sealed class RockPlace
{
    const float Cell = 2f;

    public string name;
    public Vector3 lo, hi;
    public Vector2 from, to, outward;
    public float turn, foot;
    public Eye[] eyes;
    public float noonHigh, noonFrom, lowHigh, lowFrom;
    Vector2 origin;
    float[] heights, scale, off;
    int nx, nz;
    bool arched;

    public float Along(Vector3 p) => Vector2.Dot(new Vector2(p.x, p.z) - from, (to - from).normalized);
    public float Long => (to - from).magnitude;

    void Fill(Func<Vector2, float> height)
    {
        origin = new Vector2(lo.x - 90f, lo.z - 90f);
        nx = Mathf.CeilToInt((hi.x - lo.x + 180f) / Cell) + 1;
        nz = Mathf.CeilToInt((hi.z - lo.z + 180f) / Cell) + 1;
        heights = new float[nx * nz];
        scale = new float[nx * nz];
        for (int j = 0; j < nz; j++)
            for (int i = 0; i < nx; i++) heights[j * nx + i] = height(origin + new Vector2(i, j) * Cell);
        Footed();
        for (int j = 0; j < nz; j++)
            for (int i = 0; i < nx; i++)
            {
                float H(int a, int b) => heights[Mathf.Clamp(j + b, 0, nz - 1) * nx + Mathf.Clamp(i + a, 0, nx - 1)];
                float most = 0f;
                for (int b = -2; b <= 2; b++)
                    for (int a = -2; a <= 2; a++)
                    {
                        float u = (H(a + 1, b) - H(a - 1, b)) / (2f * Cell), v = (H(a, b + 1) - H(a, b - 1)) / (2f * Cell);
                        most = Mathf.Max(most, u * u + v * v);
                    }
                scale[j * nx + i] = 1f / Mathf.Sqrt(1f + most);
            }
    }

    void Footed()
    {
        off = new float[nx * nz];
        for (int k = 0; k < off.Length; k++) off[k] = heights[k] > 5f ? 0f : 999f;
        for (int turn = 0; turn < 2; turn++)
        {
            int s = turn == 0 ? 1 : -1;
            for (int b = 1; b < nz - 1; b++)
                for (int a = 1; a < nx - 1; a++)
                {
                    int i = s > 0 ? a : nx - 1 - a, j = s > 0 ? b : nz - 1 - b, k = j * nx + i;
                    off[k] = Mathf.Min(off[k], Mathf.Min(Mathf.Min(off[k - s] + Cell, off[k - s * nx] + Cell), Mathf.Min(off[k - s - s * nx], off[k + s - s * nx]) + 1.414f * Cell));
                }
        }
    }

    public float FromFoot(Vector3 p)
    {
        float u = Mathf.Clamp((p.x - origin.x) / Cell, 0f, nx - 1.01f), v = Mathf.Clamp((p.z - origin.y) / Cell, 0f, nz - 1.01f);
        int i = (int)u, j = (int)v, o = j * nx + i;
        return Mathf.Lerp(Mathf.Lerp(off[o], off[o + 1], u - i), Mathf.Lerp(off[o + nx], off[o + nx + 1], u - i), v - j);
    }

    static float Bent(float a, float b, float c, float d, float t) => b + 0.5f * t * (c - a + t * (2f * a - 5f * b + 4f * c - d + t * (3f * (b - c) + d - a)));

    public float Height(float x, float z)
    {
        float u = Mathf.Clamp((x - origin.x) / Cell, 1f, nx - 2.01f), v = Mathf.Clamp((z - origin.y) / Cell, 1f, nz - 2.01f);
        int i = (int)u, j = (int)v;
        u -= i;
        v -= j;
        float Row(int k)
        {
            int o = (j + k) * nx + i;
            return Bent(heights[o - 1], heights[o], heights[o + 1], heights[o + 2], u);
        }
        return Bent(Row(-1), Row(0), Row(1), Row(2), v);
    }

    float Scale(float x, float z)
    {
        float u = Mathf.Clamp((x - origin.x) / Cell, 0f, nx - 1.01f), v = Mathf.Clamp((z - origin.y) / Cell, 0f, nz - 1.01f);
        int i = (int)u, j = (int)v, o = j * nx + i;
        return Mathf.Lerp(Mathf.Lerp(scale[o], scale[o + 1], u - i), Mathf.Lerp(scale[o + nx], scale[o + nx + 1], u - i), v - j);
    }

    public float Old(Vector3 p)
    {
        float f = (p.y - Height(p.x, p.z)) * Scale(p.x, p.z);
        if (arched && p.y < 110f && p.x < -215f && p.z < 60f && p.z > -80f && DoorIsland.Opening(new Vector2(p.x, p.z), out float under, out float aside) && Mathf.Abs(aside) < 1.4f) f = Mathf.Max(f, Mathf.Abs(aside) < 1f ? Mathf.Min((under - p.y) * 0.45f, (1f - Mathf.Abs(aside)) * 40f) : (1f - Mathf.Abs(aside)) * 40f);
        return f;
    }

    public float Lip(Vector3 p)
    {
        var into = -outward;
        float most = 0f;
        for (float t = 0f; t < 46f; t += 6f) most = Mathf.Max(most, Height(p.x + into.x * t, p.z + into.y * t));
        return most;
    }

    public bool Spared(Vector3 p)
    {
        float s = Along(p);
        if (s < 3f || s > Long - 3f || p.y < foot) return true;
        if (Height(p.x + outward.x * 22f, p.z + outward.y * 22f) > p.y - 6f) return true;
        if (Height(p.x - outward.x * 27f, p.z - outward.y * 27f) < p.y - 1f) return true;
        return arched && DoorIsland.Opening(new Vector2(p.x, p.z), out _, out float aside) && Mathf.Abs(aside) < 1.16f;
    }

    public float Ends(Vector3 p)
    {
        float s = Along(p) + 9f * Shaping.Noise(p.y / 31f, 2.3f, 92) + 4f * Shaping.Noise(p.y / 9f, 5.1f, 93), end = Mathf.Min(s + 6f, Long + 6f - s);
        if (arched && DoorIsland.Opening(new Vector2(p.x, p.z), out _, out float aside)) end = Mathf.Min(end, (Mathf.Abs(aside) - 1.16f) * 46f);
        return Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(end / 28f));
    }

    public float Shaped(Vector3 p)
    {
        float f = Old(p);
        if (f < -26f || f > 4f) return f;
        float ends = Ends(p), up = Mathf.Clamp01((p.y - 2f) / 26f);
        if (ends <= 0f) return f;
        float s = Along(p) + 0.16f * p.y;
        float cut = 1f - Mathf.Abs(Shaping.Noise(s / 34f, p.y / 190f, 94)) * 2.6f, gully = Mathf.Clamp01(cut);
        float broad = Shaping.Noise(s / 52f + 7f, p.y / 60f, 95);
        return f + ends * (0.35f + 0.65f * up) * (9.5f * gully * gully + 3.2f * Mathf.Clamp01(0.4f + broad));
    }

    public bool Within(Vector3 p, float round)
    {
        float s = Along(p);
        return s > -round && s < Long + round && Height(p.x + outward.x * 34f, p.z + outward.y * 34f) < p.y - 2f + round;
    }

    Vector3 On(float s, float off, float up)
    {
        var at = from + (to - from).normalized * s;
        float reach = 60f;
        while (reach > -120f && Height(at.x + outward.x * reach, at.y + outward.y * reach) < Mathf.Max(3f, foot + 3f)) reach -= 1f;
        at += outward * (reach + off);
        return new Vector3(at.x, Mathf.Max(0f, Height(at.x, at.y)) + up, at.y);
    }

    void Look(float tall)
    {
        float half = Long * 0.5f;
        var middle = On(half, 0f, 0f);
        var face = new Vector3(middle.x, 0f, middle.z);
        eyes = new[]
        {
            new Eye("boat 300 m off", On(half, 300f, 0f) is var b ? new Vector3(b.x, 3.2f, b.z) : default, face + Vector3.up * tall * 0.44f, 62f),
            new Eye("at anchor 80 m off", On(half - 14f, 80f, 0f) is var c ? new Vector3(c.x, 3.2f, c.z) : default, On(half + 16f, 0f, 0f) + Vector3.up * tall * 0.36f, 84f),
            new Eye("at its foot", On(half - 22f, 34f, 1.65f), On(half + 26f, -2f, 0f) + Vector3.up * 13f, 72f),
            new Eye("straight up", On(half + 6f, 9f, 1.65f), On(half + 8f, -9f, 0f) + Vector3.up * 60f, 78f),
        };
    }

    public static RockPlace Of(string which) => which == "home" ? Home() : Door();

    static RockPlace Door()
    {
        var land = (DoorIsland)SongIsland.Of("door").Made();
        var p = new RockPlace { name = "door", arched = true, from = new Vector2(-262f, 26f), to = new Vector2(-158f, 172f), foot = 1f, lo = new Vector3(-392f, -16f, -24f), hi = new Vector3(-82f, 262f, 236f), noonHigh = 68f, noonFrom = 165f, lowHigh = 17f, lowFrom = 86f };
        var way = (p.to - p.from).normalized;
        p.outward = new Vector2(way.y, -way.x);
        p.turn = Mathf.Atan2(p.outward.y, p.outward.x) * Mathf.Rad2Deg;
        p.Fill(q => DoorIsland.Opening(q, out _, out float aside) && Mathf.Abs(aside) < DoorIsland.StoneTo && q.x > -520f ? land.Whole(q) : land.Surface(q));
        p.Look(200f);
        return p;
    }

    static RockPlace Home()
    {
        var land = HomeIslandGround.Made;
        var p = new RockPlace { name = "home", from = new Vector2(252f, 176f), to = new Vector2(78f, 186f), foot = 2f, lo = new Vector3(60f, -12f, 112f), hi = new Vector3(272f, 190f, 262f), noonHigh = 68f, noonFrom = 200f, lowHigh = 17f, lowFrom = 248f };
        p.outward = new Vector2(0f, -1f);
        p.turn = -90f;
        p.Fill(q => land.Height(q.x, q.y));
        p.Look(150f);
        return p;
    }
}
