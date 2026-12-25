using System;
using UnityEngine;
using static RookeryParts;

// The rookery landing's rope lift and its car (RookeryLandingKit).
public static class RookeryLiftKit
{
    public static void Lift(KitRecipe r, Grown g, SettlementBuilding h, Func<Vector2, float> ground)
    {
        var f = RookeryLandingKit.Front(h, 0.75f);
        f.square = 5f;
        float middle = h.wide * 0.5f, drop = h.rise, out_ = RookeryParts.Rock - LiftOut(h);
        var door = new FrontHole(middle, 0f, 1.5f, 2.2f, true);
        f.holes.Add(door);
        RookeryParts.Wall(r, g, f, RookeryLandingKit.Lowest(h, ground));
        RookeryParts.Jambs(r, f, door, 0.4f);
        RookeryParts.Brow(r, g, f, 0.5f, 0.6f, h.seed + 11);
        RookeryLandingKit.DoorSteps(r, f, door, ground);
        float back = h.deep - 0.25f;
        RookeryLandingKit.Rooms(r, g, h, f, 0.5f, h.wide - 0.5f, back, false, 2.65f);
        RookeryLandingKit.Entered(r, f, door, 1.6f, h.wide - 1.6f, back - 1.35f, RookeryLandingKit.LeafOf(h), true);
        float top = RookeryLandingKit.LiftHigh, edge = out_ + 2.1f, tip = out_;
        var head = new Vector3(middle, top, tip);
        foreach (float s in new[] { -1f, 1f })
        {
            Vector3 footOut = new(middle + s * 1.75f, Mathf.Max(-0.5f, ground(new Vector2(middle + s * 1.75f, edge))) - 0.3f, edge), kneeIn = new(middle + s * 1.35f, f.high + 0.3f, RookeryParts.Rock - 0.2f), peak = new(middle + s * 0.42f, top + 0.25f, tip - 0.35f);
            RookeryParts.Pole(g, footOut, peak, 0.13f, h.seed + (int)s);
            RookeryParts.Pole(g, footOut + new Vector3(s * 0.12f, 0f, 0.5f), new Vector3(middle + s * 0.8f, top - 0.5f, edge - 0.2f), 0.1f, h.seed + 3 + (int)s);
            RookeryParts.Pole(g, kneeIn, peak + new Vector3(0f, -0.15f, 0.5f), 0.1f, h.seed + 5 + (int)s);
            RookeryParts.Pole(g, Vector3.Lerp(footOut, peak, 0.45f), Vector3.Lerp(kneeIn, peak, 0.45f), 0.06f, h.seed + 7);
            RookeryParts.Lashed(g, Vector3.Lerp(footOut, peak, 0.97f), 0.17f);
        }
        foreach (float t in new[] { 0.42f, 0.7f }) RookeryParts.Pole(g, Vector3.Lerp(new Vector3(middle - 1.75f, 0f, edge), new Vector3(middle - 0.42f, top, tip), t) - Vector3.right * 0.3f, Vector3.Lerp(new Vector3(middle + 1.75f, 0f, edge), new Vector3(middle + 0.42f, top, tip), t) + Vector3.right * 0.3f, 0.07f, h.seed + 9);
        RookeryParts.Pole(g, new Vector3(middle - 0.85f, top, tip), new Vector3(middle + 0.85f, top, tip), 0.11f, h.seed + 12);
        g.Tube(new[] { head + new Vector3(-0.12f, -0.12f, 0f), head + new Vector3(0.12f, -0.12f, 0f) }, _ => 0.34f, 12, (_, _) => CityLooks.OldPlank);
        g.Tube(new[] { head + new Vector3(-0.05f, -0.12f, 0f), head + new Vector3(0.05f, -0.12f, 0f) }, _ => 0.37f, 12, (_, _) => Yolk);
        var drum = new Vector3(middle, 0.95f, f.Z(middle, 1f) - 1.15f);
        RookeryParts.Line(g, head + new Vector3(0f, 0.2f, 0.3f), new Vector3(middle + 1.45f, 2.9f, f.Z(middle, 2f) - 0.2f), 0.1f, 0.035f, 4);
        float hang = h.lean ? drop * 0.42f : 1.2f;
        if (drum.y > 9f) hang = drop;
        RookeryParts.Line(g, head - new Vector3(0.18f, 0.12f, 0.34f), head - new Vector3(0.18f, hang + top - 1.9f, 0.34f), 0f, 0.035f, 1);
        RookeryParts.Line(g, head + new Vector3(0.18f, -0.12f, -0.34f), head + new Vector3(0.18f, -drop - top + 0.6f, -0.34f), 0f, 0.03f, 1);
        Car(g, new Vector3(middle, 0f - hang, tip - 0.34f), h.seed);
        for (int k = 0; k < 3; k++)
        {
            float t = 0.35f + 0.25f * k;
            RookeryParts.Hung(g, head + new Vector3(0.75f - 0.5f * k, 0.05f, 0f), head + new Vector3(0.35f - 0.5f * k, 0.05f, 0f), 0.55f + 0.2f * t, k == 1 ? Yolk : RookeryParts.Feather, h.seed + k);
        }
        RookeryParts.OilBowl(r, g, f.At(middle - 1.2f, 1.75f, 0.2f), 0.12f, 0.9f);
        RookeryBirds.Standing(g, new Vector3(middle + 0.75f, top + 0.1f, tip), 150f, 0.85f, h.seed);
    }

    public static float LiftOut(SettlementBuilding h) => h.lean ? 5.9f : 7.1f;

    public static void Car(Grown g, Vector3 at, int seed)
    {
        const int sides = 14;
        g.Tube(new[] { at, at + Vector3.up * 0.06f, at + Vector3.up * 0.5f, at + Vector3.up * 1.02f }, t => 0.62f + 0.2f * t, sides, (i, j) => (i + j) % 2 == 0 ? Scrub : CityLooks.Plait, null, false);
        g.Sheet(sides, 1, (i, j) => at + new Vector3(j * 0.66f * Mathf.Cos(2f * Mathf.PI * i / sides), 0.12f, j * 0.66f * Mathf.Sin(2f * Mathf.PI * i / sides)), (_, _) => CityLooks.OldPlait, true);
        g.Tube(Ring(at + Vector3.up * 1.03f, 0.84f), _ => 0.05f, 6, (_, _) => Scrub, null, false);
        g.Tube(Ring(at + Vector3.up * 0.55f, 0.76f), _ => 0.035f, 5, (_, _) => Yolk, null, false);
        for (int k = 0; k < 4; k++)
        {
            float a = Mathf.PI * (0.25f + 0.5f * k);
            RookeryParts.Line(g, at + new Vector3(0.82f * Mathf.Cos(a), 1.03f, 0.82f * Mathf.Sin(a)), at + new Vector3(0f, 2.55f, 0f), 0f, 0.025f, 1);
        }
        RookeryParts.Basket(g, at + new Vector3(0.25f, 0.13f, 0.1f), 0.42f, seed);
    }

    static Vector3[] Ring(Vector3 at, float round)
    {
        var path = new Vector3[17];
        for (int k = 0; k <= 16; k++) path[k] = at + new Vector3(round * Mathf.Cos(Mathf.PI * k / 8f), 0f, round * Mathf.Sin(Mathf.PI * k / 8f));
        return path;
    }
}
