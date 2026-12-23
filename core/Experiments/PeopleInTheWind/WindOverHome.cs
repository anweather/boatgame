using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// How much of the storm's wind a person feels at a place on the home island, and what they could do there. The game's own sums, as the ruined village uses them (HomeVillageRuin): land roughens the wind, a hill upwind hides, a home upwind hides, and wind is less near the ground. Two the game has no sum for, the simplest honest ones: a wood hides by how many standing palms are in the strip upwind of it, and a crest quickens the wind by its height over the ground either side of it (the rule of thumb of Taylor and Lee, 1984: 1.6 times height over half-length for a round hill). A palm falls where it feels PalmStands or more, and all within 70 m of the fire as in the ruin. Feet find steps on a slope, so no more than SteepMost of it counts against their grip.
public enum OnFoot { Walk, Lean, Crawl, Blown, Sea }

public sealed class WindOverHome
{
    public const float Cell = 2f, LandCell = 8f, HomesWithin = 130f, Chest = 1.1f, WoodHides = 0.35f, WoodPalms = 4f, WoodReach = 60f, WoodWide = 8f, CrestGives = 1.6f, CrestMost = 1.6f, PalmStands = 28f, BodyWide = 0.6f, SandBelow = 2f, RockFrom = 0.5f, SteepMost = 0.15f, Edge = 24f;
    static readonly float[] CrestLooks = { 40f, 80f, 160f, 320f };

    public readonly IslandPlan island;
    public readonly HomeVillageRuin ruin;
    public readonly List<(Vector2 foot, float height)> palms;
    public readonly Vector2 from;
    public readonly int wide, high, landWide, landHigh;
    public readonly SailorInWind sailor;
    readonly float[] ground;
    readonly bool[] rock;

    public sealed class Shares
    {
        public Vector2 way;
        public float[] land;
        public Func<HomeRuined, bool> stands;
        public List<bool> up;
    }

    public WindOverHome(IslandPlan island, HomeVillageRuin ruin, List<(Vector2 foot, float height)> palms, SailorInWind sailor)
    {
        this.island = island;
        this.ruin = ruin;
        this.palms = palms;
        this.sailor = sailor;
        float x0 = float.MaxValue, x1 = float.MinValue, z0 = float.MaxValue, z1 = float.MinValue;
        for (float x = -island.half; x <= island.half; x += 10f)
            for (float z = -island.half; z <= island.half; z += 10f)
            {
                if (island.Height(island.centre + new Vector2(x, z)) <= 0f) continue;
                x0 = Mathf.Min(x0, x);
                x1 = Mathf.Max(x1, x);
                z0 = Mathf.Min(z0, z);
                z1 = Mathf.Max(z1, z);
            }
        from = island.centre + new Vector2(x0 - Edge, z0 - Edge);
        wide = (int)((x1 - x0 + 2f * Edge) / Cell);
        high = (int)((z1 - z0 + 2f * Edge) / Cell);
        landWide = (int)(wide * Cell / LandCell) + 2;
        landHigh = (int)(high * Cell / LandCell) + 2;
        ground = new float[wide * high];
        rock = new bool[wide * high];
        Parallel.For(0, high, z =>
        {
            for (int x = 0; x < wide; x++)
            {
                ground[z * wide + x] = island.Shape(At(x, z), out _, out float bare, out _);
                rock[z * wide + x] = bare > RockFrom;
            }
        });
    }

    public Vector2 At(int x, int z) => from + new Vector2((x + 0.5f) * Cell, (z + 0.5f) * Cell);

    public float GroundAt(int k) => ground[k];

    public float Ground(Vector2 p)
    {
        float x = (p.x - from.x) / Cell - 0.5f, z = (p.y - from.y) / Cell - 0.5f;
        if (x < 0f || z < 0f || x >= wide - 1 || z >= high - 1) return -5f;
        int i = (int)x, j = (int)z, k = j * wide + i;
        float a = Mathf.Lerp(ground[k], ground[k + 1], x - i), b = Mathf.Lerp(ground[k + wide], ground[k + wide + 1], x - i);
        return Mathf.Lerp(a, b, z - j);
    }

    int Index(Vector2 p) => Mathf.Clamp((int)((p.y - from.y) / Cell), 0, high - 1) * wide + Mathf.Clamp((int)((p.x - from.x) / Cell), 0, wide - 1);

    public static float ByHeight(float up) => Mathf.Pow(Mathf.Max(0.05f, up) / HomeVillageRuin.StandsHigh, 0.125f);

    public float Rough(Vector2 p, Vector2 way)
    {
        float land = 0f;
        while (land < 200f && Ground(p - way * land) > 0f) land += 4f;
        return 1f - HomeVillageRuin.RoughMost * (1f - Mathf.Exp(-land / HomeVillageRuin.Roughens));
    }

    public float Hill(Vector2 p, Vector2 way) => 1f - HomeVillageRuin.HillHides * HomeVillageRuin.HillLee(Ground, p, Ground(p) + Chest, way);

    public float Crest(Vector2 p, Vector2 way)
    {
        float here = Mathf.Max(0f, Ground(p)), most = 0f;
        foreach (float d in CrestLooks) most = Mathf.Max(most, 2f * (here - 0.5f * (Mathf.Max(0f, Ground(p - way * d)) + Mathf.Max(0f, Ground(p + way * d)))) / d);
        return Mathf.Min(CrestMost, 1f + CrestGives * most);
    }

