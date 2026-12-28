using System;
using System.Collections.Generic;
using UnityEngine;

// What a body stands on and is stopped by on a city's second level (#1794, CityAbove), as boxes in the city's place: each deck its ring of boards with the well of its stair cut in it, a rail wherever one would fall but where a bridge or a room begins, the stem itself, each step of a stair with a rail on its open side, each bridge's boards between two rails, each room's floor and its wall round its door, the queen's stair and gallery. The game's colliders and the walk that proves the ways are both made from these, so what is proved is what is met.
public readonly struct AboveBox
{
    public readonly Vector3 centre, size;
    public readonly Quaternion turn;
    readonly Quaternion back;
    readonly Vector3 up;
    readonly float reach;

    public AboveBox(Vector3 centre, Vector3 size, Quaternion turn)
    {
        (this.centre, this.size, this.turn, back) = (centre, size, turn, Quaternion.Inverse(turn));
        up = back * Vector3.up;
        reach = size.magnitude * 0.5f;
    }

    public bool Between(float low, float high) => centre.y - reach <= high && centre.y + reach >= low;

    public bool Through(float x, float z, float grown, out float low, out float high) => Through(x, z, grown, out low, out high, out _);

    public bool Through(float x, float z, float grown, out float low, out float high, out float level)
    {
        (low, high, level) = (float.MinValue, float.MaxValue, 1f);
        Vector3 from = back * (new Vector3(x, centre.y, z) - centre), way = up, half = size * 0.5f + new Vector3(grown, 0f, grown);
        for (int k = 0; k < 3; k++)
        {
            float o = from[k], d = way[k], h = half[k];
            if (Mathf.Abs(d) < 1e-5f)
            {
                if (Mathf.Abs(o) > h) return false;
                continue;
            }
            float a = (-h - o) / d, b = (h - o) / d;
            low = Mathf.Max(low, Mathf.Min(a, b));
            if (Mathf.Max(a, b) >= high) continue;
            (high, level) = (Mathf.Max(a, b), Mathf.Abs(d));
        }
        if (low > high) return false;
        low += centre.y;
        high += centre.y;
        return true;
    }
}

public static class CityAboveSolids
{
    public const float StepDown = 0.17f, StepDeep = 0.36f, QueensSill = 1.06f;
    const int Boards = 32, Rails = 72, RoomWalls = 20;
    const int HallTiers = 3, RailsInside = 3;
    const float Turn = 2f * Mathf.PI, Thick = 0.24f, RailThick = 0.07f, StepWide = 0.5f, OpenSteps = 4f, WellPast = 0.35f, RailIn = 0.12f, StemOver = 2.6f, OntoTheDeck = 0.28f, DoorTurn = 0.36f, HallHigh = 5.5f, StemPart = 3.5f, QueenPart = 1.2f, SkinPart = 2.2f, IntoTheStem = 0.9f;

    static Quaternion Facing(float angle) => Quaternion.Euler(0f, -angle * Mathf.Rad2Deg, 0f);

    static Vector3 Way(float angle) => new(Mathf.Cos(angle), 0f, Mathf.Sin(angle));

    static bool Within(float a, (float from, float to) well) => Mathf.Repeat(a - well.from, Turn) < well.to - well.from;

