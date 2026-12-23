using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The cap landing as a test ground to picture: its bare ground worn where the plan's ways, market and square are trodden, nothing levelled, each round floor kept clear of the ground under it, and the settlement drawn on it; and the landing as a place in the one list (PlaceList).
public static class CapLandingDrawn
{
    static readonly Lazy<ISettlementGround> ground = new(() => new TestSettlementGround(new CapLandingGround(), CapLandingGround.HeightAt, new SiteMarks().Point(CapLanding.KnollMark, CapLandingGround.Knoll).Point(CapLanding.PoolMark, CapLandingGround.Pool).Field(CapLanding.InlandMark, CapLandingGround.Inland)));
    static readonly Lazy<CapLandingPlan> plan = new(() => CapLanding.Make(Ground));

    public static ISettlementGround Ground => ground.Value;
    public static CapLandingPlan Plan => plan.Value;

    static readonly Lazy<CapTown> town = new(() => new CapTown(Plan, TestGroundVillages.Plan(CapLanding.Key)));

    public static CapTown Town => town.Value;

    public static readonly MadePlace[] Places =
    {
        new(CapLanding.Key, () => CapLanding.Settlement(Plan), Drawn, new PlaceKit(CapLandingKit.Kinds, CapLandingKit.Make, CapLandingKit.Said, CapLandingKit.Features)) { dress = PersonDress.Robe, people = () => Town.homes.Sum(h => h.works.Length + h.children), ways = () => Plan.ways.Select(w => (w.name, w.line, w.half)), folk = hour => Town.Folk(hour, TestGroundVillages.Plan(CapLanding.Key)), glows = new PlaceGlow[] { new(CapGrowth.Lantern, 0.5f), new(CapGrowth.Moss, 0.36f, 0.55f), new(CityLooks.Ember, 0.1f, burns: true) }, meets = look => !look.StartsWith(CapGrowth.Moss), tall = 14.5f, body = Bodied, quay = new Vector2(300f, 106f) },
    };

    static void Bodied(PlacePerson p, PersonSkins into, float step)
    {
        var turn = Quaternion.Euler(0f, p.turn, 0f);
        foreach (var g in CapPerson.Of(CapFolk.Of(p), step).grown)
        {
            var s = into.Of(g.look, CapPerson.Colours[g.look]);
            int first = s.vertices.Count;
            foreach (var v in g.vertices) s.vertices.Add(p.at + turn * v);
            foreach (var n in g.normals) s.normals.Add(turn * n);
            foreach (int t in g.triangles) s.triangles.Add(first + t);
        }
    }

    public static ITestGround Drawn() => new WorkedGround(CapLanding.Key, new CapLandingGround(Trodden, Greened), _ => Array.Empty<EarthPad>(), null, (_, h) => QuarterPieces.Village(TestGroundVillages.Plan(CapLanding.Key), h, CapLanding.Key), null, null, null, _ => Floors(), null, null);

    static readonly Lazy<WornLines> trod = new(() => new WornLines(Plan.ways.Where(w => w.kind != CapWay.Quay).Select(w => (w.line, w.half * (w.kind is CapWay.Street or CapWay.Ring ? 0.8f : 0.9f)))));

    static float Greened(float x, float z)
    {
        float best = 0f;
        var at = new Vector2(x, z);
        foreach (var g in Plan.places)
            if (g.use == CapUse.Green) best = Mathf.Max(best, Mathf.Clamp01((g.reach + 0.6f - Vector2.Distance(g.at, at) + 0.9f * TestGround.Noise(x / 2.4f, z / 2.4f, 8223)) / 0.9f));
        return best;
    }

    static float Trodden(float x, float z)
    {
        if (Plan.OffWalls(new Vector2(x, z)) < 0.2f) return 1f;
        float market = Mathf.Clamp01((CapLanding.MarketReach - Vector2.Distance(new Vector2(x, z), CapLanding.MarketAt) + 1.5f * TestGround.Noise(x / 3f, z / 3f, 8221)) / 2f), square = Mathf.Clamp01((9f - Vector2.Distance(new Vector2(x, z), CapLanding.Square) + 1.5f * TestGround.Noise(x / 3f, z / 3f, 8221)) / 2.5f);
        float worn = Mathf.Max(trod.Value.Worn(x, z), 0.85f * Mathf.Max(market, square));
        var here = new Vector2(x, z);
        foreach (var o in Plan.places)
        {
            float wide = o.use switch { CapUse.Water => o.reach + 1.5f, CapUse.Washing => 2.4f, CapUse.Work => o.reach + 1f, CapUse.Gate => 6f, _ => 0f };
            if (wide > 0f) worn = Mathf.Max(worn, 0.9f * Mathf.Clamp01((wide - Vector2.Distance(here, o.at) + 0.9f * TestGround.Noise(x / 2f, z / 2f, 8224)) / 1.4f));
        }
        return Mathf.Max(worn, 0.9f * Mathf.Clamp01((6.4f - Vector2.Distance(here, CapLanding.DyeYard) + 0.9f * TestGround.Noise(x / 2f, z / 2f, 8224)) / 1.6f));
    }

    static IEnumerable<(Vector2[] line, float floor)> Floors()
    {
        foreach (var b in Plan.buildings)
        {
            var line = new Vector2[16];
            float round = b.kit == CapLandingKit.QueenHall ? 8.6f : 0f;
            for (int k = 0; k < 16; k++)
            {
                float a = 2f * Mathf.PI * k / 16f, c = Mathf.Cos(a), s = Mathf.Sin(a);
                float square = b.kit == CapLandingKit.RootHut ? 4.2f : 2.5f, reach = round > 0f ? round : Mathf.Pow(Mathf.Pow(Mathf.Abs(c) / (b.wide * 0.5f - (b.kit == CapLandingKit.RootHut ? 0.2f : 0.75f)), square) + Mathf.Pow(Mathf.Abs(s) / (b.deep * 0.5f - (b.kit == CapLandingKit.RootHut ? 0.3f : 0.8f)), square), -1f / square);
                line[k] = b.at + b.Across * (c * reach) + b.front * (s * reach);
            }
            yield return (line, b.floor);
        }
    }
}
