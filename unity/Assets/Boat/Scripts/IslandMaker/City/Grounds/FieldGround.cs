using UnityEngine;

// The field's test ground (C143's overnight biomes, the user 2026-12-08: "field (worked land: hedges, furrows, field edges)"): old enclosed farmland on a gentle slope falling south to a small brook with alders along it; fields of every shape (the cells round seeds about 80 m apart, their edges warped so no hedge runs ruler-straight) each worked its own way: ploughed earth in furrows, young corn in drill rows with tramlines, pale stubble, grazed pasture, a hay meadow, and old ridge and furrow under grass, the furrows of each field turned its own way; hedges on low banks along most edges with a few gaps, an uncut margin inside them; a sunken lane winding across between its hedges, gravel in its wheel ruts and grass up its middle; a green beside the lane's bend for a quarter (the site: 24 m and more of flat grass by the route). Metres, x east and z north from the south-west corner, the brook's water at 1 m; every unevenness a fixed hash of the place, never a seed; past the square the fields go on, the ground folded back and forth for its look.
public sealed class FieldGround : ITestGround
{
    public const string Key = "field";
    public const float DrillApart = 0.7f, WaterLevel = 1f, BrookHalf = 1.4f, BrookDeep = 0.55f, LaneHalf = 2f, LaneSunk = 0.65f, HedgeHalf = 1.1f, MarginTo = 4.5f;
    public const float FieldEvery = 80f, From = -20f, To = 420f, FieldStep = 2f, GreenReach = 17f, GreenBlend = 8f;

    public static readonly Vector2[] Lane =
    {
        new(-80f, 336f), new(40f, 305f), new(110f, 262f), new(170f, 232f), new(215f, 214f), new(250f, 200f), new(290f, 176f), new(330f, 140f),
        new(360f, 110f), new(395f, 96f), new(480f, 88f),
    };

    public static readonly Vector2[] Brook =
    {
        new(-80f, 74f), new(60f, 52f), new(140f, 66f), new(220f, 42f), new(300f, 60f), new(380f, 44f), new(480f, 62f),
    };

    public static readonly Vector2 Green = new(240f, 236f);

    public enum Use { Plough, Corn, Stubble, Pasture, Meadow, Ridged }

    public static readonly TestPalette Colours = new(new Color(0.19f, 0.31f, 0.08f), new Color(0.36f, 0.38f, 0.17f), new Color(0.58f, 0.52f, 0.33f),
        new Color(0.3f, 0.22f, 0.15f), new Color(0.18f, 0.14f, 0.1f), new Color(0.44f, 0.41f, 0.35f), new Color(0.2f, 0.19f, 0.15f),
        new Color(0.4f, 0.39f, 0.37f), new Color(0.88f, 0.9f, 0.93f), new Color(0.62f, 0.56f, 0.38f));

    static readonly Vector2[] laneLine = ForestGround.Curve(Lane, 12);
    static readonly Vector2[] brookLine = ForestGround.Curve(Brook, 12);
    static readonly int side = Mathf.RoundToInt((To - From) / FieldStep) + 1;
    static float[] laneField, brookField;

    string ITestGround.Key => Key;
    public float Size => TestGround.Size;
    public float Water => WaterLevel;
    public float WaterAt(float x, float z) => float.NegativeInfinity;
    public TestPalette Palette => Colours;
    public float Folded(float v) => Mathf.PingPong(v, TestGround.Size);
    public float FoldBand => TestGround.Size;

    public float FromLane(float x, float z) => Field(ref laneField, laneLine, x, z);

    public float FromBrook(float x, float z) => Field(ref brookField, brookLine, x, z);

    public float Height(float x, float z) => HeightIn(Folded(x), Folded(z));

