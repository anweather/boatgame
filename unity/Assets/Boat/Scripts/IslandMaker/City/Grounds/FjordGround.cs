using System.Collections.Generic;
using UnityEngine;

// The fjord test ground (C143's biome grounds): 800 m square, no seed, a glacier's trough drowned by the sea, its walls rising some 350 to 420 m from the water as a U (steepest high up, plunging under the water, rounded onto the shoulders above), its spurs truncated, its faces ribbed, banded by ledges and smoothed to slabs low down; couloirs worn down the fall line each feed a scree cone at the wall's foot, its blocks sorted largest at the toe; on the east a hanging valley ends at the trough's wall in a notch the stream has cut, the stream falls from it onto a fan it built into the fjord; at the head the river's delta fills the trough flat, a plain a metre or two above the water, its front a low bank onto tidal flats, then a steep slope under the water. Every number is chosen by hand and every unevenness is a fixed hash of the place. Metres, x east and z north from its south-west corner, the sea at Water; past the edges the trough, its walls and the river go on.
public static partial class FjordGround
{
    public const float Size = 800f, Water = 0f, Power = 2.3f, Floor = -55f, Upland = 0.12f;
    public const float PlainHigh = 1.3f, PlainRise = 0.004f, BankRun = 7f, FlatHigh = 0.25f, FlatLow = -0.7f, FlatRun = 45f, Foreset = 0.35f;
    public const float RiverDeep = 1.7f, Repose = 0.8f, ReposeEases = 0.0017f, ConeUnder = 0.7f, FanSlope = 0.27f, FanUnder = 0.5f;
    public const float LipHeight = 205f, LipX = 648f, LipRise = 0.05f, NotchDeep = 16f, StreamDeep = 1.1f, StreamHalf = 2.5f;
    public const float GridFrom = -100f, GridStep = 1f;
    public const int GridPoints = 1001;
    public static readonly Vector2 Site = new(440f, 568f);
    public const float SiteRadius = 15f;

    public static readonly Vector2[] Axis = { new(600f, -900f), new(520f, -500f), new(440f, -220f), new(418f, 0f), new(402f, 200f), new(392f, 420f), new(402f, 600f), new(420f, 800f), new(470f, 1100f), new(590f, 1400f), new(760f, 1800f) };

    public static readonly Vector2[] RiverPoints =
    {
        new(800f, 1850f), new(612f, 1420f), new(488f, 1120f), new(436f, 860f), new(452f, 770f), new(430f, 690f), new(404f, 640f), new(412f, 590f), new(402f, 545f), new(398f, 500f), new(396f, 440f),
    };

    public static readonly Vector2[] OldChannelPoints = { new(424f, 705f), new(392f, 672f), new(352f, 640f), new(338f, 600f), new(352f, 548f), new(348f, 510f) };

    public static readonly (int side, float z, float deep, float apex)[] Couloirs =
    {
        (-1, 92f, 14f, 55f), (-1, 208f, 9f, 36f), (-1, 296f, 17f, 70f), (-1, 452f, 12f, 47f), (-1, 655f, 13f, 44f), (-1, 735f, 8f, 30f),
        (1, 66f, 12f, 45f), (1, 178f, 15f, 62f), (1, 486f, 10f, 40f), (1, 596f, 14f, 54f), (1, 712f, 8f, 28f),
    };

    const int RiverSteps = 16;
    static readonly Vector2[] riverLine = GroundLines.Curve(RiverPoints, RiverSteps);
    static readonly Vector2[] oldLine = GroundLines.Curve(OldChannelPoints, RiverSteps);
    static readonly Vector2[] hangingLine = HangingLine();
    static FjordCone[] cones;
    static Vector2[] fallLine;
    static Vector2[] fanStream;
    static float fanTop;
    static float[] heights;
    static byte[] forms;
    static readonly object making = new();

    public static Vector2[] RiverLine => riverLine;
    public static Vector2[] OldChannel => oldLine;
    public static Vector2[] HangingStream => hangingLine;

    public static FjordCone[] Cones
    {
        get
        {
            Ready();
            return cones;
        }
    }

    public static Vector2[] FallLine
    {
        get
        {
            Ready();
            return fallLine;
        }
    }

    public static Vector2[] FanStream
    {
        get
        {
            Ready();
            return fanStream;
        }
    }

