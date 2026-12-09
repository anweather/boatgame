using System.Collections.Generic;
using UnityEngine;

// The forest's test ground (C143's overnight biomes, the user 2026-12-08: "forest (trees allowed: the ground and its trees)"): a slow brook wandering west to east along a flat valley floor 20 to 35 m either side of it, wooded hills rising from it to 20 to 40 m, cut by two side dells whose runs fall to the brook, rock showing on their steepest sides; a glade on the brook's south bank (the quarter's site: flat grass by the water); the floor under the trees leaf and needle litter, moss in the damp hollows and by the water, low green undergrowth (bilberry, small plants) in drifts through it; broadleaves on the valley floor, conifers taking over up the slopes, thinner and shorter on the ridges, saplings in the gaps and at the glade's edge. Metres, x east and z north from its south-west corner, the brook's water at 1 m; every unevenness a fixed hash of the place, never a seed; past the square the ground folded back and forth as the river valley's is.
public sealed class ForestGround : ITestGround
{
    public const string Key = "forest";
    public const float WaterLevel = 1f, FloorHigh = 1.7f, BrookHalf = 2.4f, BrookDeep = 0.9f, BankRun = 1.6f, Rise = 60f, FoldBand = 60f, Undergrowth = 0.6f;
    public const float FieldStep = 2f, TreeCell = 5f, GladeReach = 34f;

    public static readonly Vector2[] Brook =
    {
        new(-40f, 140f), new(40f, 152f), new(110f, 176f), new(165f, 172f), new(215f, 182f), new(262f, 205f), new(318f, 196f), new(370f, 178f), new(440f, 186f),
    };

    public static readonly Vector2[][] Dells =
    {
        new Vector2[] { new(96f, 430f), new(112f, 330f), new(128f, 250f), new(122f, 192f) },
        new Vector2[] { new(352f, -30f), new(330f, 60f), new(312f, 140f), new(300f, 192f) },
    };

    public static readonly Vector2 Glade = new(214f, 152f);

    public static readonly TestPalette Colours = new(new Color(0.15f, 0.27f, 0.07f), new Color(0.3f, 0.32f, 0.14f), new Color(0.45f, 0.42f, 0.28f),
        new Color(0.22f, 0.17f, 0.115f), new Color(0.11f, 0.17f, 0.05f), new Color(0.37f, 0.37f, 0.34f), new Color(0.14f, 0.12f, 0.085f));

    static readonly Vector2[] brookLine = Curve(Brook, 12);
    static readonly Vector2[][] dellLines = { Curve(Dells[0], 12), Curve(Dells[1], 12) };
    static readonly int fieldSide = Mathf.RoundToInt(TestGround.Size / FieldStep) + 1;
    static float[] brookField, dellField, dellAlong;

    public bool Littered => true;
    string ITestGround.Key => Key;
    public float Size => TestGround.Size;
    public float Water => WaterLevel;
    public float WaterAt(float x, float z) => float.NegativeInfinity;
    public TestPalette Palette => Colours;
    public float Folded(float v) => v < 0f ? Mathf.PingPong(-v, FoldBand) : v > TestGround.Size ? TestGround.Size - Mathf.PingPong(v - TestGround.Size, FoldBand) : v;

    public float FromBrook(float x, float z) => Field(ref brookField, 0, x, z);

    public float Height(float x, float z)
    {
        float fx = Folded(x), fz = Folded(z);
        float d = FromBrook(fx, fz);
        float half = BrookHalf + 0.6f * TestGround.Noise(fx / 6f, fz / 6f, 611);
        float floor = FloorHigh + 0.12f * TestGround.Noise(x / 9f, z / 9f, 612) + 0.06f * TestGround.Noise(x / 3f, z / 3f, 613);
        if (d < half) return WaterLevel - BrookDeep * (1f - (d / half) * (d / half)) + 0.08f * TestGround.Noise(x / 2f, z / 2f, 614);
        if (d < half + BankRun) return Mathf.Lerp(WaterLevel, floor, Ease((d - half) / BankRun));
        float floorHalf = 26f + 9f * TestGround.Noise(fx / 70f, fz / 70f, 615) + 30f * (1f - Ease(Mathf.Clamp01(Vector2.Distance(new Vector2(fx, fz), Glade) / 80f)));
        float up = Ease(Mathf.Clamp01((d - floorHalf) / Rise));
        float hills = Hills(x, z);
        float dell = Field(ref dellField, 1, fx, fz);
        float dellRun = Field(ref dellAlong, 2, fx, fz);
        float cut = dell < 22f ? (1f - Ease(dell / 22f)) * Mathf.Clamp01(dellRun / 50f) * (5f + 3f * TestGround.Noise(fx / 30f, fz / 30f, 616)) : 0f;
        return floor + Mathf.Max(0f, hills * up - cut * up);
    }