    float HeightIn(float x, float z)
    {
        float b = FromBrook(x, z);
        float rolling = 2.4f * TestGround.Noise(x / 170f, z / 170f, 1101) + 1.1f * TestGround.Noise(x / 65f, z / 65f, 1102) + 0.25f * TestGround.Noise(x / 22f, z / 22f, 1103);
        float valley = 1.9f + 0.034f * Mathf.Min(b, 260f) + Ease(Mathf.Clamp01((b - 8f) / 40f)) * rolling;
        float h = valley;
        float half = BrookHalf + 0.4f * TestGround.Noise(x / 7f, z / 7f, 1104);
        if (b < half) h = WaterLevel - BrookDeep * (1f - (b / half) * (b / half)) + 0.05f * TestGround.Noise(x / 2f, z / 2f, 1105);
        else if (b < half + 1.8f) h = Mathf.Lerp(WaterLevel + 0.05f, valley, Ease((b - half) / 1.8f));
        var at = Cell(x, z, out _, out float edge, out var use, out float furrow);
        if (use == Use.Ridged && edge > MarginTo) h += 0.32f * Mathf.Sin(furrow * Mathf.PI * 2f / 7.5f) * Ease(Mathf.Clamp01((edge - MarginTo) / 4f));
        if (Hedged(x, z, at, edge) && edge < HedgeHalf + 0.9f) h += 0.45f * Ease(1f - Mathf.Clamp01((edge - HedgeHalf * 0.3f) / (HedgeHalf + 0.6f)));
        float l = FromLane(x, z);
        if (l < LaneHalf + 3.5f)
        {
            float sunk = LaneSunk * (1f - Ease(Mathf.Clamp01((l - LaneHalf) / 2.2f)));
            float bank = l > LaneHalf + 1.4f ? 0.5f * Ease(1f - Mathf.Clamp01(Mathf.Abs(l - LaneHalf - 2.6f) / 1.2f)) : 0f;
            h += bank - sunk + (l < LaneHalf ? 0.06f * Mathf.Abs(Mathf.Sin(l * Mathf.PI / LaneHalf * 1.6f)) : 0f);
        }
        float g = Vector2.Distance(new Vector2(x, z), Green);
        if (g < GreenReach + GreenBlend)
        {
            float flat = 1.9f + 0.034f * Mathf.Min(FromBrook(Green.x, Green.y), 260f);
            h = Mathf.Lerp(flat + 0.03f * TestGround.Noise(x / 5f, z / 5f, 1106), h, Ease(Mathf.Clamp01((g - GreenReach) / GreenBlend)));
        }
        return h;
    }

    public static readonly Vector2 PathFrom = new(224f, 221f), PathTo = new(257f, 252f);

    public static float Worn(float x, float z)
    {
        var p = new Vector2(x, z);
        var ab = PathTo - PathFrom;
        float t = Mathf.Clamp01(Vector2.Dot(p - PathFrom, ab) / ab.sqrMagnitude);
        var on = PathFrom + ab * t + new Vector2(-ab.y, ab.x).normalized * 2.2f * Mathf.Sin(t * Mathf.PI * 1.7f);
        return Vector2.Distance(p, on) + 0.2f * TestGround.Noise(x / 1.5f, z / 1.5f, 1124);
    }

    public bool OnTheGreen(float x, float z) => Vector2.Distance(new Vector2(x, z), Green) < GreenReach + 2f * TestGround.Noise(x / 6f, z / 6f, 1107);

