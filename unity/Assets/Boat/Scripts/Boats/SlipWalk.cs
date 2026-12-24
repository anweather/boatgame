using System.Collections.Generic;
using UnityEngine;

// What a body meets at the crew's ship on her slip (-ship-on-the-slip, #1655): every board, ramp and step one walks on and every timber one cannot walk through, as plain boxes in the slip's frame, by how far she is built. From the street one goes up the two ramps to the staging, in by the gap in her side while she is ribs and planks and down a ramp to the boards along her keel, or, once she is decked, up two steps to her gangway and about her decks. On handles a box as ground or as a wall for a walker without Unity; the game makes a collider of each.
public readonly struct SlipSolid
{
    public readonly string name;
    public readonly Vector3 at, size;
    public readonly Quaternion turn;
    public readonly bool floor;

    public SlipSolid(string name, Vector3 at, Vector3 size, Quaternion turn, bool floor)
    {
        this.name = name;
        this.at = at;
        this.size = size;
        this.turn = turn;
        this.floor = floor;
    }

    public float? TopAt(float x, float z)
    {
        Vector3 up = turn * Vector3.up, foot = at + up * (size.y * 0.5f);
        if (up.y < 0.4f) return null;
        float y = foot.y - (up.x * (x - foot.x) + up.z * (z - foot.z)) / up.y;
        var p = Quaternion.Inverse(turn) * (new Vector3(x, y, z) - at);
        return Mathf.Abs(p.x) <= size.x * 0.5f + 0.01f && Mathf.Abs(p.z) <= size.z * 0.5f + 0.01f ? y : null;
    }

    public bool Holds(Vector3 p, float round)
    {
        var q = Quaternion.Inverse(turn) * (p - at);
        return Mathf.Abs(q.x) < size.x * 0.5f + round && Mathf.Abs(q.y) < size.y * 0.5f && Mathf.Abs(q.z) < size.z * 0.5f + round;
    }
}

public static class SlipWalk
{
    const float G = SlipYard.G;

