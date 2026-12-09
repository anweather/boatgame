using System.Collections.Generic;
using UnityEngine;

// The coastal test ground (C143's biome grounds, the user 2026-12-08: "island/coastal"): a cove 400 m square between two rocky headlands whose sea cliffs stand on a wave-cut platform with tide pools and a sea stack, softening to old grassed cliffs where sand and land lie at their foot; a sand beach curved tight in the west headland's lee and straighter to the east, its foreshore rising to a berm, marram on the foredune behind and dune grass on the older dunes, a damp slack between; a stream from the hills behind running in its valley across the flat land, deflected east behind the dunes by the drift and breaking out over the beach, where its gravel and the east cliff's fall make a stretch of shingle; the hills rained on until gullies cut them; a worn path from the flat by the stream through the dunes to the sand. The sea lies at the water level, 0. Every number is chosen by hand and every unevenness is a fixed hash of the place, never a seed. Metres, x east and z north from its south-west corner.
public enum CoastalSurface { Grass, DuneGrass, Earth, Rock, Scree, Sand, Shingle, Mud, Water }

public enum CoastalPart { Sea, Beach, Dune, Land, Stream, Platform, Face, Top, Stack }

public readonly struct CoastalPoint
{
    public readonly float height, shore, along, edge, exposure, water, fromStream, streamHalf;
    public readonly CoastalPart part;

    public CoastalPoint(float height, float shore, float along, float edge, float exposure, float water, float fromStream, float streamHalf, CoastalPart part)
    {
        this.height = height;
        this.shore = shore;
        this.along = along;
        this.edge = edge;
        this.exposure = exposure;
        this.water = water;
        this.fromStream = fromStream;
        this.streamHalf = streamHalf;
        this.part = part;
    }

    public bool Wet => height < water;
}

public readonly struct CoastalLook
{
    public readonly float grass, dune, earth, rock, scree, sand, shingle, mud, water, wet, weed, lush;

    public CoastalLook(float grass, float dune, float earth, float rock, float scree, float sand, float shingle, float mud, float water, float wet, float weed, float lush)
    {
        this.grass = grass;
        this.dune = dune;
        this.earth = earth;
        this.rock = rock;
        this.scree = scree;
        this.sand = sand;
        this.shingle = shingle;
        this.mud = mud;
        this.water = water;
        this.wet = wet;
        this.weed = weed;
        this.lush = lush;
    }

    public CoastalSurface Most
    {
        get
        {
            var most = CoastalSurface.Grass;
            float w = grass;
            if (dune > w) { most = CoastalSurface.DuneGrass; w = dune; }
            if (earth > w) { most = CoastalSurface.Earth; w = earth; }
            if (rock > w) { most = CoastalSurface.Rock; w = rock; }
            if (scree > w) { most = CoastalSurface.Scree; w = scree; }
            if (sand > w) { most = CoastalSurface.Sand; w = sand; }
            if (shingle > w) { most = CoastalSurface.Shingle; w = shingle; }
            if (mud > w) { most = CoastalSurface.Mud; w = mud; }
            if (water > w) most = CoastalSurface.Water;
            return most;
        }
    }
}

public sealed class CoastalLine
{
    public readonly Vector2[] points;
    public readonly float[] along;
    readonly Vector2[] control;
    readonly int steps;
    readonly int[][] cells;
    const float Cell = 16f, From = -400f;
    const int Cells = 75;

    public CoastalLine(Vector2[] control, int steps, float reach)
    {
        this.control = control;
        this.steps = steps;
        points = Curve(control, steps);
        along = new float[points.Length];
        for (int i = 1; i < points.Length; i++) along[i] = along[i - 1] + Vector2.Distance(points[i - 1], points[i]);
        cells = new int[Cells * Cells][];
        float pad = reach + Cell * 0.75f;
        for (int j = 0; j < Cells; j++)
            for (int i = 0; i < Cells; i++)
            {
                var middle = new Vector2(From + (i + 0.5f) * Cell, From + (j + 0.5f) * Cell);
                var near = new List<int>();
                for (int s = 0; s < points.Length - 1; s++)
                    if (Foot(points[s], points[s + 1], middle, out _) <= pad) near.Add(s);
                cells[j * Cells + i] = near.ToArray();
            }
    }

    public float Length => along[along.Length - 1];

    public float AlongOf(int controlIndex) => along[controlIndex * steps];

    public (float from, float side, float along) Near(float x, float z)
    {
        var p = new Vector2(x, z);
        int ci = Mathf.FloorToInt((x - From) / Cell), cj = Mathf.FloorToInt((z - From) / Cell);
        int[] near = ci >= 0 && cj >= 0 && ci < Cells && cj < Cells ? cells[cj * Cells + ci] : System.Array.Empty<int>();
        if (near.Length == 0) return Rough(p);
        float best = float.MaxValue, side = 1f, at = 0f;
        foreach (int i in near)
        {
            float d = Foot(points[i], points[i + 1], p, out float t);
            if (d >= best) continue;
            best = d;
            side = Side(points[i], points[i + 1], p);
            at = Mathf.Lerp(along[i], along[i + 1], t);
        }
        return (best, side, at);
    }

    (float, float, float) Rough(Vector2 p)
    {
        float best = float.MaxValue, side = 1f, at = 0f;
        for (int i = 0; i < control.Length - 1; i++)
        {
            float d = Foot(control[i], control[i + 1], p, out float t);
            if (d >= best) continue;
            best = d;
            side = Side(control[i], control[i + 1], p);
            at = Mathf.Lerp(AlongOf(i), AlongOf(i + 1), t);
        }
        return (best, side, at);
    }

    static float Side(Vector2 a, Vector2 b, Vector2 p) => (b.x - a.x) * (p.y - a.y) - (b.y - a.y) * (p.x - a.x) >= 0f ? 1f : -1f;

