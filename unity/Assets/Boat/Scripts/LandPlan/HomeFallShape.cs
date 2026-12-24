using System;
using System.Collections.Generic;
using UnityEngine;

// Home's waterfall made again (#1709, -home-fall), from the island's plan and its ground as drawn, in the island's own frame and the same for the same plan (D2): the way the water takes from the lip over two ledges into the pool, a thin strand parting from it at each; the sheets it falls in, every corner knowing the moment its water left the lip, how far it has fallen free since the last ledge and how white it broke there; the wall of rock it falls down, bedded and split, the ledges standing out under the water, near and for far off; the boulders that hold its pool on the slope and the water spilling over them; the pool and the streams down to the sea, deeper in their middles; the ferns on its shelves (with -cut-leaves); and the puffs of spray at the foot and on the ledges. Drawn by the gorge's own water (Boat/Gorge Falls, Boat/Gorge Water), Boat/Falls Mist and Boat/Fall Rock.
public sealed class HomeFallShape
{
    public sealed class Piece
    {
        public readonly List<Vector3> at = new(), normal = new();
        public readonly List<Vector2> uv = new();
        public readonly List<Vector4> more = new();
        public readonly List<Color> tint = new();
        public readonly List<int> tris = new();
    }

    public struct Stop
    {
        public float along, high, aside, half;
    }

    struct Strand
    {
        public int from, to;
        public float aside, half, salt, ahead, strong;
    }

    public const float Gravity = 9.81f, Fastest = 15f, LeavesAt = 2.4f, Water = FallsShape.GrownWater, PoolRound = 3.9f, PoolAlong = 13.8f, PoolUnder = 3.5f, Rim = 1.5f, StreamHalf = 2.3f, Deepest = 0.55f;
    public const int Rows = 16, Across = 8, StreamAcross = 6, PoolCells = 18, DamCells = 34, Ferns = 105, Flung = 46, Veil = 26, Broken = 14;
    public const float WallHalf = 20f, WallNear = 0.8f, WallFar = 3.2f, WallOver = 2.5f, WallUnder = 2.5f;

    public readonly CutPieces green = new();
    public readonly Piece sheet = new(), stream = new(), mist = new(), wall = new(), wallFar = new();
    public readonly Stop[] stops;
    public readonly Vector3 lip, foot;
    public readonly float seconds;

    readonly Vector2 lipAt, down, across, centre;
    readonly Func<Vector2, float> ground;
    readonly int seed;

    public HomeFallShape(IslandPlan plan, Func<Vector2, float> ground)
    {
        var g = plan.Grown;
        this.ground = ground;
        seed = plan.seed;
        centre = plan.centre;
        int k = Mathf.Clamp(g.fallsLip, 0, g.falls.at.Count - 2);
        lipAt = g.falls.at[k];
        down = (g.falls.at[k + 1] - lipAt).normalized;
        across = new Vector2(-down.y, down.x);
        float top = g.falls.bed[k] + Water, level = g.falls.bed[k + 1] + Water - PoolUnder, drop = top - level;
        stops = new[]
        {
            new Stop { along = 0.2f, high = top, aside = 0f, half = 1.25f },
            new Stop { along = 3.5f, high = top - drop * 0.36f, aside = 0.9f, half = 1.9f },
            new Stop { along = 7f, high = top - drop * 0.67f, aside = -0.5f, half = 2.6f },
            new Stop { along = 12.2f, high = level, aside = -0.7f, half = 3.4f },
        };
        lip = Place(stops[0].along, 0f, top);
        foot = Place(stops[3].along, stops[3].aside, level);
        seconds = Sheets();
        Wall(wall, WallNear);
        Wall(wallFar, WallFar);
        Dam();
        Pool(level);
        foreach (var s in g.streams) Stream(s, s == g.falls ? k : -1);
        Mist();
        Green();
    }

    public static float Flow(float humidity, float rain) => Mathf.Clamp01(0.25f + 0.5f * Mathf.InverseLerp(0.35f, 0.75f, humidity) + 0.6f * rain);

    Vector2 Plan(float along, float aside) => lipAt + down * along + across * aside;

    Vector3 Place(float along, float aside, float high)
    {
        var p = Plan(along, aside) - centre;
        return new Vector3(p.x, high, p.y);
    }

