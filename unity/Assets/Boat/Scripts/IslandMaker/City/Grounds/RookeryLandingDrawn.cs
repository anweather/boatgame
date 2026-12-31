using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The rookery landing as a test ground to picture: its bare ground worn where the plan's ways are trodden, cut down to each floor where a room goes into the rock, and the settlement drawn on it.
public static class RookeryLandingDrawn
{
    public static readonly MadePlace[] Places =
    {
        new MadePlace(RookeryLanding.Key, RookeryLanding.Settlement, Drawn, new PlaceKit(RookeryLandingKit.Kinds, RookeryLandingKit.Make, RookeryLandingKit.Said, RookeryLandingKit.Features)) { heights = () => RookeryLanding.Plan.ways.Select(w => (w.name, w.line, w.halves.Min())), glows = new PlaceGlow[] { new(CityLooks.LampFlame, 1.1f), new(CityLooks.OilPane, 0.55f), new(CityLooks.Ember, 0.1f, burns: true) } }.Peopled(true),
    };

    static readonly bool painted = RookeryFacePaint.Hand();

    public static ITestGround Drawn() => new WorkedGround(RookeryLanding.Key, new RookeryLandingGround(Trodden), _ => Array.Empty<EarthPad>(), null, (_, h) => QuarterPieces.Village(TestGroundVillages.Plan(RookeryLanding.Key), h, RookeryLanding.Key), null, null, null, _ => Floors(), null, null);

    static readonly Lazy<WornLines> trod = new(() => new WornLines(RookeryLanding.Plan.ways.Where(w => w.kind is RookWay.Street or RookWay.Path or RookWay.Lane or RookWay.Door && w.line[0].y < 5f).Select(w => (w.line.Select(RookeryLanding.Flat).ToArray(), w.Widest * 0.9f))));

    static float Trodden(float x, float z) => trod.Value.Worn(x, z);

    static IEnumerable<(Vector2[] line, float floor)> Floors()
    {
        foreach (var b in RookeryLanding.Plan.buildings)
        {
            bool hut = b.kit == RookeryLandingKit.NestHut;
            float x = b.wide * 0.5f - (hut ? 0.4f : 0.05f), z0 = hut ? 0.75f : 0.65f, z1 = b.deep + (hut ? -0.75f : 0.6f);
            Vector2 P(float a, float z) => b.at + b.Across * a + b.front * (b.deep * 0.5f - z);
            yield return (new[] { P(-x, z0), P(x, z0), P(x, z1), P(-x, z1) }, b.floor);
        }
    }
}
