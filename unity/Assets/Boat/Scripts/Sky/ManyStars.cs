using System.Collections.Generic;
using UnityEngine;

// The night's stars as unlike each other as real ones (#1713, -many-stars, off by default), with no engine: about six thousand from the world's seed, each thrown at random over the sphere by its own numbers, counted by brightness as the real sky's are (four brighter than magnitude 0, about three times as many of each step fainter), twice as thick along the Milky Way (Sky.shader MilkyWay lies along the same circle), four to six tight knots, and a colour in the brightest fifty alone. The pole star and its pointers (NightStars.Plan) and the sixteen steering groups (StarCompass.Groups) lie where they are, a cluster's ring and a row no longer drawn with a compass (Loosened), and take their own places in the count, so the sky has no more bright stars for them; no brilliant star comes near the pole, and none near a group that could be taken for one of it. A star's light is how bright its middle is drawn overhead, white at 1 (Shaders/ManyStars.hlsl), and drawn a little less unlike than it is (Drawn), for a night sky on a screen is not black. StarTable lays them out for the shaders.
public static class ManyStars
{
    public const string Flag = "-many-stars";
    public static readonly bool Switched = CommandLine.Has(Flag);

    public struct Lit
    {
        public Vector3 place, tint;
        public float magnitude, phase;
        public bool figure, knot;
        public float Light => LightOf(magnitude);
    }

    public const int Most = 6300, Coloured = 50, KnotsLeast = 4, KnotsMost = 6, KnotLeast = 5, KnotMost = 7;
    public const float WhiteAt = 3.2f, Drawn = 0.8f, WayThick = 0.24f, WayTwice = 1f;
    public const float PoleMagnitude = 0.95f, PointerMagnitude = 2.1f, PointerStep = 0.12f;
    public const float LoneMagnitude = 1.4f, PairMagnitude = 2f, RowMagnitude = 2.4f, ClusterMagnitude = 3.6f, ChiefMagnitude = 2.5f, GroupUnlike = 0.45f, RingUnlike = 0.7f;
    public const float RingTurns = 27f, RingStrays = 0.45f, ChiefStrays = 0.45f, ChiefClear = 0.28f, RowBends = 17f, RowStrays = 0.32f, GroupPale = 0.2f;
    public const float Brilliant = 2.4f, ClearOfPole = 20f, Marked = 3.6f, ClearOfGroups = StarCompass.ClearOfBright, Plain = 4.8f, ClearOfFigures = 1.4f;
    public const float KnotChief = 3.1f, KnotChiefSpread = 0.7f, KnotFrom = 3.7f, KnotTo = 4.6f, KnotNarrow = 0.6f, KnotWide = 1.4f, KnotsApart = 25f, KnotOffPole = 25f, KnotOffFigures = 8f, KnotLowest = -50f, KnotStarsApart = 0.22f;
    const int Salt = 20000, Draws = 64, KnotSalt = 2000000, GroupSalt = 3000000, Tries = 20;

    public static readonly Vector3 WayAxis = new Vector3(0.45f, 0.35f, 0.82f).normalized;
    public static readonly Vector3 White = new Vector3(0.93f, 0.96f, 1f);

    static readonly float[] CountMagnitudes = { -1.5f, 0f, 1f, 2f, 3f, 4f, 5f, 6f, 6.25f };
    static readonly float[] Counts = { 0.5f, 4f, 15f, 48f, 170f, 513f, 1604f, 5023f, 6600f };

    static readonly (float share, Vector3 tint)[] Tints =
    {
        (0.42f, new Vector3(0.66f, 0.80f, 1f)), (0.60f, new Vector3(0.97f, 0.98f, 1f)), (0.80f, new Vector3(1f, 0.90f, 0.66f)), (0.92f, new Vector3(1f, 0.70f, 0.38f)), (1f, new Vector3(1f, 0.50f, 0.27f)),
    };

    public static float LightOf(float magnitude) => Mathf.Pow(10f, -0.4f * Drawn * (magnitude - WhiteAt));

    public static float MagnitudeOfCount(float count)
    {
        int k = 1;
        while (k < Counts.Length - 1 && count > Counts[k]) k++;
        float from = Mathf.Log(Counts[k - 1]), to = Mathf.Log(Counts[k]);
        return Mathf.LerpUnclamped(CountMagnitudes[k - 1], CountMagnitudes[k], (Mathf.Log(count) - from) / (to - from));
    }