    Vector3 Way(float along, float aside, float up) => new(down.x * along + across.x * aside, up, down.y * along + across.y * aside);

    float Hash(int a, int b, int salt) => Seeded.Short(seed * 7 + salt * 131, a * 977 + b);

    float Noise(float x, float y, int salt)
    {
        int i = Mathf.FloorToInt(x), j = Mathf.FloorToInt(y);
        float u = x - i, v = y - j;
        u = u * u * (3f - 2f * u);
        v = v * v * (3f - 2f * v);
        return Mathf.Lerp(Mathf.Lerp(Hash(i, j, salt), Hash(i + 1, j, salt), u), Mathf.Lerp(Hash(i, j + 1, salt), Hash(i + 1, j + 1, salt), u), v);
    }

    public static float Speed(float fallen) => Mathf.Min(Fastest, Mathf.Sqrt(LeavesAt * LeavesAt + 2f * Gravity * fallen));

    float Sheets()
    {
        var strands = new[]
        {
            new Strand { from = 0, to = 3, aside = 0f, half = 1f, salt = 0f, ahead = 0f, strong = 1f },
            new Strand { from = 0, to = 3, aside = 0f, half = 0.72f, salt = 1f, ahead = 0.45f, strong = 0.85f },
            new Strand { from = 1, to = 3, aside = 3.1f, half = 0.36f, salt = 2f, ahead = -0.6f, strong = 0.8f },
            new Strand { from = 2, to = 3, aside = -3.7f, half = 0.34f, salt = 3f, ahead = -0.5f, strong = 0.7f },
        };
        float whole = 0f, tall = stops[0].high - stops[3].high;
        foreach (var strand in strands)
        {
            float time = 0f;
            for (int part = 0; part < strand.to; part++)
            {
                Stop a = stops[part], b = stops[part + 1];
                float fell = a.high - b.high;
                int first = sheet.at.Count;
                for (int r = 0; r <= Rows; r++)
                {
                    float t = (float)r / Rows, low = fell * t;
                    if (r > 0) time += fell / Rows / Speed(fell * (t - 0.5f / Rows));
                    if (part < strand.from) continue;
                    float out_ = Mathf.Sqrt(t), own = part == strand.from ? Mathf.Clamp01(t * 3f + 0.3f) : 1f;
                    float half = Mathf.Lerp(part == 0 ? a.half : a.half * 1.16f, b.half, Mathf.Pow(t, 1.4f)) * strand.half * own;
                    float spread = strand.aside == 0f ? 0f : Mathf.Lerp(0.6f, 1f + 0.12f * (part - strand.from), part == strand.from ? Mathf.Sqrt(t) : 1f);
                    float aside = Mathf.Lerp(a.aside, b.aside, out_) + strand.aside * spread, along = Mathf.Lerp(a.along, b.along, out_) + strand.ahead * Mathf.Clamp01(low / 3f);
                    float broken = part > 0 ? Mathf.Exp(-low / 3.4f) : 0f, strikes = Mathf.Clamp01(1f - (fell - low) / 2.2f);
                    for (int c = 0; c <= Across; c++)
                    {
                        float side = 2f * c / Across - 1f, bow = (1f - side * side) * 0.35f * t;
                        sheet.at.Add(Place(along + bow, aside + side * half, a.high - low));
                        sheet.normal.Add(Way(0f, half, 0f));
                        sheet.uv.Add(new Vector2(side * half + strand.salt * 9f, a.high - low));
                        sheet.more.Add(new Vector4((stops[0].high - a.high + low) / tall, side, time, strand.salt));
                        sheet.tint.Add(new Color(1f - Mathf.Clamp01(broken + 0.7f * strikes), t, part == strand.from && strand.from > 0 ? Mathf.Clamp01(t * 6f) : part < 2 ? Mathf.Clamp01((1f - t) * 14f) : 1f, strand.strong));
                    }
                }
                if (part >= strand.from) Grid(sheet, first, Rows, Across);
            }
            whole = Mathf.Max(whole, time);
        }
        return whole;
    }

