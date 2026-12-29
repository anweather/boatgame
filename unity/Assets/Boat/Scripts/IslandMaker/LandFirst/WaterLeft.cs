using System.Collections.Generic;
using UnityEngine;

// What the water left on an island made land first, as its ground keeps it (#1819, -dirt-stays): at every cell how much of the boulders, the gravel and the mud in steps of five centimetres, which cells a stream keeps bare or are new land in the sea, and the few boulders that stand as stones, picked where the sum laid most of them, each its place and its breadth, with cobbles strewn in the bare beds; and the channels themselves, where nothing grows (their half breadth, nought where one begins). At asks what lies at a place; Painted gives the ground as drawn there (its colour linear, how it is grained in its alpha) the colour of it, and says how much of it is open gravel (over one where it is coarse) and how much open mud.
public sealed class WaterLeft
{
    public const float Step = 0.05f, Seen = 0.15f, StonesEvery = 17f, Fewest = 0.1f, Certain = 2.4f, Boulder = 0.8f, Cobbles = 0.05f, MudOpens = 0.7f, Strand = 1f;
    public const int ChannelEvery = 3;

    public int wide;
    public float cell;
    public Vector2 from;
    public byte[] boulders, gravel, mud, bare;
    public List<Vector3> stones = new(), channels = new();

    public static WaterLeft Of(DirtLaid dirt, StreamBeds streams, Vector2 from)
    {
        var ages = dirt.ages;
        var left = new WaterLeft { wide = ages.wide, cell = ages.cell / 256f, from = from, boulders = Thick(dirt.lying[LongAges.Boulders]), gravel = Thick(dirt.lying[LongAges.Gravel]), mud = Thick(dirt.lying[LongAges.Mud]), bare = new byte[ages.wide * ages.wide] };
        foreach (var s in streams.all)
        {
            left.Bared(dirt, s);
            for (int k = 0; k < s.many; k += ChannelEvery) left.channels.Add(new Vector3(from.x + s.x[k] / 256f, from.y + s.y[k] / 256f, k == 0 ? 0f : s.half[k] / 256f + 0.7f));
        }
        left.NewLand(dirt);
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
        for (int c = 0; c < bare.Length; c++)
        {
            if (dirt.ages.start[c] > 0 || dirt.ground[c] <= 0) continue;
            for (int n = 0; n < (2 * Beside + 1) * (2 * Beside + 1); n++)
            {
                int i = c % wide + n % (2 * Beside + 1) - Beside, j = c / wide + n / (2 * Beside + 1) - Beside, o = j * wide + i;
                if (i >= 0 && j >= 0 && i < wide && j < wide && dirt.ground[o] < Strand * WaterCuts.One) bare[o] = 255;
            }
        }
    }

    void Bared(DirtLaid dirt, StreamBed s)
    {
        for (int k = 0; k < s.many; k++)
        {
            var at = from + new Vector2(s.x[k], s.y[k]) / 256f;
            float half = s.half[k] / 256f, over = (s.bed[k] + s.bank[k] * 1.1f) / WaterCuts.One + 0.35f, out1 = half + 2.5f + 5f * Seeded.Grain(dirt.ages.asked.seed + 81, k / 6, s.many);
            int r = Mathf.CeilToInt(out1 / cell), x = Mathf.RoundToInt((at.x - from.x) / cell), y = Mathf.RoundToInt((at.y - from.y) / cell);
            for (int o = 0; o < (2 * r + 1) * (2 * r + 1); o++)
            {
                int i = x + o % (2 * r + 1) - r, j = y + o / (2 * r + 1) - r, c = j * wide + i;
                if (i < 0 || j < 0 || i >= wide || j >= wide || dirt.ground[c] / (float)WaterCuts.One > over) continue;
                float off = (from + new Vector2(i, j) * cell - at).magnitude;
                if (off < out1) bare[c] = (byte)Mathf.Max(bare[c], Mathf.RoundToInt(255f * Mathf.Clamp01((out1 - off) / 2.5f)));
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
            if (bare[c] < 90 || gravel[c] + boulders[c] < 4 || dirt.ground[c] < WaterCuts.One || Seeded.Grain(seed + 91, c, 1) > Cobbles) continue;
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

    public DirtAt At(Vector2 p) => new(On(boulders, p) * Step, On(gravel, p) * Step, On(mud, p) * Step);

    public float Bare(Vector2 p) => On(bare, p) / 255f;

    public Color Painted(Vector2 p, MadeLook look, Color drawn, Color stone, Color earth, ref float sand, out Vector2 kinds)
    {
        kinds = Vector2.zero;
        if (look is MadeLook.Road or MadeLook.Cliff or MadeLook.Field or MadeLook.Lake or MadeLook.River) return drawn;
        var lies = At(p);
        bool sea = look == MadeLook.Sea;
        float bed = Mathf.Max(Bare(p), sea ? 0f : OpenMud(p, lies.mud)), shown = Mathf.Clamp01((lies.Deep - Seen * 0.3f) / 0.4f);
        if (shown <= 0f && bed <= 0f) return drawn;
        float coarse = lies.Deep < Seen ? 1f : (lies.gravel + lies.boulders * 1.5f) / Mathf.Max(lies.Deep, 0.01f);
        Color shingle = Greyer(Color.Lerp(stone, Shingle, sea ? 0.6f : 0.35f)).linear, silt = Color.Lerp(earth, Silt, 0.9f).linear;
        float stony = Mathf.SmoothStep(0f, 1f, Mathf.Clamp01(coarse * 1.6f - 0.3f)), bared = sea ? shown : Mathf.Max(bed, drawn.a > 1.5f ? 0f : shown);
        kinds = new Vector2(stony * bared * (1f + Mathf.Clamp01(lies.boulders * 4f)), (1f - stony) * bared);
        var open = Color.Lerp(silt, shingle, stony);
        var grown = drawn.a > 1.5f ? Color.Lerp(Color.Lerp(drawn, Lush, 0.45f), Color.Lerp(drawn, shingle, 0.3f), coarse) : Color.Lerp(drawn, open, 0.7f);
        var c = Color.Lerp(Color.Lerp(drawn, grown, shown), open, sea ? 1f : bed);
        sand = Mathf.Lerp(sand, -MadeLooks.SandHeld, Mathf.Max(bed, Mathf.Clamp01(shown * 1.6f - 0.5f)));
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

    static readonly Color Shingle = new(0.66f, 0.6f, 0.5f), Silt = new(0.2f, 0.17f, 0.135f), Lush = new(0.03f, 0.075f, 0.018f);
}
