using System.Collections.Generic;
using UnityEngine;

// What the water left on an island made land first, as its ground keeps it (#1819, -dirt-stays): at every cell how much of the boulders, the gravel, the mud and the sand in steps of five centimetres, which cells a stream keeps bare or are new land in the sea, and the few boulders that stand as stones, picked where the sum laid most of them, each its place and its breadth, with cobbles strewn in the bare beds; how near the streams' own water is (Wet: one in it, nought WetTo metres off); and the channels themselves, where nothing grows (their half breadth, nought where one begins). At asks what lies at a place; Painted gives the ground as drawn there (its colour linear, how it is grained in its alpha) the colour of it, and says how much of it is open gravel (over one where it is coarse) and how much open mud.
public sealed class WaterLeft
{
    public const float Step = 0.05f, Seen = 0.15f, StonesEvery = 17f, Fewest = 0.1f, Certain = 2.4f, Boulder = 0.8f, Cobbles = 0.05f, MudOpens = 0.7f, Strand = 1f, SandGoes = -1.5f, OnABeach = 0.35f, BeachUnder = 5f, WetFrom = 1f, WetTo = 5f, InIt = 0.93f, ByIt = 0.4f;
    public const int ChannelEvery = 3;

    public int wide;
    public float cell;
    public Vector2 from;
    public byte[] boulders, gravel, mud, sand, bare, wet;
    public List<Vector3> stones = new(), channels = new();

    public static WaterLeft Of(DirtLaid dirt, StreamBeds streams, Vector2 from)
    {
        var ages = dirt.ages;
        var left = new WaterLeft { wide = ages.wide, cell = ages.cell / 256f, from = from, boulders = Thick(dirt.lying[LongAges.Boulders]), gravel = Thick(dirt.lying[LongAges.Gravel]), mud = Thick(dirt.lying[LongAges.Mud]), sand = Thick(dirt.lying[DirtLaid.Sand]), bare = new byte[ages.wide * ages.wide], wet = new byte[ages.wide * ages.wide] };
        left.NewLand(dirt);
        foreach (var s in streams.all)
        {
            left.Bared(dirt, s);
            for (int k = 0; k < s.many; k += ChannelEvery) left.channels.Add(new Vector3(from.x + s.x[k] / 256f, from.y + s.y[k] / 256f, k == 0 ? 0f : s.half[k] / 256f + 0.7f));
        }
        left.Stones(dirt);
        left.Strewn(dirt);
        return left;
    }

    static byte[] Thick(int[] lying)
    {
        var to = new byte[lying.Length];
        for (int c = 0; c < to.Length; c++) to[c] = (byte)Mathf.Min(255, Mathf.RoundToInt(lying[c] / (WaterCuts.One * Step)));
        return to;
    }

    void NewLand(DirtLaid dirt)
    {
        const int Beside = 3;
        var shore = new float[bare.Length];
        for (int c = 0; c < bare.Length; c++)
        {
            if (dirt.ages.start[c] > 0 || dirt.ground[c] <= 0) continue;
            for (int n = 0; n < (2 * Beside + 1) * (2 * Beside + 1); n++)
            {
                int i = n % (2 * Beside + 1) - Beside, j = n / (2 * Beside + 1) - Beside, x = c % wide + i, y = c / wide + j, o = y * wide + x;
                if (x < 0 || y < 0 || x >= wide || y >= wide) continue;
                shore[o] = Mathf.Max(shore[o], Mathf.Clamp01((Beside + 1f - Mathf.Sqrt(i * i + j * j)) / Beside) * Mathf.Clamp01(1f + Strand - dirt.ground[o] / (float)WaterCuts.One));
            }
        }
        for (int c = 0; c < bare.Length; c++)
            if (shore[c] > 0f) bare[c] = (byte)Mathf.RoundToInt(255f * shore[c] * new DirtAt(boulders[c] * Step, gravel[c] * Step, mud[c] * Step, sand[c] * Step).Lies);
    }

    void Bared(DirtLaid dirt, StreamBed s)
    {
        for (int k = 0; k < s.many; k++)
        {
            var at = from + new Vector2(s.x[k], s.y[k]) / 256f;
            float half = s.half[k] / 256f, over = (s.bed[k] + s.bank[k] * 1.1f) / WaterCuts.One + 0.35f, out1 = half + (2.5f + 5f * Seeded.Grain(dirt.ages.asked.seed + 81, k / 6, s.many)) * Mathf.Lerp(OnABeach, 1f, (s.bed[k] + s.bank[k]) / (float)WaterCuts.One / BeachUnder);
            int r = Mathf.CeilToInt(Mathf.Max(out1, half + WetTo) / cell), x = Mathf.RoundToInt((at.x - from.x) / cell), y = Mathf.RoundToInt((at.y - from.y) / cell);
            for (int o = 0; o < (2 * r + 1) * (2 * r + 1); o++)
            {
                int i = x + o % (2 * r + 1) - r, j = y + o / (2 * r + 1) - r, c = j * wide + i;
                if (i < 0 || j < 0 || i >= wide || j >= wide ) continue;
                float off = (from + new Vector2(i, j) * cell - at).magnitude;
                wet[c] = (byte)Mathf.Max(wet[c], Mathf.RoundToInt(255f * Mathf.Clamp01((half + WetTo - off) / (WetTo - WetFrom))));
                if (off < out1) bare[c] = (byte)Mathf.Max(bare[c], Mathf.RoundToInt(255f * Mathf.Clamp01((out1 - off) / 3.5f) * Mathf.Clamp01(1f + (over - dirt.ground[c] / (float)WaterCuts.One) * 2f)));
            }
        }
    }

