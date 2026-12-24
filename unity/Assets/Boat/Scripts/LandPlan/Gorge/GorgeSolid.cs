// The worn gorge as a solid (#203): how far inside rock or out in the air any place lies, from GorgeLine's plan: walls that lean and overhang by turns, sheeted and jointed like granite above and polished by the water below, cut under on the outside of the bends, a bowl under the falls with a cave behind them, pools, gravel, and the walker's way cut into the wall. Every machine works it out alike (GorgeNoise).
using System.Collections.Generic;
using UnityEngine;

public sealed class GorgeSolid
{
    public const float Reach = 36f, Upstream = 16f, Cell = 1f, Beside = 2.5f;

    public readonly GorgeLine line;
    readonly float west, south;
    readonly int wide, deep;
    readonly float[] along, across, ground, trench;
    readonly int seed;

    public Vector2 Lo => new(west, south);
    public Vector2 Hi => new(west + (wide - 1) * Cell, south + (deep - 1) * Cell);

    public GorgeSolid(GorgeLine line, System.Func<Vector2, float> drawn, float step)
    {
        this.line = line;
        seed = line.given.seed;
        Vector2 lo = Vector2.one * float.MaxValue, hi = Vector2.one * float.MinValue;
        foreach (var s in line.steps)
        {
            lo = Vector2.Min(lo, s.at);
            hi = Vector2.Max(hi, s.at);
        }
        west = Mathf.Floor(lo.x - Reach);
        south = Mathf.Floor(lo.y - Reach);
        wide = Mathf.CeilToInt((hi.x + Reach - west) / Cell) + 1;
        deep = Mathf.CeilToInt((hi.y + Reach - south) / Cell) + 1;
        along = new float[wide * deep];
        across = new float[wide * deep];
        ground = new float[wide * deep];
        trench = new float[wide * deep];
        LowWork.For(0, deep, j =>
        {
            for (int i = 0; i < wide; i++) Lay(j * wide + i, new Vector2(west + i * Cell, south + j * Cell), drawn, step);
        });
    }

