using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The near village as it is made to be looked at (#1571, D61; its study is on feature/near-village-made), one settlement plan (D56) on the plan NearVillage lays (its five homes, twelve people, stall, board, pans and plot where D61 has them): the homes by the home village's own recipes in this village's dress (NearVillageKit), the hammock house a crew sleeps in, what stands between them and over the isle (NearVillageWorks, NearIsleFinds, NearTern), and the ways it needs beside the plan's own. Plan is the plan being drawn, handed in with its ground by whoever knows the isle's growth (City/Game's NearIsleGround). Everything is in the village's own frame: the fire at the middle, u across, v to the sea.
public static class NearVillageMade
{
    public const string Key = NearVillage.Key, Flag = "-near-village-made", HillWay = "the hill path to the tern";
    public const int HammockHouse = -1, SightMost = 66000;
    public const float HammocksU = 11.6f, HammocksV = 21.6f, HammocksWide = 8.4f, HammocksDeep = 4.6f, WalkFrom = -42f, WalkTo = 19f, WalkV = -29.6f, StrandV = -31f, PansWay = -36.45f;
    public static readonly Vector2 Summit = new(0f, -134f), Well = new(9.4f, -0.6f), Green = new(-17.2f, -19.6f);

    public static readonly Vector2[] HillPath = { new(22.4f, -13f), new(24.1f, -21f), new(24.4f, -32f), new(31f, -43f), new(34f, -52f), new(26f, -61f), new(12f, -65f), new(6f, -79f), new(4.6f, -98f), new(2.6f, -117f), new(1.6f, -128f) };

    static HomeVillagePlan plan;
    static Func<HomeVillagePlan> from;
    static ITestGround ground;
    static Func<IEnumerable<(Vector2[] line, float wide)>> surf;
    static Func<IEnumerable<(Vector3 a, Vector3 b, Vector3 c, Color colour)>> afar;

    public static readonly MadePlace[] Places =
    {
        new(Key, () => Settlement(Plan), () => ground, new PlaceKit(NearVillageKit.Kinds, NearVillageKit.Make, b => b.household.name, b => new[] { b.household.name }))
        {
            homely = true, ready = () => ground != null, sightMost = SightMost, people = () => Plan.huts.Sum(h => h.household.People), folk = hour => NearVillageFolk.Placed(Plan, hour), still = NearVillageWorks.Waters,
            ways = () => Plan.ways.Select(w => (w.name, w.line, w.wide * 0.5f)).Append(("round the isle by the beach", NearIsleFinds.Round(Plan), 0.6f)), surf = () => surf(), afar = () => afar(),
            glows = new PlaceGlow[] { new(CityLooks.HomeFlameLow, 1.15f, burns: true), new(CityLooks.HomeFlameHigh, 0.95f, burns: true), new(CityLooks.HomeFire, 10f * FlamePaint.Burns, burns: true) },
        },
    };

    public static bool On => CommandLine.Has(Flag);

    public static HomeVillagePlan Plan => plan ??= from?.Invoke() ?? throw new InvalidOperationException("the near village has been handed no plan: NearIsleGround.Fill first");

    public static void Handed(HomeVillagePlan p)
    {
        if (plan == null && from == null) plan = p;
    }

    public static void Hand(Func<HomeVillagePlan> laid, ITestGround drawn, Func<IEnumerable<(Vector2[] line, float wide)>> breaks, Func<IEnumerable<(Vector3 a, Vector3 b, Vector3 c, Color colour)>> beyond)
    {
        from = laid;
        ground = drawn;
        surf = breaks;
        afar = beyond;
        plan = null;
    }

    public static SettlementPlan Raised(HomeVillagePlan p) => On ? Settlement(p) : NearVillage.Settlement(p);

    public static HomeVillagePlan Lay(ISettlementGround on) => WithWays(NearVillage.Lay(on));

    public static HomeVillagePlan WithWays(HomeVillagePlan p)
    {
        var s = p.site;
        Vector2 At(float u, float v) => s.At(u, v);
        HomeVillage.Lead(p, HomeWayKind.Work, "the way to the hammock house", -1, 0.9f, At(0.2f, 17.2f), At(HammocksU, HammocksV - HammocksDeep * 0.5f - 1.5f));
        HomeVillage.Lead(p, HomeWayKind.Spring, "the way to the well", -1, 0.8f, At(9.2f, 4f), At(Well.x, Well.y + 1.5f));
        HomeVillage.Lead(p, HomeWayKind.Work, "from the rope-maker's hut to the rope walk", -1, 0.9f, At(-6.6f, -4.6f), At(-8f, WalkV), At(-7.6f, -16f));
        HomeVillage.Lead(p, HomeWayKind.Work, "from the stall-keeper's door to the rope walk", -1, 0.8f, At(0.6f, -16.2f), At(6.9f, WalkV), At(6.7f, -20f));
        Line(p, HomeWayKind.Work, "the rope walk", 1.5f, new(WalkFrom, WalkV), new(-24f, WalkV), new(-10f, WalkV), new(6f, WalkV), new(12f, WalkV + 0.2f), new(17.6f, -27.7f), new(24.3f, -27.4f));
        Line(p, HomeWayKind.Work, "the pans' middle way", 1.1f, new(-25.6f, 20f), new(-31f, 19.4f), new(PansWay, 18.8f), new(PansWay, 4f), new(PansWay, -13.4f), new(PansWay, -21f), new(PansWay, WalkV));
        Line(p, HomeWayKind.Work, HillWay, 0.8f, HillPath);
        if (TrailsToViews.On) Line(p, HomeWayKind.Work, NearIsleTrail.Way, NearIsleTrail.Wide, NearIsleTrail.Path);
        Line(p, HomeWayKind.Work, "the way to the far flax", 0.8f, new(23.2f, -11.4f), new(28f, -10.1f), new(40.6f, -9.8f), new(41.4f, -14f), new(41.6f, -24f));
        return p;
    }

    static void Line(HomeVillagePlan p, HomeWayKind kind, string name, float wide, params Vector2[] through)
    {
        var line = new List<Vector2> { p.site.At(through[0].x, through[0].y) };
        for (int i = 1; i < through.Length; i++)
        {
            Vector2 a = through[Mathf.Max(0, i - 2)], b = through[i - 1], c = through[i], d = through[Mathf.Min(through.Length - 1, i + 1)];
            int n = Mathf.Max(1, Mathf.CeilToInt((c - b).magnitude / HomeVillage.WayStep));
            for (int k = 1; k <= n; k++)
            {
                float t = (float)k / n;
                var q = 0.5f * (2f * b + (c - a) * t + (2f * a - 5f * b + 4f * c - d) * (t * t) + (3f * b - a - 3f * c + d) * (t * t * t));
                q = Vector2.Lerp(Vector2.Lerp(b, c, t), q, 0.7f);
                line.Add(p.site.At(q.x, q.y));
            }
        }
        p.ways.Add(new HomeWay { kind = kind, name = name, label = name, wide = wide, worn = 0.7f, line = line.ToArray() });
    }

    public static float HammockFloor(HomeVillagePlan p)
    {
        float high = 0f;
        foreach (float u in new[] { -0.5f, 0f, 0.5f })
            foreach (float v in new[] { -0.5f, 0.5f }) high = Mathf.Max(high, p.Ground(p.site.At(HammocksU + u * HammocksWide, HammocksV + v * HammocksDeep)));
        return high + 0.32f;
    }

    public static SettlementPlan Settlement(HomeVillagePlan p)
    {
        var s = new SettlementPlan(Key);
        foreach (var h in p.huts)
            s.buildings.Add(new SettlementBuilding(h.at, h.Front, h.wide, h.deep, h.floor, h.wall, h.peak - h.eaves, CityLooks.Pandanus, CityLooks.HomeGrey, false, false, h.index,
                new SettlementHousehold("home", h.name, true, CottageTrade.Fisher, Standing.Middle, h.household.People), VillageWalling.Plank, NearVillageKit.KindOf(h)));
        s.buildings.Add(new SettlementBuilding(p.site.At(HammocksU, HammocksV), -p.site.toSea, HammocksWide, HammocksDeep, HammockFloor(p), 2.6f, 2.6f, CityLooks.Pandanus, CityLooks.HomeGrey, false, false, HammockHouse,
            new SettlementHousehold("lodging", "the hammock house", false, CottageTrade.Fisher, Standing.Middle), VillageWalling.Plank, NearVillageKit.Hammocks));
        foreach (var pad in p.pads) s.pads.Add(pad.pad);
        foreach (var w in p.ways) s.ways.Add((w.line, w.wide * 0.5f));
        s.pieces.AddRange(NearVillageWorks.Of(p));
        s.pieces.AddRange(NearIsleFinds.Of(p));
        if (TrailsToViews.On) s.pieces.AddRange(NearIsleTrail.Of(p));
        return s;
    }
}