    void Stones(DirtLaid dirt)
    {
        int seed = dirt.ages.asked.seed, every = Mathf.Max(1, Mathf.RoundToInt(StonesEvery / cell)), many = wide / every;
        for (int b = 0; b < many * many; b++)
        {
            int most = -1;
            float worth = 0f;
            for (int o = 0; o < every * every; o++)
            {
                int c = (b / many * every + o / every) * wide + b % many * every + o % every;
                float w = boulders[c] * (0.3f + Seeded.Grain(seed + 82, c, 1));
                if (dirt.ground[c] > WaterCuts.One && w > worth) (most, worth) = (c, w);
            }
            if (most < 0 || boulders[most] * Step < Fewest || Seeded.Grain(seed + 83, b, 2) * Certain > boulders[most] * Step + 0.15f) continue;
            float big = Seeded.Grain(seed + 84, b, 3);
            var at = new Vector2(most % wide, most / wide) * cell + from + new Vector2(Seeded.Grain(seed + 85, b, 4) - 0.5f, Seeded.Grain(seed + 86, b, 5) - 0.5f) * (cell * 1.6f);
            float broad = Mathf.Lerp(0.8f, 3.1f, big * big * big);
            stones.Add(new Vector3(at.x, at.y, broad));
            for (int k = 0; k < 3; k++)
            {
                if (Seeded.Grain(seed + 87, b, k) > 0.42f) continue;
                float turn = Seeded.Grain(seed + 88, b, k) * 2f * Mathf.PI, away = broad * 0.7f + 0.5f + 3.5f * Seeded.Grain(seed + 89, b, k);
                stones.Add(new Vector3(at.x + Mathf.Cos(turn) * away, at.y + Mathf.Sin(turn) * away, broad * Mathf.Lerp(0.3f, 0.65f, Seeded.Grain(seed + 90, b, k))));
            }
        }
    }

    void Strewn(DirtLaid dirt)
    {
        int seed = dirt.ages.asked.seed;
        for (int c = 0; c < bare.Length; c++)
        {
            if (bare[c] < 90 || gravel[c] + boulders[c] < 4 || dirt.ground[c] < WaterCuts.One || wet[c] > InIt * 255f || Seeded.Grain(seed + 91, c, 1) > Cobbles) continue;
            float big = Seeded.Grain(seed + 92, c, 2);
            stones.Add(new Vector3((c % wide + Seeded.Grain(seed + 93, c, 3) - 0.5f) * cell + from.x, (c / wide + Seeded.Grain(seed + 94, c, 4) - 0.5f) * cell + from.y, Mathf.Lerp(0.3f, Boulder * 0.95f, big * big)));
        }
    }

    float On(byte[] of, Vector2 p)
    {
        float x = (p.x - from.x) / cell, y = (p.y - from.y) / cell;
        if (x < 0f || y < 0f || x >= wide - 1 || y >= wide - 1) return 0f;
        int i = (int)x, j = (int)y, c = j * wide + i;
        return Mathf.Lerp(Mathf.Lerp(of[c], of[c + 1], x - i), Mathf.Lerp(of[c + wide], of[c + wide + 1], x - i), y - j);
    }

    public DirtAt At(Vector2 p) => new(On(boulders, p) * Step, On(gravel, p) * Step, On(mud, p) * Step, On(sand, p) * Step);

    public float Wet(Vector2 p) => On(wet, p) / 255f;

    public bool InTheBed(Vector2 p) => Wet(p) > 0.15f || Bare(p) > 0.5f;

    public float Bare(Vector2 p) => On(bare, p) / 255f;

    public static bool Keeps(MadeLook look) => look is MadeLook.Road or MadeLook.Cliff or MadeLook.Field or MadeLook.Lake or MadeLook.River;

    public static Color ShingleOf(Color stone, bool sea) => Greyer(Color.Lerp(stone, Shingle, sea ? 0.6f : 0.35f)).linear;

    public static Color SiltOf(Color earth) => Color.Lerp(earth, Silt, 0.9f).linear;