    static float Foot(Vector2 a, Vector2 b, Vector2 p, out float t)
    {
        var ab = b - a;
        t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
        return Vector2.Distance(p, a + ab * t);
    }

    static Vector2[] Curve(Vector2[] c, int steps)
    {
        var line = new List<Vector2>();
        for (int i = 0; i < c.Length - 1; i++)
        {
            var p0 = c[Mathf.Max(0, i - 1)];
            var p1 = c[i];
            var p2 = c[i + 1];
            var p3 = c[Mathf.Min(c.Length - 1, i + 2)];
            for (int s = 0; s < steps; s++)
            {
                float t = s / (float)steps, t2 = t * t, t3 = t2 * t;
                line.Add(0.5f * (2f * p1 + (p2 - p0) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (3f * p1 - p0 - 3f * p2 + p3) * t3));
            }
        }
        line.Add(c[c.Length - 1]);
        return line.ToArray();
    }
}

public static class CoastalGround
{
    public const float Size = 400f, Water = 0f, Backland = 4f;
    public const float Foreshore = 16f, Berm = 1.9f, ShingleCrest = 3f, PlatformTop = 0.45f, PlatformFall = 0.018f;
    public const float Walkable = 0.8f, StripWanted = 24f;
    public static readonly Vector2 Site = new(187f, 236f);
    public const float SiteHalf = 14f;
    public static readonly Vector2 Stack = new(126f, 6f);
    public static readonly Vector2 WindFrom = new Vector2(-0.6f, -0.8f).normalized;

    public static readonly Vector2[] ShoreControl =
    {
        new(-300f, 262f), new(-60f, 258f), new(26f, 234f), new(80f, 168f), new(112f, 136f), new(134f, 115f), new(165f, 102f),
        new(200f, 97f), new(236f, 99f), new(266f, 105f), new(292f, 114f), new(318f, 126f), new(342f, 158f), new(388f, 246f),
        new(460f, 258f), new(700f, 262f),
    };

    public const int CoveFrom = 2, CoveTo = 13, EndFrom = 3, EndTo = 12;

    public static readonly Vector2[] WestAxis = { new(-40f, 320f), new(20f, 240f), new(52f, 166f), new(76f, 96f), new(108f, 38f) };
    public static readonly float[] WestHalf = { 44f, 40f, 34f, 27f, 22f };
    public static readonly float[] WestTop = { 27f, 25f, 22f, 19f, 16f };

    public static readonly Vector2[] EastAxis = { new(440f, 320f), new(386f, 240f), new(350f, 166f), new(325f, 96f), new(292f, 40f) };
    public static readonly float[] EastHalf = { 46f, 42f, 30f, 25f, 22f };
    public static readonly float[] EastTop = { 31f, 29f, 25f, 21f, 18f };

    public static readonly (Vector2 at, float surface, float half, float bank, float valley)[] StreamControl =
    {
        (new Vector2(190f, 440f), 19f, 1.3f, 1.1f, 0.4f),
        (new Vector2(186f, 380f), 14.5f, 1.4f, 1.1f, 0.38f),
        (new Vector2(194f, 318f), 9.6f, 1.6f, 1f, 0.32f),
        (new Vector2(204f, 268f), 5.6f, 1.8f, 0.9f, 0.2f),
        (new Vector2(214f, 236f), 3.55f, 2f, 0.75f, 0.12f),
        (new Vector2(232f, 212f), 3.05f, 2.1f, 0.7f, 0.1f),
        (new Vector2(250f, 194f), 2.7f, 2.2f, 0.7f, 0.12f),
        (new Vector2(263f, 178f), 2.25f, 2.3f, 0.6f, 0.18f),
        (new Vector2(262f, 160f), 1.75f, 2.6f, 0.5f, 0.22f),
        (new Vector2(271f, 143f), 1.15f, 2.9f, 0.45f, 0.25f),
        (new Vector2(280f, 127f), 0.45f, 3.6f, 0.3f, 0.3f),
        (new Vector2(282f, 111f), 0.05f, 4.4f, 0.15f, 0.3f),
        (new Vector2(277f, 88f), -0.6f, 5.5f, 0.1f, 0.3f),
    };

    public static readonly Vector2[] PathControl = { new(199f, 218f), new(206f, 210f), new(218f, 192f), new(232f, 176f), new(238f, 156f), new(236f, 138f), new(232f, 124f) };

    public static readonly (float wave, float rise, int salt)[] Hollows = { (85f, 4.2f, 645), (36f, 1.6f, 648) };

    public const float ErodeFromZ = 20f, ErodeCell = 1f, MostCut = 2.4f, ErodeAbove = 5f;
    public const int ErodeWide = 401, ErodeLong = 381, Rains = 60000;

    static readonly CoastalLine shore = new(ShoreControl, 12, 130f);
    static readonly CoastalLine west = new(WestAxis, 10, 80f);
    static readonly CoastalLine east = new(EastAxis, 10, 80f);
    static readonly CoastalLine stream = new(System.Array.ConvertAll(StreamControl, c => c.at), 12, 70f);
    static readonly CoastalLine path = new(PathControl, 8, 6f);
    static readonly float coveFrom = shore.AlongOf(CoveFrom), coveTo = shore.AlongOf(CoveTo), endFrom = shore.AlongOf(EndFrom), endTo = shore.AlongOf(EndTo);

    public static Vector2[] ShoreLine => shore.points;
    public static Vector2[] StreamLine => stream.points;
    public static Vector2[] PathLine => path.points;

    public static float Height(float x, float z) => At(x, z).height;