    void Lay(int k, Vector2 p, System.Func<Vector2, float> drawn, float step)
    {
        Nearest(p, out along[k], out across[k]);
        var g = line.given;
        float least = float.MaxValue, high = 0f;
        for (int r = g.lip + 1; r + 1 < g.at.Count; r++)
        {
            var a = g.at[r];
            var ab = g.at[r + 1] - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f)), d = (a + ab * t - p).sqrMagnitude;
            if (d >= least) continue;
            least = d;
            high = Mathf.Lerp(g.bed[r], g.bed[r + 1], t);
        }
        float uncut = g.uncut(p), cut = 5f + Mathf.Max(0f, uncut - high) / 5f, away = Mathf.Sqrt(least) - cut;
        trench[k] = away;
        float s = along[k], n = Mathf.Abs(across[k]);
        if (s < 2f) uncut = Mathf.Min(uncut, line.lipHigh - 0.45f + Mathf.Max(0f, n - 1.7f) * (0.75f + 0.05f * Mathf.Min(n, 8f)));
        ground[k] = Mathf.Lerp(uncut, drawn(p), Mathf.Clamp01((away - step * 0.75f) / 2f) * Mathf.Clamp01(s < 2f && n < 10f ? (-s - 5f) / 4f : 1f));
    }

    void Nearest(Vector2 p, out float s, out float n)
    {
        float least = float.MaxValue;
        s = n = 0f;
        var steps = line.steps;
        for (int k = 0; k + 1 < steps.Length; k++)
        {
            var a = steps[k].at;
            var ab = steps[k + 1].at - a;
            float t = Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f);
            t = Mathf.Clamp(t, k == 0 ? -60f : 0f, k + 2 == steps.Length ? 60f : 1f);
            var off = p - a - ab * t;
            float d = off.sqrMagnitude;
            if (d >= least) continue;
            least = d;
            s = k + t;
            var side = line.Across(k);
            n = Mathf.Sqrt(d) * (Vector2.Dot(off, side) >= 0f ? 1f : -1f);
        }
    }

    bool Read(float x, float z, out int k, out float u, out float v)
    {
        float a = (x - west) / Cell, b = (z - south) / Cell;
        int i = Mathf.Clamp(Mathf.FloorToInt(a), 0, wide - 2), j = Mathf.Clamp(Mathf.FloorToInt(b), 0, deep - 2);
        k = j * wide + i;
        u = Mathf.Clamp01(a - i);
        v = Mathf.Clamp01(b - j);
        return a >= 0f && b >= 0f && a <= wide - 1 && b <= deep - 1;
    }

    float Of(float[] map, int k, float u, float v) => Mathf.Lerp(Mathf.Lerp(map[k], map[k + 1], u), Mathf.Lerp(map[k + wide], map[k + wide + 1], u), v);

    public bool Where(float x, float z, out float s, out float n)
    {
        bool on = Read(x, z, out int k, out float u, out float v);
        s = Of(along, k, u, v);
        n = Of(across, k, u, v);
        return on;
    }

    public float Ground(float x, float z)
    {
        Read(x, z, out int k, out float u, out float v);
        return Of(ground, k, u, v);
    }

    public float FromOldBed(float x, float z)
    {
        Read(x, z, out int k, out float u, out float v);
        return Of(along, k, u, v) < -1f ? 99f : Of(trench, k, u, v);
    }

    public float[] Filled(float[] heights, int n, float step, float half)
    {
        var filled = (float[])heights.Clone();
        for (int k = 0; k < filled.Length; k++)
        {
            float x = k % n * step - half, z = k / n * step - half;
            if (Within(x, z)) filled[k] = Mathf.Max(filled[k], Ground(x, z));
        }
        return filled;
    }

    public bool Within(float x, float z)
    {
        if (!Read(x, z, out int k, out float u, out float v)) return false;
        float s = Of(along, k, u, v), n = Of(across, k, u, v);
        if (s < -Upstream + 4f || s > line.Length - 2f) return false;
        return Of(trench, k, u, v) < Beside && s > -1f || Mathf.Abs(n) < Rim(s, n) + Beside && s > -1f || s <= -1f && Mathf.Abs(n) < 12f;
    }

    public float Rim(float s, float n)
    {
        var at = Step(s);
        float high = Mathf.Max(0f, at.high - at.water);
        return Wide(s, n >= 0f, high, high);
    }

    GorgeStep Step(float s) => line.steps[Mathf.Clamp(Mathf.RoundToInt(s), 0, line.Length - 1)];

    void Blend(float s, out float water, out float high, out float wideA, out float wideB, out float half, out float channel)
    {
        float k = Mathf.Clamp(s, 0f, line.Length - 1.001f);
        int i = (int)k;
        float t = k - i;
        ref readonly var a = ref line.steps[i];
        ref readonly var b = ref line.steps[i + 1];
        water = Mathf.Lerp(a.water, b.water, t);
        high = Mathf.Lerp(a.high, b.high, t);
        wideA = Mathf.Lerp(a.wideA, b.wideA, t);
        wideB = Mathf.Lerp(a.wideB, b.wideB, t);
        half = Mathf.Lerp(a.half, b.half, t);
        channel = Mathf.Lerp(a.channel, b.channel, t);
    }

    static float Eased(float t)
    {
        t = Mathf.Clamp01(t);
        return t * t * (3f - 2f * t);
    }

    float Wide(float s, bool sideA, float h, float high)
    {
        Blend(Mathf.Max(s, GorgeLine.PoolAt), out _, out _, out float wideA, out float wideB, out _, out _);
        float low = sideA ? wideA : wideB, from = s - GorgeLine.PoolAt;
        float round = GorgeLine.PoolRound * GorgeLine.PoolRound - from * from;
        if (from <= 0f) low = GorgeLine.PoolRound;
        else if (round > 0f) low = Mathf.Max(low, Mathf.Sqrt(round));
        float bend = GorgeLine.Hump(s, line.BendFrom, line.BendTo), back = GorgeLine.Hump(s, line.BendTo - 12f, line.SwayTo);
        float inside = sideA ? bend : back, outside = sideA ? back : bend;
        int salt = seed + (sideA ? 21 : 22);
        float shallow = Mathf.Clamp01(1f - high / 14f);
        float lean = 0.15f + 0.05f * GorgeNoise.Along(s / 23f, salt) + 0.3f * inside - 0.07f * outside + 0.75f * shallow;
        float rim = low + lean * high;
        if (s < line.bridgeAt + 9f) rim = Mathf.Min(Mathf.Max(rim, low), 4.2f + high * 0.2f);
        float t = Mathf.Clamp01(h / Mathf.Max(high, 1f)), k = 1f + 0.75f * GorgeNoise.Along(s / 19f + 40f, salt);
        t = t / (t + Mathf.Max(0.3f, k) * (1f - t) + 1e-4f);
        return Mathf.Lerp(low, rim, t);
    }

    float Face(float s, float n, float a, float y, float h, float high, bool plain)
    {
        bool sideA = n >= 0f;
        float w = Wide(s, sideA, h, high);
        if (plain || Mathf.Abs(a - w) > Wildest) return w;
        float c = Around(s, n), up = Eased((h - 2f) / 6f);
        int salt = seed + (sideA ? 31 : 37);
        float tall = 6.5f, phase = GorgeNoise.Along(c / 31f, salt + 1) * 0.8f + (y + 0.12f * c) / tall, stage = Mathf.Floor(phase);
        float ledge = Wide(s, sideA, h + (stage + 1f - phase) * tall, high) - w;
        w += Mathf.Min(ledge, 1.6f) * 0.75f * up * (0.6f + 0.4f * GorgeNoise.Along(c / 11f, salt + 2));
        float bend = GorgeLine.Hump(s, line.BendFrom, line.BendTo), back = GorgeLine.Hump(s, line.BendTo - 12f, line.SwayTo);
        float under = (sideA ? back * 1.8f : bend * 2.8f + 0.9f * GorgeLine.Hump(s, 34f, 72f)) * Mathf.Clamp01(high / 10f);
        float hollow = h < 0.8f ? 1f : Mathf.Clamp01(1f - (h - 0.8f) / 3.6f);
        w += under * hollow * hollow * (3f - 2f * hollow);
        float rough = Mathf.Clamp01(high / 8f);
        float turnedC = c + 1.9f * GorgeNoise.At(c / 7.5f, y / 5f, 3f, salt + 8), turnedY = y + 0.16f * c + 1.7f * GorgeNoise.At(c / 8.5f, y / 9f, 7f, salt + 9);
        float broken = Mathf.Clamp01(0.45f + 1.1f * GorgeNoise.At(c / 15f, y / 12f, 11f, salt + 10)), massive = 1f - broken;
        w += rough * (1.25f * GorgeNoise.At(c / 11f, y / 9f, 0f, salt + 3) + (0.25f + 0.35f * massive) * GorgeNoise.At(c / 3.8f, y / 4.6f, 0f, salt + 4) + 0.13f * GorgeNoise.At(c / 1.1f, y / 1.3f, 0f, salt + 11));
        w += rough * 0.95f * up * (0.3f + 0.7f * broken) * GorgeNoise.Block(turnedC + 0.2f * y, turnedY, 5.6f, 4.3f, 0.45f, salt + 5);
        w += rough * 0.4f * up * broken * GorgeNoise.Block(turnedC - 0.25f * y, turnedY * 1.07f, 2.1f, 2.6f, 0.25f, salt + 6);
        w += rough * 0.38f * (1f - up) * GorgeNoise.At(c / 1.5f, y / 3.1f, 0f, salt + 7);
        return w;
    }

    static float Around(float s, float n) => s >= GorgeLine.PoolAt || Mathf.Abs(n) > (GorgeLine.PoolAt - s) * 1.1f ? s : (n >= 0f ? GorgeLine.PoolAt - GorgeLine.PoolRound : -60f) + n;

    public float Floor(float s, float n)
    {
        Blend(s, out float water, out _, out _, out _, out float half, out float channel);
        float lower = GorgeLine.Hump(s, line.LowerFrom - 6f, line.LowerTo + 6f), dn = Mathf.Abs(n - channel);
        float stones = 0.16f * GorgeNoise.At(s / 1.3f, n / 1.3f, 3f, seed + 61) + 0.1f * GorgeNoise.At(s / 0.45f, n / 0.45f, 5f, seed + 62);
        float depth = 0.42f + (GorgeLine.LowerDeep - 0.42f) * Mathf.Clamp01(lower * 2f);
        float bank = Mathf.Min((dn - half) * Mathf.Lerp(0.34f, 0.9f, Mathf.Clamp01(lower * 3f)), Mathf.Lerp(1.05f, 0.7f, Mathf.Clamp01(lower * 3f)));
        float floor = dn < half ? water - depth * (1f - dn * dn / (half * half)) : water + bank;
        floor += stones * Mathf.Lerp(1f, 0.3f, Mathf.Clamp01(lower * 3f));
        float ds = s - GorgeLine.PoolAt, d = Mathf.Sqrt(ds * ds + n * n), pool = 8.7f + 0.7f * GorgeNoise.At(ds / 5f, n / 5f, 1f, seed + 63);
        if (d < GorgeLine.PoolRound + 5f)
        {
            float level = line.steps[8].water, share = d / pool;
            float bowl = share < 1f ? level - GorgeLine.PoolDeep * (1f - share * share * share) : level + Mathf.Min((d - pool) * 0.32f, 0.85f);
            bool mouth = s > GorgeLine.PoolAt && Mathf.Abs(n - channel) < half + 1.5f;
            float over = Eased((d - GorgeLine.PoolRound) / 5f);
            floor = mouth ? Mathf.Lerp(Mathf.Min(bowl, floor), floor, over) : Mathf.Lerp(bowl + stones, Mathf.Max(floor, bowl), over);
        }
        return floor;
    }

    float Cave(float s, float n, float y)
    {
        float level = line.steps[8].water + GorgeLine.CaveFloor + 0.05f * Mathf.Max(0f, 1f - s);
        float bent = n + 0.9f * GorgeNoise.Along(s / 6f, seed + 71), a = (s - 1.5f) / (GorgeLine.CaveDeep + 1.5f), wideHere = GorgeLine.CaveWide * (1f - 0.35f * a * a);
        float b = bent / wideHere, tall = GorgeLine.CaveTall * (1f - 0.3f * a * a) + 0.8f * GorgeNoise.At(s / 3f, n / 3f, 0f, seed + 72), c = (y - level) / tall;
        float inside = Mathf.Sqrt(a * a + b * b + (c > 0f ? c * c : 0f));
        float air = (1f - inside) * 5.5f + 0.35f * GorgeNoise.At(s / 1.9f, y / 1.9f, n / 1.9f, seed + 73);
        return Mathf.Min(air, y - level - 0.12f * GorgeNoise.At(s / 1.4f, n / 1.4f, 2f, seed + 74));
    }

    public const float Wildest = 7f;

    public float Rock(Vector3 p) => Rock(p, out _);

    public float Rock(Vector3 p, out bool wall, bool plain = false)
    {
        wall = false;
        bool on = Where(p.x, p.z, out float s, out float n);
        float top = Ground(p.x, p.z) - p.y;
        if (!on || s < -Upstream) return top;
        Blend(s, out float water, out float high, out _, out _, out _, out _);
        float tall = Mathf.Max(high - water, 0.5f), h = p.y - water;
        float a = Mathf.Abs(n);
        if (a > 40f || h > tall + 14f) return top;
        float near = s < GorgeLine.PoolAt ? Headed(s, a, Wide(s, n >= 0f, h, tall)) : a, face = Face(s, n, near, p.y, h, tall, plain);
        if (s < GorgeLine.PoolAt)
        {
            float back = GorgeLine.PoolAt - s, reach = GorgeLine.PoolAt + 1.6f * Eased(1f - h / 30f) + 0.5f * (face - Wide(s, n >= 0f, h, tall)), across = face, r = back / Mathf.Max(reach, 1f) * across;
            a = Mathf.Sqrt(r * r + a * a);
        }
        float side = a - face;
        if (s > 4f && n > 0f) side = OnTheWay(s, a, p.y, side);
        float rock = Mathf.Max(side, Floor(s, n) - p.y);
        wall = rock < top;
        rock = Mathf.Min(rock, top);
        if (s < 3f + GorgeLine.CaveDeep && s > -GorgeLine.CaveDeep - 3f && h < 12f && h > -1f && Mathf.Abs(n) < 14f && p.y < line.lipHigh - 10f)
        {
            float air = Cave(s, n, p.y);
            if (-air < rock) (rock, wall) = (-air, true);
        }
        return rock;
    }

    static float Headed(float s, float a, float across)
    {
        float r = (GorgeLine.PoolAt - s) / GorgeLine.PoolAt * across;
        return Mathf.Sqrt(r * r + a * a);
    }

    static float Round(float a, float b, float over)
    {
        float t = Mathf.Max(over - Mathf.Abs(a - b), 0f) / over;
        return Mathf.Min(a, b) - t * t * over * 0.25f;
    }

    float OnTheWay(float s, float a, float y, float side)
    {
        for (int turn = 0; turn < 2; turn++)
        {
            if (!line.WayHigh(s, turn, out float way)) continue;
            float d = y - way;
            if (d < -4f || d > GorgeLine.HeadRoom + 2f) continue;
            float inner = Kerb(s, turn), outer = inner + GorgeLine.WayWide + (s < GorgeLine.TurnAt + 4f ? 1.6f : 0f);
            if (d < 0f)
            {
                float under = a - inner - 0.12f * GorgeNoise.Along(s / 1.7f, seed + 81);
                side = Mathf.Max(side, Round(under + d * -0.05f, -d + 0.03f * GorgeNoise.Along(s / 0.8f, seed + 82), 0.55f) - Mathf.Clamp01((-d - 2f) / 2f) * 2f);
            }
            else
            {
                float open = d > GorgeLine.HeadRoom ? outer - (d - GorgeLine.HeadRoom) * 1.3f : outer;
                side = Mathf.Min(side, Mathf.Max(a - open, -d));
            }
        }
        return side;
    }

    public float Kerb(float s, int turn)
    {
        line.WayHigh(s, turn, out float y);
        Blend(s, out float water, out float high, out _, out _, out _, out _);
        float tall = Mathf.Max(high - water, 0.5f), w = Wide(s, true, y - water, tall);
        if (turn == 0) return Mathf.Lerp(w - 0.4f, w - 1.1f, Mathf.Clamp01((line.WayFrom - s) / 10f)) - 0.4f;
        return Mathf.Lerp(w - 0.6f, w + 0.2f, Mathf.Clamp01((s - line.topAt + 12f) / 12f));
    }

    public bool Trodden(Vector3 p, float s, float n) => s > GorgeLine.TurnAt && s < line.topAt + 4f && n > 0f && line.WayHigh(s, 1, out float y) && Mathf.Abs(p.y - y) < 1.2f && n < Kerb(s, 1) + GorgeLine.WayWide + 0.4f;

    bool Soil(Vector3 p, float s, float n, out float soil)
    {
        var at = Step(s);
        soil = 0f;
        if (p.y < line.Water(s) + 0.35f) return false;
        Rock(p - Vector3.up * 0.1f, out bool wall);
        float low = Mathf.Clamp01((7f - (at.high - at.water)) / 3f), bank = Mathf.Abs(n - at.channel) - at.half;
        if (wall && low <= 0f) return false;
        soil = Mathf.Clamp01(wall ? low * (bank - 2.4f) / 1.8f : Mathf.Max((FromOldBed(p.x, p.z) + 1.4f) / 2.6f, low * (bank - 2.4f) / 1.8f));
        return true;
    }

    public Color32 Look(Vector3 p, Vector3 way, float s, float n)
    {
        float water = line.Water(s), h = p.y - water;
        float ds = s - GorgeLine.PoolAt, off = Mathf.Sqrt(ds * ds + n * n);
        float spray = Mathf.Clamp01(1.25f - (off + Mathf.Max(0f, h) * 0.45f) / 32f);
        float splash = Mathf.Clamp01(1.3f - h / 1.1f), runs = Mathf.Clamp01(GorgeNoise.At(p.x / 4.5f, p.y / 38f, p.z / 4.5f, seed + 91) * 1.8f - 0.35f);
        float deep = s > 0f ? Mathf.Clamp01((line.steps[Mathf.Clamp((int)s, 0, line.Length - 1)].high - p.y) / 26f) : 0f;
        float wet = Mathf.Max(Mathf.Max(spray, splash), Mathf.Max(runs * 0.75f, Mathf.Max(0.42f * deep, s > 0f && way.y > 0.6f ? 0.34f : 0f)));
        bool cave = s < 1.5f && h < 10f && h > -1f && p.y < line.lipHigh - 12f && Mathf.Abs(n) < 10f;
        bool floor = !cave && way.y > 0.6f && p.y < Floor(s, n) + 0.35f && Mathf.Abs(n) < 15f;
        if (!cave && way.y > 0.5f && !Trodden(p, s, n) && Soil(p, s, n, out float soil)) return new Color32((byte)(255f * wet), (byte)(255f * soil), GorgeRock.Soil, (byte)(255f * Open(p, way)));
        return new Color32((byte)(255f * wet), (byte)(255f * (0.5f + 0.5f * GorgeNoise.At(p.x / 6f, p.y / 4f, p.z / 6f, seed + 92))), floor ? GorgeRock.Gravel : cave ? GorgeRock.Cave : GorgeRock.Wall, (byte)(255f * Open(p, way)));
    }

    public Vector3 Out(Vector3 p, float e)
    {
        float x = Rock(p + new Vector3(e, 0f, 0f)) - Rock(p - new Vector3(e, 0f, 0f)), y = Rock(p + new Vector3(0f, e, 0f)) - Rock(p - new Vector3(0f, e, 0f)), z = Rock(p + new Vector3(0f, 0f, e)) - Rock(p - new Vector3(0f, 0f, e));
        var way = new Vector3(-x, -y, -z);
        return way.sqrMagnitude > 1e-12f ? way.normalized : Vector3.up;
    }

    public float Open(Vector3 p, Vector3 way)
    {
        float sum = 0f, whole = 0f;
        foreach (var ray in Rays)
        {
            float faces = Vector3.Dot(ray, way);
            if (faces < 0.05f) continue;
            whole += faces;
            float clear = 1f;
            foreach (float far in Fars)
            {
                float rock = Rock(p + way * 0.25f + ray * far, out _, far > 3f);
                if (rock <= 0f) continue;
                clear = far < 3f ? 0f : far < 9f ? 0.12f : 0.3f;
                break;
            }
            sum += faces * clear;
        }
        return whole > 0f ? sum / whole : 1f;
    }

    static readonly float[] Fars = { 1.2f, 4f, 11f, 26f };
    static readonly Vector3[] Rays = Around();

    static Vector3[] Around()
    {
        var all = new List<Vector3> { Vector3.up };
        float[] c = { 1f, 0.7071f, 0f, -0.7071f, -1f, -0.7071f, 0f, 0.7071f };
        for (int k = 0; k < 8; k++)
        {
            all.Add(new Vector3(c[k], 0.45f, c[(k + 6) % 8]).normalized);
            if (k % 2 == 0) all.Add(new Vector3(c[k] * 0.5f, 1f, c[(k + 6) % 8] * 0.5f).normalized);
        }
        return all.ToArray();
    }
}
