using System.Collections.Generic;
using UnityEngine;

// The near isle's palms (#1571, D61): the isles' own growth's, less those that would stand in the village's ways, works, homes, the hill before the tern or its finds (Clear), and those people planted along the rope walk and between the homes (Planted: place in the village's frame, height, the way it leans from the village's north). None bears a nut: the isle buys coconuts because it has none.
public static class NearIslePalms
{
    public const float Sink = 0.15f, WalkHigh = 8.4f, WalkHigher = 1.8f, PlantedLean = 0.09f;
    const int Salt = 8463;

    static readonly (float u, float v, float high, float turn)[] byTheHomes =
    {
        (-13.5f, 27.5f, 8.8f, 20f), (-15.6f, 29.4f, 7.2f, 330f), (23.4f, 26.5f, 9.2f, 40f), (25.4f, 28.4f, 6.8f, 350f), (21.8f, 17.6f, 9.6f, 60f), (-22.4f, 24.8f, 9f, 300f), (29.6f, 4f, 9.4f, 30f), (31.5f, 6.3f, 7.4f, 80f), (-9.6f, -5.1f, 9.8f, 250f),
    };

    public static List<(Vector2 at, float high, float turn)> Planted()
    {
        var all = new List<(Vector2, float, float)>();
        for (int k = 0; k < NearVillageWorks.WalkPalms.Length; k++)
        {
            var at = NearVillageWorks.WalkPalms[k];
            all.Add((at, WalkHigh + WalkHigher * TestGround.Hash(k, 3, Salt), at.y < NearVillageMade.WalkV ? 0f : 180f));
        }
        foreach (var (u, v, high, turn) in byTheHomes) all.Add((new Vector2(u, v), high, turn));
        if (TrailsToViews.On) all.AddRange(NearIsleTrail.Palms());
        return all;
    }

    public static bool Clear(HomeVillagePlan plan, Vector2 foot, float height)
    {
        var at = plan.site.Local(foot);
        float lean = 1f + 0.12f * height;
        if (at.magnitude < HomeVillage.FireClear + 3f || plan.ways.Exists(w => w.Distance(foot) < w.wide * 0.5f + 1.1f)) return false;
        if (plan.huts.Exists(h => h.Outside(foot) < 2.6f) || plan.pieces.Exists(p => p.Outside(foot) < 2.5f) || plan.shore.Exists(s => s.Outside(foot) < 1.5f)) return false;
        bool In(float u0, float v0, float u1, float v1) => at.x > u0 - lean && at.x < u1 + lean && at.y > v0 - lean && at.y < v1 + lean;
        if (In(-46f, -20f, -26f, 30f) || In(26f, -23f, 58f, 4f) || In(-43f, -35f, 23f, -24f) || In(6.5f, 18f, 16.5f, 25f) || In(-7f, 5f, 8f, 46f) || In(-22f, -66f, 24f, -36f) || (at - NearVillageMade.Green).magnitude < 5f || (at - NearVillageMade.Well).magnitude < 4f) return false;
        if ((at - NearVillageMade.Summit).magnitude < 17f || TrailsToViews.On && NearIsleTrail.Bare(at, lean)) return false;
        foreach (float bearing in NearIsleFinds.Bearings)
            if ((at - NearIsleFinds.Ashore(plan, bearing, 1.2f)).magnitude < 9.5f) return false;
        return true;
    }

    public static List<PalmGroves.Palm> Of(HomeVillagePlan plan, MadeGround ground, int worldSeed)
    {
        var all = new List<PalmGroves.Palm>();
        foreach (var tile in IslandGrowth.For(NearIsle.Isle.shape, new IslandSites(), worldSeed, WorldSites.WeatherFrom(worldSeed), ground).Every())
            foreach (var p in tile.palms)
                if (Clear(plan, p.Foot, p.height)) all.Add(PalmGroves.Barren(p.foot, p.height, p.lean, p.leanTurn, p.coastal, all.Count, worldSeed));
        foreach (var (at, high, turn) in Planted())
        {
            var foot = plan.site.At(at.x, at.y);
            all.Add(PalmGroves.Barren(new Vector3(foot.x, plan.Ground(foot) - Sink, foot.y), high, high * PlantedLean, turn + plan.site.Facing, 0f, all.Count, worldSeed));
        }
        return all;
    }
}