    public static CoastalPoint At(float x, float z)
    {
        var p = Shaped(x, z);
        float h = p.height;
        var part = p.part;
        if (part != CoastalPart.Sea && part != CoastalPart.Platform && part != CoastalPart.Stream) h += Gullied(x, z);
        float water = p.water;
        if (part == CoastalPart.Platform && Pool(x, z, out float surface, out float bottom))
        {
            h = Mathf.Min(h, bottom);
            water = Mathf.Max(water, surface);
        }
        return new CoastalPoint(h, p.shore, p.along, p.edge, p.exposure, water, p.fromStream, p.streamHalf, part);
    }

    public static CoastalPoint Shaped(float x, float z)
    {
        var (sFrom, sSide, sAlong) = shore.Near(x, z);
        float s = sFrom * sSide;
        float past = Ease(Mathf.Clamp01((sAlong - endTo) / 40f)) + Ease(Mathf.Clamp01((endFrom - sAlong) / 40f));
        s += 80f * past * Ease(Mathf.Clamp01(s / 6f));
        float beachy = Ease(Mathf.Clamp01((sAlong - coveFrom + 30f) / 30f)) * Ease(Mathf.Clamp01((coveTo + 30f - sAlong) / 30f));
        var part = CoastalPart.Land;
        float h = Coast(x, z, s, sAlong, beachy, ref part);

        float water = float.NegativeInfinity, fromStream = float.MaxValue, half = 0f, channel = float.MaxValue;
        var (stFrom, _, stAlong) = stream.Near(x, z);
        if (stFrom < 70f)
        {
            var (surface, sHalf, bank, valley) = StreamAt(stAlong);
            fromStream = stFrom + 0.8f * TestGround.Noise(x / 11f, z / 11f, 611);
            fromStream = Mathf.Max(0f, fromStream);
            half = sHalf + 0.4f * TestGround.Noise(x / 4f, z / 4f, 613);
            float g = fromStream - half;
            float cut;
            if (g < 0f)
            {
                float depth = Mathf.Lerp(0.18f, 0.4f, Mathf.Clamp01((surface - 0.3f) / 3f)) * (0.8f + 0.2f * TestGround.Noise(x / 3f, z / 3f, 617));
                cut = surface - depth * (1f - (fromStream / half) * (fromStream / half));
            }
            else cut = surface + bank * Ease(Mathf.Clamp01(g / 1.4f)) + Mathf.Max(0f, g - 1.4f) * valley;
            if (g < 1f) channel = cut;
            if (cut < h)
            {
                h = cut;
                if (g < 0.6f) part = CoastalPart.Stream;
            }
            if (g < 1.2f) water = surface;
        }

        if (part == CoastalPart.Dune || part == CoastalPart.Land || part == CoastalPart.Beach)
        {
            var (pFrom, _, _) = path.Near(x, z);
            float wide = 0.9f + 0.3f * TestGround.Noise(x / 6f, z / 6f, 621);
            if (pFrom < wide + 1.2f && s > Foreshore + 4f)
            {
                float worn = part == CoastalPart.Dune ? 0.45f : 0.12f;
                h -= worn * (1f - Ease(Mathf.Clamp01((pFrom - wide) / 1.2f)));
            }
        }

        float exposure = 1f - Ease(Mathf.Clamp01((h - 0.8f) / 3f));
        float edge = float.MaxValue;
        foreach (var (line, halves, tops, salt) in Headlands)
        {
            var (d, side, a) = line.Near(x, z);
            if (d > 120f) continue;
            float k = a / line.Length * (halves.Length - 1);
            int i = Mathf.Min((int)k, halves.Length - 2);
            float f = k - i;
            float geo = Mathf.Max(0f, TestGround.Noise(a / 13f + 0.3f * TestGround.Noise(x / 9f, z / 9f, salt + 22), side * 7f, salt + 20) - 0.42f) * Mathf.Lerp(26f, 18f, Mathf.Clamp01(d / 30f)) * Ease(Mathf.Clamp01(a / line.Length * 1.6f - 0.2f));
            float broad = Mathf.Lerp(halves[i], halves[i + 1], f);
            float w = broad + 7f * TestGround.Noise(x / 26f, z / 26f, salt) + 2.6f * TestGround.Noise(x / 8f, z / 8f, salt + 1) - Mathf.Min(geo, 0.3f * broad);
            float e = d - w;
            edge = Mathf.Min(edge, e);
            float top = Mathf.Lerp(tops[i], tops[i + 1], f) + 3.5f * TestGround.Noise(x / 75f, z / 75f, salt + 6) + 1.5f * TestGround.Noise(x / 40f, z / 40f, salt + 2) + 0.5f * TestGround.Noise(x / 13f, z / 13f, salt + 3);
            if (e >= 0f)
            {
                float plat = Platform(x, z, e, salt);
                if (plat > h)
                {
                    h = plat;
                    part = plat > Water - 0.6f ? CoastalPart.Platform : CoastalPart.Sea;
                }
                continue;
            }
            float run = Mathf.Lerp(20f, 3.2f, exposure) * (0.8f + 0.4f * (TestGround.Noise(x / 17f, z / 17f, salt + 4) * 0.5f + 0.5f));
            float upper = top - 2.6f * (1f - Ease(Mathf.Clamp01(-e / 28f)));
            float foot = Mathf.Max(h, PlatformTop + Talus(x, z, 0f, salt) * exposure);
            float c;
            CoastalPart made;
            upper += Ease(Mathf.Clamp01(-e / 20f)) * (0.9f * TestGround.Noise(x / 24f, z / 24f, salt + 7) + 0.35f * TestGround.Noise(x / 7f, z / 7f, salt + 8));
            if (e <= -run)
            {
                c = upper;
                made = CoastalPart.Top;
            }
            else
            {
                float t = (e + run) / run;
                float sharp = Mathf.Clamp01(t + 0.07f * TestGround.Noise(x / 9f, z / 9f, salt + 5));
                float soft = Ease(t);
                c = upper + (foot - upper) * Mathf.Lerp(soft, sharp, exposure);
                made = CoastalPart.Face;
            }
            if (c > h)
            {
                h = c;
                part = made;
            }
        }

        if (part == CoastalPart.Platform && channel < h)
        {
            h = channel;
            part = CoastalPart.Stream;
        }

        float sr = Vector2.Distance(new Vector2(x, z), Stack) / (5.5f + 1.2f * TestGround.Noise(x / 3f, z / 3f, 631));
        if (sr < 1.4f)
        {
            float stackTop = 12.5f + 0.8f * TestGround.Noise(x / 2.5f, z / 2.5f, 633);
            float c = sr < 1f ? stackTop * (1f - Mathf.Pow(sr, 8f)) + PlatformTop * Mathf.Pow(sr, 8f) : PlatformTop + 0.9f * (1.4f - sr);
            if (c > h)
            {
                h = c;
                part = sr < 1f ? CoastalPart.Stack : CoastalPart.Platform;
            }
        }

        if (h < Water && water < Water) water = Water;
        if (h < Water && part != CoastalPart.Platform) part = CoastalPart.Sea;
        return new CoastalPoint(h, s, sAlong, edge, exposure, water, fromStream, half, part);
    }