    static float Draw(int seed, int star, int what) => Seeded.Stars(seed, Salt + star * Draws + what);

    static float KnotDraw(int seed, int knot, int what) => Seeded.Stars(seed, KnotSalt + knot * 512 + what);

    static Vector3 Thrown(float round, float up)
    {
        float y = 2f * up - 1f, flat = Mathf.Sqrt(Mathf.Max(0f, 1f - y * y)), a = round * 2f * Mathf.PI;
        return new Vector3(flat * Mathf.Cos(a), y, flat * Mathf.Sin(a));
    }

    public static float Thickness(Vector3 place)
    {
        float off = Vector3.Dot(place, WayAxis) / WayThick;
        return 1f + WayTwice * Mathf.Exp(-off * off);
    }

    public static List<Lit> Figures(int seed)
    {
        var plan = NightStars.Plan(seed);
        var all = new List<Lit> { new Lit { place = plan.pole.place, magnitude = PoleMagnitude, tint = White, figure = true } };
        for (int i = 0; i < plan.pointers.Length; i++) all.Add(new Lit { place = plan.pointers[i].place, magnitude = PointerMagnitude + PointerStep * i, tint = White, figure = true });
        var groups = StarCompass.Groups(seed);
        var laid = new List<Vector3>();
        for (int g = 0; g < groups.Length; g++)
            for (int i = groups[g].stars.Length - 1; i >= 0; i--)
            {
                float Loose(int what) => Seeded.Stars(seed, GroupSalt + (g * 8 + i) * 4 + what) * 2f - 1f;
                var shape = groups[g].kind.shape;
                float unlike = shape == StarCompass.Shape.Lone ? 0f : shape == StarCompass.Shape.Cluster && i > 0 ? RingUnlike : GroupUnlike;
                var place = Loosened(groups[g], i, Loose(0), Loose(1));
                for (int t = 1; t < Tries && Near(place, laid, ChiefClear); t++) place = Loosened(groups[g], i, Seeded.Stars(seed, GroupSalt * 2 + (g * 8 + i) * 64 + t) * 2f - 1f, Loose(1));
                laid.Add(place);
                all.Add(new Lit { place = place, magnitude = GroupMagnitude(shape, i) + unlike * Loose(2), tint = GroupTint(groups[g].stars[i].hue), phase = 0.5f + 0.5f * Loose(3), figure = true });
            }
        return all;
    }

    public static Vector3 GroupTint(StarCompass.Hue hue) => Vector3.Lerp(StarCompass.Tint(hue), White, GroupPale);

    static Vector3 Loosened(StarCompass.Group group, int star, float round, float away)
    {
        var place = group.stars[star].star.place;
        bool ring = group.kind.shape == StarCompass.Shape.Cluster;
        if (ring && star == 0) return NightStars.Away(place, 180f * round, ChiefStrays * (0.6f + 0.4f * away));
        if (star == 0 || !ring && group.kind.shape != StarCompass.Shape.Row) return place;
        var turned = NightStars.Turn(place, group.place, (ring ? RingTurns : RowBends) * round);
        return (group.place + (turned - group.place) * (1f + (ring ? RingStrays : RowStrays) * away)).normalized;
    }

    static float GroupMagnitude(StarCompass.Shape shape, int star) => shape switch
    {
        StarCompass.Shape.Lone => LoneMagnitude,
        StarCompass.Shape.Pair => PairMagnitude,
        StarCompass.Shape.Row => RowMagnitude,
        _ => star == 0 ? ChiefMagnitude : ClusterMagnitude,
    };

