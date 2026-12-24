using System.Collections.Generic;
using UnityEngine;
using static BuiltParts;
using static ShipParts;

// The ship's decks in kit parts (ShipParts lays them in order): the floors a walker stands on, their boards round the hatch and the masts' collars, the waterways along the sides, the beams under them, the stairs with their hand rails, and the hatch's coaming.
public static class KitShipDecks
{
    const float BoardLongest = 6f, WaterwayWide = 0.3f, WaterwayThick = 0.085f, WaterwayStep = 0.012f, BeamWide = 0.18f, BeamEvery = 1f;
    const float TreadThick = 0.05f, StringerDeep = 0.25f;

    public static void Lay(KitShipLaid laid)
    {
        Decks(laid);
        Stairs(laid);
        HatchCoaming(laid);
    }

    static Floor HullFloor(string name, ShipPlan.Deck deck, float y, float aft, float fore) => new Floor
    {
        name = name,
        deck = deck,
        y = y,
        aft = aft,
        fore = fore,
        half = z => y >= HullPlan.TopAt(ShipPlan.Lines, z) ? Half(z) - ShipPlan.Wall : ShipPlan.Inside(z, y),
    };

    static void Decks(KitShipLaid laid)
    {
        var lower = HullFloor("lower deck", ShipPlan.Deck.Lower, ShipPlan.LowerDeck, ShipPlan.LowerAft, ShipPlan.LowerFore);
        var main = HullFloor("main deck", ShipPlan.Deck.Main, ShipPlan.MainDeck, ShipPlan.Stern + ShipPlan.Wall, ShipPlan.CabinEnd);
        main.holes.Add(new ShipPlan.Box(-ShipPlan.HatchHalf, ShipPlan.HatchAft, ShipPlan.HatchHalf, ShipPlan.HatchFore));
        var wheel = HullFloor("wheel deck", ShipPlan.Deck.Wheel, ShipPlan.WheelDeck, ShipPlan.Stern + ShipPlan.Wall, ShipPlan.Break);
        var fore = HullFloor("fore deck", ShipPlan.Deck.Fore, ShipPlan.ForeDeck, ShipPlan.Forecastle, ShipPlan.ForeDeckEnd);
        var nest = new Floor { name = "crow's nest", deck = ShipPlan.Deck.Nest, y = ShipPlan.NestFloor, centreZ = ShipPlan.MainMast.z, radius = ShipPlan.NestRadius, aft = ShipPlan.MainMast.z - ShipPlan.NestRadius, fore = ShipPlan.MainMast.z + ShipPlan.NestRadius };
        laid.floors.AddRange(new[] { lower, main, wheel, fore, nest });
        foreach (var f in Floors)
        {
            var collars = new List<ShipPlan.Box>();
            foreach (var m in ShipPlan.Masts)
                if (m.z > f.aft && m.z < f.fore && (f.deck == ShipPlan.Deck.Lower || f.deck == ShipPlan.Deck.Main || (f.Round && m == ShipPlan.MainMast)))
                {
                    m.RoundAt(f.y, out float at, out float across);
                    float h = CollarHalf(across);
                    var box = new ShipPlan.Box(-h, at - h, h, at + h);
                    collars.Add(box);
                    laid.Add(Kind.Collar, KitLook.Sealed, Shape.Box, new Vector3(0f, f.y - BoardThick * 0.5f + 0.01f, at), new Vector3(h * 2f, BoardThick + 0.02f, h * 2f), Quaternion.identity, m.name);
                }
            Boards(laid, f, collars);
            if (!f.Round)
            {
                Waterways(laid, f);
                BeamsUnder(laid, f);
            }
        }
    }