    static readonly (CoastalLine line, float[] halves, float[] tops, int salt)[] Headlands = { (west, WestHalf, WestTop, 700), (east, EastHalf, EastTop, 720) };

    public static float Platform(float x, float z, float e, int salt)
    {
        float wide = 24f + 15f * TestGround.Noise(x / 45f, z / 45f, salt + 9) + 6f * TestGround.Noise(x / 13f, z / 13f, salt + 15);
        var strike = new Vector2(0.86f, 0.5f);
        float across = (-strike.y * x + strike.x * z) / 2.6f, alongStrike = (strike.x * x + strike.y * z) / 21f;
        float bedding = 0.13f * Mathf.Abs(TestGround.Noise(across + 0.6f * TestGround.Noise(alongStrike, across * 0.2f, salt + 11), alongStrike, salt + 10)) - 0.05f;
        float rough = 0.06f * TestGround.Noise(x / 1.3f, z / 1.3f, salt + 12);
        float joint = (strike.x * x + strike.y * z) / 11f + 0.5f * TestGround.Noise(x / 17f, z / 17f, salt + 16);
        float line = Mathf.Abs(TestGround.Noise(joint, (-strike.y * x + strike.x * z) / 40f, salt + 17));
        float width = 0.05f + 0.04f * TestGround.Noise(x / 9f, z / 9f, salt + 18);
        float channel = (1f - Ease(Mathf.Clamp01(line / width))) * Ease(Mathf.Clamp01((e - 1.5f) / 4f)) * (0.7f + 0.3f * TestGround.Noise(x / 5f, z / 5f, salt + 19));
        float top = PlatformTop - PlatformFall * e + bedding + rough + Talus(x, z, e, salt) - 0.9f * channel;
        if (e <= wide) return top;
        return Mathf.Lerp(top, -2.8f, Ease(Mathf.Clamp01((e - wide) / 4f)));
    }

    public static float Talus(float x, float z, float e, int salt)
    {
        float fallen = Mathf.Clamp01(0.4f + 1.3f * TestGround.Noise(x / 14f, z / 14f, salt + 13));
        return 1.4f * fallen * Mathf.Exp(-e / 3.2f) * (0.8f + 0.3f * TestGround.Noise(x / 2f, z / 2f, salt + 14));
    }

    public static bool Pool(float x, float z, out float surface, out float bottom)
    {
        surface = float.NegativeInfinity;
        bottom = float.MaxValue;
        const float cell = 7f;
        int ci = Mathf.FloorToInt(x / cell), cj = Mathf.FloorToInt(z / cell);
        bool any = false;
        for (int dj = -1; dj <= 1; dj++)
            for (int di = -1; di <= 1; di++)
            {
                int i = ci + di, j = cj + dj;
                if (TestGround.Hash(i, j, 651) < 0.05f) continue;
                var at = new Vector2((i + 0.5f + 0.35f * TestGround.Hash(i, j, 652)) * cell, (j + 0.5f + 0.35f * TestGround.Hash(i, j, 653)) * cell);
                float rx = 1.1f + 1.4f * (TestGround.Hash(i, j, 654) * 0.5f + 0.5f), rz = rx * (0.5f + 0.45f * (TestGround.Hash(i, j, 655) * 0.5f + 0.5f));
                float turn = TestGround.Hash(i, j, 656) * Mathf.PI;
                float c = Mathf.Cos(turn), s = Mathf.Sin(turn);
                float dx = x - at.x, dz = z - at.y;
                float wob = 1f + 0.18f * TestGround.Noise(x / 0.9f, z / 0.9f, 657);
                float u = (c * dx + s * dz) / rx * wob, v = (-s * dx + c * dz) / rz * wob;
                float r2 = u * u + v * v;
                if (r2 >= 1f) continue;
                if (!PoolHolds(at, rx, out float rim)) continue;
                float depth = 0.22f + 0.35f * (TestGround.Hash(i, j, 658) * 0.5f + 0.5f);
                float level = rim - 0.035f;
                surface = Mathf.Max(surface, level);
                bottom = Mathf.Min(bottom, level - depth * (1f - r2));
                any = true;
            }
        return any;
    }