    static void Grid(Piece piece, int first, int rows, int across)
    {
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < across; c++)
            {
                int a = first + r * (across + 1) + c, d = a + across + 1;
                piece.tris.AddRange(new[] { a, d, a + 1, a + 1, d, d + 1 });
            }
    }

    float Face(float aside, float high)
    {
        float low = -6f, far = -6f;
        while (far < 34f && ground(Plan(far, aside)) > high) (low, far) = (far, far + 1f);
        if (far >= 34f) return far;
        for (int i = 0; i < 5; i++)
        {
            float mid = (low + far) * 0.5f;
            if (ground(Plan(mid, aside)) > high) low = mid;
            else far = mid;
        }
        return far;
    }

    float WaterAt(float high, out float aside, out float half, out float along)
    {
        for (int k = 0; k + 1 < stops.Length; k++)
            if (high >= stops[k + 1].high || k == stops.Length - 2)
            {
                float t = Mathf.Clamp01((stops[k].high - high) / (stops[k].high - stops[k + 1].high)), out_ = Mathf.Sqrt(t);
                (aside, half, along) = (Mathf.Lerp(stops[k].aside, stops[k + 1].aside, out_), Mathf.Lerp(stops[k].half, stops[k + 1].half, t), Mathf.Lerp(stops[k].along, stops[k + 1].along, out_));
                return t;
            }
        (aside, half, along) = (0f, 1f, 0f);
        return 0f;
    }

    float Bedded(float aside, float high, out float shelf)
    {
        float bent = high + 0.9f * Noise(aside * 0.16f, high * 0.05f, 3) - 0.05f * aside, bed = bent / 2.7f;
        int own = Mathf.FloorToInt(bed);
        float up = bed - own, block = Mathf.Floor(aside / 2.1f + 0.7f * Hash(own, 5, 9) + 0.5f * Noise(aside * 0.4f, own, 8));
        float stands = 0.15f + 0.95f * Hash(own, 11, 10) + 0.75f * Hash((int)block, own, 11);
        shelf = Mathf.Clamp01((up - 0.8f) * 5f);
        float split = Mathf.Abs(Mathf.Repeat(aside / 2.1f + 0.7f * Hash(own, 5, 9) + 0.5f * Noise(aside * 0.4f, own, 8), 1f) - 0.5f) * 2f;
        return stands * (1f - 0.75f * shelf) * (0.72f + 0.28f * up) - 0.35f * Mathf.Clamp01((split - 0.8f) * 5f) + 0.5f * Noise(aside * 0.9f, high * 0.8f, 12) + 1.1f * Noise(aside * 0.17f + 4f, high * 0.11f, 13);
    }

    void Wall(Piece wall, float cell)
    {
        float top = stops[0].high + WallOver, bottom = stops[3].high - WallUnder;
        int rows = Mathf.CeilToInt((top - bottom) / cell), columns = Mathf.CeilToInt(2f * WallHalf / cell);
        var outs = new float[(rows + 1) * (columns + 1)];
        var edges = new float[outs.Length];
        var highs = new float[rows + 1];
        for (int r = 0; r <= rows; r++)
        {
            highs[r] = Mathf.Lerp(top, bottom, (float)r / rows);
            for (int c = 0; c <= columns; c++)
            {
                float aside = Mathf.Lerp(-WallHalf, WallHalf, (float)c / columns), high = highs[r];
                float face = Face(aside, high), steep = Mathf.Clamp01((5.2f - (Face(aside, high - 1.5f) - Face(aside, high + 1.5f))) / 1.8f);
                float shown = steep * Mathf.Clamp01((WallHalf - 1f - 6f * Noise(aside > 0f ? 3f : 11f, high * 0.13f, 21) - 2f * Noise(aside * 0.5f, high * 0.45f, 22) - Mathf.Abs(aside)) / 5f) * Mathf.Clamp01((stops[0].high + 0.7f - 2.6f * Noise(aside * 0.28f, 1f, 23) * Mathf.Clamp01(Mathf.Abs(aside) / 3f) - high) / 1.4f);
                WaterAt(high, out float middle, out float half, out float along);
                shown = Mathf.Max(shown, Mathf.Clamp01((8.5f - 2f * Noise(aside, high * 0.4f, 28) - Mathf.Abs(aside - middle)) / 1.5f) * Mathf.Clamp01(stops[0].high + 0.4f - high));
                shown *= Mathf.Clamp01((13f + 3f * Noise(aside * 0.5f, 5f, 29) - face) / 4f);
                float stands = Mathf.Min(face, 16f) + Mathf.Lerp(-0.9f, 0.25f + Bedded(aside, high, out _), shown);
                float off = Mathf.Abs(aside - middle);
                float shelf = 0f;
                for (int k = 1; k < 3; k++)
                {
                    float under = stops[k].high - high + 0.25f, wide = Mathf.Clamp01((stops[k].half + 2.4f + 1.2f * Noise(aside * 0.7f, k, 14) - Mathf.Abs(aside - stops[k].aside)) / 1.6f);
                    if (under > 0f && under < 6f) shelf = Mathf.Max(shelf, wide * (stops[k].along - 0.15f - 0.22f * under * (0.6f + 0.8f * Noise(aside, under, 15))));
                }
                stands = Mathf.Max(stands, shelf);
                if (off < half + 1.4f && high < stops[0].high - 0.5f && high > stops[3].high + 0.3f && shelf <= 0f) stands = Mathf.Min(stands, Mathf.Max(along - 0.45f, face + 0.15f));
                float open = PoolRound * PoolRound - (aside - stops[3].aside) * (aside - stops[3].aside);
                if (high < stops[3].high + 2.5f && open > 0f) stands = Mathf.Min(stands, Mathf.Max(face + 0.12f, PoolAlong - Mathf.Sqrt(open) - 0.4f * (high - stops[3].high)));
                edges[r * (columns + 1) + c] = 1f - shown;
                outs[r * (columns + 1) + c] = stands;
            }
        }
        for (int r = 0; r <= rows; r++)
            for (int c = 0; c <= columns; c++)
            {
                float aside = Mathf.Lerp(-WallHalf, WallHalf, (float)c / columns), high = highs[r];
                float Out(int j, int i) => outs[Mathf.Clamp(j, 0, rows) * (columns + 1) + Mathf.Clamp(i, 0, columns)];
                float slopeAcross = (Out(r, c + 1) - Out(r, c - 1)) / (2f * 2f * WallHalf / columns), slopeUp = (Out(r - 1, c) - Out(r + 1, c)) / (2f * (top - bottom) / rows);
                var n = Way(1f, -slopeAcross, -slopeUp).normalized;
                WaterAt(high, out float middle, out float half, out _);
                float off = Mathf.Max(0f, Mathf.Abs(aside - middle) - half), wet = Mathf.Exp(-off / Mathf.Lerp(3.4f, 7.5f, Mathf.InverseLerp(stops[0].high, stops[3].high, high)));
                wall.at.Add(Place(outs[r * (columns + 1) + c], aside, high));
                wall.normal.Add(n);
                wall.uv.Add(new Vector2(aside, high - 0.45f * outs[r * (columns + 1) + c]));
                wall.more.Add(new Vector4(wet, Mathf.Clamp01(-slopeUp * 0.5f), edges[r * (columns + 1) + c], 0f));
                wall.tint.Add(Color.white);
            }
        for (int r = 0; r < rows; r++)
            for (int c = 0; c < columns; c++)
            {
                int a = r * (columns + 1) + c, d = a + columns + 1;
                if (Mathf.Min(Mathf.Min(edges[a], edges[a + 1]), Mathf.Min(edges[d], edges[d + 1])) > 0.95f) continue;
                wall.tris.AddRange(new[] { a, d, a + 1, a + 1, d, d + 1 });
            }
    }

    float DamAt(float along, float aside)
    {
        float x = along - PoolAlong, y = aside - stops[3].aside, r = Mathf.Sqrt(x * x + y * y), level = stops[3].high;
        float around = Mathf.Atan2(y, x), front = Mathf.Abs(around);
        float stone = Noise(around * 3.1f + 20f, r * 0.55f, 24), top = level + 0.15f + 0.75f * stone - 0.95f * Mathf.Clamp01(1f - front / 0.42f);
        if (r < PoolRound) return Mathf.Min(top, level - 0.2f - 1.4f * (PoolRound - r)) - 0.2f;
        float past = r - PoolRound - Rim * (0.7f + 0.6f * stone), low = past <= 0f ? top : top - past * (0.85f + 0.5f * Noise(around * 4f, 3f, 25));
        return low + 0.55f * (Noise(along * 0.9f, aside * 0.9f, 26) - 0.5f) + 0.3f * (Noise(along * 2.3f, aside * 2.3f, 27) - 0.5f);
    }

    void Dam()
    {
        float reach = PoolRound + Rim + 4.6f, step = 2f * reach / DamCells;
        var highs = new float[(DamCells + 1) * (DamCells + 1)];
        float High(int j, int i) => highs[Mathf.Clamp(j, 0, DamCells) * (DamCells + 1) + Mathf.Clamp(i, 0, DamCells)];
        for (int j = 0; j <= DamCells; j++)
            for (int i = 0; i <= DamCells; i++)
            {
                float along = PoolAlong - reach + j * step, aside = stops[3].aside - reach + i * step, land = ground(Plan(along, aside)), stands = DamAt(along, aside), away = new Vector2(along - PoolAlong, aside - stops[3].aside).magnitude;
                highs[j * (DamCells + 1) + i] = Mathf.Max(land - 0.6f, stands - 2f * Mathf.Max(0f, away - reach + 1f));
            }
        int first = wall.at.Count;
        for (int j = 0; j <= DamCells; j++)
            for (int i = 0; i <= DamCells; i++)
            {
                float along = PoolAlong - reach + j * step, aside = stops[3].aside - reach + i * step, high = High(j, i);
                var n = Way(-(High(j + 1, i) - High(j - 1, i)) / (2f * step), -(High(j, i + 1) - High(j, i - 1)) / (2f * step), 1f).normalized;
                float off = Mathf.Max(0f, new Vector2(along - PoolAlong, aside - stops[3].aside).magnitude - PoolRound), spill = along > PoolAlong ? Mathf.Exp(-Mathf.Abs(aside - stops[3].aside) / 1.6f) : 0f;
                wall.at.Add(Place(along, aside, high));
                wall.normal.Add(n);
                wall.uv.Add(new Vector2(aside, stops[3].high - 0.8f * along + 0.4f * high));
                wall.more.Add(new Vector4(Mathf.Max(Mathf.Exp(-off / 1.7f), spill), 0.12f, 0f, 0f));
                wall.tint.Add(Color.white);
            }
        for (int r = 0; r < DamCells; r++)
            for (int c = 0; c < DamCells; c++)
            {
                int a = first + r * (DamCells + 1) + c, d = a + DamCells + 1;
                if (highs[a - first] < ground(Plan(PoolAlong - reach + r * step, stops[3].aside - reach + c * step)) - 0.5f && highs[d - first + 1] < ground(Plan(PoolAlong - reach + (r + 1) * step, stops[3].aside - reach + (c + 1) * step)) - 0.5f) continue;
                wall.tris.AddRange(new[] { a, d, a + 1, a + 1, d, d + 1 });
            }
    }

    void Green()
    {
        if (!CutLeaves.On) return;
        int columns = Mathf.CeilToInt(2f * WallHalf / WallNear), rows = Mathf.CeilToInt((stops[0].high + WallOver - stops[3].high + WallUnder) / WallNear), set = 0;
        for (int k = 0; k < 2600 && set < Ferns; k++)
        {
            int c = 2 + (int)(Hash(k, 1, 40) * (columns - 4)), r = 3 + (int)(Hash(k, 2, 40) * (rows - 6)), at = r * (columns + 1) + c;
            var n = wall.normal[at];
            float high = wall.at[at].y;
            WaterAt(high, out float middle, out float half, out _);
            float off = Mathf.Abs(wall.uv[at].x - middle) - half;
            float rim = wall.more[at].z;
            bool edge = rim > 0.25f && rim < 0.85f && set % 3 != 0;
            if (!edge && (rim > 0.35f || off < 1f || off > 11f || n.y + 0.5f * wall.more[at].y < 0.18f + 0.3f * Hash(k, 3, 40))) continue;
            set++;
            var out_ = new Vector3(n.x, 0f, n.z).normalized;
            float size = (0.7f + 1.3f * Hash(k, 4, 40)) * (edge ? 1.5f : 1f);
            int fronds = 6 + (int)(3.9f * Hash(k, 5, 40));
            for (int f = 0; f < fronds; f++)
            {
                float turn = (f + 0.5f) / fronds * 200f - 100f + 24f * (Hash(k, 10 + f, 41) - 0.5f);
                var way = Quaternion.AngleAxis(turn, Vector3.up) * out_ + Vector3.up * (0.25f + 0.9f * Hash(k, 20 + f, 41));
                bool left = Hash(k, 30 + f, 41) < 0.5f;
                green.Strip(LeafSpray.FernFronds, left ? 0.01f : 0.51f, left ? 0.49f : 0.99f, wall.at[at] - out_ * 0.15f, way, size * (0.75f + 0.5f * Hash(k, 40 + f, 41)), size * 0.42f, 0.75f, 3, 0.1f, 0.8f, 0.6f);
            }
        }
    }

    void Pool(float level)
    {
        int first = stream.at.Count;
        float ahead = PoolAlong;
        for (int j = 0; j <= PoolCells; j++)
            for (int i = 0; i <= PoolCells; i++)
            {
                float u = 2f * i / PoolCells - 1f, v = 2f * j / PoolCells - 1f, round = Mathf.Sqrt(u * u + v * v), box = Mathf.Max(Mathf.Abs(u), Mathf.Abs(v)), by = round > 1e-4f ? box / round : 0f;
                float aside = u * by * (PoolRound + 0.9f), along = v * by * (PoolRound + 0.9f), rim = 1f - box;
                float under = level - Mathf.Max(ground(Plan(ahead + along, stops[3].aside + aside)), DamAt(ahead + along, stops[3].aside + aside));
                Wet(Place(ahead + along, stops[3].aside + aside, level), new Vector2(aside, along), new Vector4(0f, Mathf.Clamp(under - 0.03f, -0.2f, 2.2f), Mathf.Clamp01(0.3f + rim * 2f), 0f));
            }
        Grid(stream, first, PoolCells, PoolCells);
    }

    void Wet(Vector3 at, Vector2 uv, Vector4 more)
    {
        stream.at.Add(at);
        stream.normal.Add(Vector3.up);
        stream.uv.Add(uv);
        stream.more.Add(more);
        float open = Mathf.Clamp01((6f - at.y) / 3.5f);
        stream.tint.Add(new Color(open, open, open, 1f));
    }

    void Stream(GrownStream s, int lipOf)
    {
        const int Cut = 2;
        float along = 0f;
        int last = -1;
        var pool = Plan(PoolAlong, stops[3].aside);
        for (int k = 0; k + 1 < s.at.Count; k++)
            for (int i = 0; i < Cut; i++)
            {
                float t = (float)i / Cut;
                var at = Bend(s.at, k, t);
                var way = (Bend(s.at, k, t + 0.1f) - Bend(s.at, k, t - 0.1f)).normalized;
                float length = (s.at[k + 1] - s.at[k]).magnitude, level = Mathf.Lerp(s.bed[k], s.bed[k + 1], t) + Water, steep = Mathf.Max(0f, s.bed[k] - s.bed[k + 1]) / Mathf.Max(length, 0.01f);
                along += length / Cut;
                if (lipOf >= 0 && k < lipOf) steep *= 0.3f;
                bool over = k == lipOf, spills = false;
                bool poolHere = lipOf >= 0 && k > lipOf && Vector2.Dot(at - pool, down) < PoolRound + 0.2f;
                if (over)
                {
                    if (i > 0)
                    {
                        last = -1;
                        continue;
                    }
                    steep = 0.3f;
                }
                if (lipOf >= 0 && k > lipOf && k < lipOf + 6)
                {
                    var off_ = at - pool;
                    float over_ = DamAt(PoolAlong + Vector2.Dot(off_, down), stops[3].aside + Vector2.Dot(off_, across)) + 0.1f;
                    if (over_ > level) (level, steep, spills) = (over_, 0.8f, true);
                }
                if (poolHere || level < 0.02f)
                {
                    last = -1;
                    continue;
                }
                var side = new Vector2(-way.y, way.x);
                int first = stream.at.Count, seedAt = Mathf.RoundToInt(at.x * 3f);
                float drop = Mathf.Clamp01(steep * 1.7f - 0.1f), wide = (spills ? 1.25f : StreamHalf) * (0.82f + 0.36f * Noise(along * 0.13f, 1f, 17)), middle = 0.5f * (Noise(along * 0.21f, 7f, 18) - 0.5f);
                for (int c = 0; c <= StreamAcross; c++)
                {
                    float e = 2f * c / StreamAcross - 1f, aside = e * wide;
                    var xz = at + side * aside;
                    float bank = ground(xz), y = Mathf.Min(Mathf.Max(level, bank + 0.1f), level + 0.45f), off = e - middle * (1f - e * e), deep = Deepest * (1f - off * off) - 0.02f;
                    if (spills) y = Mathf.Max(bank, DamAt(PoolAlong + Vector2.Dot(xz - pool, down), stops[3].aside + Vector2.Dot(xz - pool, across))) + 0.09f;
                    var p = xz - centre;
                    float parted = drop > 0.1f && Mathf.Abs(e) < 0.9f ? Mathf.Clamp01((Hash(seedAt, c, 19) - 0.62f) * 3f) : 0f;
                    Wet(new Vector3(p.x, y, p.y), new Vector2(aside, along), new Vector4(drop, c is 0 or StreamAcross ? -0.03f : deep, Mathf.Clamp01(0.55f - steep * 8f), parted));
                }
                if (last >= 0)
                    for (int c = 0; c < StreamAcross; c++)
                    {
                        int a = last + c, d = first + c;
                        stream.tris.AddRange(new[] { a, d, a + 1, a + 1, d, d + 1 });
                    }
                last = first;
            }
    }

    static Vector2 Bend(List<Vector2> at, int k, float t)
    {
        Vector2 a = at[Mathf.Max(k - 1, 0)], b = at[k], c = at[Mathf.Min(k + 1, at.Count - 1)], d = at[Mathf.Min(k + 2, at.Count - 1)];
        return 0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * (t * t) + (3f * b - a - 3f * c + d) * (t * t * t));
    }

    void Mist()
    {
        for (int k = 0; k < Flung; k++)
        {
            float r = 3.4f * Mathf.Sqrt(Hash(k, 1, 30)), a = Hash(k, 2, 30) * 6.2831853f;
            Puff(foot + Way(Mathf.Sin(a) * r, Mathf.Cos(a) * r, 0.3f), Hash(k, 3, 30), 1.2f + 1.8f * Hash(k, 4, 30), 2.2f + 1.4f * Hash(k, 5, 30), 1.4f + 2.6f * Hash(k, 6, 30), 0.13f + 0.14f * Hash(k, 7, 30));
        }
        for (int k = 0; k < Veil; k++)
        {
            float r = 8f * Mathf.Sqrt(Hash(k, 1, 31)), a = Hash(k, 2, 31) * 6.2831853f;
            Puff(foot + Way(3f + Mathf.Sin(a) * r, Mathf.Cos(a) * r, 0.8f + 2f * Hash(k, 8, 31)), Hash(k, 3, 31), 3.4f + 3.6f * Hash(k, 4, 31), 8f + 6f * Hash(k, 5, 31), 6f + 12f * Hash(k, 6, 31), 0.04f + 0.05f * Hash(k, 7, 31));
        }
        for (int stop = 1; stop < 3; stop++)
            for (int k = 0; k < Broken; k++)
                Puff(Place(stops[stop].along + 0.5f * Hash(k, 1, 31 + stop), stops[stop].aside + (Hash(k, 2, 31 + stop) - 0.5f) * 2.4f * stops[stop].half, stops[stop].high + 0.2f), Hash(k, 3, 31 + stop), 0.8f + 1.1f * Hash(k, 4, 31 + stop), 1.4f + Hash(k, 5, 31 + stop), 1f + 1.5f * Hash(k, 6, 31 + stop), 0.1f + 0.12f * Hash(k, 7, 31 + stop));
    }

    void Puff(Vector3 at, float phase, float size, float life, float rise, float alpha)
    {
        int first = mist.at.Count;
        for (int c = 0; c < 4; c++)
        {
            mist.at.Add(at);
            mist.normal.Add(Vector3.up);
            mist.uv.Add(new Vector2(c is 0 or 3 ? -1f : 1f, c < 2 ? -1f : 1f));
            mist.more.Add(new Vector4(phase, size, life, rise));
            mist.tint.Add(new Color(1f, 1f, 1f, alpha));
        }
        mist.tris.AddRange(new[] { first, first + 1, first + 2, first, first + 2, first + 3 });
    }
}
