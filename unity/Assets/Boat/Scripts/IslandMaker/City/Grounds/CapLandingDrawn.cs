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

    public static readonly Place[] Places =
    {
        new(CapLanding.Key, () => CapLanding.Settlement(Plan), Drawn, new PlaceKit(CapLandingKit.Kinds, CapLandingKit.Make, CapLandingKit.Said, CapLandingKit.Features)) { glows = new PlaceGlow[] { new(CapGrowth.Lantern, 0.5f), new(CapGrowth.Moss, 0.36f, 0.55f) } },
    };

    public static ITestGround Drawn() => new WorkedGround(CapLanding.Key, new CapLandingGround(Trodden), _ => Array.Empty<EarthPad>(), null, (_, h) => QuarterPieces.Village(TestGroundVillages.Plan(CapLanding.Key), h, CapLanding.Key), null, null, null, _ => Floors(), null, null);

    static readonly Lazy<WornLines> trod = new(() => new WornLines(Plan.ways.Where(w => w.kind != CapWay.Quay).Select(w => (w.line, w.half * (w.kind is CapWay.Street or CapWay.Ring ? 0.8f : 0.9f)))));

    static float Trodden(float x, float z)
    {
        float market = Mathf.Clamp01((CapLanding.MarketReach - Vector2.Distance(new Vector2(x, z), CapLanding.MarketAt) + 1.5f * TestGround.Noise(x / 3f, z / 3f, 8221)) / 2f), square = Mathf.Clamp01((9f - Vector2.Distance(new Vector2(x, z), CapLanding.Square) + 1.5f * TestGround.Noise(x / 3f, z / 3f, 8221)) / 2.5f);
        return Mathf.Max(trod.Value.Worn(x, z), 0.85f * Mathf.Max(market, square));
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
                float reach = round > 0f ? round : Mathf.Pow(Mathf.Pow(Mathf.Abs(c) / (b.wide * 0.5f - 1.15f), 2.5f) + Mathf.Pow(Mathf.Abs(s) / (b.deep * 0.5f - 1.15f), 2.5f), -0.4f);
                line[k] = b.at + b.Across * (c * reach) + b.front * (s * reach);
            }
            yield return (line, b.floor);
        }
    }
}