    public static Vector2 FallTop => FallLine[0];
    public static Vector2 FallFoot => FallLine[FallLine.Length - 1];
    public static float FanTop
    {
        get
        {
            Ready();
            return fanTop;
        }
    }

    public static float Height(float x, float z)
    {
        Ready();
        float gx = (x - GridFrom) / GridStep, gz = (z - GridFrom) / GridStep;
        if (gx < 0f || gz < 0f || gx > GridPoints - 1 || gz > GridPoints - 1) return Shape(x, z, out _);
        int i = Mathf.Min((int)gx, GridPoints - 2), j = Mathf.Min((int)gz, GridPoints - 2);
        float fx = gx - i, fz = gz - j;
        int k = j * GridPoints + i;
        return Mathf.Lerp(Mathf.Lerp(heights[k], heights[k + 1], fx), Mathf.Lerp(heights[k + GridPoints], heights[k + GridPoints + 1], fx), fz);
    }

    public static FjordForm Form(float x, float z)
    {
        Ready();
        int i = Mathf.RoundToInt((x - GridFrom) / GridStep), j = Mathf.RoundToInt((z - GridFrom) / GridStep);
        if (i < 0 || j < 0 || i >= GridPoints || j >= GridPoints)
        {
            Shape(x, z, out var form);
            return form;
        }
        return (FjordForm)forms[j * GridPoints + i];
    }

    public static float Slope(float x, float z)
    {
        const float h = 1f;
        float dx = (Height(x + h, z) - Height(x - h, z)) / (2f * h);
        float dz = (Height(x, z + h) - Height(x, z - h)) / (2f * h);
        return Mathf.Sqrt(dx * dx + dz * dz);
    }

    public static Vector2 Downhill(float x, float z)
    {
        const float h = 1f;
        return new Vector2(Height(x - h, z) - Height(x + h, z), Height(x, z - h) - Height(x, z + h)) / (2f * h);
    }

    public static float Hollow(float x, float z, float reach = 6f)
    {
        float around = (Height(x + reach, z) + Height(x - reach, z) + Height(x, z + reach) + Height(x, z - reach)) * 0.25f;
        return around - Height(x, z);
    }

    public static float Shape(float x, float z, out FjordForm form)
    {
        float rock = Rock(x, z, true);
        float fill = Fill(x, z, out var fillForm);
        float h = SoftMax(rock, fill, 6f);
        form = fill >= rock ? fillForm : FjordForm.Rock;
        if (cones != null)
        {
            foreach (var c in cones)
            {
                float d = ConeDistance(c, x, z);
                if (d > c.toe + 60f) continue;
                float s = ConeAt(c, d) + (0.7f * Noise(x / 9f, z / 9f, 611) + 0.25f * Noise(x / 3f, z / 3f, 612)) * Mathf.Clamp01(d / 30f) + Chutes(c, x, z, d);
                if (s > h - 3f)
                {
                    if (s > h) form = FjordForm.Cone;
                    h = SoftMax(h, s, 3f);
                }
            }
            float f = Fan(x, z);
            if (f > h - 3f)
            {
                if (f > h) form = FjordForm.Fan;
                h = SoftMax(h, f, 3f);
            }
        }
        return h;
    }

    public static float Fill(float x, float z, out FjordForm form)
    {
        float front = Front(x);
        float into = z - front;
        float plain = PlainHigh + PlainRise * Mathf.Max(0f, into) + 0.22f * Noise(x / 38f, z / 38f, 551) + 0.1f * Noise(x / 9f, z / 9f, 552) + 0.12f * Mathf.Max(0f, Noise(x / 3.5f, z / 3.5f, 556));
        plain -= 0.45f * TestGround.Patch(x, z, 70f, 553) * Ease(Mathf.Clamp01((Vector2.Distance(new Vector2(x, z), Nearest(riverLine, x, z)) - 30f) / 40f));
        float h;
        float bankRun = BankRun * (0.4f + 1.4f * (Noise(x / 35f, 2.5f, 557) * 0.5f + 0.5f));
        float flatRun = FlatRun * (0.5f + 1.1f * (Noise(x / 60f, 6.5f, 558) * 0.5f + 0.5f));
        if (into >= 0f)
        {
            float bank = Ease(Mathf.Clamp01(into / bankRun));
            h = Mathf.Lerp(FlatHigh + 0.3f, plain, bank);
            form = FjordForm.Plain;
        }
        else
        {
            float seaward = -into;
            float flat = FlatHigh + 0.3f - (FlatHigh + 0.3f - FlatLow) * Mathf.Clamp01(seaward / flatRun) + 0.15f * Noise(x / 14f, z / 14f, 554) + 0.1f * Noise(x / 5f, z / 5f, 559);
            h = seaward <= flatRun ? flat : FlatLow - Foreset * (seaward - flatRun);
            form = h > Water - 0.2f ? FjordForm.Flat : FjordForm.Seabed;
        }
        h = Channels(x, z, h);
        if (h < Floor)
        {
            h = Floor + 0.5f * Noise(x / 30f, z / 30f, 555);
            form = FjordForm.Seabed;
        }
        return h;
    }