    public static List<SlipSolid> Of(ShipDress d, bool launching = false)
    {
        var all = new List<SlipSolid>();
        void Floor(string name, float x0, float x1, float z0, float z1, float y) => all.Add(new SlipSolid(name, new Vector3((x0 + x1) * 0.5f, y - 0.06f, (z0 + z1) * 0.5f), new Vector3(Mathf.Abs(x1 - x0), 0.12f, Mathf.Abs(z1 - z0)), Quaternion.identity, true));
        void Slope(string name, Vector3 a, Vector3 b, float wide)
        {
            var turn = Quaternion.LookRotation((b - a).normalized, Vector3.up);
            all.Add(new SlipSolid(name, (a + b) * 0.5f - turn * Vector3.up * 0.06f, new Vector3(wide, 0.12f, (b - a).magnitude + 0.1f), turn, true));
        }
        void Wall(string name, Vector3 at, Vector3 size, Quaternion? turn = null) => all.Add(new SlipSolid(name, at, size, turn ?? Quaternion.identity, false));
        Floor("the loft's floor", SlipYard.Loft.x - SlipYard.LoftWide * 0.5f, SlipYard.Loft.x + SlipYard.LoftWide * 0.5f, SlipYard.Loft.z - SlipYard.LoftLong * 0.5f, SlipYard.Loft.z + SlipYard.LoftLong * 0.5f, G + 0.14f);
        Wall("the wright's bench", SlipYard.Bench + Vector3.up * SlipYard.BenchHigh * 0.5f, new Vector3(2.2f, SlipYard.BenchHigh, 0.76f));
        Wall("the steam box", SlipYard.Steam + Vector3.up * 0.75f, new Vector3(1f, 1.5f, SlipYard.SteamLong));
        Wall("the tar kettle", SlipYard.Kettle + Vector3.up * 0.4f, new Vector3(1f, 0.8f, 1f));
        foreach (float s in new[] { -1f, 1f }) Wall("a leg of the crane", new Vector3(s * (SlipYard.LegsOut - 0.15f), G + 1.2f, SlipYard.CraneAt(d) + 0.03f), new Vector3(0.45f, 2.4f, 0.45f));
        foreach (float z in SlipYard.BlocksAt()) Wall("a keel block", new Vector3(0f, (G + SlipYard.BlockTop(d, z)) * 0.5f, z), new Vector3(1f, SlipYard.BlockTop(d, z) - G, 0.36f));
        if (d.unlaid) return all;
        if (d.stage >= ShipStage.Ribs || d.done > 2) Staging(d, launching, Floor, Slope);
        if (launching) return all;
        for (int k = 0; k < 7; k++)
        {
            float z = -9f + 3f * k, under = SlipYard.KeelUnder(z);
            Wall("her keel", new Vector3(0f, under + 0.3f, z), new Vector3(0.3f, 0.6f, 3f));
        }
        Wall("her stem", new Vector3(0f, -1f, 13.2f), new Vector3(0.36f, 6f, 1f), Quaternion.Euler(-18f, 0f, 0f));
        Wall("her stern post", new Vector3(0f, -2.2f, ShipPlan.Stern - 0.1f), new Vector3(0.36f, 5f, 0.4f));
        if (d.stage < ShipStage.Ribs) return all;
        Sides(d, Wall);
        bool inside = d.stage == ShipStage.Ribs || d.stage == ShipStage.Planks && d.done < 3;
        if (inside)
        {
            Floor("the boards along her keel", -SlipShip.WalkHalf, SlipShip.WalkHalf, -9.6f, 8.6f, SlipShip.WalkHigh);
            Floor("the boards in at her side", -4.75f, -1.2f, SlipGrowth.WayInAt - 0.57f, SlipGrowth.WayInAt + 0.57f, SlipShip.LandingHigh);
            Slope("the ramp down inside her", SlipShip.RampTop, SlipShip.RampFoot, 0.8f);
            return all;
        }
        if (d.stage == ShipStage.Planks)
        {
            Floor("the boards in at her side", -4.75f, -3.1f, SlipGrowth.WayInAt - 0.57f, SlipGrowth.WayInAt + 0.57f, SlipShip.LandingHigh);
            Decks(ShipPlan.Deck.Main, ShipPlan.Break, ShipPlan.Forecastle, Floor);
            return all;
        }
        foreach (var (x0, x1, up) in SlipYard.BrowSteps) Floor("a step to her gangway", -x1, -x0, SlipGrowth.WayInAt - 0.45f, SlipGrowth.WayInAt + 0.45f, SlipYard.Upper + up);
        Floor("her gangway", -3.45f, -3f, SlipGrowth.WayInAt - 0.45f, SlipGrowth.WayInAt + 0.45f, ShipParts.SideTop(ShipPlan.GangwayPort) - 0.12f);
        foreach (var f in ShipParts.Floors)
            if (!f.Round) Decks(f.deck, f.aft, f.fore, Floor);
        foreach (var s in ShipPlan.Stairs) Slope(s.name, s.foot + Vector3.up * s.Rise * 0.5f, s.head, s.width);
        foreach (var w in ShipParts.Walls)
        {
            if ((w.b - w.a).magnitude < 0.02f) continue;
            var mid = (w.a + w.b) * 0.5f;
            var along = w.b - w.a;
            Wall(w.name, new Vector3(mid.x, (w.bottom + w.top) * 0.5f, mid.y), new Vector3(0.08f, w.top - w.bottom, along.magnitude), Quaternion.LookRotation(new Vector3(along.x, 0f, along.y).normalized, Vector3.up));
        }
        for (int m = 0; m < ShipPlan.Masts.Length; m++)
            if (SlipGrowth.Up(d, m)) Wall(ShipPlan.Masts[m].name, new Vector3(0f, ShipPlan.Masts[m].z > 0f ? 2f : 2f, ShipPlan.Masts[m].z), new Vector3(0.6f, 9f, 0.6f));
        return all;
    }

