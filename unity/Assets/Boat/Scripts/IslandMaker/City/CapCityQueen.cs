using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The queen cap of a whole city (#1794): she of the cap landing (CapLandingKit.QueenHall), made for a view that holds a city: the same stem as broad as a house, moss up her walls, a deck where the bridges come in and a gallery under her gills, her stairs winding from the one to the other, and in her foot the hall, one round room one walks into from her yard. She stands straight and is told from her own middle, so that where she is walked and where she is drawn are the same sums whichever way her door looks.
public static partial class CapLandingKit
{
    public const float QueensRoom = 6.6f, QueensDoor = 1.5f;
    const float CityFlare = 0.8f, CityBend = 7f;

    public static (Vector3 at, float round) QueenRoundAt(float up) => (new Vector3(0f, up, 0f), QueenRound * (1.05f + CityFlare * Mathf.Pow(1f - Mathf.Clamp01(up / QueenHigh), CityBend)));

    public static (float from, float to) QueensWell(float head, float from, float to) => Opening(QueenRoundAt, from, to, head, 1f);

    public static IEnumerable<(Vector3 tread, float turn, float round)> QueensSteps(float head, float from, float to) =>
        Rounds(QueenRoundAt, from, to, head, 1f).Select(q => (q.at + new Vector3(Mathf.Cos(q.turn), 0f, Mathf.Sin(q.turn)) * (q.round + 0.5f * StepOut), q.turn, q.round));

    public static KitRecipe CityQueen(float door, float deck, float gallery, float deckWide, float galleryWide, float head, float[] ways, int seed, Func<Vector2, float> ground)
    {
        var r = new KitRecipe(CapKitId, "queen cap hall", BuildingRole.Great, true, 1f, 1f, seed) { floor = FloorTop };
        var g = new Grown(r);
        var w = new WallForm { at = Vector3.zero, across = QueenRound, deep = QueenRound, square = 2f, low = 0f, high = QueenHigh, thick = 0.7f, belly = 0.02f, flare = CityFlare, bend = CityBend, number = seed, sides = 36, rows = 16, look = Flesh, inside = Flesh, insideFoot = CityLooks.CapFoot };
        var holes = new List<WallHole> { new() { angle = door, half = QueensDoor, low = 0f, high = 3.7f, frame = Tuff } };
        g.shown = GrownShown.Whole;
        CapGrowth.Wall(g, w, holes);
        g.shown = GrownShown.Plain;
        CapGrowth.Stem(g, new StemForm { foot = Vector3.zero, top = Vector3.up * QueenHigh, round = QueenRound, waist = QueenRound, spread = 0.7f, number = seed + 2, sides = 14, rings = 7 });
        g.shown = GrownShown.Always;
        float down = 0.3f;
        for (int k = 0; k < 16; k++) down = Mathf.Max(down, 0.3f - ground(new Vector2(Mathf.Cos(k * 0.3927f), Mathf.Sin(k * 0.3927f)) * QueenRound * 1.85f));
        g.Tube(new[] { Vector3.up * -down, Vector3.up * -0.01f }, _ => QueenRound * 1.88f, 28, (_, _) => Tuff);
        for (int k = 0; k < 14; k++)
        {
            float a = door + 0.42f + (Round - 0.84f) * (k + 0.5f * U(seed, k, 7152)) / 14f, tall = 3.5f + 6f * U(seed, k, 7153);
            if (k % 2 == 0)
            {
                g.shown = GrownShown.Whole;
                CapGrowth.MossUp(g, w, a, 0.06f, 1.1f, tall, seed + k);
                g.shown = GrownShown.Always;
            }
            r.Glow(SolidShape.Box, Moss, CapGrowth.OnWall(w, a, tall * 0.5f, 0.35f), new Vector3(0.6f, tall, 0.2f), Quaternion.Euler(0f, 90f - a * Mathf.Rad2Deg, 0f));
        }
        for (int k = 0; k < 9; k++)
        {
            float a = door + 0.6f + (Round - 1.2f) * k / 8f, y = 2.4f + 0.9f * U(seed, k, 7151);
            r.Glow(SolidShape.Dome, Lantern, CapGrowth.OnWall(w, a, y, 0.1f), Vector3.one * 0.9f, Quaternion.identity);
        }
        var top = Vector3.up * QueenHigh;
        var c = new CapForm { at = top - Vector3.up * 5.6f, reach = QueenReach, high = 17f, droop = 4f, inner = QueenRound * 0.8f, tilt = new Vector2(0.07f, 0.03f), number = seed + 1, sides = 64, rings = 14, gills = 100 };
        g.shown = GrownShown.Whole;
        CapGrowth.Cap(g, c);
        CapGrowth.Flakes(g, c, 30, CityLooks.CapRim, 1.3f);
        g.shown = GrownShown.Plain;
        (c.sides, c.rings, c.gills) = (30, 7, 0);
        CapGrowth.Cap(g, c);
        g.shown = GrownShown.Always;
        r.canopies.Add(new KitCanopy(c.at, QueenReach));
        g.thrifty = true;
        CapGrowth.Skirt(g, new StemForm { foot = Vector3.zero, top = top, round = QueenRound, waist = QueenRound, number = seed + 2 }, 0.875f, 4f, 2.1f, 36);
        var (at, round) = QueenRoundAt(deck);
        Landing(g, r, at, round, deckWide, seed + 4, ways, QueensWell(head, 0f, deck), CityDeckSides);
        (at, round) = QueenRoundAt(gallery);
        Landing(g, r, at, round, galleryWide, seed + 6, null, QueensWell(head, deck, gallery), CityDeckSides);
        Spiral(g, r, QueenRoundAt, deck, gallery, head, 1f);
        Spiral(g, r, QueenRoundAt, 0f, deck, head, 1f);
        g.thrifty = false;
        TheHall(r, g, door);
        r.Block(SolidShape.Round, Flesh, new Vector3(-QueenRound, 0f, -QueenRound), new Vector3(QueenRound, QueenHigh, QueenRound));
        r.Block(SolidShape.Dome, CityLooks.CapSkin, new Vector3(-QueenReach, QueenHigh - 8f, -QueenReach), new Vector3(QueenReach, QueenHigh + 11f, QueenReach));
        return r;
    }

    static void TheHall(KitRecipe r, Grown g, float door)
    {
        var way = new Vector3(Mathf.Cos(door), 0f, Mathf.Sin(door));
        g.Tube(new[] { Vector3.up * -0.02f, Vector3.up * FloorTop }, _ => QueensRoom + 0.4f, 24, (_, _) => Lilac);
        r.Add(SolidShape.Box, Tuff, way * ((QueensRoom + QueenRoundAt(1f).round * CityAboveSolids.QueensSill) * 0.5f) + Vector3.up * (FloorTop - 0.13f), new Vector3(QueenRoundAt(1f).round * CityAboveSolids.QueensSill - QueensRoom + 0.3f, 0.26f, QueensDoor * 2f + 0.6f), Quaternion.Euler(0f, -door * Mathf.Rad2Deg, 0f));
        g.within = true;
        g.Tube(new[] { Vector3.up * 5.4f, Vector3.up * 5.6f }, _ => QueensRoom + 0.4f, 24, (_, _) => CityLooks.CapGill);
        g.within = false;
        for (int k = 0; k < 9; k++)
        {
            float a = door + Round * (k + 1f) / 10f;
            CapGrowth.Puffball(g, new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * (QueensRoom - 0.7f) + Vector3.up * (FloorTop + 0.2f), 0.34f, k);
        }
        CapGrowth.Little(g, Vector3.up * FloorTop, 2.6f, 0.9f, 5, Lantern);
        r.Glow(SolidShape.Dome, Lantern, Vector3.up * 2.4f, Vector3.one * 1.5f, Quaternion.identity);
        foreach (float side in new[] { -0.36f, 0.36f }) Lamp(r, g, new Vector3(Mathf.Cos(door + side), 0f, Mathf.Sin(door + side)) * (QueenRoundAt(3.9f).round + 0.3f) + Vector3.up * 3.9f, 0.9f, 0.34f);
    }

    public const int CityDeckSides = 40;
    const string CapKitId = "cap";
}