    public float Homes(Vector2 p, Vector2 way, Func<HomeRuined, bool> stands)
    {
        float hides = 0f;
        var across = new Vector2(way.y, -way.x);
        foreach (var b in ruin.buildings)
        {
            if (!stands(b)) continue;
            var o = b.hut;
            var off = o.at - p;
            float upwind = -Vector2.Dot(off, way), reach = HomeVillageRuin.HomesReach * Mathf.Max(1f, o.floor + o.peak - o.groundLow);
            if (upwind <= 0f || upwind >= reach) continue;
            float cover = Mathf.Clamp01(1.5f - Mathf.Abs(Vector2.Dot(off, across)) / (0.5f * (Mathf.Max(o.wide, o.deep) + BodyWide)));
            hides = Mathf.Max(hides, HomeVillageRuin.HomesHide * cover * (1f - upwind / reach));
        }
        return 1f - hides;
    }

    float[] Woods(Vector2 way, List<bool> up)
    {
        var many = new float[landWide * landHigh];
        var across = new Vector2(way.y, -way.x);
        for (int k = 0; k < palms.Count; k++)
        {
            if (!up[k]) continue;
            for (float d = LandCell * 0.5f; d <= WoodReach; d += LandCell)
                for (float s = -WoodWide; s <= WoodWide; s += LandCell)
                {
                    var p = (palms[k].foot + way * d + across * s - from) / LandCell;
                    int x = Mathf.RoundToInt(p.x), z = Mathf.RoundToInt(p.y);
                    if (x >= 0 && z >= 0 && x < landWide && z < landHigh) many[z * landWide + x] += 1f - d / WoodReach;
                }
        }
        for (int k = 0; k < many.Length; k++) many[k] = 1f - WoodHides * (1f - Mathf.Exp(-many[k] / WoodPalms));
        return many;
    }

    public Shares Felt(Vector2 way, List<bool> up, Func<HomeRuined, bool> stands)
    {
        var land = Woods(way, up);
        Parallel.For(0, landHigh, z =>
        {
            for (int x = 0; x < landWide; x++)
            {
                var p = from + new Vector2(x, z) * LandCell;
                land[z * landWide + x] *= ByHeight(Chest);
                if (Ground(p) > 0f) land[z * landWide + x] *= Rough(p, way) * Hill(p, way) * Crest(p, way);
            }
        });
        return new Shares { way = way, land = land, stands = stands, up = up };
    }

    public float ShareAt(Shares s, Vector2 p)
    {
        float x = Mathf.Clamp((p.x - from.x) / LandCell, 0f, landWide - 1.001f), z = Mathf.Clamp((p.y - from.y) / LandCell, 0f, landHigh - 1.001f);
        int i = (int)x, j = (int)z, k = j * landWide + i;
        float land = Mathf.Lerp(Mathf.Lerp(s.land[k], s.land[k + 1], x - i), Mathf.Lerp(s.land[k + landWide], s.land[k + landWide + 1], x - i), z - j);
        return (p - ruin.plan.site.middle).magnitude < HomesWithin ? land * Homes(p, s.way, s.stands) : land;
    }

    public List<bool> AllUp => palms.ConvertAll(_ => true);

    public float[] PalmsGo(Shares s, float strongest, float over)
    {
        var goes = new float[palms.Count];
        for (int k = 0; k < goes.Length; k++)
        {
            float strain = ShareAt(s, palms[k].foot) / ByHeight(Chest) * strongest / PalmStands;
            bool byTheFire = (palms[k].foot - ruin.plan.site.middle).magnitude < HomeVillageRuin.PalmsWithin;
            goes[k] = strain >= 1f ? over * 0.5f / (strain * strain) : byTheFire ? over * 0.5f : float.PositiveInfinity;
        }
        return goes;
    }

    public WindOnSailor On(Vector2 p, Vector2 way, float share, in StormMoment m, bool wet, WindStance stance, WindHold hold = WindHold.Nothing)
    {
        float up = Ground(p + way * 2f), down = Ground(p - way * 2f);
        var across = new Vector2(way.y, -way.x) * 2f;
        float rise = Mathf.Clamp((up - down) / 4f, -SteepMost, SteepMost), side = (Ground(p + across) - Ground(p - across)) / 4f, steady = m.speed * share;
        return new WindOnSailor { steady = steady, gust = steady * m.Gust, lull = steady * m.Lull, rise = rise, steep = Mathf.Min(SteepMost, Mathf.Sqrt(rise * rise + side * side)), ground = Under(p), wet = wet, stance = stance, hold = hold };
    }

    public WindGround Under(Vector2 p)
    {
        int k = Index(p);
        return rock[k] ? WindGround.Rock : ground[k] < SandBelow ? WindGround.Sand : WindGround.Grass;
    }

    public OnFoot Could(Vector2 p, Shares s, in StormMoment m, bool wet, float sea) =>
        Ground(p) <= Mathf.Max(0f, sea) ? OnFoot.Sea : Could(On(p, s.way, ShareAt(s, p), m, wet, WindStance.Upright));

    public OnFoot Could(WindOnSailor w)
    {
        if (sailor.Says(w).does == WindDoes.Stands) return OnFoot.Walk;
        w.stance = WindStance.Leaning;
        if (sailor.Says(w).KeepsFeet) return OnFoot.Lean;
        w.stance = WindStance.Crawling;
        return sailor.Says(w).KeepsFeet ? OnFoot.Crawl : OnFoot.Blown;
    }
}