    public Vector2Int Cell(float x, float z, out Vector2 seed, out float edge, out Use use, out float furrow)
    {
        float wx = x + 9f * TestGround.Noise(x / 75f, z / 75f, 1111) + 2.5f * TestGround.Noise(x / 19f, z / 19f, 1112);
        float wz = z + 9f * TestGround.Noise(x / 75f, z / 75f, 1113) + 2.5f * TestGround.Noise(x / 19f, z / 19f, 1114);
        int ci = Mathf.FloorToInt(wx / FieldEvery), cj = Mathf.FloorToInt(wz / FieldEvery);
        float best = float.MaxValue, second = float.MaxValue;
        var nearest = new Vector2Int(0, 0);
        seed = Vector2.zero;
        var p = new Vector2(wx, wz);
        for (int dj = -1; dj <= 1; dj++)
            for (int di = -1; di <= 1; di++)
            {
                int i = ci + di, j = cj + dj;
                var s = SeedOf(i, j);
                float d = (s - p).sqrMagnitude;
                if (d < best) { second = best; best = d; nearest = new Vector2Int(i, j); seed = s; }
                else if (d < second) second = d;
            }
        float d1 = Mathf.Sqrt(best), d2 = Mathf.Sqrt(second);
        edge = Mathf.Max(0f, (d2 - d1) * 0.5f);
        use = UseOf(nearest);
        float turn = (TestGround.Hash(nearest.x, nearest.y, 1115) * 0.5f + 0.5f) * Mathf.PI;
        var dir = new Vector2(Mathf.Cos(turn), Mathf.Sin(turn));
        furrow = Vector2.Dot(new Vector2(x, z), dir) + 3f * Mathf.Sin(Vector2.Dot(new Vector2(x, z), new Vector2(-dir.y, dir.x)) / 45f);
        return nearest;
    }

    public static Vector2 SeedOf(int i, int j) => new((i + 0.5f + 0.38f * TestGround.Hash(i, j, 1116)) * FieldEvery, (j + 0.5f + 0.38f * TestGround.Hash(i, j, 1117)) * FieldEvery);

    public static Use UseOf(Vector2Int cell)
    {
        float u = TestGround.Hash(cell.x, cell.y, 1118) * 0.5f + 0.5f;
        return u < 0.2f ? Use.Plough : u < 0.36f ? Use.Corn : u < 0.48f ? Use.Stubble : u < 0.74f ? Use.Pasture : u < 0.87f ? Use.Meadow : Use.Ridged;
    }