    static bool PoolHolds(Vector2 at, float r, out float rim)
    {
        rim = float.MaxValue;
        var middle = Shaped(at.x, at.y);
        if (middle.part != CoastalPart.Platform || middle.edge < 3f || middle.height < Water + 0.12f || middle.height > 1.3f) return false;
        for (int k = 0; k < 8; k++)
        {
            float a = k * Mathf.PI / 4f;
            var p = Shaped(at.x + Mathf.Cos(a) * r * 1.1f, at.y + Mathf.Sin(a) * r * 1.1f);
            if (p.part != CoastalPart.Platform) return false;
            rim = Mathf.Min(rim, p.height);
        }
        return rim > Water + 0.1f;
    }

    public static (float surface, float half, float bank, float valley) StreamAt(float along)
    {
        int n = StreamControl.Length;
        if (along <= 0f) return (StreamControl[0].surface, StreamControl[0].half, StreamControl[0].bank, StreamControl[0].valley);
        for (int i = 1; i < n; i++)
        {
            float a0 = stream.AlongOf(i - 1), a1 = stream.AlongOf(i);
            if (along > a1 && i < n - 1) continue;
            float t = Mathf.Clamp01((along - a0) / (a1 - a0));
            var p = StreamControl[i - 1];
            var q = StreamControl[i];
            return (Mathf.Lerp(p.surface, q.surface, t), Mathf.Lerp(p.half, q.half, t), Mathf.Lerp(p.bank, q.bank, t), Mathf.Lerp(p.valley, q.valley, t));
        }
        var last = StreamControl[n - 1];
        return (last.surface, last.half, last.bank, last.valley);
    }

    public static float Inland(float x, float z)
    {
        float up = Ease(Mathf.Clamp01((z - 248f) / 165f));
        float hills = up * (24f + 7f * TestGround.Noise(x / 130f, 3.1f, 641)) + up * 4.5f * TestGround.Noise(x / 85f, z / 85f, 642);
        float roll = (0.22f * TestGround.Noise(x / 47f, z / 47f, 643) + 0.08f * TestGround.Noise(x / 16f, z / 16f, 644)) * (1f + 4f * up);
        float bySite = Vector2.Distance(new Vector2(x, z), Site) / 45f;
        float sheltered = Mathf.Lerp(0.35f, 1f, Ease(Mathf.Clamp01(bySite - 0.4f)));
        float hollows = 0f;
        foreach (var (wave, rise, salt) in Hollows)
        {
            float wx = x + 0.4f * wave * TestGround.Noise(x / (wave * 1.7f), z / (wave * 1.7f), salt + 1);
            float wz = z + 0.4f * wave * TestGround.Noise(x / (wave * 1.7f), z / (wave * 1.7f), salt + 2);
            hollows += rise * TestGround.Noise(wx / wave, wz / wave, salt);
        }
        float onHill = Ease(Mathf.Clamp01((z - 258f) / 60f));
        return Backland + hills + roll * Mathf.Lerp(sheltered, 1f, up) + hollows * onHill;
    }

    static float Coast(float x, float z, float s, float along, float beachy, ref CoastalPart part)
    {
        float inland = Inland(x, z);
        float rocky = s < 0f ? -1f + 0.06f * s : Mathf.Min(inland, 1f + 2.5f * s);
        if (beachy <= 0f)
        {
            part = s < 0f ? CoastalPart.Sea : CoastalPart.Land;
            return rocky;
        }
        float shingle = Shingle01(x, along);
        float front;
        if (s <= 0f) front = -0.035f * -s - 0.0004f * s * s + 0.35f * Mathf.Exp(-((s + 38f) / 9f) * ((s + 38f) / 9f));
        else
        {
            float fs = Foreshore + 2f * TestGround.Noise(along / 37f, 1.3f, 661);
            float crest = Berm + 0.15f * TestGround.Noise(along / 29f, 2.7f, 662);
            float sand = s < fs ? crest * Mathf.Pow(s / fs, 1.1f) : crest - 0.22f * Mathf.Exp(-((s - fs - 6f) / 3f) * ((s - fs - 6f) / 3f)) + 0.4f * Ease(Mathf.Clamp01((s - fs - 8f) / 14f));
            const float sfs = 8.5f;
            float pebbly = s < sfs ? ShingleCrest * Mathf.Pow(s / sfs, 0.9f) : ShingleCrest - 0.75f * Ease(Mathf.Clamp01((s - sfs - 3f) / 11f));
            front = Mathf.Lerp(sand, pebbly, shingle);
        }
        float lee = Ease(Mathf.Clamp01((s - 36f) / 44f));
        float baseline = Mathf.Lerp(2.3f, 3.7f, lee);
        float strength = (0.45f + 0.55f * Ease(Mathf.Clamp01((along - coveFrom - 20f) / 80f))) * (1f - 0.65f * shingle);
        float crestAt = 48f + 5f * TestGround.Noise(along / 70f, 4.1f, 663);
        float crestUp = 3.3f + 1.2f * TestGround.Noise(along / 40f, 5.3f, 664);
        float face = Mathf.Lerp(10f, 5.5f, Ease(Mathf.Clamp01((along - coveFrom - 40f) / 60f)));
        float fore = s < crestAt ? Mathf.Pow(Mathf.Clamp01((s - (crestAt - face)) / face), 0.7f) : 1f - Ease(Mathf.Clamp01((s - crestAt) / 21f));
        fore = s < crestAt ? Ease(Mathf.Clamp01(fore * 1.1f)) * 0.3f + fore * 0.7f : fore;
        var wind = WindFrom;
        float wx = (wind.x * x + wind.y * z) / 34f, wz = (-wind.y * x + wind.x * z) / 13f;
        float hummock = Mathf.Max(0f, TestGround.Noise(wx + 0.4f * TestGround.Noise(x / 20f, z / 20f, 666), wz, 665) + 0.15f) * 2f
            + 0.35f * TestGround.Noise(x / 6f, z / 6f, 667);
        float zone = Ease(Mathf.Clamp01((s - 50f) / 10f)) * (1f - Ease(Mathf.Clamp01((s - 92f) / 14f)));
        float blowout = Ease(Mathf.Clamp01((TestGround.Noise(along / 26f, 6.7f, 668) - 0.35f) / 0.2f));
        float slack = 0.5f * Mathf.Exp(-((s - 71f) / 7f) * ((s - 71f) / 7f)) * Ease(Mathf.Clamp01(TestGround.Noise(x / 25f, z / 25f, 669) * 2f + 0.6f));
        float dunes = baseline + strength * (crestUp * fore * (1f - 0.7f * blowout) + hummock * zone) - slack;
        float beach = Mathf.Lerp(front, dunes, Ease(Mathf.Clamp01((s - 30f) / 8f)));
        float back = Back(x, z, s);
        float h = Mathf.Lerp(beach, inland, Ease(Mathf.Clamp01((back - 88f) / 22f)));
        h = Mathf.Lerp(rocky, h, beachy);
        if (s < 0f && h < Water) part = CoastalPart.Sea;
        else if (s < 36f) part = CoastalPart.Beach;
        else if (back < 102f && beachy > 0.5f) part = CoastalPart.Dune;
        else part = CoastalPart.Land;
        return h;
    }

