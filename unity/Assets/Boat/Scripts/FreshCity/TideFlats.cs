using System.Collections.Generic;
using UnityEngine;

// The ground of a city that stands in the tide (#1794), part of step 1: mud flats round a low island, a hand's breadth to a few under the sea, out to where the ships' water begins, and the creeks the ebb has cut in them: from the deep edge in toward the land, winding, forking, narrower and shallower as they go. The creeks are kept as lines, for they are the city's water streets.
public sealed class TideCreek
{
    public readonly List<Vector2> line = new();
    public readonly List<float> half = new();
}

public sealed class TideFlats
{
    public const float Step = 6f, ForkEvery = 62f, ForkTurns = 0.95f, WidestHalf = 8f, NarrowHalf = 2.4f, Winds = 0.5f, FallsOff = 0.16f, MudUneven = 0.22f, BankWide = 5f, LandFrom = 30f, LandTo = 190f, CreekDeep = 1.5f, Beyond = 25f, Apart = 34f;
    public const int Mouths = 9;

    public readonly List<TideCreek> creeks = new();
    readonly IslandShape shape;
    readonly LandRecipe asked;
    readonly int seed;

    public TideFlats(IslandShape shape, LandRecipe asked)
    {
        this.shape = shape;
        this.asked = asked;
        seed = shape.recipe.seed;
        for (int k = 0; k < Mouths; k++)
        {
            float a = (k + 0.7f * U(k, 1)) * Mathf.PI * 2f / Mathf.Max(1, Mouths);
            var way = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            float far = shape.recipe.OwnLandReach + asked.flatsTo + Beyond;
            while (far > 0f && Out(way * far) > asked.flatsTo + Beyond) far -= Step;
            Cut(way * far, -way, WidestHalf, asked.flatsTo + Beyond + LandFrom, k * 100 + 7, 0);
        }
    }

    float U(int k, int salt) => Seeded.Unit(seed, k, 1795 + salt);

    float Out(Vector2 p) => -shape.Inland(p, out _);

    void Cut(Vector2 from, Vector2 way, float half, float length, int salt, int fork)
    {
        var c = new TideCreek();
        var at = from;
        float turned = 0f, since = ForkEvery * (0.4f + 0.5f * U(salt, 2)), whole = length;
        int hand = U(salt, 3) < 0.5f ? 1 : -1, n = 0;
        for (float gone = 0f; gone < whole; gone += Step, n++)
        {
            float share = gone / whole, wide = Mathf.Lerp(half, NarrowHalf, share);
            if (Out(at) < -LandFrom || fork > 0 && n > 3 && Near(at, c)) break;
            c.line.Add(at);
            c.half.Add(wide);
            float wind = Winds * Mathf.Sin(gone * 0.055f + U(salt, 4) * 6.3f) + 0.25f * (U(salt * 31 + n, 5) - 0.5f);
            turned = Mathf.Lerp(turned, wind, 0.35f);
            at += Turned(way, turned) * Step;
            if (fork >= 2 || gone < since || share > 0.8f) continue;
            since = gone + ForkEvery * (0.8f + 0.5f * U(salt * 31 + n, 6));
            Cut(at, Turned(way, hand * ForkTurns), wide * 0.72f, whole * 0.55f, salt * 13 + n, fork + 1);
            hand = -hand;
        }
        if (c.line.Count > 4) creeks.Add(c);
    }

    bool Near(Vector2 p, TideCreek own)
    {
        foreach (var c in creeks)
            foreach (var q in c.line)
                if (c != own && (q - p).sqrMagnitude < Apart * Apart) return true;
        return false;
    }

    static Vector2 Turned(Vector2 v, float a) => new(v.x * Mathf.Cos(a) - v.y * Mathf.Sin(a), v.x * Mathf.Sin(a) + v.y * Mathf.Cos(a));

    float Height(Vector2 p, float natural, float off)
    {
        float uneven = MudUneven * (shape.Noise(p / 38f) * 0.7f + shape.Noise(p / 11f) * 0.3f), mud = -asked.flats + uneven;
        if (off <= 0f) return Mathf.Lerp(mud, Mathf.Max(mud, natural), IslandShape.Edge(LandFrom, LandTo, -off));
        return off < asked.flatsTo ? mud : Mathf.Max(Mathf.Min(natural, mud), mud - (off - asked.flatsTo) * FallsOff);
    }

    public LandField Laid(LandField natural, LandField inland)
    {
        var to = natural.Like();
        for (int c = 0; c < to.v.Length; c++) to.v[c] = Height(to.At(c), natural[to.At(c)], -inland.v[c]);
        foreach (var c in creeks)
            for (int k = 0; k < c.line.Count; k++) Hollowed(to, c.line[k], c.half[k]);
        return to;
    }

    void Hollowed(LandField f, Vector2 at, float half)
    {
        int c = f.CellOf(at), r = Mathf.CeilToInt((half + BankWide) / f.cell) + 1, x = c % f.wide, y = c / f.wide;
        for (int j = Mathf.Max(0, y - r); j <= Mathf.Min(f.wide - 1, y + r); j++)
            for (int i = Mathf.Max(0, x - r); i <= Mathf.Min(f.wide - 1, x + r); i++)
            {
                int o = j * f.wide + i;
                float d = (f.At(o) - at).magnitude, bed = -asked.flats - CreekDeep * Mathf.Lerp(0.6f, 1f, half / WidestHalf);
                f.v[o] = Mathf.Min(f.v[o], Mathf.Lerp(bed, f.v[o], IslandShape.Edge(half * 0.6f, half + BankWide, d)));
            }
    }
}