    public bool Hedged(float x, float z, Vector2Int cell, float edge)
    {
        if (edge > HedgeHalf + 1.5f) return false;
        float gap = TestGround.Noise(x / 16f, z / 16f, 1119) + 0.6f * TestGround.Noise(x / 5f, z / 5f, 1120);
        return gap > -0.62f && FromBrook(x, z) > 4f;
    }

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        float bed = 1f - Ease(Mathf.Clamp01((height - (WaterLevel - 0.15f)) / 0.2f));
        float b = FromBrook(x, z), l = FromLane(x, z);
        float damp = Mathf.Clamp01(0.2f + 1.4f * hollow + (b < 18f ? 0.6f * (1f - b / 18f) : 0f));
        var cell = Cell(x, z, out _, out float edge, out var use, out float furrow);
        bool hedged = Hedged(x, z, cell, edge);
        float rest = 1f - bed;
        float patchy = TestGround.Patch(x, z, 14f, 1121) - 0.5f;
        if (b < BrookHalf + 2.2f) return new TestLook(bed, rest * 0.55f, 0f, rest * 0.1f, 0.9f);
        if (l < LaneHalf)
        {
            float rut = Mathf.Abs(Mathf.Abs(l) - 0.9f);
            float gravel = rut < 0.45f ? 0.85f : l < 0.35f ? 0.05f : 0.35f;
            return new TestLook(0f, gravel * 0.25f, gravel * 0.6f, gravel * 0.15f, 0.45f, 0.2f);
        }
        if (l < LaneHalf + 1.4f) return new TestLook(0f, 0.25f, 0f, 0.25f, 0.6f, 0.4f);
        if (OnTheGreen(x, z))
        {
            float trodden = Mathf.Clamp01(1f - (Worn(x, z) - 0.35f) / 0.5f) * 0.55f;
            return new TestLook(0f, trodden * 0.3f, 0f, trodden * 0.7f, Mathf.Clamp01(0.62f + 0.3f * patchy), 0.02f);
        }
        if (hedged && edge < HedgeHalf) return new TestLook(0f, 0.45f, 0f, 0.35f, 0.7f, 0.3f);
        if (edge < MarginTo || (l < LaneHalf + 4.5f)) return new TestLook(0f, 0f, 0f, 0.05f, Mathf.Clamp01(0.6f + 0.3f * patchy), 0.75f);
        float into = Ease(Mathf.Clamp01((edge - MarginTo) / 3f));
        float wave = 0.5f + 0.5f * Mathf.Sin(furrow * Mathf.PI * 2f / 1.5f);
        float tram = Mathf.Repeat(furrow, 24f);
        bool tramline = tram < 0.5f || Mathf.Abs(tram - 1.9f) < 0.25f;
        switch (use)
        {
            case Use.Plough:
            {
                float shadow = wave * wave * wave * 0.55f + 0.15f * patchy;
                return new TestLook(0f, Mathf.Clamp01(shadow) * into, 0f, into * (1f - Mathf.Clamp01(shadow)), 0.5f);
            }
            case Use.Corn:
            {
                float drill = 0.5f + 0.5f * Mathf.Sin(furrow * Mathf.PI * 2f / DrillApart);
                float bare = tramline ? 0.8f : Mathf.Clamp01((0.55f - drill) * 2.2f) * 0.75f + 0.05f;
                return new TestLook(0f, 0f, 0f, bare * into, Mathf.Clamp01(0.35f + 0.15f * patchy), Mathf.Clamp01(0.95f * into));
            }
            case Use.Stubble:
            {
                float bare = tramline ? 0.45f : 0.12f + 0.2f * wave * wave;
                float straw = Mathf.Clamp01(0.75f - bare) * into;
                return new TestLook(0f, 0f, 0f, bare * into, 0.05f, 0.5f, 0f, 0f, straw);
            }
            case Use.Meadow:
                return new TestLook(0f, 0f, 0f, 0f, Mathf.Clamp01(0.6f + 0.35f * patchy + 0.3f * damp), Mathf.Clamp01(0.55f + 0.4f * TestGround.Patch(x, z, 25f, 1122)));
            case Use.Ridged:
            {
                float lushFurrow = 0.5f + 0.25f * Mathf.Sin(furrow * Mathf.PI * 2f / 7.5f + Mathf.PI);
                return new TestLook(0f, 0f, 0f, 0f, Mathf.Clamp01(lushFurrow + 0.25f * patchy), 0.15f);
            }
            default:
            {
                float worn = Mathf.Clamp01((TestGround.Patch(x, z, 9f, 1123) - 0.82f) * 3f);
                return new TestLook(0f, worn * 0.3f, 0f, worn * 0.3f, Mathf.Clamp01(0.5f + 0.35f * patchy + 0.35f * damp), 0.12f);
            }
        }
    }

    public TestGroundScatter Scatter() => FieldGroundScatter.Make(this);

    float Field(ref float[] field, Vector2[] line, float x, float z)
    {
        field ??= Made(line);
        float gx = Mathf.Clamp((x - From) / FieldStep, 0f, side - 1.001f), gz = Mathf.Clamp((z - From) / FieldStep, 0f, side - 1.001f);
        int i = (int)gx, j = (int)gz;
        float fx = gx - i, fz = gz - j;
        int k = j * side + i;
        return Mathf.Lerp(Mathf.Lerp(field[k], field[k + 1], fx), Mathf.Lerp(field[k + side], field[k + side + 1], fx), fz);
    }

    static float[] Made(Vector2[] line)
    {
        var f = new float[side * side];
        System.Threading.Tasks.Parallel.For(0, side, j =>
        {
            for (int i = 0; i < side; i++) f[j * side + i] = ForestGround.Nearest(line, new Vector2(From + i * FieldStep, From + j * FieldStep), out _);
        });
        return f;
    }

    static float Ease(float t) => t * t * (3f - 2f * t);
}