    public static float Apart(float a, float b) => Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, b * Mathf.Rad2Deg)) * Mathf.Deg2Rad;

    public static List<AboveBox> OfDeck(CityAbove c, int cap)
    {
        var all = new List<AboveBox>();
        var (at, round) = c.Deck(cap);
        var ways = c.Ways(cap);
        var well = Well(c, cap);
        Ring(all, at, round, c.wide, well, a => Array.Exists(ways, w => Apart(a, w) * (round + c.wide) < CityAbove.BridgeHalf + 0.12f) || InADoor(c, cap, a, round + c.wide));
        Stem(all, c, cap);
        if (cap == CityAbove.Queen) return all;
        if (!c.caps[cap].stair) return all;
        var foot = new Vector3(c.caps[cap].at.x, c.feet[cap], c.caps[cap].at.y);
        foreach (var s in CapStemStair.Steps(c.caps[cap].Tree, HeadOf(c, cap))) Step(all, foot + s.On(0.5f * CapLandingKit.StepOut), foot + s.On(CapLandingKit.StepOut + 0.02f), s.turn, s.up < OpenSteps * CapLandingKit.StepRise);
        return all;
    }

    static bool InADoor(CityAbove c, int cap, float a, float reach)
    {
        foreach (var r in c.RoomsOf(cap))
            if (Apart(a, r.angle) * reach < CityAbove.DoorHalf) return true;
        return false;
    }

    public static float HeadOf(CityAbove c, int cap) => cap == CityAbove.Queen && !float.IsNaN(c.queenHead) ? c.queenHead : CapStemStair.Head(c.Ways(cap));

    public static (float from, float to)? Well(CityAbove c, int cap)
    {
        if (cap == CityAbove.Queen) return CapLandingKit.QueensWell(HeadOf(c, cap), 0f, c.queenDeck);
        return c.caps[cap].stair ? CapStemStair.WellOf(HeadOf(c, cap)) : null;
    }

    static void Ring(List<AboveBox> all, Vector3 at, float round, float wide, (float from, float to)? well, Func<float, bool> open)
    {
        float reach = round + wide, hole = round + CapLandingKit.StepOut + WellPast;
        var cuts = new List<float>();
        for (int k = 0; k < Boards; k++) cuts.Add(Turn * k / Boards);
        if (well is { } ends) cuts.AddRange(new[] { Mathf.Repeat(ends.from, Turn), Mathf.Repeat(ends.to, Turn) });
        cuts.Sort();
        for (int k = 0; k < cuts.Count; k++)
        {
            float from = cuts[k], to = k + 1 < cuts.Count ? cuts[k + 1] : cuts[0] + Turn, a = (from + to) * 0.5f, inner = well is { } w && Within(a, w) ? hole : round - IntoTheStem;
            if (to - from > 1e-4f) all.Add(new AboveBox(at + Way(a) * ((inner + reach) * 0.5f) - Vector3.up * (Thick * 0.5f), new Vector3(reach - inner, Thick, 2f * reach * Mathf.Tan((to - from) * 0.5f)), Facing(a)));
        }
        for (int k = 0; k < Rails; k++)
        {
            float a = Turn * (k + 0.5f) / Rails;
            if (!open(a)) Rail(all, at + Way(a) * (reach - RailIn), a, 2f * reach * Mathf.Tan(Mathf.PI / Rails) + 0.02f);
        }
        if (well is not { } o) return;
        float off = round + CapLandingKit.StepOut + 0.13f;
        int parts = Mathf.Max(3, Mathf.CeilToInt((o.to - o.from) * off / 0.4f));
        for (int k = 0; k < parts; k++) Rail(all, at + Way(Mathf.Lerp(o.from, o.to, (k + 0.5f) / parts)) * off, Mathf.Lerp(o.from, o.to, (k + 0.5f) / parts), (o.to - o.from) * off / parts + 0.03f);
        all.Add(new AboveBox(at + Way(o.from) * (round + 0.6f) + Vector3.up * (CityAbove.RailHigh * 0.5f), new Vector3(1.4f, CityAbove.RailHigh, RailThick), Facing(o.from)));
    }

    static void Rail(List<AboveBox> all, Vector3 foot, float a, float along) => all.Add(new AboveBox(foot + Vector3.up * (CityAbove.RailHigh * 0.5f), new Vector3(RailThick, CityAbove.RailHigh, along), Facing(a)));

    public static List<AboveBox> OfAStem(CityAbove c, int cap)
    {
        var all = new List<AboveBox>();
        Stem(all, c, cap);
        return all;
    }

    static void Stem(List<AboveBox> all, CityAbove c, int cap)
    {
        float top = (cap == CityAbove.Queen ? CityAbove.Gallery : c.caps[cap].landing) + StemOver;
        if (cap == CityAbove.Queen) TheHall(all, c);
        float from = cap == CityAbove.Queen ? HallHigh - 0.4f : -0.5f, round = c.Stem(cap, top * 0.5f).round;
        int parts = Mathf.CeilToInt((top - from) / (cap == CityAbove.Queen ? QueenPart : StemPart));
        for (int k = 0; k < parts; k++)
        {
            Vector3 p = Middle(c, cap, Mathf.Lerp(from, top, k / (float)parts)), q = Middle(c, cap, Mathf.Lerp(from, top, (k + 1f) / parts));
            if (cap == CityAbove.Queen) round = c.Stem(cap, Mathf.Lerp(from, top, (k + 1f) / parts)).round;
            float across = cap == CityAbove.Queen ? 0.8f : 0.95f;
            var leans = Quaternion.FromToRotation(Vector3.up, q - p);
            for (int side = 0; side < 4; side++) all.Add(new AboveBox((p + q) * 0.5f, new Vector3(round * (across * 2f), (q - p).magnitude, round * across * 0.83f), leans * Facing(Mathf.PI * 0.25f * side)));
        }
    }

    static Vector3 Middle(CityAbove c, int cap, float up)
    {
        var at = c.Stem(cap, Mathf.Max(0f, up)).at;
        return at + Vector3.up * Mathf.Min(0f, up);
    }

    static void TheHall(List<AboveBox> all, CityAbove c)
    {
        const int walls = 36;
        float door = c.QueensDoor, round = CapLandingKit.QueenRoundAt(1f).round;
        var foot = new Vector3(c.queenAt.x, c.queenFloor, c.queenAt.y);
        int tiers = HallTiers + Mathf.CeilToInt((CityAbove.Gallery + StemOver - HallHigh) / SkinPart);
        for (int tier = 0; tier < tiers; tier++)
        {
            float low = tier < HallTiers ? Mathf.Lerp(-0.6f, HallHigh, tier / (float)HallTiers) : HallHigh + (tier - HallTiers) * SkinPart, high = tier < HallTiers ? Mathf.Lerp(-0.6f, HallHigh, (tier + 1f) / HallTiers) : low + SkinPart, wide = CapLandingKit.QueenRoundAt(low).round, narrow = CapLandingKit.QueenRoundAt(high).round, thick = Mathf.Max(0.5f, narrow - CapLandingKit.QueensRoom);
            for (int k = 0; k < walls; k++)
            {
                float a = Turn * (k + 0.5f) / walls;
                if (tier < HallTiers && Apart(a, door) * round < CapLandingKit.QueensDoor + 0.2f) continue;
                var leans = Quaternion.FromToRotation(Vector3.up, Vector3.up * (high - low) - Way(a) * (wide - narrow));
                all.Add(new AboveBox(foot + Way(a) * ((wide + narrow) * 0.5f) + Vector3.up * ((low + high) * 0.5f) - leans * Way(a) * (thick * 0.5f), new Vector3(thick, new Vector2(high - low, wide - narrow).magnitude + 0.05f, 2f * wide * Mathf.Tan(Mathf.PI / walls)), leans * Facing(a)));
            }
        }
        float under = CapLandingKit.QueensRoom + IntoTheStem;
        for (int k = 0; k < 4; k++) all.Add(new AboveBox(foot - Vector3.up * 0.1f, new Vector3(under * 2f, 0.24f, under * 0.83f), Facing(door + Mathf.PI * 0.25f * k)));
        float sill = round * QueensSill, half = CapLandingKit.QueensDoor;
        for (int k = 0; k < c.queenSteps; k++) all.Add(new AboveBox(foot + Way(door) * (sill + (k + 0.5f) * StepDeep) - Vector3.up * ((k + 1) * StepDown + 0.3f), new Vector3(StepDeep + 0.04f, 0.6f, half * 2f), Facing(door)));
        all.Add(new AboveBox(foot + Way(door) * ((CapLandingKit.QueensRoom + sill) * 0.5f) - Vector3.up * 0.1f, new Vector3(sill - CapLandingKit.QueensRoom + 0.3f, 0.24f, half * 2f), Facing(door)));
        if (c.queenSteps == 0) return;
        for (int k = -RailsInside; k < c.queenSteps; k++)
            foreach (int hand in new[] { -1, 1 })
                all.Add(new AboveBox(foot + Way(door) * (sill + (k + 0.5f) * StepDeep) + Way(door + Mathf.PI * 0.5f) * (hand * half) + Vector3.up * (CityAbove.RailHigh * 0.5f - Mathf.Max(0, k + 1) * StepDown), new Vector3(StepDeep + 0.04f, CityAbove.RailHigh, RailThick), Facing(door)));
    }

    public static Vector3 OnHerRail(CityAbove c, float step, int hand) =>
        Way(c.QueensDoor) * (CapLandingKit.QueenRoundAt(1f).round * QueensSill + step * StepDeep) + Way(c.QueensDoor + Mathf.PI * 0.5f) * (hand * CapLandingKit.QueensDoor) - Vector3.up * (Mathf.Max(0f, step) * StepDown);

    static void Step(List<AboveBox> all, Vector3 at, Vector3 hand, float a, bool open)
    {
        all.Add(new AboveBox(at - Way(a) * (IntoTheStem * 0.5f) - Vector3.up * 0.1f, new Vector3(CapLandingKit.StepOut + 0.1f + IntoTheStem, 0.2f, StepWide), Facing(a)));
        if (!open) all.Add(new AboveBox(hand + Vector3.up * (CityAbove.RailHigh * 0.5f), new Vector3(RailThick, CityAbove.RailHigh, StepWide), Facing(a)));
    }

    public static List<AboveBox> OfTheQueensStair(CityAbove c)
    {
        var all = new List<AboveBox>();
        if (c.queenDeck <= 0f) return all;
        var foot = new Vector3(c.queenAt.x, c.queenFloor, c.queenAt.y);
        float head = HeadOf(c, CityAbove.Queen);
        foreach (var (from, to) in new[] { (0f, c.queenDeck), (c.queenDeck, CityAbove.Gallery) })
            foreach (var (tread, a, round) in CapLandingKit.QueensSteps(head, from, to))
                Step(all, foot + tread, foot + new Vector3(0f, tread.y, 0f) + Way(a) * (round + CapLandingKit.StepOut + 0.02f), a, tread.y - from < 1.5f * CapLandingKit.StepRise);
        var (at, wide) = CapLandingKit.QueenRoundAt(CityAbove.Gallery);
        Ring(all, foot + at, wide, CityAbove.GalleryWide, CapLandingKit.QueensWell(head, c.queenDeck, CityAbove.Gallery), _ => false);
        return all;
    }

    public static List<AboveBox> OfSpan(AboveSpan s)
    {
        var all = new List<AboveBox>();
        int parts = Mathf.Max(4, Mathf.RoundToInt((s.b - s.a).magnitude / 1.4f));
        var side = Vector3.Cross(Vector3.up, new Vector3(s.b.x - s.a.x, 0f, s.b.z - s.a.z).normalized);
        for (int k = 0; k < parts; k++)
        {
            Vector3 p = s.At(k / (float)parts), q = s.At((k + 1f) / parts), mid = (p + q) * 0.5f;
            var turn = Quaternion.LookRotation(q - p, Vector3.up);
            float far = (q - p).magnitude + 0.04f;
            all.Add(new AboveBox(mid - Vector3.up * 0.06f, new Vector3(CityAbove.BridgeHalf * 2f, 0.12f, far), turn));
            foreach (float w in new[] { -1f, 1f }) all.Add(new AboveBox(mid + side * (w * (CityAbove.BridgeHalf + 0.03f)) + Vector3.up * (CityAbove.RailHigh * 0.5f), new Vector3(RailThick, CityAbove.RailHigh, far), turn));
        }
        return all;
    }

    public static List<AboveBox> OfRoom(AboveRoom r)
    {
        var all = new List<AboveBox>();
        const float round = CityAbove.RoomRound;
        float inward = round + OntoTheDeck;
        all.Add(new AboveBox(r.at + r.Out * ((round - inward) * 0.5f) - Vector3.up * (Thick * 0.5f), new Vector3(round + inward, Thick, round * 1.9f), Facing(r.angle)));
        for (int k = 0; k < RoomWalls; k++)
        {
            float a = Turn * (k + 0.5f) / RoomWalls;
            if (Apart(a, r.angle + Mathf.PI) < DoorTurn) continue;
            all.Add(new AboveBox(r.at + Way(a) * round + Vector3.up * (CityAbove.RoomHigh * 0.5f), new Vector3(CityAbove.RoomWall, CityAbove.RoomHigh, 2f * round * Mathf.Tan(Mathf.PI / RoomWalls) + 0.02f), Facing(a)));
        }
        return all;
    }

    public static List<AboveBox> Of(CityAbove c)
    {
        var all = new List<AboveBox>();
        foreach (int k in c.Decks()) all.AddRange(OfDeck(c, k));
        all.AddRange(OfTheQueensStair(c));
        foreach (var s in c.spans) all.AddRange(OfSpan(s));
        foreach (var r in c.rooms) all.AddRange(OfRoom(r));
        return all;
    }
}
