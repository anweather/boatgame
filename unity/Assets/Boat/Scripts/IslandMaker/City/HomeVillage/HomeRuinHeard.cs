using System.Collections.Generic;
using UnityEngine;

// The village's roofs heard going in the great storm, and the morning after it (what one hears; S06, S10), read from the ruin (HomeVillageRuin) and never a roll: at the second each house goes it is heard from where it stands, by what is left of it and in its own voice, for a big roof is lower than a small one and reed is drier than woven: its thatch lifting, or that and then its rafters tearing out, or those and the whole frame going down (a shed with no walls has only its frame to lose); and where several go within a breath they are heard one after another (Waits). In the dark on the hill that is the only news there is. When the wind has died there is not even the breath of it that is always in the ears (Still); the eaves that are left drip, slower and slower, and now and then a timber settles in what has fallen. Places are the village's own; whoever plays it says where the ears are.
public static class HomeRuinHeard
{
    public const float LiftsFor = 2.6f, TearsFor = 3.4f, SmallRoof = 4f, BigRoof = 11f, DripsFor = 700f, DripsEvery = 2.2f, DripsSlowTo = 9f, SettlesEvery = 46f, MostStep = 2f, Together = 3f, Apart = 2.3f;

    static readonly (string name, float after)[] lifts = { (HeardHere.RoofLifts, 0f) }, tears = { (HeardHere.RoofLifts, 0f), (HeardHere.RoofTears, LiftsFor) }, falls = { (HeardHere.RoofLifts, 0f), (HeardHere.RoofTears, LiftsFor), (HeardHere.HouseFalls, LiftsFor + TearsFor) }, onlyFalls = { (HeardHere.HouseFalls, 0f) };

    public const float StillUnder = 1.2f, StillFor = 1000f;

    public static float Still(float sinceOver, float wind) => sinceOver <= 0f || sinceOver >= StillFor ? 0f : Mathf.Clamp01(sinceOver / 60f) * Mathf.Clamp01((StillFor - sinceOver) / 120f) * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(StillUnder, StillUnder * 3f, wind)));

    public static (string name, float after)[] Goes(HomeLeft was, HomeLeft left, bool open = false) => left switch
    {
        HomeLeft.Torn => lifts,
        HomeLeft.Bare => was == HomeLeft.Torn ? new[] { (HeardHere.RoofTears, 0f) } : tears,
        HomeLeft.Down => open || was == HomeLeft.Bare ? onlyFalls : falls,
        _ => System.Array.Empty<(string, float)>(),
    };

    public static float Pitch(HomeHut h, int seed) => Mathf.Lerp(1.22f, 0.8f, Mathf.InverseLerp(SmallRoof, BigRoof, Mathf.Max(h.wide, h.deep))) * (h.walls == HomeWalls.Reed ? 1.06f : h.walls == HomeWalls.Woven ? 0.97f : 1f) * (0.96f + 0.08f * Seeded.Unit(seed, h.index, 7221));

    static Vector3 Roof(HomeHut h, float up) => new(h.at.x, h.floor + up, h.at.y);

    public static void Between(HomeVillageRuin ruin, float from, float to, List<HeardThing> heard)
    {
        if (to <= from || to - from > MostStep) return;
        int seed = ruin.plan.site.seed;
        foreach (var b in ruin.buildings)
        {
            if (b.goesAt > from && b.goesAt <= to) Heard(b.hut, seed, HomeLeft.Whole, b.first, Waits(ruin, b, b.goesAt), heard);
            if (b.worseAt > from && b.worseAt <= to) Heard(b.hut, seed, b.first, b.left, Waits(ruin, b, b.worseAt), heard);
        }
        float over = ruin.storm.Over;
        if (to < over) return;
        foreach (var b in ruin.buildings) Morning(b, seed * 31 + b.hut.index, from - over, to - over, heard);
    }

    public static float Waits(HomeVillageRuin ruin, HomeRuined b, float at)
    {
        int before = 0;
        foreach (var o in ruin.buildings)
        {
            if (o == b) break;
            if (Mathf.Abs(o.goesAt - at) < Together || Mathf.Abs(o.worseAt - at) < Together) before++;
        }
        return before * Apart;
    }

    static void Heard(HomeHut h, int seed, HomeLeft was, HomeLeft left, float waits, List<HeardThing> heard)
    {
        foreach (var (name, after) in Goes(was, left, h.walls == HomeWalls.Open)) heard.Add(new HeardThing { name = name, at = Roof(h, h.eaves), loud = 0.85f + 0.15f * Seeded.Unit(seed, h.index, 7223), pitch = Pitch(h, seed), late = waits + after });
    }

    static void Morning(HomeRuined b, int own, float from, float to, List<HeardThing> heard)
    {
        if (b.left <= HomeLeft.Torn && to < DripsFor)
        {
            float every = Mathf.Lerp(DripsEvery, DripsSlowTo, Mathf.Floor(to / DripsFor * 6f) / 6f);
            if (Uneven.Between(own, from, to, every, 0.9f, out long n))
            {
                float a = Uneven.Of(own, n, 3) * Mathf.PI * 2f;
                var eave = Roof(b.hut, 0.1f) + new Vector3(Mathf.Cos(a) * b.hut.wide, 0f, Mathf.Sin(a) * b.hut.deep) * 0.55f;
                heard.Add(new HeardThing { name = HeardHere.Drips, at = eave, loud = 0.5f + 0.5f * Uneven.Of(own, n, 1), pitch = 0.8f + 0.5f * Uneven.Of(own, n, 2) });
            }
        }
        if (b.left >= HomeLeft.Bare && Uneven.Between(own + 977, from, to, SettlesEvery, 0.9f, out long m)) heard.Add(new HeardThing { name = HeardHere.Settles, at = Roof(b.hut, 0.3f), loud = 0.6f + 0.4f * Uneven.Of(own, m, 1), pitch = 0.85f + 0.3f * Uneven.Of(own, m, 2) });
    }
}