    public static float Back(float x, float z, float s) => s - 16f * TestGround.Noise(x / 55f, z / 55f, 672) - 6f * TestGround.Noise(x / 17f, z / 17f, 673);

    public static float Shingle01(float x, float along)
    {
        float east = Ease(Mathf.Clamp01((x - 276f) / 12f));
        float west = 0.75f * (1f - Ease(Mathf.Clamp01((x - 112f) / 16f)));
        float ragged = 0.15f * TestGround.Noise(along / 9f, 7.7f, 671);
        return Mathf.Clamp01(Mathf.Max(east, west) + ragged * Mathf.Max(east, west));
    }

    public static float Gullied(float x, float z)
    {
        float gx = x / ErodeCell, gz = (z - ErodeFromZ) / ErodeCell;
        if (gx < 0f || gz < 0f || gx > ErodeWide - 1 || gz > ErodeLong - 1) return 0f;
        var cut = Erosion.Cut;
        int i = Mathf.Min((int)gx, ErodeWide - 2), j = Mathf.Min((int)gz, ErodeLong - 2);
        float fx = gx - i, fz = gz - j;
        int k = j * ErodeWide + i;
        return Mathf.Lerp(Mathf.Lerp(cut[k], cut[k + 1], fx), Mathf.Lerp(cut[k + ErodeWide], cut[k + ErodeWide + 1], fx), fz);
    }

    public static float Slope(float x, float z)
    {
        const float h = 0.5f;
        float dx = (Height(x + h, z) - Height(x - h, z)) / (2f * h);
        float dz = (Height(x, z + h) - Height(x, z - h)) / (2f * h);
        return Mathf.Sqrt(dx * dx + dz * dz);
    }

    public static float Hollow(float x, float z)
    {
        const float h = 5f;
        float around = (Height(x + h, z) + Height(x - h, z) + Height(x, z + h) + Height(x, z - h)) * 0.25f;
        return around - Height(x, z);
    }

    public static CoastalSurface Surface(float x, float z)
    {
        var p = At(x, z);
        return Look(x, z, p, Slope(x, z), Hollow(x, z)).Most;
    }

