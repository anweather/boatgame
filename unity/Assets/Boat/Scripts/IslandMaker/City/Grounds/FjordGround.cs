using System.Collections.Generic;
using UnityEngine;

// The fjord test ground (C143's biome grounds): 800 m square, no seed, a glacier's trough drowned by the sea, its walls rising some 350 to 420 m from the water as a U (steepest high up, plunging under the water, rounded onto the shoulders above), its spurs truncated, its faces ribbed, banded by ledges and smoothed to slabs low down; couloirs worn down the fall line each feed a scree cone at the wall's foot, its blocks sorted largest at the toe; on the east a hanging valley ends at the trough's wall in a notch the stream has cut, the stream falls from it onto a fan it built into the fjord; at the head the river's delta fills the trough flat, a plain a metre or two above the water, its front a low bank onto tidal flats, then a steep slope under the water. Every number is chosen by hand and every unevenness is a fixed hash of the place. Metres, x east and z north from its south-west corner, the sea at Water; past the edges the trough, its walls and the river go on.
public enum FjordCover { Water, Mud, Sand, Shingle, Grass, Heather, Moss, Scree, Rock, Slab, Snow }

public enum FjordForm { Rock, Cone, Fan, Plain, Flat, Seabed }

public readonly struct FjordCone
{
    public readonly Vector2 apex, down;
    public readonly float top, toe, deep, eases;
    public readonly Vector2[] couloir;

    public FjordCone(Vector2 apex, Vector2 down, float top, float toe, float deep, float eases, Vector2[] couloir)
    {
        this.down = down;
        this.eases = eases;
        this.apex = apex;
        this.deep = deep;
        this.top = top;
        this.toe = toe;
        this.couloir = couloir;
    }
}