    public static float Hills(float x, float z)
    {
        float wx = x + 25f * TestGround.Noise(x / 90f, z / 90f, 621), wz = z + 25f * TestGround.Noise(x / 90f, z / 90f, 622);
        float north = Mathf.Clamp01((z - 170f) / 150f) * 8f;
        return Mathf.Max(3f, 19f + 11f * TestGround.Noise(wx / 150f, wz / 150f, 623) + 5f * TestGround.Noise(wx / 55f, wz / 55f, 624) + 1.6f * TestGround.Noise(wx / 18f, wz / 18f, 625) + north);
    }

    public float Glade01(float x, float z)
    {
        float r = Vector2.Distance(new Vector2(x, z), Glade) / GladeReach;
        float ragged = 0.22f * TestGround.Noise(x / 9f, z / 9f, 631) + 0.1f * TestGround.Noise(x / 3.5f, z / 3.5f, 632);
        return 1f - Ease(Mathf.Clamp01((r - 0.7f + ragged) / 0.45f));
    }

    public float Wooded(float x, float z)
    {
        float d = FromBrook(Folded(x), Folded(z));
        float meadow = 1f - Ease(Mathf.Clamp01((d - 5f - 3f * TestGround.Noise(x / 11f, z / 11f, 633)) / 7f));
        float gaps = Mathf.Clamp01(0.75f + 1.6f * TestGround.Noise(x / 26f, z / 26f, 634));
        return Mathf.Clamp01((1f - Glade01(x, z)) * (1f - 0.8f * meadow) * gaps);
    }

    public TestLook Look(float x, float z, float height, float slope, float hollow)
    {
        float bed = 1f - Ease(Mathf.Clamp01((height - (WaterLevel - 0.2f)) / 0.25f));
        float d = FromBrook(Folded(x), Folded(z));
        float wooded = Wooded(x, z);
        float damp = Mathf.Clamp01(0.25f + 1.2f * hollow + (d < 14f ? 0.5f * (1f - d / 14f) : 0f) + 0.35f * TestGround.Noise(x / 13f, z / 13f, 641));
        float rock = Ease(Mathf.Clamp01((slope - 0.55f) / 0.3f)) * Mathf.Clamp01(0.6f + 1.4f * TestGround.Noise(x / 5f, z / 5f, 642));
        float rest = 1f - bed;
        float shingle = Mathf.Min(rock, rest);
        float outsideSquare = Mathf.Max(Mathf.Max(-x, x - TestGround.Size), Mathf.Max(-z, z - TestGround.Size));
        float drifts = Ease(Mathf.Clamp01((TestGround.Patch(x, z, 9f, 653) + 0.5f * (TestGround.Patch(x, z, 3.2f, 654) - 0.5f) - 0.45f) / 0.22f)) * Ease(Mathf.Clamp01((TestGround.Patch(x, z, 1.6f, 655) + 0.6f * (TestGround.Patch(x, z, 0.6f, 656) - 0.5f) - 0.4f) / 0.15f)) * (1f - Ease(Mathf.Clamp01(outsideSquare / 40f)));
        float floorShare = Mathf.Clamp01(wooded * 1.3f) * (rest - shingle) * (1f - Undergrowth * drifts);
        float moss = 0.12f + damp * 0.55f + 0.45f * (TestGround.Patch(x, z, 7f, 643) - 0.45f) + 0.35f * (TestGround.Patch(x, z, 23f, 644) - 0.5f) + 0.25f * (TestGround.Patch(x, z, 2.5f, 645) - 0.5f);
        float outside = Mathf.Max(Mathf.Max(-x, x - TestGround.Size), Mathf.Max(-z, z - TestGround.Size));
        float far = Ease(Mathf.Clamp01((outside - ForestGroundScatter.Beyond + 40f) / 60f));
        float mud = floorShare * Mathf.Clamp01(Mathf.Max(moss, far));
        float earth = floorShare - mud;
        float bank = d < BrookHalf + BankRun + 1.2f ? 0.6f * (rest - shingle - mud - earth) : 0f;
        mud += bank;
        float lush = 0.55f + 0.4f * damp + 0.2f * (TestGround.Patch(x, z, 28f, 651) - 0.5f) + 0.35f * drifts * wooded;
        float seeding = TestGround.Patch(x, z, 36f, 652) * 0.7f * (1f - wooded);
        return new TestLook(bed, mud, shingle, earth, Mathf.Clamp01(lush), seeding);
    }