    static void Boards(KitShipLaid laid, Floor f, List<ShipPlan.Box> collars)
    {
        string owner = f.name;
        float widest = 0f;
        for (float z = f.aft; z <= f.fore; z += 0.1f) widest = Mathf.Max(widest, f.HalfAt(z));
        int lanes = Mathf.CeilToInt(widest / BoardPitch);
        var cutsBy = new List<ShipPlan.Box>(f.holes);
        cutsBy.AddRange(collars);
        for (int lane = -lanes; lane < lanes; lane++)
        {
            float x0 = lane * BoardPitch, x1 = x0 + BoardPitch;
            foreach (var (from, to) in RunsOf(f, x0, x1, cutsBy))
            {
                float a = SnapToCut(from, cutsBy, x0, x1, f.aft, true), b = SnapToCut(to, cutsBy, x0, x1, f.fore, false);
                float stagger = ((lane % 3) + 3) % 3 * 2f;
                var joints = new List<float> { a };
                for (float j = f.aft + stagger + BoardLongest; j < b - 0.5f; j += BoardLongest) if (j > a + 0.5f) joints.Add(j);
                joints.Add(b);
                for (int k = 0; k + 1 < joints.Count; k++)
                {
                    float s = joints[k] + (k > 0 ? BoardGap * 0.5f : 0f), e = joints[k + 1] - (k + 2 < joints.Count ? BoardGap * 0.5f : 0f);
                    if (e - s < 0.02f) continue;
                    laid.Add(Kind.Board, KitLook.WornPlank, Shape.Box, new Vector3((x0 + x1) * 0.5f, f.y - BoardThick * 0.5f, (s + e) * 0.5f), new Vector3(BoardPitch - BoardGap, BoardThick, e - s), Quaternion.identity, owner);
                }
            }
        }
    }

    static List<(float from, float to)> RunsOf(Floor f, float x0, float x1, List<ShipPlan.Box> cutsBy)
    {
        const float dz = 0.01f;
        float inner = Mathf.Min(Mathf.Abs(x0), Mathf.Abs(x1)), outer = Mathf.Max(Mathf.Abs(x0), Mathf.Abs(x1)), runFrom = float.NaN;
        var runs = new List<(float from, float to)>();
        for (float z = f.aft; z <= f.fore + dz * 0.5f; z += dz)
        {
            float zc = Mathf.Min(z, f.fore), h = f.HalfAt(zc);
            bool fits = f.Round ? inner <= h : inner <= h - WaterwayWide + 0.05f && outer <= h + 0.02f;
            foreach (var c in cutsBy) if (c.zMin < zc && c.zMax > zc && c.xMin < x1 - BoardGap && c.xMax > x0 + BoardGap) fits = false;
            if (fits && float.IsNaN(runFrom)) runFrom = zc;
            if (!fits && !float.IsNaN(runFrom)) { runs.Add((runFrom, zc - dz)); runFrom = float.NaN; }
        }
        if (!float.IsNaN(runFrom)) runs.Add((runFrom, f.fore));
        return runs;
    }

    static float SnapToCut(float z, List<ShipPlan.Box> cuts, float x0, float x1, float end, bool start)
    {
        if (Mathf.Abs(z - end) < 0.015f) return end;
        foreach (var c in cuts)
        {
            if (!(c.xMin < x1 - BoardGap && c.xMax > x0 + BoardGap)) continue;
            if (start && Mathf.Abs(z - c.zMax) < 0.015f) return c.zMax;
            if (!start && Mathf.Abs(z - c.zMin) < 0.015f) return c.zMin;
        }
        return z;
    }

    static void Waterways(KitShipLaid laid, Floor f)
    {
        foreach (float side in new[] { -1f, 1f })
        {
            int piece = 0;
            foreach (var (z0, z1) in KitShipLaid.Steps(f.aft, f.fore, 0.5f))
            {
                float h0 = f.HalfAt(z0), h1 = f.HalfAt(z1);
                float mid0 = h0 - WaterwayWide * 0.5f + 0.015f, mid1 = h1 - WaterwayWide * 0.5f + 0.015f;
                float thick = WaterwayThick - (piece % 2) * WaterwayStep, lower = (piece++ % 2) * WaterwayStep * 0.5f;
                var a = new Vector3(side * mid0, f.y - thick * 0.5f + 0.01f - lower, z0);
                var b = new Vector3(side * mid1, f.y - thick * 0.5f + 0.01f - lower, z1);
                var way = (b - a).normalized;
                float stretch = 0.02f + (WaterwayWide + 0.03f) * Mathf.Abs(mid1 - mid0) / Mathf.Max(z1 - z0, 1e-3f);
                laid.Add(Kind.Waterway, KitLook.Sealed, Shape.Box, (a + b) * 0.5f, new Vector3(WaterwayWide + 0.03f, thick, (b - a).magnitude + stretch), Quaternion.LookRotation(way, Vector3.up), f.name);
            }
        }
    }

