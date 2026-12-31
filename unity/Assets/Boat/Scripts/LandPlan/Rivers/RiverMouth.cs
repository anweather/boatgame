// Where a river meets the sea (brief 628): over its last sand it spreads and thins to a hand's depth, parted into braids by bars that lie along it; where the beach is lower than the river's own level the water lies on the beach and goes down with it, and beside its channel it never stands over lower sand; so its sheet ends nowhere but in the sea or in sand it has only wetted. Plain sums, the same on every machine.
using UnityEngine;

public static class RiverMouth
{
    public const float From = 0.85f, Whole = 0.2f, Wider = 2.1f, Widest = 9f, Shallow = 0.17f, BarOver = 0.05f, Dries = 0.1f;

    public static float Spread(in RiverStep s) => s.sand * RiverNoise.Ease(From, Whole, s.level);

    public static float Off(in RiverStep s, float beyond) => beyond + s.wider * RiverNoise.Ease(0f, 9f, beyond);

    public static void Spreads(ref RiverStep s)
    {
        float spread = Spread(s), was = s.half;
        s.half = Mathf.Max(was, Mathf.Lerp(was, Mathf.Min(was * Wider, Widest), spread));
        s.wider = s.half - was;
        s.deep = Mathf.Lerp(s.deep, Shallow, spread);
    }

    public static float Bar(int seed, in RiverStep s, in RiverSpot at, float deep)
    {
        float spread = Spread(s);
        if (spread <= 0f) return 0f;
        float parts = RiverNoise.At(seed + 61 + at.course, at.aside / 2.3f, at.along / 11f) + 0.4f * RiverNoise.At(seed + 62 + at.course, at.aside / 0.9f, at.along / 4.3f);
        return spread * (deep + BarOver) * RiverNoise.Ease(0f, 0.5f, parts) * RiverNoise.Ease(0f, 1.1f, s.half - Mathf.Abs(at.aside));
    }

    public static float Beside(in RiverStep s, float beyond, float ground) => s.sand <= 0f ? s.level : Mathf.Lerp(s.level, Mathf.Min(s.level, ground - Mathf.Max(beyond, 0f) * Dries), Mathf.Clamp01(s.sand * 4f));

    public static bool Perched(in RiverStep s, float bed, float sandy, ref RiverHere here)
    {
        if (bed <= here.ground) return false;
        if (s.sand <= 0f || here.level > -100f) return true;
        (here.level, here.way, here.quick) = (here.ground + s.level - bed, s.way, s.quick);
        (here.sand, here.bare) = (Mathf.Max(here.sand, sandy), 1f);
        return true;
    }

    public static float SandBeside(RiverLand land, Vector2 p)
    {
        float most = 0f;
        for (int c = 0; c < land.courses.Count; c++)
            if (land.Beside(p, c, out var place)) most = Mathf.Max(most, place.step.sand);
        return most;
    }
}