    public static float Front(float x) => 512f + 30f * Mathf.Exp(-Mathf.Pow((x - 402f) / 85f, 2f)) + 7f * Noise(x / 45f, 1.5f, 561) + 3f * Noise(x / 13f, 4.5f, 562);

    public static float RiverHalf(float along, float length) => 8f + 3f * Ease(Mathf.Clamp01((along - length + 500f) / 450f)) + 1.2f * Mathf.Sin(along / 37f);

    static float Channels(float x, float z, float h)
    {
        var p = new Vector2(x, z);
        float d = Distance(riverLine, p, out float along, out float length);
        float half = RiverHalf(along, length) + 0.7f * Noise(x / 6f, z / 6f, 571);
        if (d < half + 14f)
        {
            float bed = Water - RiverDeep * (1f - Mathf.Pow(Mathf.Clamp01(d / half), 2f));
            if (d < half) h = Mathf.Min(h, bed);
            else
            {
                float levee = 0.25f * Mathf.Exp(-Mathf.Pow((d - half - 6f) / 4f, 2f));
                h = Mathf.Min(h, Mathf.Lerp(Water - 0.1f, h + levee, Ease(Mathf.Clamp01((d - half) / 5f)))) + (d > half + 5f ? levee : 0f);
            }
        }
        float od = Distance(oldLine, p, out float oa, out float ol);
        float oldHalf = 5f + 1.5f * Noise(x / 11f, z / 11f, 572);
        float oldFade = Ease(Mathf.Clamp01(oa / 25f)) * Ease(Mathf.Clamp01((ol - oa) / 15f + 1f));
        if (od < oldHalf + 6f) h = Mathf.Min(h, Mathf.Lerp(h, Water + 0.2f, oldFade * (1f - Ease(Mathf.Clamp01((od - oldHalf) / 6f)))));
        return h;
    }

    static void Ready()
    {
        if (heights != null) return;
        lock (making)
        {
            if (heights != null) return;
            Make();
        }
    }

    static void Make()
    {
        var made = new List<FjordCone>();
        foreach (var (side, z, deep, apex) in Couloirs)
        {
            float ax = Along(Axis, z);
            float reach = (side > 0 ? 292f : 305f) + Spurs(z, side > 0 ? 501 : 503);
            var start = new Vector2(ax + side * reach * 0.9f, z);
            var line = Trace(start, apex);
            var end = line[line.Length - 1];
            float top = Rock(end.x, end.y, false) + 3f;
            float eases = Mathf.Min(ReposeEases, Repose * Repose / (4f * (top - Water)) * 0.75f);
            float r = (Repose - Mathf.Sqrt(Repose * Repose - 4f * eases * (top - Water))) / (2f * eases);
            var heading = (end - line[Mathf.Max(0, line.Length - 6)]).normalized;
            made.Add(new FjordCone(end, heading, top, r, deep, eases, line));
        }
        var lip = new Vector2(LipX, HangingZ(LipX));
        var fall = Trace(new Vector2(lip.x - 4f, lip.y), 18f);
        var foot = fall[fall.Length - 1];
        float top2 = Rock(foot.x, foot.y, false) + 2f;
        var down = new Vector2(Along(Axis, foot.y) - foot.x, 0f).normalized;
        var stream = new List<Vector2>();
        float shore = top2 / FanSlope;
        for (float s = 0f; s <= shore + 30f; s += 6f)
        {
            float bend = 14f * Mathf.Sin(s / 37f + 0.7f) + 6f * Noise(s / 13f, 0.5f, 601);
            stream.Add(foot + down * s + new Vector2(0f, 1f) * bend * Mathf.Clamp01(s / 20f));
        }
        var falling = new List<Vector2> { lip };
        falling.AddRange(fall);
        cones = made.ToArray();
        fallLine = falling.ToArray();
        fanStream = stream.ToArray();
        fanTop = top2;
        var h = new float[GridPoints * GridPoints];
        var f = new byte[GridPoints * GridPoints];
        LowWork.For(0, GridPoints, j =>
        {
            for (int i = 0; i < GridPoints; i++)
            {
                h[j * GridPoints + i] = Shape(GridFrom + i * GridStep, GridFrom + j * GridStep, out var form);
                f[j * GridPoints + i] = (byte)form;
            }
        });
        forms = f;
        heights = h;
    }