    public static List<Lit> Knots(int seed, List<Lit> figures)
    {
        var stars = new List<Lit>();
        var middles = new List<Vector3>();
        var pole = NightStars.Pole(NightStars.HomeLatitude);
        int knots = KnotsLeast + (int)(KnotDraw(seed, 0, 0) * 0.999f * (KnotsMost - KnotsLeast + 1));
        for (int t = 1; middles.Count < knots && t < 400; t++)
        {
            var at = Thrown(KnotDraw(seed, t, 0), KnotDraw(seed, t, 1));
            float up = 90f - NightStars.Apart(at, pole);
            if (up < KnotLowest || up > 90f - KnotOffPole || Near(at, middles, KnotsApart) || Near(at, figures, KnotOffFigures, 99f)) continue;
            int knot = stars.Count, count = KnotLeast + (int)(KnotDraw(seed, t, 2) * 0.999f * (KnotMost - KnotLeast + 1));
            float wide = Mathf.Lerp(KnotNarrow, KnotWide, KnotDraw(seed, t, 3));
            for (int k = 0, d = 4; k < count && d < 500; d += 3)
            {
                var place = NightStars.Away(at, KnotDraw(seed, t, d) * 360f, wide * Mathf.Sqrt(KnotDraw(seed, t, d + 1)));
                bool close = false;
                for (int o = knot; o < stars.Count; o++) close |= NightStars.Apart(place, stars[o].place) < KnotStarsApart;
                if (close) continue;
                float bright = KnotDraw(seed, t, d + 2);
                stars.Add(new Lit { place = place, magnitude = k == 0 ? KnotChief + KnotChiefSpread * bright : Mathf.Lerp(KnotFrom, KnotTo, bright), tint = White, phase = bright, knot = true });
                k++;
            }
            middles.Add(at);
        }
        return stars;
    }

    static bool Near(Vector3 place, List<Vector3> others, float degrees)
    {
        foreach (var o in others)
            if (NightStars.Apart(place, o) < degrees) return true;
        return false;
    }

    static bool Near(Vector3 place, List<Lit> others, float degrees, float brighterThan)
    {
        float least = Mathf.Cos(degrees * Mathf.Deg2Rad);
        foreach (var o in others)
            if (o.magnitude < brighterThan && Vector3.Dot(place, o.place) > least) return true;
        return false;
    }

    static bool Fits(Vector3 place, float magnitude, Vector3 pole, List<Lit> figures) =>
        !(magnitude < Brilliant && NightStars.Apart(place, pole) < ClearOfPole
            || magnitude < Marked && Near(place, figures, ClearOfGroups, 99f)
            || magnitude < Plain && Near(place, figures, ClearOfFigures, 99f));

    static Vector3 Tint(float share)
    {
        foreach (var (till, tint) in Tints)
            if (share <= till) return tint;
        return White;
    }

    public static List<Lit> Scatter(int seed)
    {
        var given = Figures(seed);
        given.AddRange(Knots(seed, given));
        var figures = given.FindAll(s => s.figure);
        var pole = NightStars.Pole(NightStars.HomeLatitude);
        var taken = new List<float>();
        foreach (var s in given) taken.Add(s.magnitude);
        taken.Sort();
        var stars = new List<Lit>(Most);
        int next = 0;
        for (int rank = 0; rank < Most; rank++)
        {
            float magnitude = MagnitudeOfCount(rank + 0.35f + 0.6f * Draw(seed, rank, 0));
            if (next < taken.Count && taken[next] <= magnitude)
            {
                next++;
                continue;
            }
            var place = Vector3.up;
            for (int t = 0; t < Tries; t++)
            {
                place = Thrown(Draw(seed, rank, 4 + t * 3), Draw(seed, rank, 5 + t * 3));
                if (Draw(seed, rank, 6 + t * 3) * (1f + WayTwice) <= Thickness(place) && Fits(place, magnitude, pole, figures)) break;
            }
            if (!Fits(place, magnitude, pole, figures)) continue;
            stars.Add(new Lit { place = place, magnitude = magnitude, tint = stars.Count < Coloured ? Tint(Draw(seed, rank, 1)) : White, phase = Draw(seed, rank, 2) });
        }
        return stars;
    }

    public static List<Lit> All(int seed)
    {
        var all = Figures(seed);
        all.AddRange(Knots(seed, all));
        all.AddRange(Scatter(seed));
        return all;
    }

    public const float DuskPutsOut = 3f, MoonPutsOut = 0.05f, HighFlickerCalm = 0.04f, HighFlickerBlow = 0.24f, BlowWind = 5f, FlickerWrap = 2f * Mathf.PI * 64f;

    public static float PutOut(float night, float moonLit, float moonUp) => DuskPutsOut * (1f - night) * (1f - night) + MoonPutsOut * moonLit * Mathf.Clamp01(moonUp * 4f);

    public static float HighFlicker(float wind) => Mathf.Lerp(HighFlickerCalm, HighFlickerBlow, Mathf.Clamp01(wind / BlowWind));

    public static float FlickerClock(double now) => (float)(now % FlickerWrap);
}