    public static CoastalLook Look(float x, float z, CoastalPoint p, float slope, float hollow)
    {
        float h = p.height;
        float water = p.water > float.NegativeInfinity ? Ease(Mathf.Clamp01((p.water - h) / 0.04f)) : 0f;
        float rest = 1f - water;
        float grass = 0f, dune = 0f, earth = 0f, rock = 0f, scree = 0f, sand = 0f, shingle = 0f, mud = 0f, wet = 0f, weed = 0f;
        float steep = Ease(Mathf.Clamp01((slope - 0.75f) / 0.3f));
        float bare = Mathf.Clamp01(0.5f + 1.5f * TestGround.Noise(x / 7f, z / 7f, 681) + 0.5f * TestGround.Noise(x / 2f, z / 2f, 682));
        float gully = Mathf.Clamp01((-Gullied(x, z) - 0.5f) / 1f);
        float worn = Worn01(x, z);
        float byStream = p.fromStream - p.streamHalf;
        switch (p.part)
        {
            case CoastalPart.Sea:
                sand = p.shore > -40f ? 1f : 0f;
                rock = 1f - sand;
                wet = 1f;
                break;
            case CoastalPart.Platform:
            case CoastalPart.Stack:
            {
                float talus = Mathf.Clamp01(Talus(x, z, Mathf.Max(0f, p.edge), p.part == CoastalPart.Stack ? 700 : Salt(x)) / 0.6f) * Ease(Mathf.Clamp01(1f - p.edge / 10f));
                scree = talus * 0.9f;
                rock = 1f - scree;
                float low = 1f - Ease(Mathf.Clamp01((h - Water - 0.1f) / 0.45f));
                weed = Mathf.Clamp01(low * (0.6f + 0.6f * TestGround.Noise(x / 3f, z / 3f, 683)));
                wet = Mathf.Max(low, 0.4f * (1f - Ease(Mathf.Clamp01((h - 0.6f) / 0.8f))));
                if (p.shore > -2f && p.shore < Foreshore + 4f && p.edge > 5f && h < 0.5f)
                {
                    float filled = Mathf.Clamp01(0.5f + 1.5f * TestGround.Noise(x / 5f, z / 5f, 684));
                    sand = filled * (1f - scree);
                    rock -= sand;
                }
                break;
            }
            case CoastalPart.Face:
            {
                float cliff = Ease(Mathf.Clamp01((slope - 1f) / 0.6f));
                float exposed = Mathf.Max(cliff * p.exposure, Ease(Mathf.Clamp01((slope - 1.6f) / 0.6f)));
                rock = exposed;
                scree = (1f - exposed) * steep * (1f - bare) * 0.8f;
                earth = (1f - exposed) * steep * bare * 0.5f;
                grass = Mathf.Max(0f, 1f - rock - scree - earth);
                break;
            }
            case CoastalPart.Beach:
            {
                float sh = Shingle01(x, p.along) * Ease(Mathf.Clamp01((30f - p.shore) / 6f));
                shingle = sh;
                sand = 1f - sh;
                wet = 1f - Ease(Mathf.Clamp01((h - 0.25f) / 0.9f));
                break;
            }
            case CoastalPart.Dune:
            {
                float fixedSand = Ease(Mathf.Clamp01((p.shore - 56f) / 12f));
                float open = Ease(Mathf.Clamp01((TestGround.Noise(x / 9f, z / 9f, 685) + 0.1f * TestGround.Noise(x / 2.5f, z / 2.5f, 686) - 0.25f) / 0.2f));
                float blown = Mathf.Clamp01(steep * 1.2f + open * (1f - fixedSand * 0.6f));
                float fore = 0.45f * Ease(Mathf.Clamp01((p.shore - 38f) / 5f)) * (1f - steep);
                dune = Mathf.Max(fixedSand * (1f - blown), fore);
                float greener = Ease(Mathf.Clamp01((Back(x, z, p.shore) - 78f) / 24f));
                grass = dune * greener;
                dune -= grass;
                sand = 1f - dune - grass;
                if (worn > 0f)
                {
                    sand = Mathf.Max(sand, worn);
                    dune *= 1f - worn;
                    grass *= 1f - worn;
                }
                break;
            }
            case CoastalPart.Stream:
            {
                float onBeach = 1f - Ease(Mathf.Clamp01((p.shore - 30f) / 10f));
                shingle = Mathf.Lerp(0.55f, 0.8f, onBeach);
                sand = onBeach * 0.2f;
                mud = 1f - shingle - sand;
                wet = 1f;
                break;
            }
            default:
            {
                float onTop = p.part == CoastalPart.Top ? 1f : 0f;
                float thin = onTop * Ease(Mathf.Clamp01((6f - (-p.edge)) / 8f)) * Mathf.Clamp01(TestGround.Noise(x / 5f, z / 5f, 687) * 2.5f + 0.2f);
                rock = Mathf.Max(thin, steep * 0.6f * (1f - bare));
                earth = Mathf.Max(Mathf.Max(steep * bare * 0.7f, worn), gully * 0.8f * bare);
                float banks = p.streamHalf > 0f ? 1f - Ease(Mathf.Clamp01((byStream - 0.3f) / 1.3f)) : 0f;
                mud = banks * Mathf.Clamp01(0.5f + 1.5f * TestGround.Noise(x / 3f, z / 3f, 688)) * (p.shore > 60f ? 0.8f : 0f);
                float total = rock + earth + mud;
                if (total > 1f)
                {
                    rock /= total;
                    earth /= total;
                    mud /= total;
                }
                grass = Mathf.Max(0f, 1f - rock - earth - mud);
                wet = banks * 0.5f;
                break;
            }
        }
        float lush = 0.4f + 0.6f * Mathf.Clamp01(hollow * 1.5f) + 0.35f * (byStream < 12f ? 1f - byStream / 12f : 0f) - 0.25f * Mathf.Max(0f, p.exposure - 0.3f)
            + 0.15f * TestGround.Noise(x / 11f, z / 11f, 689) - 0.004f * Mathf.Max(0f, h - Backland);
        if (p.part == CoastalPart.Top) lush -= 0.15f * Ease(Mathf.Clamp01((12f + p.edge) / 12f));
        return new CoastalLook(grass * rest, dune * rest, earth * rest, rock * rest, scree * rest, sand * rest, shingle * rest, mud * rest, water, wet, weed, Mathf.Clamp01(lush));
    }

    public static float Worn01(float x, float z)
    {
        var (d, _, _) = path.Near(x, z);
        if (d > 3f) return 0f;
        float wide = 0.7f + 0.3f * TestGround.Noise(x / 6f, z / 6f, 621);
        float broken = Ease(Mathf.Clamp01(0.8f + 0.8f * TestGround.Noise(x / 8f, z / 8f, 691)));
        return (1f - Ease(Mathf.Clamp01((d - wide) / 0.7f))) * 0.9f * broken;
    }

    static int Salt(float x) => x < Size * 0.5f ? 700 : 720;

    public static float Ease(float t) => t * t * (3f - 2f * t);

    static class Erosion
    {
        public static readonly float[] Cut = Rained();

        const float Inertia = 0.3f, Capacity = 1f, LeastCapacity = 0.01f, Deposit = 0.2f, Erode = 0.08f, Evaporate = 0.005f, Gravity = 4f, MostLaid = 0.4f;
        const int Steps = 150, Brush = 3, Smoothing = 2;
        const float HeadFrom = 10f, HeadRun = 30f;