    public TestGroundScatter Scatter() => ForestGroundScatter.Make(this);

    float Field(ref float[] field, int which, float x, float z)
    {
        field ??= Made(which);
        float gx = Mathf.Clamp(x / FieldStep, 0f, fieldSide - 1.001f), gz = Mathf.Clamp(z / FieldStep, 0f, fieldSide - 1.001f);
        int i = (int)gx, j = (int)gz;
        float fx = gx - i, fz = gz - j;
        int k = j * fieldSide + i;
        return Mathf.Lerp(Mathf.Lerp(field[k], field[k + 1], fx), Mathf.Lerp(field[k + fieldSide], field[k + fieldSide + 1], fx), fz);
    }

    static float[] Made(int which)
    {
        var f = new float[fieldSide * fieldSide];
        System.Threading.Tasks.Parallel.For(0, fieldSide, j =>
        {
            for (int i = 0; i < fieldSide; i++)
            {
                var p = new Vector2(i * FieldStep, j * FieldStep);
                if (which == 0) f[j * fieldSide + i] = Nearest(brookLine, p, out _);
                else
                {
                    float best = float.MaxValue, run = 0f;
                    foreach (var line in dellLines)
                    {
                        float d = Nearest(line, p, out float along);
                        if (d < best) { best = d; run = along; }
                    }
                    f[j * fieldSide + i] = which == 1 ? best : run;
                }
            }
        });
        return f;
    }

    public static float Nearest(Vector2[] line, Vector2 p, out float fromEnd)
    {
        float best = float.MaxValue, at = 0f, walked = 0f, total = 0f;
        for (int s = 1; s < line.Length; s++) total += Vector2.Distance(line[s - 1], line[s]);
        for (int s = 1; s < line.Length; s++)
        {
            var a = line[s - 1];
            var ab = line[s] - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            float d = Vector2.Distance(p, a + ab * t);
            if (d < best) { best = d; at = walked + t * ab.magnitude; }
            walked += ab.magnitude;
        }
        fromEnd = total - at;
        return best;
    }

    public static Vector2[] Curve(Vector2[] points, int steps)
    {
        var line = new List<Vector2>();
        for (int i = 0; i < points.Length - 1; i++)
        {
            var p0 = points[Mathf.Max(0, i - 1)];
            var p1 = points[i];
            var p2 = points[i + 1];
            var p3 = points[Mathf.Min(points.Length - 1, i + 2)];
            for (int s = 0; s < steps; s++)
            {
                float t = s / (float)steps, t2 = t * t, t3 = t2 * t;
                line.Add(0.5f * (2f * p1 + (p2 - p0) * t + (2f * p0 - 5f * p1 + 4f * p2 - p3) * t2 + (3f * p1 - p0 - 3f * p2 + p3) * t3));
            }
        }
        line.Add(points[points.Length - 1]);
        return line.ToArray();
    }

    static float Ease(float t) => t * t * (3f - 2f * t);
}