    static Vector2[] Trace(Vector2 from, float until)
    {
        var line = new List<Vector2> { from };
        var p = from;
        var heading = Vector2.zero;
        for (int s = 0; s < 400; s++)
        {
            const float e = 2f;
            float here = Rock(p.x, p.y, false);
            if (here <= until) break;
            var g = new Vector2(Rock(p.x - e, p.y, false) - Rock(p.x + e, p.y, false), Rock(p.x, p.y - e, false) - Rock(p.x, p.y + e, false));
            if (g.sqrMagnitude < 1e-8f) break;
            heading = (heading * 0.5f + g.normalized).normalized;
            p += heading * 3f;
            line.Add(p);
        }
        return line.ToArray();
    }

    public static float Noise(float x, float y, int salt) => TestGround.Noise(x, y, salt);

    public static float Hash(int x, int y, int salt) => TestGround.Hash(x, y, salt);

    public static float Distance(Vector2[] line, Vector2 p, out float along, out float length)
    {
        float best = float.MaxValue, at = 0f, run = 0f;
        along = 0f;
        for (int i = 0; i < line.Length - 1; i++)
        {
            var a = line[i];
            var ab = line[i + 1] - a;
            float l2 = ab.sqrMagnitude;
            float seg = Mathf.Sqrt(l2);
            float t = l2 > 0f ? Mathf.Clamp01(Vector2.Dot(p - a, ab) / l2) : 0f;
            float dx = a.x + ab.x * t - p.x, dz = a.y + ab.y * t - p.y;
            float d = dx * dx + dz * dz;
            if (d < best)
            {
                best = d;
                at = run + seg * t;
            }
            run += seg;
        }
        along = at;
        length = run;
        return Mathf.Sqrt(best);
    }

    static Vector2 Nearest(Vector2[] line, float x, float z)
    {
        var p = new Vector2(x, z);
        float best = float.MaxValue;
        var near = line[0];
        for (int i = 0; i < line.Length - 1; i++)
        {
            var a = line[i];
            var ab = line[i + 1] - a;
            float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / ab.sqrMagnitude);
            var f = a + ab * t;
            float d = (f - p).sqrMagnitude;
            if (d < best)
            {
                best = d;
                near = f;
            }
        }
        return near;
    }

    static Vector2[] HangingLine()
    {
        var line = new List<Vector2>();
        for (float x = LipX; x <= 1300f; x += 6f) line.Add(new Vector2(x, HangingZ(x)));
        return line.ToArray();
    }

    public static float SoftMin(float a, float b, float k)
    {
        float h = Mathf.Max(k - Mathf.Abs(a - b), 0f) / k;
        return Mathf.Min(a, b) - h * h * k * 0.25f;
    }

    public static float SoftMax(float a, float b, float k) => -SoftMin(-a, -b, k);

    public static float Ease(float t) => t * t * (3f - 2f * t);

    public static float Along(Vector2[] points, float key)
    {
        if (key <= points[0].y) return points[0].x;
        for (int i = 1; i < points.Length; i++)
            if (key <= points[i].y)
                return Mathf.Lerp(points[i - 1].x, points[i].x, Ease((key - points[i - 1].y) / (points[i].y - points[i - 1].y)));
        return points[points.Length - 1].x;
    }
}