        static float[] Rained()
        {
            int w = ErodeWide, l = ErodeLong;
            var h = new float[w * l];
            var stop = new bool[w * l];
            var most = new float[w * l];
            System.Threading.Tasks.Parallel.For(0, l, j =>
            {
                for (int i = 0; i < w; i++)
                {
                    float x = i * ErodeCell, z = ErodeFromZ + j * ErodeCell;
                    var p = Shaped(x, z);
                    h[j * w + i] = p.height;
                    bool soft = p.part == CoastalPart.Land || p.part == CoastalPart.Top || p.part == CoastalPart.Face;
                    stop[j * w + i] = !soft || p.height < ErodeAbove || p.fromStream - p.streamHalf < 1.5f;
                    float hard = Mathf.Clamp01(0.55f + 0.9f * TestGround.Noise(x / 38f, z / 38f, 695));
                    most[j * w + i] = soft ? MostCut * hard * Ease(Mathf.Clamp01((p.height - ErodeAbove) / 6f)) : 0f;
                }
            });
            var start = (float[])h.Clone();
            var brush = new List<(int di, int dj, float weight)>();
            float total = 0f;
            for (int dj = -Brush; dj <= Brush; dj++)
                for (int di = -Brush; di <= Brush; di++)
                {
                    float d = Mathf.Sqrt(di * di + dj * dj);
                    if (d > Brush) continue;
                    brush.Add((di, dj, Brush - d));
                    total += Brush - d;
                }
            for (int b = 0; b < brush.Count; b++) brush[b] = (brush[b].di, brush[b].dj, brush[b].weight / total);

            for (int r = 0; r < Rains; r++)
            {
                float px = (TestGround.Hash(r, 1, 691) * 0.5f + 0.5f) * (w - 1), pz = (TestGround.Hash(r, 2, 691) * 0.5f + 0.5f) * (l - 1);
                if (stop[(int)pz * w + (int)px]) continue;
                float dx = 0f, dz = 0f, speed = 1f, water = 1f, sediment = 0f;
                for (int s = 0; s < Steps; s++)
                {
                    int ci = (int)px, cj = (int)pz;
                    float ox = px - ci, oz = pz - cj;
                    var (old, gx, gz) = Sample(h, w, ci, cj, ox, oz);
                    dx = dx * Inertia - gx * (1f - Inertia);
                    dz = dz * Inertia - gz * (1f - Inertia);
                    float len = Mathf.Sqrt(dx * dx + dz * dz);
                    if (len < 1e-6f) break;
                    px += dx / len;
                    pz += dz / len;
                    if (px < 0f || pz < 0f || px >= w - 1 || pz >= l - 1) break;
                    if (stop[(int)pz * w + (int)px])
                    {
                        Lay(h, w, ci, cj, ox, oz, sediment);
                        break;
                    }
                    float now = Sample(h, w, (int)px, (int)pz, px - (int)px, pz - (int)pz).height;
                    float drop = now - old;
                    float can = Mathf.Max(-drop * speed * water * Capacity, LeastCapacity);
                    if (sediment > can || drop > 0f)
                    {
                        float laid = drop > 0f ? Mathf.Min(drop, sediment) : (sediment - can) * Deposit;
                        sediment -= laid;
                        Lay(h, w, ci, cj, ox, oz, laid);
                    }
                    else
                    {
                        float taken = Mathf.Min((can - sediment) * Erode * Ease(Mathf.Clamp01((s - HeadFrom) / HeadRun)), -drop);
                        foreach (var (di, dj, weight) in brush)
                        {
                            int bi = ci + di, bj = cj + dj;
                            if (bi < 0 || bj < 0 || bi >= w || bj >= l) continue;
                            int k = bj * w + bi;
                            float bit = Mathf.Min(h[k] - start[k] + most[k], taken * weight);
                            if (bit <= 0f) continue;
                            h[k] -= bit;
                            sediment += bit;
                        }
                    }
                    speed = Mathf.Sqrt(Mathf.Max(0f, speed * speed - drop * Gravity));
                    speed = Mathf.Min(speed, 6f);
                    water *= 1f - Evaporate;
                }
            }
            var cut = new float[w * l];
            for (int k = 0; k < cut.Length; k++) cut[k] = stop[k] ? 0f : Mathf.Min(h[k] - start[k], MostLaid);
            Blur(cut, w, l, Smoothing);
            for (int k = 0; k < cut.Length; k++)
            {
                int i = k % w, j = k / w;
                cut[k] *= Mathf.Clamp01(Mathf.Min(Mathf.Min(i, w - 1 - i), Mathf.Min(j, l - 1 - j)) / 8f);
            }
            return cut;
        }

        static void Blur(float[] f, int w, int l, int passes)
        {
            var t = new float[f.Length];
            for (int p = 0; p < passes; p++)
            {
                for (int j = 0; j < l; j++)
                    for (int i = 0; i < w; i++)
                        t[j * w + i] = (f[j * w + Mathf.Max(0, i - 1)] + 2f * f[j * w + i] + f[j * w + Mathf.Min(w - 1, i + 1)]) * 0.25f;
                for (int j = 0; j < l; j++)
                    for (int i = 0; i < w; i++)
                        f[j * w + i] = (t[Mathf.Max(0, j - 1) * w + i] + 2f * t[j * w + i] + t[Mathf.Min(l - 1, j + 1) * w + i]) * 0.25f;
            }
        }

        static (float height, float gx, float gz) Sample(float[] h, int w, int i, int j, float ox, float oz)
        {
            int k = j * w + i;
            float a = h[k], b = h[k + 1], c = h[k + w], d = h[k + w + 1];
            return (a * (1 - ox) * (1 - oz) + b * ox * (1 - oz) + c * (1 - ox) * oz + d * ox * oz, (b - a) * (1 - oz) + (d - c) * oz, (c - a) * (1 - ox) + (d - b) * ox);
        }

        static void Lay(float[] h, int w, int i, int j, float ox, float oz, float amount)
        {
            int k = j * w + i;
            h[k] += amount * (1 - ox) * (1 - oz);
            h[k + 1] += amount * ox * (1 - oz);
            h[k + w] += amount * (1 - ox) * oz;
            h[k + w + 1] += amount * ox * oz;
        }
    }
}