    static void BeamsUnder(KitShipLaid laid, Floor f)
    {
        foreach (var (z0, _) in KitShipLaid.Steps(f.aft + 0.3f, f.fore - 0.3f, BeamEvery))
        {
            float z = z0, half = f.HalfAt(z), y = f.y - BoardThick - BeamHigh * 0.5f;
            var cuts = new List<(float, float)>();
            foreach (var h in f.holes) if (z > h.zMin - BeamWide && z < h.zMax + BeamWide) cuts.Add((h.xMin, h.xMax));
            foreach (var m in ShipPlan.Masts) if (Mathf.Abs(z - m.z) < m.diameter * 0.5f + BeamWide) cuts.Add((-m.diameter * 0.5f - 0.02f, m.diameter * 0.5f + 0.02f));
            float at = -half;
            cuts.Sort();
            foreach (var (from, to) in cuts)
            {
                if (from > at) laid.Add(Kind.Beam, KitLook.Pole, Shape.Box, new Vector3((at + from) * 0.5f, y, z), new Vector3(from - at, BeamHigh, BeamWide), Quaternion.identity, f.name);
                at = Mathf.Max(at, to);
            }
            if (half > at) laid.Add(Kind.Beam, KitLook.Pole, Shape.Box, new Vector3((at + half) * 0.5f, y, z), new Vector3(half - at, BeamHigh, BeamWide), Quaternion.identity, f.name);
        }
    }

    static void Stairs(KitShipLaid laid)
    {
        foreach (var s in ShipPlan.Stairs)
        {
            var side = new Vector3(s.Way.z, 0f, -s.Way.x);
            for (int k = 0; k + 1 < s.risers; k++)
            {
                var t = s.Tread(k);
                laid.Add(Kind.Tread, KitLook.FreshPlank, Shape.Box, t - Vector3.up * (TreadThick * 0.5f) + s.Way * 0.02f, new Vector3(s.width, TreadThick, s.Going + 0.04f), Quaternion.LookRotation(s.Way, Vector3.up), s.name);
            }
            foreach (float k in new[] { -1f, 1f })
            {
                var off = side * (k * (s.width * 0.5f + StringerThick * 0.5f));
                laid.Between(Kind.Stringer, KitLook.FreshPlank, Shape.Box, s.foot + off + Vector3.up * (StringerDeep * 0.3f), s.head + off + Vector3.up * (StringerDeep * 0.3f - 0.05f), StringerThick, StringerDeep, s.name, Vector3.up);
                var lowTop = s.foot + off + Vector3.up * (s.Rise + ShipPlan.Rail);
                var highTop = s.head + off + Vector3.up * ShipPlan.Rail;
                laid.Between(Kind.HandRail, KitLook.Sealed, Shape.Round, lowTop, highTop, RailThick * 0.7f, RailThick * 0.7f, s.name, Vector3.up);
                laid.Between(Kind.Post, KitLook.FreshPlank, Shape.Turned, s.foot + off + Vector3.up * s.Rise, lowTop, PostThick, PostThick, s.name, Vector3.forward);
                int posts = Mathf.Max(1, Mathf.FloorToInt(s.Run / 1.2f));
                for (int i = 1; i < posts; i++)
                {
                    float u = i / (float)posts;
                    var foot = Vector3.Lerp(s.foot + Vector3.up * s.Rise, s.head, u) + off;
                    laid.Between(Kind.Post, KitLook.FreshPlank, Shape.Turned, foot, foot + Vector3.up * ShipPlan.Rail, PostThick, PostThick, s.name, Vector3.forward);
                }
            }
        }
    }

    static void HatchCoaming(KitShipLaid laid)
    {
        float y = ShipPlan.MainDeck, h = ShipPlan.HatchHalf, a = ShipPlan.HatchAft, f = ShipPlan.HatchFore;
        const string hatch = "the hatch down";
        laid.Add(Kind.Coaming, KitLook.Sealed, Shape.Box, new Vector3(-h - CoamingThick * 0.5f, y + CoamingHigh * 0.5f, (a + f) * 0.5f), new Vector3(CoamingThick, CoamingHigh, f - a), Quaternion.identity, hatch);
        laid.Add(Kind.Coaming, KitLook.Sealed, Shape.Box, new Vector3(h + CoamingThick * 0.5f, y + CoamingHigh * 0.5f, (a + f) * 0.5f), new Vector3(CoamingThick, CoamingHigh, f - a), Quaternion.identity, hatch);
        laid.Add(Kind.Coaming, KitLook.Sealed, Shape.Box, new Vector3(0f, y + CoamingHigh * 0.5f, f + CoamingThick * 0.5f), new Vector3(h * 2f + CoamingThick * 2f, CoamingHigh, CoamingThick), Quaternion.identity, hatch);
        laid.openings.Add(new Opening(hatch, OpeningKind.Hatch, new Vector3(0f, y, (a + f) * 0.5f), h * 2f, f - a));
    }
}