    float Smooth(byte[] of, Vector2 p)
    {
        float x = (p.x - from.x) / cell, y = (p.y - from.y) / cell;
        if (x < 1f || y < 1f || x >= wide - 2 || y >= wide - 2) return 0f;
        int i = (int)(x + 0.5f), j = (int)(y + 0.5f), c = j * wide + i;
        float u = x - i, v = y - j, a = 0.5f * (0.5f - u) * (0.5f - u), b = 0.75f - u * u, d = 1f - a - b, e = 0.5f * (0.5f - v) * (0.5f - v), f = 0.75f - v * v;
        float Row(int o) => of[o - 1] * a + of[o] * b + of[o + 1] * d;
        return Row(c - wide) * e + Row(c) * f + Row(c + wide) * (1f - e - f);
    }

    public Vector2 Open(Vector2 p, MadeLook look)
    {
        if (look is MadeLook.Road or MadeLook.Cliff or MadeLook.Field or MadeLook.Lake) return Vector2.zero;
        var lies = new DirtAt(Smooth(boulders, p) * Step, Smooth(gravel, p) * Step, Smooth(mud, p) * Step, Smooth(sand, p) * Step);
        float dirt = lies.boulders + lies.gravel + lies.mud, open = look == MadeLook.Sea ? lies.Lies : Mathf.Max(Smooth(bare, p) / 255f, OpenMud(p, lies.mud) * lies.Lies), stony = StonyOf(lies, dirt);
        return new Vector2(stony * open * (1f + Mathf.Clamp01(lies.boulders * 4f)), (1f - stony) * open);
    }

    static float StonyOf(DirtAt lies, float dirt) => Mathf.SmoothStep(0f, 1f, Mathf.Clamp01((dirt < Seen ? 1f : (lies.gravel + lies.boulders * 1.5f) / Mathf.Max(dirt, 0.01f)) * 1.6f - 0.3f));

    public Color Painted(Vector2 p, MadeLook look, Color drawn, Color stone, Color earth, ref float sand, out Vector2 kinds)
    {
        kinds = Vector2.zero;
        if (Keeps(look)) return drawn;
        var lies = At(p);
        bool sea = look == MadeLook.Sea;
        float dirt = lies.boulders + lies.gravel + lies.mud, bed = Mathf.Max(Bare(p), sea ? 0f : OpenMud(p, lies.mud) * lies.Lies), shown = lies.Lies;
        if (shown <= 0f && bed <= 0f) return drawn;
        float coarse = dirt < Seen ? 1f : (lies.gravel + lies.boulders * 1.5f) / Mathf.Max(dirt, 0.01f);
        Color shingle = ShingleOf(stone, sea), silt = SiltOf(earth);
        float stony = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(coarse * 1.6f - 0.3f)), bared = sea ? shown : Mathf.Max(bed, drawn.a > 1.5f ? 0f : shown);
        kinds = new Vector2(stony * bared * (1f + Mathf.Clamp01(lies.boulders * 4f)), (1f - stony) * bared);
        var open = Color.Lerp(silt, shingle, stony);
        var grown = drawn.a > 1.5f ? Color.Lerp(Color.Lerp(drawn, Lush, 0.45f), Color.Lerp(drawn, shingle, 0.3f), coarse) : Color.Lerp(drawn, open, 0.7f);
        var c = Color.Lerp(Color.Lerp(drawn, grown, shown), open, sea ? 1f : bed);
        sand = Mathf.Lerp(sand, SandGoes, Mathf.Max(bed, Mathf.Clamp01(shown * 1.6f - 0.5f)));
        c.a = sea ? Mathf.Max(shown, bed) : Mathf.Lerp(drawn.a, 1f, bed);
        return c;
    }

    public float Mud(Vector2 p)
    {
        var lies = At(p);
        return lies.mud <= 0f ? 0f : lies.Muddy * Mathf.Max(Bare(p), OpenMud(p, lies.mud));
    }

    static Color Greyer(Color c)
    {
        float grey = 0.3f * c.r + 0.59f * c.g + 0.11f * c.b;
        return Color.Lerp(c, new Color(grey, grey, grey), 0.55f);
    }

    static float OpenMud(Vector2 p, float mud)
    {
        if (mud < MudOpens) return 0f;
        float Patch(float size, int salt)
        {
            float x = p.x / size + 4096f, y = p.y / size + 4096f;
            int i = (int)x, j = (int)y;
            float u = Mathf.SmoothStep(0f, 1f, x - i), v = Mathf.SmoothStep(0f, 1f, y - j);
            return Mathf.Lerp(Mathf.Lerp(Seeded.Grain(salt, i, j), Seeded.Grain(salt, i + 1, j), u), Mathf.Lerp(Seeded.Grain(salt, i, j + 1), Seeded.Grain(salt, i + 1, j + 1), u), v);
        }
        float open = Patch(17f, 95) * 0.65f + Patch(5f, 96) * 0.35f;
        return Mathf.Clamp01((mud - MudOpens) * 2f) * Mathf.Clamp01((open - 0.46f) * 8f);
    }

    static readonly Color Shingle = new(0.66f, 0.6f, 0.5f), Silt = new(0.395f, 0.36f, 0.31f), Lush = new(0.03f, 0.075f, 0.018f);
}