public static class FjordGround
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
    static readonly Vector2[] riverLine = Curve(RiverPoints, RiverSteps);
    static readonly Vector2[] oldLine = Curve(OldChannelPoints, RiverSteps);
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

    public static float Rock(float x, float z, bool worn)
    {
        float ax = Along(Axis, z);
        float d = x - ax;
        bool east = d > 0f;
        float ad = Mathf.Abs(d);
        float reach = (east ? 292f : 305f) + Spurs(z, east ? 501 : 503);
        float rim = (east ? 345f : 405f) + Summits(x, z, east ? 505 : 506);
        float bottom = -90f + 55f * Ease(Mathf.Clamp01((z - 380f) / 260f));
        float t = ad / reach;
        float wall = bottom + (rim - bottom) * Mathf.Pow(t, Power);
        float shoulder = rim + Upland * (ad - reach) + 9f * Noise(x / 70f, z / 70f, 507) + 3.5f * Noise(x / 23f, z / 23f, 508);
        float rock = SoftMin(wall, shoulder, 40f);
        if (east) rock = SoftMin(rock, Hanging(x, z), 18f);
        float onWall = Ease(Mathf.Clamp01((t - 0.3f) / 0.25f)) * (1f - Ease(Mathf.Clamp01((t - 0.92f) / 0.15f)));
        float slab = Slabby(x, z);
        float ribs = 12f * Ridged(x / 110f, z / 38f, 511) + 5f * Noise(x / 45f, z / 15f, 512) + 2f * Noise(x / 20f, z / 6f, 515);
        float rough = 1.6f * Noise(x / 7f, z / 7f, 513) + 0.5f * Noise(x / 2.3f, z / 2.3f, 514);
        rock += onWall * (ribs * (1f - 0.7f * slab) + rough * (1f - 0.85f * slab));
        rock = Ledged(x, z, rock, onWall * (1f - slab));
        if (!worn) return rock;
        if (cones != null)
            foreach (var c in cones) rock -= Couloir(c.couloir, x, z, c.deep);
        rock -= Notch(x, z);
        return rock;
    }

    public static float Slabby(float x, float z)
    {
        float n = Noise(x / 90f, z / 90f, 521) + 0.4f * Noise(x / 30f, z / 30f, 522);
        return Ease(Mathf.Clamp01((n - 0.15f) / 0.3f));
    }

    public static float Ledged(float x, float z, float h, float on)
    {
        if (on <= 0f) return h;
        const float band = 13f;
        float tilted = h + 9f * Noise(x / 95f, z / 95f, 532) + 3f * Noise(x / 30f, z / 30f, 534);
        float at = tilted / band;
        int k = Mathf.FloorToInt(at);
        float f = at - k;
        float present = Hash(k, 0, 531) * 0.5f + 0.5f;
        if (present < 0.68f) return h;
        float tread = 0.25f + 0.35f * (Hash(k, 1, 531) * 0.5f + 0.5f);
        float rise = Mathf.Clamp01((f - tread) / (1f - tread));
        float stepped = (k + Mathf.Lerp(rise, Ease(rise), 0.6f)) * band - (tilted - h);
        float pinch = Ease(Mathf.Clamp01((Noise(x / 60f, z / 45f, 533 + k) + 0.05f) / 0.35f));
        return Mathf.Lerp(h, stepped, 0.7f * pinch * on);
    }

    public static float Spurs(float z, int salt) => 38f * Noise(z / 170f, 3.3f, salt) + 14f * Noise(z / 60f, 7.1f, salt + 7) + 5f * Noise(z / 23f, 5.5f, salt + 9);

    public static float Summits(float x, float z, int salt) => 45f * Ridged(z / 140f + 0.3f * Noise(x / 90f, z / 90f, salt + 5), x / 170f, salt) + 18f * Noise(z / 55f, x / 70f, salt + 3) - 15f;

    public static float Ridged(float x, float y, int salt) => 1f - 2f * Mathf.Abs(Noise(x, y, salt));

    public static float Hanging(float x, float z)
    {
        float zh = HangingZ(x);
        float across = Mathf.Abs(z - zh);
        float floor = LipHeight + LipRise * (x - 640f) + 2f * Noise(x / 40f, z / 40f, 541);
        float wall = floor + 170f * Mathf.Pow(across / 125f, 2.1f);
        return SoftMin(wall, 420f + 0.1f * across, 30f);
    }

    public static float HangingZ(float x) => 362f + 14f * Mathf.Sin(x / 70f + 0.8f) + 5f * Noise(x / 30f, 2.5f, 542);

    public static float Notch(float x, float z)
    {
        float cut = 0f;
        var p = new Vector2(x, z);
        float d = Distance(hangingLine, p, out float along, out _);
        float deep = NotchDeep * (1f - Ease(Mathf.Clamp01(along / 110f))) + StreamDeep;
        float half = StreamHalf + 0.9f * deep;
        if (d < half + 8f) cut = Mathf.Max(cut, deep * (1f - Ease(Mathf.Clamp01(d / half))));
        if (fallLine != null)
        {
            float df = Distance(fallLine, p, out float down, out float length);
            float slot = 13f * Ease(Mathf.Clamp01(down / 20f)) * (1f - Ease(Mathf.Clamp01((down - length + 25f) / 25f)));
            float wide = 14f + 6f * Ease(Mathf.Clamp01(down / length));
            if (df < wide) cut = Mathf.Max(cut, slot * (1f - Ease(df / wide)));
        }
        return cut;
    }

    public static float Fill(float x, float z, out FjordForm form)
    {
        float front = Front(x);
        float into = z - front;
        float plain = PlainHigh + PlainRise * Mathf.Max(0f, into) + 0.22f * Noise(x / 38f, z / 38f, 551) + 0.1f * Noise(x / 9f, z / 9f, 552) + 0.12f * Mathf.Max(0f, Noise(x / 3.5f, z / 3.5f, 556));
        plain -= 0.45f * Patch(x, z, 70f, 553) * Ease(Mathf.Clamp01((Vector2.Distance(new Vector2(x, z), Nearest(riverLine, x, z)) - 30f) / 40f));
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

    static float ConeAt(FjordCone c, float d)
    {
        if (d >= c.toe) return Water - ConeUnder * (d - c.toe);
        return c.top - d * (Repose - c.eases * d);
    }

    public static float ConeDistance(FjordCone c, float x, float z)
    {
        var away = new Vector2(x, z) - c.apex;
        float along = Vector2.Dot(away, c.down);
        float across = c.down.x * away.y - c.down.y * away.x;
        float narrow = 1.15f + 0.25f * Noise(along / 40f, c.apex.y / 50f, 631);
        float lobe = 1f + 0.12f * Noise(Mathf.Atan2(across, along + 1f) * 3f, c.apex.x / 40f, 632);
        return Mathf.Sqrt(along * along + narrow * narrow * across * across) * lobe;
    }

    static float Chutes(FjordCone c, float x, float z, float d)
    {
        if (d < 8f || d > c.toe) return 0f;
        float sum = 0f;
        var away = new Vector2(x, z) - c.apex;
        for (int k = 0; k < 3; k++)
        {
            float a = (Hash((int)c.apex.x, (int)c.apex.y, 621 + k) * 0.5f + 0.5f) * 6.2832f;
            var along = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            float ahead = Vector2.Dot(away, along);
            if (ahead <= 0f) continue;
            float wander = 3f * Noise(ahead / 14f, k, 622);
            float side = Mathf.Abs(along.x * away.y - along.y * away.x + wander);
            float reach = 1f - Ease(Mathf.Clamp01((ahead - c.toe * (0.55f + 0.4f * (Hash(k, (int)c.apex.y, 623) * 0.5f + 0.5f))) / 10f));
            float channel = -1.1f * (1f - Ease(Mathf.Clamp01(side / 2.2f)));
            float levee = 0.45f * Mathf.Exp(-Mathf.Pow((side - 3.5f) / 1.4f, 2f));
            sum += (channel + levee) * reach * Ease(Mathf.Clamp01((d - 8f) / 10f));
        }
        return sum;
    }

    static float Fan(float x, float z)
    {
        var apex = fallLine[fallLine.Length - 1];
        float d = Vector2.Distance(new Vector2(x, z), apex);
        float s = fanTop - FanSlope * d + 0.4f * Noise(x / 17f, z / 17f, 581);
        float shore = fanTop / FanSlope;
        if (d > shore) s = Water - FanUnder * (d - shore);
        float sd = Distance(fanStream, new Vector2(x, z), out _, out _);
        s -= StreamDeep * (1f - Ease(Mathf.Clamp01(sd / (StreamHalf + 4f))));
        return s;
    }

    static float Couloir(Vector2[] line, float x, float z, float most)
    {
        var first = line[0];
        var last = line[line.Length - 1];
        float minX = Mathf.Min(first.x, last.x) - 40f, maxX = Mathf.Max(first.x, last.x) + 40f;
        float minZ = Mathf.Min(first.y, last.y) - 60f, maxZ = Mathf.Max(first.y, last.y) + 60f;
        if (x < minX || x > maxX || z < minZ || z > maxZ) return 0f;
        float d = Distance(line, new Vector2(x, z), out float along, out float length);
        float t = along / length;
        float deep = most * Ease(Mathf.Clamp01(t / 0.3f)) * (1f - Ease(Mathf.Clamp01((t - 0.75f) / 0.25f)));
        deep *= 0.8f + 0.4f * (Noise(along / 25f, most, 591) * 0.5f + 0.5f);
        float half = 6f + 0.8f * deep;
        if (d >= half) return 0f;
        float v = d / half;
        return deep * (1f - v * v * (3f - 2f * v));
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
        System.Threading.Tasks.Parallel.For(0, GridPoints, j =>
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

    public static FjordCover Cover(float x, float z)
    {
        float h = Height(x, z);
        return Look(x, z, h, Slope(x, z), Hollow(x, z), Form(x, z));
    }

    public static FjordCover Look(float x, float z, float h, float slope, float hollow, FjordForm form)
    {
        var p = new Vector2(x, z);
        float stream = Mathf.Min(Distance(hangingLine, p, out _, out _), fanStream != null ? Distance(fanStream, p, out _, out _) : 1e9f);
        if (stream < StreamHalf && form != FjordForm.Rock) return FjordCover.Water;
        if (h < Water) return FjordCover.Water;
        float n = Noise(x / 11f, z / 11f, 701) + 0.4f * Noise(x / 3.5f, z / 3.5f, 702);
        float spray = fallLine != null ? Ease(Mathf.Clamp01(1f - (Vector2.Distance(p, fallLine[fallLine.Length - 1]) - 15f) / 50f)) : 0f;
        switch (form)
        {
            case FjordForm.Flat:
            case FjordForm.Seabed:
            case FjordForm.Plain:
            {
                float river = Distance(riverLine, p, out _, out _);
                float sheltered = Ease(Mathf.Clamp01((river - 35f) / 60f)) * Ease(Mathf.Clamp01((0.6f + Noise(x / 45f, z / 45f, 703)) / 0.8f));
                if (form != FjordForm.Plain)
                {
                    if (h < Water + 0.25f) return sheltered > 0.45f ? FjordCover.Mud : FjordCover.Sand;
                    return sheltered > 0.6f ? FjordCover.Mud : n > 0.35f ? FjordCover.Shingle : FjordCover.Sand;
                }
                if (river < RiverHalf(0f, 1f) + 3f + 2f * n) return FjordCover.Shingle;
                if (h < Water + 0.45f) return sheltered > 0.4f ? FjordCover.Mud : FjordCover.Sand;
                if (h < Water + 0.8f || hollow > 0.12f) return sheltered > 0.3f ? (n > -0.1f ? FjordCover.Moss : FjordCover.Mud) : FjordCover.Grass;
                return n > 0.75f ? FjordCover.Moss : FjordCover.Grass;
            }
            case FjordForm.Fan:
            {
                if (stream < StreamHalf + 2.5f) return FjordCover.Shingle;
                if (h < Water + 0.8f) return FjordCover.Shingle;
                if (spray > 0.3f) return FjordCover.Moss;
                return n > 0.3f ? FjordCover.Heather : FjordCover.Grass;
            }
            case FjordForm.Cone:
            {
                if (h < Water + 1.2f) return FjordCover.Shingle;
                float fresh = 0.45f + 0.15f * n;
                if (slope > fresh) return FjordCover.Scree;
                if (slope > fresh - 0.12f) return n > 0f ? FjordCover.Heather : FjordCover.Scree;
                return n > 0.2f ? FjordCover.Heather : n > -0.35f ? FjordCover.Grass : FjordCover.Moss;
            }
            default:
            {
                if (h < Water + 1.5f) return FjordCover.Rock;
                if (spray > 0.2f && slope < 1.6f) return FjordCover.Moss;
                float shade = Downhill(x, z).y;
                if (h > 290f && hollow > 1.5f && shade < -0.2f) return FjordCover.Snow;
                if (slope > 1.25f) return Slabby(x, z) > 0.5f ? FjordCover.Slab : FjordCover.Rock;
                if (slope > 0.85f) return Slabby(x, z) > 0.5f ? FjordCover.Slab : n > 0.35f ? FjordCover.Heather : FjordCover.Rock;
                if (h > 330f) return n > 0.1f ? FjordCover.Rock : n > -0.3f ? FjordCover.Heather : FjordCover.Moss;
                if (hollow > 0.6f) return FjordCover.Moss;
                return n > -0.25f ? FjordCover.Heather : FjordCover.Grass;
            }
        }
    }

    public static float Patch(float x, float z, float across, int salt)
    {
        float wx = x + 0.45f * across * Noise(x / (across * 0.8f), z / (across * 0.8f), salt + 1);
        float wz = z + 0.45f * across * Noise(x / (across * 0.8f), z / (across * 0.8f), salt + 2);
        float n = Noise(wx / across, wz / across, salt) + 0.35f * Noise(wx / (across * 0.3f), wz / (across * 0.3f), salt + 3);
        return Ease(Mathf.Clamp01((n + 0.05f) / 0.3f));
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

    static Vector2[] Curve(Vector2[] points, int steps)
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
}