    static void Decks(ShipPlan.Deck deck, float from, float to, System.Action<string, float, float, float, float, float> floor)
    {
        foreach (var f in ShipParts.Floors)
        {
            if (f.deck != deck || f.Round) continue;
            const float step = 1f;
            for (float a = Mathf.Max(from, f.aft); a < Mathf.Min(to, f.fore) - 0.01f;)
            {
                float b = Mathf.Min(a + step, Mathf.Min(to, f.fore));
                foreach (var h in f.holes) foreach (float e in new[] { h.zMin, h.zMax }) if (e > a + 0.01f && e < b) b = e;
                float half = Mathf.Min(f.HalfAt(a + 0.001f), f.HalfAt(b - 0.001f)), mid = (a + b) * 0.5f, at = -half;
                foreach (var h in f.holes)
                    if (mid > h.zMin && mid < h.zMax)
                    {
                        floor(f.name, at, h.xMin, a, b, f.y);
                        at = h.xMax;
                    }
                floor(f.name, at, half, a, b, f.y);
                a = b;
            }
        }
    }

    static void Staging(ShipDress d, bool launching, System.Action<string, float, float, float, float, float> floor, System.Action<string, Vector3, Vector3, float> slope)
    {
        int bays = Mathf.RoundToInt((SlipYard.StagingTo - SlipYard.StagingFrom) / SlipYard.Bay), first = d.stage == ShipStage.SailsAndName ? SlipYard.StruckForTheLaunch : 0;
        foreach (float s in new[] { -1f, 1f })
            foreach (float y in SlipYard.HasUpper(d) ? new[] { SlipYard.Lower, SlipYard.Upper } : new[] { SlipYard.Lower })
                for (int k = first; k < bays; k++)
                    for (int half = 0; half < 2; half++)
                    {
                        float a = SlipYard.StagingFrom + SlipYard.Bay * (k + half * 0.5f), b = a + SlipYard.Bay * 0.5f, x = SlipYard.SideOf((a + b) * 0.5f);
                        floor("the staging", s * x, s * (x + SlipYard.StagingWide), a, b, y);
                    }
        float outer = SlipYard.RampOut + SlipYard.RampWide * 0.5f;
        floor("a landing", -outer, -(SlipYard.SideOf(8.7f) + 0.9f), SlipYard.HighRampFoot, SlipYard.LowRampTop, SlipYard.Lower);
        slope("the first ramp", new Vector3(-SlipYard.RampOut, SlipYard.Lower, SlipYard.LowRampTop), new Vector3(-SlipYard.RampOut, G, SlipYard.LowRampFoot), SlipYard.RampWide);
        if (!SlipYard.HasUpper(d)) return;
        slope("the second ramp", new Vector3(-SlipYard.RampOut, SlipYard.Upper, SlipYard.HighRampTop), new Vector3(-SlipYard.RampOut, SlipYard.Lower, SlipYard.HighRampFoot), SlipYard.RampWide);
        floor("a landing", -outer, -(SlipYard.SideOf(2.5f) + 0.9f), SlipYard.HighRampTop - 0.95f, SlipYard.HighRampTop, SlipYard.Upper);
    }

    public const int Lengths = 13, Highs = 6;

    static void Sides(ShipDress d, System.Action<string, Vector3, Vector3, Quaternion?> wall)
    {
        bool decked = d.Built(ShipStage.DeckAndMasts);
        for (int i = 0; i < Lengths * 2; i++)
            for (int j = 0; j < Highs; j++)
                foreach (float side in new[] { -1f, 1f })
                {
                    float a = Mathf.Lerp(-13.9f, 13.4f, i / (Lengths * 2f)), b = Mathf.Lerp(-13.9f, 13.4f, (i + 1) / (Lengths * 2f)), z = (a + b) * 0.5f, g0 = j / (float)Highs, g1 = (j + 1f) / Highs;
                    Vector3 low = ShipMadeHull.Skin(z, g0, side, -0.1f), high = ShipMadeHull.Skin(z, g1, side, -0.1f), mid = (low + high) * 0.5f;
                    if (side < 0f && Mathf.Abs(z - SlipGrowth.WayInAt) < SlipGrowth.WayInHalf + (b - a) * 0.5f && high.y > SlipGrowth.WayInFrom) continue;
                    var along = (ShipMadeHull.Skin(b, (g0 + g1) * 0.5f, side, -0.1f) - ShipMadeHull.Skin(a, (g0 + g1) * 0.5f, side, -0.1f)).normalized;
                    wall(decked ? "her side" : "her frames", mid, new Vector3(0.2f, (high - low).magnitude + 0.05f, b - a + 0.05f), Quaternion.LookRotation(along, (high - low).normalized));
                }
    }
}
