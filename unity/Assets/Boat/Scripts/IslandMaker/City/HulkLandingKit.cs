using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The hulk quarter's own kinds of building (docs/design/studies/city-from-ground/quarters/hulks/kinds.md, the guide docs/design/cities/hulks/architecture.md), each a dead ship kept as a house and entered by a real door: the broadside house (a door and gunports cut in a ship's side, her deck a yard over it), the high stern (a door in the transom under a gallery and a row of cabin windows), the half-sunk hull of the poor (a sail over a ridge rope on a broken longship), the turned loft (a hull keel up as the roof of a raft), the cut hull of the smoky works (the fore half of a ship bulkheaded at the cut) and the flagship (the market on her deck, her great cabin the hall, the lantern stair up her mainmast). A recipe's y is up from its floor, its hull's waterline Freeboard under it; HulkLanding.Stand gives the whole its heel.
public static class HulkLandingKit
{
    public const string Id = "hulk-landing", Broadside = "broadside house", HighStern = "high stern", HalfSunk = "low half hull", Loft = "turned loft", CutHull = "cut hull works", Flagship = "moored flagship";
    public static readonly string[] Kinds = { Broadside, HighStern, HalfSunk, Loft, CutHull, Flagship };
    public const float DoorHigh = 2.05f, Ceiling = 2.3f, CastleHigh = 4.95f, TopHigh = 13f, StairReach = 1.75f, Quarter = 2.75f, Poop = 5.3f, CabinAt = 33f, MainAt = 22f;
    const string Tar = RigShapes.Tar, OldTar = RigShapes.OldTar, Brown = RigShapes.Brown, Bleached = RigShapes.Bleached, Weed = RigShapes.Weed, Red = RigShapes.Red, Lamp = RigShapes.Lamp, Plank = RigShapes.Plank, OldPlank = RigShapes.OldPlank, Fresh = RigShapes.Fresh, Rope = RigShapes.Rope, Iron = RigShapes.Iron, Gilt = RigShapes.Gilt;

    static float U(int seed, int k, int salt) => RigShapes.U(seed, k, salt);

    public static readonly (float x, float z, float turn)[] MarketStalls = { (-4f, 14.6f, 90f), (-4f, 18.4f, 90f), (-4f, 23.2f, 90f), (-4f, 26.8f, 90f), (3.9f, 13f, 270f), (3.9f, 21.6f, 270f), (3.9f, 25.4f, 270f), (-0.9f, 13.2f, 180f), (1.3f, 28.9f, 0f) };

    public static bool Has(string kit) => Array.IndexOf(Kinds, kit) >= 0;

    public static float Freeboard(string kit) => kit switch { Flagship => 5.6f, HalfSunk => 0.6f, Loft => 1.3f, CutHull => 1.25f, _ => 1.5f };

    public static float SideOf(string kit) => kit switch { Flagship => 6.6f, HalfSunk => 1.25f, Loft => 1.5f, CutHull => 4.8f, _ => 4.85f };

    public static float DeckOf(SettlementBuilding b) => b.kit == Flagship ? 0f : b.eaves - HulkShapes.Bulwark - Freeboard(b.kit);

    public static float LevelAt(SettlementBuilding b, HullForm h, float s) => b.kit == Flagship ? 5.6f : h.Rail(s) - HulkShapes.Bulwark;

    public static HullForm FormOf(SettlementBuilding b)
    {
        float water = -Freeboard(b.kit), mid = b.wide * 0.5f;
        var h = new HullForm { number = Mathf.Abs(b.seed) % 9973, side = b.eaves, bowRise = 1f + 0.5f * U(b.seed, 1, 9601), sternRise = 0.7f + 0.5f * U(b.seed, 2, 9601), rake = 1.2f + 0.6f * U(b.seed, 3, 9601) };
        switch (b.kit)
        {
            case Broadside:
                h.length = b.wide;
                h.beam = b.deep - 0.1f;
                h.stem = new Vector3(b.wide, water, b.deep * 0.5f);
                break;
            case HighStern:
                h.length = b.deep - 0.9f;
                h.beam = b.wide - 0.1f;
                h.tuck = 0.24f;
                h.sternWide = 0.9f;
                (h.stem, h.fore, h.abeam) = (new Vector3(mid, water, b.deep), Vector3.forward, Vector3.right);
                break;
            case HalfSunk:
                h.length = b.deep - 0.3f;
                h.beam = b.wide - 0.1f;
                h.tuck = 0.3f;
                h.draw = 0.9f;
                h.bowRise = 1.7f;
                h.sternRise = 0.1f;
                h.bluff = 0.42f;
                (h.stem, h.fore, h.abeam) = (new Vector3(mid, water, b.deep), Vector3.forward, Vector3.right);
                break;
            case Loft:
                h.length = b.wide + 0.6f;
                h.beam = b.deep - 0.7f;
                h.draw = 1.9f;
                h.side = 1.35f;
                h.bowRise = 0.5f;
                h.sternRise = 0.3f;
                h.sternWide = 0.72f;
                (h.stem, h.up) = (new Vector3(b.wide + 0.3f, 2.5f + 1.35f, b.deep * 0.5f), Vector3.down);
                break;
            case CutHull:
                h.length = b.deep / 0.56f;
                h.beam = b.wide - 0.1f;
                (h.stem, h.fore, h.abeam) = (new Vector3(mid, water, b.deep), Vector3.forward, Vector3.right);
                break;
            case Flagship:
                h.length = b.deep;
                h.beam = b.wide - 0.2f;
                h.tuck = 0.34f;
                h.sternWide = 0.86f;
                h.bluff = 0.25f;
                h.bowRise = 2.5f;
                h.sternRise = 1.5f;
                h.rake = 2.4f;
                h.tumble = 0.075f;
                h.draw = 1f;
                (h.stem, h.fore, h.abeam) = (new Vector3(mid, water, 0f), Vector3.back, Vector3.right);
                break;
        }
        return h;
    }

    static float DoorX(SettlementBuilding b) => b.wide * (0.42f + 0.13f * U(b.seed, 4, 9601));

    public static Vector2 DoorAt(SettlementBuilding b)
    {
        var h = FormOf(b);
        switch (b.kit)
        {
            case Broadside: return new Vector2(DoorX(b), b.deep * 0.5f - h.Wide(b.wide - DoorX(b), Freeboard(b.kit) + 0.9f));
            case HighStern: return new Vector2(b.wide * 0.5f, 0.9f - 0.16f * (Freeboard(b.kit) + 0.8f));
            case HalfSunk: return new Vector2(b.wide * 0.5f, SunkAt);
            case Loft: return new Vector2(LoftDoor, LoftFace);
            case CutHull: return new Vector2(b.wide * 0.5f - 0.9f, 1f);
            default: return new Vector2(b.wide * 0.5f, CabinAt);
        }
    }

    public const string Family = "the net mother's stern";
    const float SunkAt = 3.1f, LoftDoor = 4.4f, BesideTheDoor = 0.78f, LoftFace = 0.75f;

    public static string[] Features(SettlementBuilding b)
    {
        string With(bool has, string what) => (has ? "+" : "-") + what;
        return new[] { b.wall, With(b.rise > 9f, "mast"), With(b.rise > 1f, "stump"), With(b.lean, "house"), With(b.chimney, "pipe"), b.roof, With(b.household.standing == Standing.High, "rich"), With(b.household.name.Contains("inn"), "inn") };
    }

    public static string Said(SettlementBuilding b)
    {
        if (b.kit is Flagship or Loft or CutHull) return b.household.name;
        var more = new List<string> { b.wall == Tar ? "tarred" : b.wall == Bleached ? "bleached, never tarred" : "brown, the tar worn off", b.rise > 9f ? "her mast whole" : b.rise > 1f ? "a stump mast" : "no mast" };
        if (b.lean) more.Add(b.kit == HalfSunk ? "a lean-to of sail" : "a deckhouse");
        if (b.chimney) more.Add("a stovepipe");
        return $"{b.household.name}: {string.Join(", ", more)}";
    }

    public static KitRecipe Make(SettlementBuilding b, Func<Vector2, float> below = null) => Make(b, HulkLanding.Plan);

    public static KitRecipe Make(SettlementBuilding b, HulkLandingPlan plan)
    {
        var role = b.kit switch { Flagship => BuildingRole.Great, HalfSunk => BuildingRole.PoorHouse, Loft or CutHull => BuildingRole.Works, _ => b.household.use == "home" ? BuildingRole.House : BuildingRole.Shop };
        var r = new KitRecipe(Id, b.kit, role, false, b.wide, b.deep, b.seed) { floor = 0.02f, waterline = 0f };
        var g = new Grown(r);
        var h = FormOf(b);
        switch (b.kit)
        {
            case Broadside: Side(r, g, h, b, plan); break;
            case HighStern: Stern(r, g, h, b, plan); break;
            case HalfSunk: Sunk(r, g, h, b); break;
            case Loft: Turned(r, g, h, b); break;
            case CutHull: Cut(r, g, h, b); break;
            case Flagship: Flag(r, g, h, b, plan); break;
            default: throw new ArgumentException($"the hulk landing has no kind {b.kit}: one of {string.Join(", ", Kinds)}");
        }
        return r;
    }

    static Func<int, int, string> Tones(string tone, int number, int count, bool striped) => (j, k) =>
    {
        float u = U(number + 17 * j, k, 9611);
        if (j == 0) return Weed;
        if (striped && j == count - 3) return u < 0.25f ? Plank : Bleached;
        if (u < 0.05f) return Fresh;
        if (tone == Tar) return u < 0.2f ? OldTar : u < 0.27f ? Brown : Tar;
        if (tone == Bleached) return u < 0.32f ? Plank : u < 0.42f ? OldPlank : Bleached;
        return u < 0.24f ? OldTar : u < 0.4f ? OldPlank : tone;
    };

    static string DeckTone(int number, int k, int i) => U(number + k * 13, i, 9612) is var u && u < 0.22f ? OldPlank : u < 0.27f ? Fresh : Plank;

    static void Hull(Grown g, HullForm h, string tone, float to, IReadOnlyList<HullHole> holes, float strake = 0.35f, float deck = HulkShapes.Bulwark, bool striped = false, string wale = null)
    {
        int count = Mathf.RoundToInt((h.side + 0.1f) / strake);
        g.shown = GrownShown.Whole;
        HulkSkin.Sides(g, h, 0f, to, _ => -h.draw, h.Rail, HulkSkin.Of(tone), 0f, count, 0f, holes);
        if (holes != null) HulkSkin.Lip(g, h, holes.Where(o => o.hi > h.Rail(o.at)).ToList(), 0.13f, OldPlank);
        string lining = tone == Tar ? HulkSkin.Of(OldTar) : CityLooks.DeckSkin;
        HulkSkin.Lining(g, h, 0f, to, s => h.Rail(s) - deck - 0.05f, h.Rail, 0.12f, holes, 1.6f, lining);
        if (striped) HulkShapes.Ribbon(g, h, 0f, to, s => h.Rail(s) * (count - 3f) / count, strake * 0.96f, 0.02f, Bleached, holes, 1.8f);
        HulkShapes.Ribbon(g, h, 0f, to, s => h.Rail(s) - deck - 0.24f, 0.22f, 0.11f, wale ?? (tone == Tar ? OldTar : Tar), holes);
        HulkShapes.Ribbon(g, h, 0f, to, s => 0.9f + 0.35f * (h.Rail(s) - h.side), 0.2f, 0.1f, wale ?? (tone == Tar ? OldTar : Tar), holes);
        g.shown = GrownShown.Plain;
        HulkSkin.Sides(g, h, 0f, to, _ => -0.5f, h.Rail, HulkSkin.Of(tone), 0f, count, 0f, null, 2.4f, 2.4f);
        HulkSkin.Lining(g, h, 0f, to, s => h.Rail(s) - deck, h.Rail, 0.12f, null, 2.4f, lining);
        g.shown = GrownShown.Always;
        HulkShapes.Ribbon(g, h, 0f, to, s => h.Rail(s), 0.1f, 0.09f, Plank, holes, 1.6f, 0.17f);
        HulkShapes.Stem(g, h, tone == Tar ? OldTar : Tar, 0.45f);
    }

    static void Decked(Grown g, HullForm h, float from, float to, Func<float, float> level, HulkGap? gap = null)
    {
        g.shown = GrownShown.Whole;
        HulkSkin.Deck(g, h, from, to, level, 0.06f, 1.6f, gap);
        g.shown = GrownShown.Plain;
        HulkSkin.Deck(g, h, from, to, level, 0.06f, 4f);
        g.shown = GrownShown.Always;
    }

    static void Port(KitRecipe r, Grown g, HullForm h, float s, float y, float hand, float half, float high, string lid, bool open, bool lit = true)
    {
        Vector3 at = h.Skin(s, y, hand), n = h.Out(s, y, hand), up = Vector3.Cross(n, h.fore).normalized;
        if (up.y < 0f) up = -up;
        var along = Vector3.Cross(up, n).normalized;
        var turn = Quaternion.LookRotation(n, up);
        g.shown = GrownShown.Whole;
        if (open)
        {
            RigShapes.Plug(g.Of(Lamp), at - up * 0.12f - n * 0.17f, along, up, n, 2f * half + 0.36f, high + 0.24f);
            foreach (float x in new[] { -half * 0.33f, half * 0.33f }) RigShapes.Slab(g, OldTar, at + along * x + up * high * 0.5f - n * 0.08f, new Vector3(0.045f, high, 0.05f), turn);
            RigShapes.Slab(g, OldTar, at + up * high * 0.5f - n * 0.08f, new Vector3(2f * half, 0.045f, 0.05f), turn);
            foreach (float x in new[] { -half - 0.05f, half + 0.05f }) RigShapes.Slab(g, OldPlank, at + along * x + up * high * 0.5f + n * 0.02f, new Vector3(0.1f, high + 0.18f, 0.2f), turn);
            foreach (float v in new[] { -0.05f, high + 0.05f }) RigShapes.Slab(g, OldPlank, at + up * v + n * 0.02f, new Vector3(2f * half + 0.2f, 0.1f, 0.2f), turn);
            var hinge = at + up * (high + 0.13f) + n * 0.1f;
            var down = Quaternion.AngleAxis(0f, n) * (n * 0.94f - up * 0.12f).normalized;
            var face = Vector3.Cross(down, along).normalized;
            RigShapes.Slab(g, lid, hinge + down * high * 0.5f, new Vector3(2f * half + 0.06f, 0.06f, high), Quaternion.LookRotation(down, face));
            foreach (float x in new[] { -half * 0.7f, half * 0.7f }) RigShapes.Line(g, hinge + down * high * 0.92f + along * x, at + up * (high + 0.75f) + along * x * 0.6f, 0f, 0.02f, 1);
            if (lit) r.Glow(SolidShape.Box, Lamp, at + up * high * 0.4f + n * 0.5f, new Vector3(half * 1.6f, high, half * 1.6f), Quaternion.identity);
        }
        else
        {
            RigShapes.Slab(g, lid, at + up * high * 0.5f + n * 0.05f, new Vector3(2f * half, high, 0.1f), turn);
            RigShapes.Plug(g.Of(lid), at - up * 0.1f - n * 0.12f, along, up, n, 2f * half + 0.26f, high + 0.2f);
            foreach (float x in new[] { -half * 0.6f, half * 0.6f }) RigShapes.Slab(g, Iron, at + along * x + up * high * 0.72f + n * 0.11f, new Vector3(0.06f, high * 0.5f, 0.03f), turn);
        }
        g.shown = GrownShown.Plain;
        RigShapes.Slab(g, open ? Lamp : lid, at + up * high * 0.5f + n * 0.03f, new Vector3(2f * half, high, 0.08f), turn);
        g.shown = GrownShown.Always;
    }

    static void Entered(KitRecipe r, Grown g, float x, float face, float plane, float wide, string frame, string leaf, bool stopped = false)
    {
        const float foot = 0.02f;
        float half = wide * 0.5f, front = plane + KitRecipe.Body + (stopped ? 1.04f : 0.1f) * wide;
        r.Door(x, wide, DoorHigh, face, foot);
        r.Threshold(new Vector3(x - half + (stopped ? 0.08f : 0.06f), foot, face), new Vector3(x + half - (stopped ? 0.08f : 0.06f), foot + DoorHigh - 0.1f, front), face);
        r.Begin(KitPart.Post, frame);
        foreach (float s in new[] { -1f, 1f }) r.Box(frame, new Vector3(x + s * (half + 0.08f) - 0.08f, -0.3f, face - 0.08f), new Vector3(x + s * (half + 0.08f) + 0.08f, DoorHigh + 0.02f, plane - TimberParts.LeafThick - 0.015f));
        if (stopped) foreach (float s in new[] { -1f, 1f }) r.Add(SolidShape.Round, frame, new Vector3(x + s * (half + 0.27f), foot + 0.2f, plane + 0.6f * wide), new Vector3(0.12f, 0.4f, 0.12f), Quaternion.identity);
        r.Box(frame, new Vector3(x - half - 0.26f, DoorHigh + 0.02f, face - 0.14f), new Vector3(x + half + 0.26f, DoorHigh + 0.2f, plane + 0.1f));
        r.Box(Plank, new Vector3(x - half - 0.16f, -0.2f, face - 0.12f), new Vector3(x + half + 0.16f, 0f, plane + 0.3f));
        TimberParts.Hang(r, leaf, x, plane, wide - 0.03f, DoorHigh, 0f, face, 1, false);
        RigShapes.Lantern(r, g, new Vector3(x + half + 0.42f, DoorHigh + 0.12f, face - 0.32f), 0.12f, 0.15f);
        RigShapes.Beam(g, Iron, new Vector3(x + half + 0.42f, DoorHigh + 0.14f, face + 0.05f), new Vector3(x + half + 0.42f, DoorHigh + 0.14f, face - 0.36f), 0.04f, 0.04f);
    }

    const float HutDoor = 0.8f;

    static void House(KitRecipe r, Grown g, Vector3 lo, Vector3 hi, string wall, string roof, bool ridgeAlongX, float door, int number, Vector2? pipe, KitStorey lit)
    {
        var faces = TimberFace.Round(lo.x, lo.z, hi.x, hi.z);
        float high = hi.y - lo.y;
        for (int f = 0; f < 4; f++)
        {
            var face = faces[f];
            var open = new List<(float at, float half, float lo, float hi)>();
            if (f == 0) open.Add((door - lo.x, HutDoor * 0.5f, 0f, 1.92f));
            float mid = face.length * 0.5f;
            foreach (float x in face.length > 4f ? new[] { face.length * 0.26f, face.length * 0.74f } : new[] { mid })
                if (f > 0 || Mathf.Abs(x - (door - lo.x)) > 1f) open.Add((x, 0.27f, high * 0.6f - 0.24f, high * 0.6f + 0.24f));
            g.shown = GrownShown.Whole;
            int n = Mathf.Max(3, Mathf.RoundToInt(face.length / 0.27f));
            for (int k = 0; k < n; k++)
            {
                float a = face.length * k / n, b = face.length * (k + 1) / n, m = (a + b) * 0.5f, deep = 0.03f * U(number + f, k, 9622);
                string look = U(number + f, k, 9621) is var u && u < 0.12f ? Fresh : u < 0.4f ? OldPlank : wall;
                float t = m / face.length, over = f % 2 == 1 == ridgeAlongX ? (0.11f * (ridgeAlongX ? hi.z - lo.z : hi.x - lo.x) + 0.08f) * (1f - 4f * (t - 0.5f) * (t - 0.5f)) : 0.02f;
                void Board(float y0, float y1)
                {
                    if (y1 - y0 <= 0.02f) return;
                    RigShapes.Slab(g, look, face.At(m, lo.y + (y0 + y1) * 0.5f, deep), new Vector3(b - a + 0.002f, y1 - y0, 0.07f), face.turn);
                    g.within = true;
                    RigShapes.Plug(g.Of(k % 4 == 0 ? Brown : k % 2 == 0 ? OldPlank : Plank), face.At(m, lo.y + y0, 0.075f), face.turn * Vector3.right, Vector3.up, face.turn * Vector3.forward, b - a + 0.002f, y1 - y0);
                    g.within = false;
                }
                int hole = open.FindIndex(o => Mathf.Abs(m - o.at) < o.half + (b - a) * 0.3f);
                if (hole < 0) Board(0f, high + over);
                else
                {
                    Board(0f, open[hole].lo);
                    Board(open[hole].hi, high + over);
                }
            }
            foreach (var (x, half, y0, y1) in open)
            {
                bool way = y0 == 0f;
                foreach (float d in new[] { -half - 0.05f, half + 0.05f }) RigShapes.Slab(g, OldTar, face.At(x + d, lo.y + (y0 + y1) * 0.5f, -0.01f), new Vector3(0.1f, y1 - y0 + 0.1f, 0.15f), face.turn);
                RigShapes.Slab(g, OldTar, face.At(x, lo.y + y1 + 0.04f, -0.01f), new Vector3(2f * half + 0.2f, 0.09f, 0.16f), face.turn);
                if (way)
                {
                    for (int k = 0; k < 4; k++) RigShapes.Slab(g, k == 2 ? Fresh : Plank, face.At(x - half - 0.1f - 0.19f * (k + 0.5f), lo.y + 0.97f, -0.1f), new Vector3(0.18f, 1.8f, 0.04f), face.turn);
                    foreach (float y in new[] { 0.4f, 1.5f }) RigShapes.Slab(g, OldTar, face.At(x - half - 0.48f, lo.y + y, -0.13f), new Vector3(0.7f, 0.1f, 0.03f), face.turn);
                    continue;
                }
                RigShapes.Slab(g, OldTar, face.At(x, lo.y + y0 - 0.04f, -0.01f), new Vector3(2f * half + 0.2f, 0.09f, 0.16f), face.turn);
                foreach (float d in new[] { -0.09f, 0.09f }) RigShapes.Slab(g, OldTar, face.At(x + d, lo.y + (y0 + y1) * 0.5f, 0f), new Vector3(0.03f, y1 - y0, 0.03f), face.turn);
                RigShapes.Plug(g.Of(Lamp), face.At(x, lo.y + y0, 0.01f), face.turn * Vector3.right, Vector3.up, face.turn * Vector3.back, 2f * half, y1 - y0);
                r.Glow(SolidShape.Box, Lamp, face.At(x, lo.y + (y0 + y1) * 0.5f, -0.25f), new Vector3(0.4f, 0.4f, 0.4f), Quaternion.identity);
                lit?.windows.Add((face.At(x, lo.y + (y0 + y1) * 0.5f, 0.2f), 0.7f, RigShapes.Sail));
            }
        }
        g.shown = GrownShown.Plain;
        RigShapes.Slab(g, wall, (lo + hi) * 0.5f, hi - lo, Quaternion.identity);
        g.shown = GrownShown.Always;
        Cambered(g, lo, hi, roof, ridgeAlongX, number);
        g.within = true;
        g.shown = GrownShown.Whole;
        g.Sheet(8, 8, (i, j) => new Vector3(Mathf.Lerp(lo.x, hi.x, i / 8f), hi.y - 0.06f + (0.11f * (hi.z - lo.z) + 0.08f) * (1f - 4f * (j / 8f - 0.5f) * (j / 8f - 0.5f)), Mathf.Lerp(lo.z, hi.z, j / 8f)), (_, j) => j % 2 == 0 ? OldPlank : Brown, false, true);
        g.within = false;
        g.shown = GrownShown.Always;
        if (pipe is { } p) Pipe(r, g, new Vector3(p.x, hi.y + 0.1f, p.y), 1.4f, 0.1f, 0.3f);
    }

    static void Pipe(KitRecipe r, Grown g, Vector3 at, float high, float round, float smoke)
    {
        var top = at + new Vector3(0.05f, high, 0.03f);
        RigShapes.Spar(g, at - Vector3.up * 0.2f, top, 2f * round, 1.8f * round, Iron, 7);
        g.shown = GrownShown.Whole;
        g.Tube(new[] { top + Vector3.up * 0.06f, top + Vector3.up * 0.22f }, t => round * (2f - 1.7f * t), 8, (_, _) => Iron);
        g.shown = GrownShown.Always;
        if (smoke > 0f) r.Glow(SolidShape.Cone, CityLooks.SmokeHole, top + Vector3.up * 0.2f, Vector3.one * smoke, Quaternion.identity);
    }

    static void Floored(Grown g, float x0, float z0, float x1, float z1, float y, HulkLadder l, int seed)
    {
        bool was = g.within;
        g.within = true;
        g.shown = GrownShown.Whole;
        float w = HulkLadder.Wide * 0.5f + 0.02f;
        Vector2 a = l.On(l.HoleFrom, -w), b = l.On(l.Long + 0.02f, w);
        float hx0 = Mathf.Min(a.x, b.x), hx1 = Mathf.Max(a.x, b.x), hz0 = Mathf.Min(a.y, b.y), hz1 = Mathf.Max(a.y, b.y);
        int n = Mathf.RoundToInt((z1 - z0) / 0.27f);
        for (int k = 0; k < n; k++)
        {
            float za = Mathf.Lerp(z0, z1, k / (float)n), zb = Mathf.Lerp(z0, z1, (k + 1f) / n), mid = (za + zb) * 0.5f;
            void Board(float xa, float xb) { if (xb - xa > 0.02f) RigShapes.Slab(g, U(seed, k, 9625) < 0.4f ? OldPlank : Plank, new Vector3((xa + xb) * 0.5f, y - 0.03f, mid), new Vector3(xb - xa, 0.06f, zb - za - 0.01f), Quaternion.identity); }
            if (mid < hz0 || mid > hz1) Board(x0, x1);
            else
            {
                Board(x0, hx0);
                Board(hx1, x1);
            }
        }
        g.within = was;
        g.shown = GrownShown.Always;
    }

    static void Cambered(Grown g, Vector3 lo, Vector3 hi, string look, bool ridgeAlongX, int number)
    {
        const float over = 0.28f;
        float rise = 0.11f * (ridgeAlongX ? hi.z - lo.z : hi.x - lo.x) + 0.08f;
        Vector3 P(float u, float v, float lift)
        {
            float a = ridgeAlongX ? v : u;
            return new Vector3(Mathf.Lerp(lo.x - over, hi.x + over, u), hi.y + lift + rise * (1f - 4f * (a - 0.5f) * (a - 0.5f)) - 0.05f, Mathf.Lerp(lo.z - over, hi.z + over, v));
        }
        int across = ridgeAlongX ? 9 : 7, along = ridgeAlongX ? 7 : 9;
        g.Sheet(across, along, (i, j) => P(i / (float)across, j / (float)along, 0.09f), (i, j) => U(number, ridgeAlongX ? i : j, 9631) < 0.25f ? OldTar : look);
        g.Sheet(across, along, (i, j) => P(i / (float)across, j / (float)along, 0f), (_, _) => OldPlank, false, true);
        var edge = g.Of(OldPlank);
        for (int i = 0; i < across; i++)
            foreach (float v in new[] { 0f, 1f }) RigShapes.Flat(edge, P(i / (float)across, v, 0f), P((i + 1) / (float)across, v, 0f), P((i + 1) / (float)across, v, 0.1f), P(i / (float)across, v, 0.1f), new Vector3(0f, 0f, v - 0.5f));
        for (int j = 0; j < along; j++)
            foreach (float u in new[] { 0f, 1f }) RigShapes.Flat(edge, P(u, j / (float)along, 0f), P(u, (j + 1) / (float)along, 0f), P(u, (j + 1) / (float)along, 0.1f), P(u, j / (float)along, 0.1f), new Vector3(u - 0.5f, 0f, 0f));
    }

    static void Mast(KitRecipe r, Grown g, HullForm h, SettlementBuilding b, float s, float high, int lamps)
    {
        float deck = LevelAt(b, h, s);
        var foot = h.On(s, deck, 0f);
        bool whole = high > 9f;
        float thick = whole ? 0.36f + 0.012f * high : 0.5f;
        var lean = -h.fore * (0.03f * high);
        var head = foot + Vector3.up * high + lean;
        RigShapes.Spar(g, foot - Vector3.up * 0.2f, head, thick, whole ? thick * 0.42f : thick * 0.86f, whole ? OldTar : OldPlank, 9, 3);
        g.shown = GrownShown.Whole;
        RigShapes.Wrap(g, foot + Vector3.up * 0.8f, Vector3.up, thick * 0.49f, 0.045f, 3);
        g.shown = GrownShown.Always;
        var across = h.abeam;
        if (!whole)
        {
            RigShapes.Yard(r, g, foot + Vector3.up * (high - 0.35f) + lean, across, 1.9f, 0.16f, 4f * (U(b.seed, 7, 9641) - 0.5f), false, 2, b.seed);
            return;
        }
        float yard = 0.56f + 0.1f * U(b.seed, 5, 9641);
        RigShapes.Yard(r, g, Vector3.Lerp(foot, head, yard), across, 2.6f + 0.09f * high, 0.24f, 14f * (U(b.seed, 6, 9641) - 0.5f), U(b.seed, 8, 9641) < 0.75f, lamps, b.seed);
        if (high > 17f) RigShapes.Yard(r, g, Vector3.Lerp(foot, head, 0.84f), across, 1.9f, 0.16f, 12f * (U(b.seed, 9, 9641) - 0.5f), false, 2, b.seed + 5);
        float rail = Mathf.Min(h.Rail(s), h.side + 1f);
        foreach (float hand in new[] { -1f, 1f }) RigShapes.Shrouds(g, Vector3.Lerp(foot, head, 0.74f), new[] { h.Skin(s - 0.7f, rail, hand, 0.05f), h.Skin(s + 0.4f, rail, hand, 0.05f), h.Skin(s + 1.5f, rail, hand, 0.05f) });
        RigShapes.Line(g, Vector3.Lerp(foot, head, 0.95f), h.On(0.2f, h.Rail(0f) + 0.3f, 0f) + h.fore * 2.6f, 0.15f, 0.045f, 3);
        RigShapes.Line(g, Vector3.Lerp(foot, head, 0.93f), h.On(h.length - 0.3f, h.Rail(h.length) + 0.1f, 0f), 0.4f, 0.04f, 4);
        if (U(b.seed, 10, 9641) < 0.6f) Pennant(g, head, b.seed, 1.6f, CityLooks.Linen);
    }

    static void Mizzen(KitRecipe r, Grown g, HullForm h, float s, float level, float high, int number)
    {
        var foot = h.On(s, level, 0f);
        var head = foot + Vector3.up * high - h.fore * 0.05f * high;
        RigShapes.Spar(g, foot - Vector3.up * 0.2f, head, 0.38f, 0.18f, OldTar, 8, 2);
        Vector3 low = Vector3.Lerp(foot, head, 0.34f) - h.fore * 2.6f - Vector3.up * 0.6f, peak = Vector3.Lerp(foot, head, 0.8f) + h.fore * 2f + Vector3.up * 1.2f;
        RigShapes.Spar(g, low, peak, 0.12f, 0.16f, OldPlank, 6);
        RigShapes.Furled(g, Vector3.Lerp(low, peak, 0.08f), Vector3.Lerp(low, peak, 0.92f), 0.17f, number, U(number, 5, 9642) < 0.5f ? RigShapes.TanSail : RigShapes.OldSail);
        foreach (float hand in new[] { -1f, 1f }) RigShapes.Shrouds(g, Vector3.Lerp(foot, head, 0.86f), new[] { h.Skin(s - 0.6f, level + 0.1f, hand), h.Skin(s + 0.7f, level + 0.1f, hand) });
        RigShapes.Lantern(r, g, low, 0.15f, 0.2f);
    }

    public static void Pennant(Grown g, Vector3 head, int number, float long_, string look) => RigShapes.Spread(g, 6, 1, (i, j) => head - Vector3.up * (0.05f + 0.34f * j * (1f - 0.12f * i) + 0.035f * i * i / 6f) + new Vector3(long_ * i / 6f, 0f, 0.14f * Mathf.Sin(1.3f * i + number)), look, Vector3.back);

    static void Bowsprit(KitRecipe r, Grown g, HullForm h, int number, float long_, string figure, bool lamp)
    {
        var foot = h.On(1.6f, h.Rail(1.6f) - 0.3f, 0f);
        var tip = h.On(0f, h.Rail(0f) + 0.25f, 0f) + h.fore * long_ + Vector3.up * long_ * 0.36f;
        RigShapes.Spar(g, foot, tip, 0.34f, 0.17f, OldTar, 8, 2);
        RigShapes.Line(g, Vector3.Lerp(foot, tip, 0.9f), h.On(0f, 1.3f, 0f) + h.fore * 0.25f, 0f, 0.05f, 1);
        if (lamp) RigShapes.Lantern(r, g, Vector3.Lerp(foot, tip, 0.93f) - Vector3.up * 0.1f, 0.35f, 0.2f);
        var at = h.On(0f, h.Rail(0f) - 0.55f, 0f) + h.fore * 0.42f;
        Figurehead(g, at, h.fore, 1f, number, figure, Fresh);
    }

    public static void Figurehead(Grown g, Vector3 at, Vector3 fore, float size, int number, string robe, string skin)
    {
        var side = Vector3.Cross(Vector3.up, fore).normalized;
        int kind = (int)(2.99f * U(number, 3, 9651));
        Vector3 P(float f, float y, float s = 0f) => at + (fore * f + Vector3.up * y + side * s) * size;
        g.Tube(new[] { P(-0.35f, -1.5f), P(0f, -0.95f), P(0.22f, -0.4f), P(0.32f, 0f), P(0.36f, 0.3f), P(0.4f, 0.46f) }, t => size * (t < 0.5f ? 0.13f + 0.32f * t : 0.29f - 0.34f * (t - 0.5f)), 9, (_, _) => robe, (a, t) => 1f + 0.1f * Mathf.Sin(a * 5f) * (1f - t));
        if (kind == 0)
        {
            g.Tube(new[] { P(0.42f, 0.4f), P(0.48f, 0.62f), P(0.52f, 0.86f) }, t => size * (0.09f + 0.11f * Mathf.Sin(Mathf.PI * Mathf.Clamp01(t * 0.8f + 0.2f))), 9, (_, _) => skin);
            g.Tube(new[] { P(0.36f, 0.94f), P(0.2f, 0.8f), P(0.08f, 0.4f), P(-0.1f, 0f) }, t => size * (0.2f - 0.1f * t), 7, (_, _) => robe == Red ? Gilt : OldPlank);
            foreach (float s in new[] { -1f, 1f }) g.Tube(new[] { P(0.34f, 0.26f, 0.2f * s), P(0.2f, -0.12f, 0.36f * s), P(0.42f, -0.3f, 0.2f * s) }, _ => size * 0.065f, 6, (_, _) => skin);
        }
        else if (kind == 1)
        {
            g.Tube(new[] { P(0.38f, 0.3f), P(0.42f, 0.7f), P(0.56f, 0.95f), P(0.78f, 0.88f), P(1.05f, 0.74f) }, t => size * (t < 0.6f ? 0.17f - 0.06f * t : 0.13f - 0.22f * (t - 0.6f)), 8, (_, _) => skin);
            foreach (float s in new[] { -1f, 1f }) g.Leaf(4, 3, (i, j) => P(0.25f - 0.32f * i, 0.25f - 0.16f * j + 0.1f * i, s * (0.2f + 0.14f * i + 0.03f * j)), skin);
        }
        else
        {
            g.Tube(new[] { P(0.38f, 0.3f), P(0.44f, 0.55f), P(0.62f, 0.7f), P(0.92f, 0.6f) }, t => size * (0.24f - 0.13f * t), 8, (_, _) => skin);
            foreach (float s in new[] { -1f, 1f }) g.Tube(new[] { P(0.46f, 0.66f, 0.1f * s), P(0.4f, 0.98f, 0.24f * s), P(0.56f, 1.22f, 0.26f * s) }, t => size * (0.06f - 0.045f * t), 5, (_, _) => Bleached);
        }
    }

    static void PlainStern(Grown g, HullForm h, string tone, float top, IReadOnlyList<HullHole> holes)
    {
        g.shown = GrownShown.Whole;
        HulkSkin.Stern(g, h, -0.4f, top, HulkSkin.Of(tone), 0f, top / HullPaint.Strake, 0f, holes);
        g.shown = GrownShown.Plain;
        HulkSkin.Stern(g, h, -0.4f, top, HulkSkin.Of(tone), 0f, top / HullPaint.Strake, 0f, null, 0f, 9f);
        g.shown = GrownShown.Always;
        Quarters(g, h, top, tone == Tar ? OldTar : OldPlank);
    }

    static bool Shut(HulkLandingPlan plan, SettlementBuilding b, HullForm h, HulkRoom room, HullHole o)
    {
        float y = (o.lo + o.hi) * 0.5f;
        var inner = h.Skin(o.at, y, o.hand, -0.45f);
        return HulkLanding.Abreast(plan, b, h.Skin(o.at, y, o.hand)) || room.Hides(new Vector2(inner.x, inner.z), o.lo - Freeboard(b.kit));
    }

    static void Side(KitRecipe r, Grown g, HullForm h, SettlementBuilding b, HulkLandingPlan plan)
    {
        float low = Freeboard(b.kit), xd = DoorX(b), sd = b.wide - xd, deck = DeckOf(b);
        var at = DoorAt(b);
        var gates = HulkLanding.GatesOf(b, h, plan);
        var holes = new List<HullHole>(gates) { new(-1f, sd, 0.5f, low - 0.1f, low + DoorHigh + 0.1f) };
        var ports = new List<(float s, float hand)>();
        foreach (float hand in new[] { -1f, 1f })
            for (float s = b.wide * 0.15f; s < b.wide * 0.9f; s += 2.35f)
                if (hand > 0f || Mathf.Abs(s - sd) > 1.75f) ports.Add((s, hand));
        float back = Mathf.Min(b.deep * 0.5f + 0.85f, b.deep - 2.55f), high = deck - 0.26f, house0 = b.wide * 0.55f, house1 = b.wide * 0.84f;
        Vector3 lo = new(b.wide - house1, deck + 0.02f, b.deep * 0.5f - 1.75f), hi = new(b.wide - house0, deck + 2.16f + 0.3f * U(b.seed, 16, 9601), b.deep * 0.5f + 1.75f);
        var who = HulkHousehold.Of(b.household.name);
        var plumb = HulkInside.Plumb(b);
        float from = sd - (2.3f + 0.4f * Mathf.Min(who.People, 5)), to = Mathf.Min(b.wide * 0.9f, Mathf.Max(house0 + 3.1f, sd + 3.4f + 0.35f * Mathf.Min(who.People, 5)));
        var climb = new HulkLadder(new Vector3(hi.x + 0.16f, 0.02f, hi.z - 0.52f), new Vector2(-1f, 0f), deck);
        var side = (HulkInside.Side)(int)(2.99f * U(b.seed, 17, 9601));
        float inset = side == HulkInside.Side.Ribbed ? 0.2f : 0.29f;
        var low0 = new HulkRoom("below deck", HulkInside.Edge(h, from + 0.06f, to - 0.06f, low + 0.12f, inset), 0.02f, high, new Vector2(xd, at.y + 1f));
        var up0 = new HulkRoom("in the deckhouse", HulkInside.Box(lo.x + 0.06f, lo.z + 0.06f, hi.x - 0.06f, hi.z - 0.06f), deck + 0.02f, hi.y - lo.y + 0.1f, climb.On(climb.Long + 0.4f));
        float hut = hi.x - 0.85f;
        low0.Doorway(xd, at.y + 0.34f, 0.94f);
        low0.Leave(new Vector2(xd, at.y + 0.8f), Vector2.right, 0.78f, 0.75f);
        up0.Leave(new Vector2(hut, lo.z + 0.4f), Vector2.right, 0.45f, 0.45f);
        up0.Use("the way out on deck", new Vector2(hut, lo.z + 0.42f));
        HulkInside.Climb(low0, up0, climb);
        HulkInside.Below(low0, who, b.seed, new Vector2(0f, -1f), new Vector2(1f, 0f), false);
        var pipe = HulkInside.Above(up0, who, b.seed, new Vector2(lo.x + 0.4f, hi.z), new Vector2(lo.x, lo.z), b.chimney, false);
        HullHole Opening(float s, float hand) => new(hand, s, 0.31f, low + 1.02f, low + 1.6f);
        foreach (var (s, hand) in ports.Where(q => !Shut(plan, b, h, low0, Opening(q.s, q.hand)))) holes.Add(Opening(s, hand));
        Hull(g, h, b.wall, b.wide, holes, striped: U(b.seed, 11, 9601) < 0.4f);
        int n = 0;
        foreach (var (s, hand) in ports) Port(r, g, h, s, low + 1.02f, hand, 0.31f, 0.58f, U(b.seed, n, 9602) < 0.3f ? Plank : OldTar, U(b.seed, n++, 9603) < 0.8f && !Shut(plan, b, h, low0, Opening(s, hand)), hand < 0f);
        Hung(g, h, b, holes);
        PlainStern(g, h, b.wall, h.Rail(b.wide), gates.Where(k => k.hand == 0f).ToList());
        var lit0 = HulkInside.Storey(r, low0);
        var lit1 = HulkInside.Storey(r, up0, 0.1f);
        lit1.hi.y += 0.45f;
        lit0.doors.Add(new Vector3(xd, 1.1f, at.y + 0.1f));
        lit1.doors.Add(new Vector3(hut, deck + 1.1f, lo.z));
        var gap = HulkInside.GapOf(h, climb);
        HulkInside.Hold(g, h, from, to, low, high, holes.Where(o => o.lo < low + 1.2f).ToList(), side, gap);
        Decked(g, h, 0.5f, b.wide, s => h.Rail(s) - HulkShapes.Bulwark, new HulkGap(house0, house1, -1.75f, 1.75f));
        HulkInside.Daylight(lit0, h, holes.Where(o => o.lo < low + 1.2f && o.lo > low + 0.5f), from, to);
        Floored(g, lo.x, lo.z, hi.x, hi.z, deck + 0.02f, climb, b.seed);
        HulkInside.Ladder(r, g, climb, 0.32f, true);
        Entered(r, g, xd, at.y, at.y + 0.34f, 0.94f, b.wall == Tar ? OldPlank : OldTar, U(b.seed, 12, 9601) < 0.5f ? Plank : Fresh);
        HulkInside.Fill(r, g, low0, lit0, plumb, b.seed, true);
        HulkInside.Fill(r, g, up0, lit1, plumb, b.seed + 1, false);
        HulkInside.Walls(r, g, low0, lit0, plumb, ports.Where(q => q.s > from && q.s < to).Select(q => h.Skin(q.s, low + 1.3f, q.hand, -0.25f)).Select(q => new Vector2(q.x, q.z)).Append(new Vector2(xd, at.y + 0.2f)).Append(climb.On(climb.Long * 0.6f)).ToList(), b.seed, 4);
        HulkInside.Lamps(r, g, low0, lit0, plumb, new Vector2(xd, b.deep * 0.5f - 0.3f), new Vector2(b.wide - to + 1.6f, b.deep * 0.5f - 0.6f), new Vector2(b.wide - from - 1.5f, b.deep * 0.5f + 0.7f));
        HulkInside.Overhead(r, g, low0, lit0, plumb, b.seed, 5, climb);
        HulkInside.Floorcloth(g, low0, new Vector2(xd - 0.6f, b.deep * 0.5f - 0.6f), 2.7f, 1.8f, who.cover, OldTar, b.seed);
        HulkInside.Floorcloth(g, up0, new Vector2((lo.x + hi.x) * 0.5f - 1.2f, b.deep * 0.5f - 0.5f), 2.4f, 1.5f, who.second, Brown, b.seed);
        HulkInside.Lamps(r, g, up0, lit1, plumb, new Vector2((lo.x + hi.x) * 0.5f - 0.5f, b.deep * 0.5f - 0.3f));
        float mast = b.wide * 0.3f;
        if (b.rise > 1f) Mast(r, g, h, b, mast, b.rise, 3);
        Bowsprit(r, g, h, b.seed, 1.6f + 1.4f * U(b.seed, 13, 9601), U(b.seed, 14, 9601) < 0.5f ? Bleached : Brown, U(b.seed, 15, 9601) < 0.55f);
        House(r, g, lo, hi, Plank, Tar, true, hut, b.seed, pipe, lit1);
        OnDeck(r, g, h, b, b.wide * 0.36f, house0, plan);
        Name(g, h, b.seed);
    }

    const float OarsReach = 1.4f;

    static void Hung(Grown g, HullForm h, SettlementBuilding b, IReadOnlyList<HullHole> holes)
    {
        g.shown = GrownShown.Whole;
        float low = Freeboard(b.kit);
        foreach (float hand in new[] { -1f, 1f })
            for (int k = 0; k < 13; k++)
            {
                float s = h.length * (0.12f + 0.062f * k) + 0.5f * U(b.seed + k, hand > 0f ? 1 : 2, 9661), y = low + (k % 2 == 0 ? 0.15f : 2.05f) + 0.3f * U(b.seed, k, 9662), half = 0.35f + 0.4f * U(b.seed + k, 3, 9663);
                float pick = U(b.seed + k, hand > 0f ? 5 : 6, 9664), reach = pick < 0.9f && pick >= (y > low + 1.5f ? 0.78f : 0.4f) ? OarsReach : half;
                bool shut = false;
                foreach (var o in holes) shut |= o.hand == hand && Mathf.Abs(o.at - s) < o.half + reach + 0.25f && o.lo < y + 0.7f && o.hi > y - 0.1f;
                if (shut || s > h.length * 0.92f) continue;
                Vector3 at = h.Skin(s, y, hand, 0.05f), n = h.Out(s, y, hand), up = Vector3.Cross(n, h.fore).normalized;
                if (up.y < 0f) up = -up;
                var turn = Quaternion.LookRotation(n, up);
                if (pick < 0.4f)
                {
                    int boards = 2 + (int)(2f * U(b.seed + k, 7, 9664));
                    for (int j = 0; j < boards; j++) RigShapes.Slab(g, U(b.seed + k, j, 9665) is var u && u < 0.35f ? Fresh : u < 0.7f ? Plank : OldPlank, at + up * (0.1f + 0.21f * j) + h.fore * (0.16f * (U(b.seed + k, j, 9666) - 0.5f)), new Vector3(2f * half + 0.3f * U(b.seed + k, j, 9667), 0.195f, 0.05f), turn * Quaternion.Euler(0f, 0f, 3f * (U(b.seed + k, j, 9668) - 0.5f)));
                    foreach (float x in new[] { -half * 0.75f, half * 0.75f }) RigShapes.Slab(g, Iron, at + h.fore * x + up * 0.105f * boards + n * 0.03f, new Vector3(0.05f, 0.2f * boards, 0.02f), turn);
                }
                else if (pick < 0.6f && y > low + 1.5f)
                {
                    RigShapes.Fender(g, at + n * 0.09f + up * 0.05f, n, 0.22f, 0.06f, k);
                    RigShapes.Spar(g, at - n * 0.05f + up * 0.24f, at + n * 0.22f + up * 0.28f, 0.05f, 0.04f, Iron, 5);
                }
                else if (pick < 0.78f && y > low + 1.5f)
                {
                    Vector3 a = at + h.fore * 0.75f + n * 0.12f + up * 0.45f, c = at - h.fore * 0.75f + n * 0.12f + up * 0.45f;
                    RigShapes.Net(g, a, c, c - Vector3.up * 0.85f - h.fore * -0.15f, a - Vector3.up * 1.05f, 0.12f, 0.16f);
                }
                else if (pick < 0.9f)
                {
                    foreach (float v in new[] { 0f, 0.22f }) RigShapes.Spar(g, at + h.fore * 1.3f + up * (0.35f + v) + n * 0.1f, at - h.fore * 1.4f + up * (0.3f + v) + n * 0.1f, 0.07f, 0.06f, v > 0f ? Fresh : Plank, 5);
                    foreach (float x in new[] { -0.8f, 0.8f }) RigShapes.Slab(g, OldTar, at + h.fore * x + up * 0.42f + n * 0.06f, new Vector3(0.08f, 0.5f, 0.12f), turn);
                }
            }
        g.shown = GrownShown.Always;
    }

    static void Name(Grown g, HullForm h, int number)
    {
        g.shown = GrownShown.Whole;
        foreach (float hand in new[] { -1f, 1f })
        {
            float s = h.length * 0.17f;
            for (int k = 0; k < 7; k++)
            {
                if (U(number, k, 9671) < 0.12f) continue;
                float at = s + 0.3f * k, y = h.Rail(at) - 0.72f;
                Vector3 p = h.Skin(at, y, hand, 0.05f), n = h.Out(at, y, hand);
                RigShapes.Slab(g, Bleached, p + Vector3.up * 0.13f, new Vector3(0.055f, 0.26f, 0.02f), Quaternion.LookRotation(n, Vector3.up));
                if (U(number, k, 9672) < 0.75f) RigShapes.Slab(g, Bleached, p + Vector3.up * (0.26f * U(number, k, 9673)) - h.fore * 0.08f, new Vector3(0.15f, 0.055f, 0.02f), Quaternion.LookRotation(n, Vector3.up));
            }
        }
        g.shown = GrownShown.Always;
    }

    static void OnDeck(KitRecipe r, Grown g, HullForm h, SettlementBuilding b, float from, float to, HulkLandingPlan plan)
    {
        float level = LevelAt(b, h, (from + to) * 0.5f), w = h.Wide((from + to) * 0.5f, level) - 0.55f;
        Vector3 P(float s, float across, float up = 0f) => h.On(s, LevelAt(b, h, s) + up, across);
        int kind = (int)(3.99f * U(b.seed, 21, 9601));
        float hand = U(b.seed, 22, 9601) < 0.5f ? -1f : 1f;
        if (kind != 1 && !(HulkLanding.GatesOf(b, h, plan).Count > 0 && kind == 2)) RigShapes.Awning(g, P(from - 0.6f, -w - 0.4f, 2.5f), P(from - 0.6f, w + 0.4f, 2.7f), P(to + 0.2f, w + 0.4f, 2.6f), P(to + 0.2f, -w - 0.4f, 2.35f), 0.4f, b.seed, b.roof);
        g.shown = GrownShown.Whole;
        if (kind != 1) foreach (float s in new[] { from - 0.6f, to + 0.2f }) foreach (float a in new[] { -w - 0.4f, w + 0.4f }) RigShapes.Spar(g, P(s, a, -0.2f), P(s, a, 2.75f), 0.09f, 0.07f, OldPlank, 5);
        RigShapes.Cask(g, P(b.kit == HighStern ? from + 0.3f : h.length * 0.2f, hand * (w - 0.5f)), 0.86f, 0.3f, false, 0f, Plank, RigShapes.Weed);
        RigShapes.Cask(g, P(b.kit == HighStern ? from + 1f : h.length * 0.225f, hand * (w - 0.35f)), 0.8f, 0.28f, false, 0f, Brown);
        RigShapes.Coil(g, P(h.length * 0.2f, -hand * (w - 0.7f)), 0.42f, 4);
        for (int k = 0; k < 3; k++) RigShapes.Spar(g, P(from + 0.4f, -hand * (w - 0.1f - 0.13f * k), 0.12f), P(to - 0.3f, -hand * (w - 0.05f - 0.13f * k), 0.12f + 0.1f * (k % 2)), 0.13f, 0.1f, k == 1 ? Fresh : OldPlank, 6);
        if (kind is 1 or 3)
        {
            Vector3 p = P(from - 0.4f, hand * (w - 0.3f), 2.3f), q = P(to, hand * (w - 0.3f), 2.3f);
            RigShapes.Line(g, p, q, 0.2f, 0.03f);
            string[] looks = { CityLooks.Linen, RigShapes.TanSail, CityLooks.Cloth, CityLooks.Woad, RigShapes.OldSail };
            for (int k = 0; k < 4; k++)
            {
                float t = 0.08f + 0.22f * k;
                RigShapes.Cloth(g, Vector3.Lerp(p, q, t) - Vector3.up * 0.14f, Vector3.Lerp(p, q, t + 0.15f) - Vector3.up * 0.17f, 0.7f + 0.5f * U(b.seed, k, 9681), k, looks[(int)(4.99f * U(b.seed, k, 9682))]);
            }
            foreach (var e in new[] { p, q }) RigShapes.Spar(g, e - Vector3.up * 2.3f, e + Vector3.up * 0.1f, 0.08f, 0.06f, OldPlank, 5);
        }
        g.shown = GrownShown.Always;
    }

    static void FamilyYard(KitRecipe r, Grown g, HullForm h, SettlementBuilding b, float from)
    {
        Vector3 P(float s, float across, float up = 0f) => h.On(s, LevelAt(b, h, s) + up, across);
        RigShapes.Awning(g, P(11.2f, -3.5f, 2.55f), P(11.2f, 3.5f, 2.75f), P(from - 0.1f, 3.3f, 2.5f), P(from - 0.1f, -3.3f, 2.35f), 0.42f, 5, RigShapes.Sail, 8, 0.16f);
        g.shown = GrownShown.Whole;
        foreach (float a in new[] { -3.3f, 3.3f }) RigShapes.Spar(g, P(11.2f, a, -0.2f), P(11.2f, a, 2.8f), 0.13f, 0.1f, OldPlank, 6);
        RigShapes.Cask(g, P(13.2f, -0.2f), 0.7f, 0.34f, false, 0f, Brown);
        g.Tube(new[] { P(13.2f, -0.2f, 0.7f), P(13.2f, -0.2f, 0.76f) }, _ => 0.78f, 14, (i, _) => i % 3 == 0 ? OldPlank : Plank);
        Crock(g, P(13f, 0.1f, 0.76f), 0.3f, CityLooks.Cob);
        foreach (var (s, a) in new[] { (13.5f, -0.6f), (13.4f, 0.2f), (12.9f, -0.5f) }) Crock(g, P(s, a, 0.76f), 0.11f, CityLooks.Smoked);
        foreach (var (s, a) in new[] { (12.1f, -0.3f), (14.2f, 0.1f), (13.3f, -1.4f) }) RigShapes.Cask(g, P(s, a), 0.4f, 0.21f, false, 0f, OldPlank);
        Vector3 lineA = P(3.4f, -2.6f, 2.6f), lineB = P(10.8f, -3.1f, 2.6f);
        RigShapes.Line(g, lineA, lineB, 0.25f, 0.03f);
        RigShapes.Spar(g, lineA - Vector3.up * 2.8f, lineA + Vector3.up * 0.1f, 0.1f, 0.08f, OldPlank, 6);
        string[] looks = { CityLooks.Linen, CityLooks.Woad, RigShapes.TanSail, CityLooks.Cloth, CityLooks.Linen, RigShapes.OldSail };
        for (int k = 0; k < 6; k++)
        {
            float t = 0.05f + 0.155f * k;
            Vector3 On(float q) => Vector3.Lerp(lineA, lineB, q) - Vector3.up * (q * (1f - q) + 0.02f);
            RigShapes.Cloth(g, On(t), On(t + (k == 1 || k == 4 ? 0.07f : 0.12f)), k == 1 ? 0.6f : 0.85f + 0.3f * U(3, k, 9683), k, looks[k]);
        }
        RigShapes.Spar(g, P(7f, 3f, -0.1f), P(7f, 3f, 3.4f), 0.16f, 0.12f, OldTar, 7);
        RigShapes.Spar(g, P(10.4f, 2.6f, -0.1f), P(10.4f, 2.6f, 3.35f), 0.16f, 0.12f, OldTar, 7);
        RigShapes.Spar(g, P(6.7f, 3f, 3.2f), P(10.7f, 2.6f, 3.2f), 0.15f, 0.13f, OldPlank, 7);
        foreach (float d in new[] { -0.27f, 0.27f }) RigShapes.Line(g, P(8.7f + d, 2.8f, 3.2f), P(8.7f + d, 2.35f, 0.5f), 0f, 0.035f, 1);
        RigShapes.Slab(g, Fresh, P(8.7f, 2.35f, 0.48f), new Vector3(0.28f, 0.05f, 0.68f), Quaternion.Euler(0f, 0f, 9f));
        RigShapes.Net(g, P(10.7f, 3.25f, 2.1f), P(14.6f, 3.2f, 2.1f), P(14.3f, 2.3f, 0.12f), P(11f, 2.1f, 0.12f), 0.3f, 0.2f);
        RigShapes.NetHeap(g, P(12.4f, 2.1f, 0.02f), 0.75f, 1.2f, 0.5f, 4, CityLooks.Net);
        RigShapes.Cask(g, P(4.6f, 1.6f), 0.95f, 0.36f, false, 0f, Plank, Weed);
        RigShapes.Awning(g, P(4f, 0.9f, 2.1f), P(4f, 2.4f, 2f), P(5.3f, 2.4f, 1.9f), P(5.3f, 0.9f, 2.1f), 0.55f, 9, RigShapes.OldSail, 2, 0.05f);
        foreach (var (s, a) in new[] { (4f, 0.9f), (4f, 2.4f), (5.3f, 2.4f), (5.3f, 0.9f) }) RigShapes.Spar(g, P(s, a), P(s, a, 2.1f), 0.07f, 0.06f, OldPlank, 5);
        RigShapes.Coil(g, P(6f, -2f), 0.4f, 4);
        for (int k = 0; k < 4; k++) Crock(g, P(15f, -1.9f + 0.36f * k), 0.28f + 0.09f * (k % 3), k % 2 == 0 ? CityLooks.Cob : Brown);
        RigShapes.Cask(g, P(11.9f, 0.9f), 0.42f, 0.36f, false, 0f, OldPlank);
        for (int k = 0; k < 5; k++) g.Tube(new[] { P(11.9f + 0.2f * Mathf.Cos(k * 1.3f), 0.9f + 0.2f * Mathf.Sin(k * 1.3f), 0.42f), P(11.9f, 0.9f, 0.6f + 0.03f * k), P(11.9f - 0.2f * Mathf.Cos(k * 1.3f), 0.9f - 0.2f * Mathf.Sin(k * 1.3f), 0.42f) }, _ => 0.09f, 7, (_, _) => looks[k % 6]);
        var toy = new HullForm { length = 0.8f, beam = 0.24f, side = 0.13f, draw = 0.05f, bowRise = 0.07f, sternRise = 0.05f, rake = 0.08f, bluff = 0.4f, stem = P(11.6f, -0.5f, 0.06f), fore = new Vector3(0.8f, 0f, 0.6f), abeam = new Vector3(0.6f, 0f, -0.8f), number = 3 };
        HulkShapes.Strakes(g, toy, 0f, 0.8f, _ => -0.05f, toy.Rail, 1, (_, _) => Red, null, 0.12f, false);
        HulkShapes.Deck(g, toy, 0.02f, 0.8f, _ => 0.11f, 0.06f, (_, _) => Fresh, 0.005f, 0.12f);
        RigShapes.Spar(g, toy.On(0.35f, 0.1f, 0f), toy.On(0.35f, 0.75f, 0f), 0.025f, 0.015f, OldPlank, 5);
        RigShapes.Spread(g, 3, 3, (i, j) => toy.On(0.3f + 0.05f * j, 0.7f - 0.17f * j, 0.2f * (i / 1.5f - 1f)), CityLooks.Linen, Vector3.up);
        RigShapes.Slab(g, OldTar, P(11.9f, -2.3f, 0.23f), new Vector3(1f, 0.44f, 0.56f), Quaternion.Euler(0f, 88f, 0f));
        RigShapes.Slab(g, Plank, P(11.9f, -2.3f, 0.47f), new Vector3(1.06f, 0.06f, 0.6f), Quaternion.Euler(0f, 88f, 0f));
        Figurehead(g, P(3.2f, 0.2f, 1.2f), Vector3.back, 0.55f, 4, RigShapes.Red, Fresh);
        g.shown = GrownShown.Always;
        for (int k = 0; k < 3; k++) RigShapes.Cloth(g, P(from + 0.03f, -0.4f + 1f * k, 3.62f), P(from + 0.03f, 0.3f + 1f * k, 3.62f), 0.7f + 0.15f * k, k, looks[(k + 1) % 6]);
        RigShapes.Lantern(r, g, P(13.2f, 0f, 2.35f), 0.1f, 0.16f);
    }

    static void Rails(Grown g, HullForm h, float from, float to, Func<float, float> level, float high, string look)
    {
        HulkShapes.Ribbon(g, h, from, to, s => level(s) + high - 0.09f, 0.09f, 0f, look, null, 1.2f, 0.12f);
        g.shown = GrownShown.Whole;
        foreach (float hand in new[] { -1f, 1f })
            for (float s = from; s < to - 0.1f; s += 1.2f) g.Rail(h.Skin(s, level(s), hand, -0.06f), h.Skin(Mathf.Min(to, s + 1.2f), level(Mathf.Min(to, s + 1.2f)), hand, -0.06f), high);
        foreach (float hand in new[] { -1f, 1f })
            for (float s = from + 0.1f; s < to; s += 0.36f) RigShapes.Spar(g, h.Skin(s, level(s), hand, -0.06f), h.Skin(s, level(s) + high, hand, -0.06f), 0.07f, 0.07f, look, 5);
        g.shown = GrownShown.Always;
    }

    static void Castle(KitRecipe r, Grown g, HullForm h, string tone, float from, float top, float cabin, Vector2? pipe, IReadOnlyList<float> rows, int across, bool rich, IReadOnlyList<HullHole> low, string trim, bool doored = true, float foot = -0.4f, float smoke = 0.3f, float decked = 999f, Func<HullHole, bool> shut = null)
    {
        float Top(float s) => top + 0.5f * Mathf.Pow((s - from) / (h.length - from), 2f);
        var holes = new List<HullHole>();
        var panes = new List<(float x, float y, float half, float high)>();
        foreach (float y in rows)
        {
            float w = h.Wide(h.length, y) - 0.3f, each = 2f * w / across;
            for (int k = 0; k < across; k++) panes.Add((-w + each * (k + 0.5f), y, each * 0.36f, 1.05f));
        }
        foreach (var (x, y, half, high) in panes) holes.Add(new HullHole(0f, x, half, y, y + high));
        if (low != null) holes.AddRange(low);
        string upper = HulkSkin.Of(tone == Tar ? OldTar : tone);
        float over = Top(h.length), wale = Mathf.Clamp(h.Rail(h.length), foot, over), rowsUp = (top - h.side) / 0.34f;
        void Skinned(IReadOnlyList<HullHole> ports, IReadOnlyList<HullHole> panes, float step, float every)
        {
            HulkSkin.Sides(g, h, from, h.length, h.Rail, Top, upper, Raised, rowsUp, float.NaN, ports, step, every);
            HulkSkin.Stern(g, h, foot, wale, HulkSkin.Of(tone), foot > 0f ? Raised : 0f, (wale - Mathf.Max(foot, 0f)) / HullPaint.Strake, Mathf.Max(foot, 0f), panes, 0f, every);
            HulkSkin.Stern(g, h, wale, over, upper, Raised, (over - wale) / 0.34f, wale, panes, 0f, every);
        }
        g.shown = GrownShown.Whole;
        Skinned(CastlePorts(h, from, cabin), holes, 1.1f, HulkSkin.RowsEvery);
        g.shown = GrownShown.Plain;
        Skinned(null, null, 2.4f, 9f);
        g.shown = GrownShown.Always;
        var way = -h.fore;
        var facing = Quaternion.LookRotation(way, Vector3.up);
        foreach (var (x, y, half, high) in panes)
        {
            var at = h.On(h.length, y, x);
            g.shown = GrownShown.Whole;
            RigShapes.Plug(g.Of(Lamp), at - way * 0.06f, h.abeam, (Vector3.up + way * 0.16f), way, 2f * half, high);
            foreach (float d in new[] { -half - 0.03f, 0f, half + 0.03f }) RigShapes.Beam(g, trim, at + h.abeam * d + way * 0.02f, at + h.abeam * d + Vector3.up * high + way * (0.02f + 0.16f * high), d == 0f ? 0.05f : 0.09f, 0.1f);
            foreach (float v in new[] { -0.03f, 0.5f * high, high + 0.03f }) RigShapes.Slab(g, trim, at + Vector3.up * v + way * (0.02f + 0.16f * v), new Vector3(2f * half + 0.16f, v > 0f && v < high ? 0.04f : 0.09f, 0.1f), facing);
            g.shown = GrownShown.Always;
        }
        g.shown = GrownShown.Plain;
        foreach (float y in rows) HulkSkin.Panes(g, h, y, 1.05f, h.Wide(h.length, y) - 0.3f, across);
        g.shown = GrownShown.Always;
        foreach (float y in rows) r.Glow(SolidShape.Box, Lamp, h.On(h.length, y + 0.5f, 0f) + way * 0.9f, new Vector3(h.beam * 0.3f, 1f, h.beam * 0.3f), Quaternion.identity);
        foreach (var o in CastlePorts(h, from, cabin)) Port(r, g, h, o.at, o.lo, o.hand, o.half, o.hi - o.lo, (int)(o.at * 3f) % 2 == 0 ? OldTar : Plank, shut == null || !shut(o), o.at < from + 1.5f);
        Decked(g, h, from, Mathf.Min(decked, h.length), s => Top(s) - 0.02f);
        float w0 = h.Wide(from, cabin + 1f);
        int boards = Mathf.RoundToInt(2f * w0 / 0.27f);
        g.shown = GrownShown.Whole;
        for (int k = 0; k < boards; k++)
        {
            float x = -w0 + 2f * w0 * (k + 0.5f) / boards;
            Vector3 a = h.On(from, !doored && Mathf.Abs(x) < 0.95f ? cabin + 2.42f : doored && Mathf.Abs(x - CabinDoor) < 0.46f ? cabin + 1.98f : cabin - 0.1f, x), c = h.On(from, Top(from), x * h.Wide(from, Top(from)) / w0);
            RigShapes.Slab(g, k % 7 == 1 ? Fresh : k % 3 == 0 ? OldPlank : Plank, (a + c) * 0.5f, new Vector3(2f * w0 / boards + 0.002f, Vector3.Distance(a, c), 0.06f + 0.02f * (k % 2)), Quaternion.LookRotation(way, (c - a).normalized));
        }
        if (doored)
        {
            foreach (float x in new[] { -0.5f, 0.5f }) RigShapes.Slab(g, OldTar, h.On(from, cabin + 1f, CabinDoor + x), new Vector3(0.1f, 2.05f, 0.14f), facing);
            RigShapes.Slab(g, OldTar, h.On(from, cabin + 2.02f, CabinDoor), new Vector3(1.14f, 0.1f, 0.16f), facing);
            for (int k = 0; k < 4; k++) RigShapes.Slab(g, k == 1 ? Fresh : Plank, h.On(from, cabin + 0.98f, CabinDoor + 0.62f) + h.fore * (0.14f + 0.2f * k), new Vector3(0.04f, 1.86f, 0.19f), Quaternion.LookRotation(h.fore, Vector3.up));
        }
        g.shown = GrownShown.Plain;
        if (doored) RigShapes.Slab(g, Plank, h.On(from, (cabin + top) * 0.5f, 0f), new Vector3(2f * w0, top - cabin, 0.1f), facing);
        g.shown = GrownShown.Always;
        Rails(g, h, from, h.length - 0.05f, s => Top(s), 0.9f, trim);
        Quarters(g, h, Top(h.length), tone == Tar ? OldTar : OldPlank);
        float wide = h.Wide(from, Top(from)) - 0.1f, ladder = h.beam > 9f ? 99f : -wide + 0.75f;
        foreach (var (a, c) in ladder > 90f ? new[] { (-1.9f, 3.3f) } : new[] { (ladder + 0.5f, wide), (-wide, ladder - 0.5f) })
        {
            RigShapes.Beam(g, trim, h.On(from + 0.08f, Top(from) + 0.88f, a), h.On(from + 0.08f, Top(from) + 0.88f, c), 0.09f, 0.08f);
            g.shown = GrownShown.Whole;
            for (float x = a; x < c; x += 0.36f) RigShapes.Spar(g, h.On(from + 0.08f, Top(from), x), h.On(from + 0.08f, Top(from) + 0.86f, x), 0.07f, 0.07f, trim, 5);
            g.shown = GrownShown.Always;
        }
        if (ladder < 90f) Stairs(g, h.On(from - 1.5f, cabin, ladder), h.On(from, Top(from), ladder), 0.7f, Plank, false);
        float wt = h.Wide(h.length, Top(h.length) + 0.5f);
        g.Tube(Enumerable.Range(0, 9).Select(i => h.On(h.length, Top(h.length) + 0.75f + 0.5f * Mathf.Sin(Mathf.PI * i / 8f), Mathf.Lerp(-wt, wt, i / 8f))).ToArray(), _ => 0.085f, 6, (_, _) => trim);
        g.shown = GrownShown.Whole;
        for (int i = 1; i < 12; i++) RigShapes.Spar(g, h.On(h.length, Top(h.length), Mathf.Lerp(-wt, wt, i / 12f)), h.On(h.length, Top(h.length) + 0.75f + 0.48f * Mathf.Sin(Mathf.PI * i / 12f), Mathf.Lerp(-wt, wt, i / 12f)), 0.07f, 0.07f, trim, 5);
        g.shown = GrownShown.Always;
        int lamps = rich ? 3 : 1;
        for (int k = 0; k < lamps; k++)
        {
            float x = (k - (lamps - 1) * 0.5f) * wt * 0.8f, up = Top(h.length) + 1.2f + (x == 0f ? 0.7f : 0.35f);
            var hook = h.On(h.length, up, x) + way * 0.35f;
            RigShapes.Spar(g, h.On(h.length, Top(h.length) + 0.8f, x), hook - Vector3.up * 0.1f, 0.08f, 0.05f, Iron, 5);
            RigShapes.Lantern(r, g, hook + Vector3.up * 0.55f, 0f, rich ? 0.27f : 0.22f);
        }
        if (pipe is { } p) Pipe(r, g, new Vector3(p.x, h.stem.y + Top(from), p.y), 1.7f, 0.11f, smoke);
    }

    const float CabinDoor = 0.9f, Raised = 5f;

    static List<HullHole> CastlePorts(HullForm h, float from, float cabin, Func<HullHole, bool> shut = null)
    {
        var holes = new List<HullHole>();
        for (int k = 0; k < (int)((h.length - from - 0.8f) / 1.7f); k++)
            foreach (float hand in new[] { -1f, 1f }) holes.Add(new HullHole(hand, from + 1.1f + 1.7f * k, 0.27f, cabin + 0.95f, cabin + 1.55f));
        if (shut != null) holes.RemoveAll(o => shut(o));
        return holes;
    }

    static void SternWall(Grown g, HullForm h, float cabin, float top, float row, int across, string look, float inward = 0.21f)
    {
        bool was = g.within;
        g.within = true;
        g.shown = GrownShown.Whole;
        var turn = Quaternion.LookRotation(h.fore, Vector3.up);
        float w = h.Wide(h.length, row) - 0.3f, each = 2f * w / across, half = each * 0.36f;
        Vector3 At(float x, float y) => h.On(h.length, y, x) + h.fore * inward;
        void Rows(float y0, float y1)
        {
            int n = Mathf.Max(1, Mathf.RoundToInt((y1 - y0) / 0.22f));
            for (int k = 0; k < n; k++)
            {
                float y = Mathf.Lerp(y0, y1, (k + 0.5f) / n);
                RigShapes.Slab(g, U(h.number + k, (int)(y * 9f), 9626) < 0.3f ? OldPlank : look, At(0f, y), new Vector3(2f * h.Wide(h.length, y) - 0.6f, (y1 - y0) / n + 0.002f, 0.04f + 0.02f * (k % 2)), turn);
            }
        }
        Rows(cabin, row - 0.04f);
        Rows(row + 1.08f, top);
        for (int k = 0; k <= across; k++)
        {
            float x0 = k == 0 ? -w : -w + each * (k - 0.5f) + half, x1 = k == across ? w : -w + each * (k + 0.5f) - half, x = (x0 + x1) * 0.5f;
            RigShapes.Beam(g, k % 2 == 0 ? OldPlank : look, At(x, row - 0.06f), At(x, row + 1.1f), x1 - x0, 0.06f);
        }
        RigShapes.Slab(g, Brown, At(0f, row - 0.05f) + h.fore * 0.08f, new Vector3(2f * w + 0.4f, 0.05f, 0.2f), turn);
        g.within = was;
        g.shown = GrownShown.Always;
    }

    static void Quarters(Grown g, HullForm h, float top, string look)
    {
        foreach (float hand in new[] { -1f, 1f }) g.Tube(Enumerable.Range(0, 7).Select(i => h.Skin(h.length, Mathf.Lerp(-0.3f, top + 0.05f, i / 6f), hand, 0.01f)).ToArray(), _ => 0.085f, 6, (_, _) => look, null, false);
    }

    static void Gallery(KitRecipe r, Grown g, HullForm h, float y, float out_, string trim, string tone)
    {
        var way = -h.fore;
        float w = h.Wide(h.length, y) + 0.12f;
        var mid = h.On(h.length, y, 0f);
        g.Sheet(8, 1, (i, j) => mid + h.abeam * Mathf.Lerp(-w, w, i / 8f) + way * (j == 0 ? -0.1f : out_ * (0.75f + 0.25f * Mathf.Sin(Mathf.PI * i / 8f))), (i, _) => i % 3 == 1 ? OldPlank : Plank, false, true);
        g.Sheet(8, 1, (i, j) => mid - Vector3.up * 0.13f + h.abeam * Mathf.Lerp(-w, w, i / 8f) + way * (j == 0 ? -0.1f : out_ * (0.75f + 0.25f * Mathf.Sin(Mathf.PI * i / 8f))), (_, _) => tone);
        Vector3 Edge(float t, float up) => mid + h.abeam * Mathf.Lerp(-w, w, t) + way * (out_ * (0.75f + 0.25f * Mathf.Sin(Mathf.PI * t))) + Vector3.up * up;
        var front = g.Of(trim);
        for (int i = 0; i < 8; i++) RigShapes.Flat(front, Edge(i / 8f, -0.16f), Edge((i + 1) / 8f, -0.16f), Edge((i + 1) / 8f, 0.04f), Edge(i / 8f, 0.04f), way);
        g.Tube(Enumerable.Range(0, 9).Select(i => Edge(i / 8f, 0.88f)).ToArray(), _ => 0.055f, 5, (_, _) => trim);
        foreach (float t in new[] { 0f, 1f }) RigShapes.Beam(g, trim, Edge(t, 0.88f), Edge(t, 0.88f) - way * (out_ * 0.75f), 0.09f, 0.09f);
        g.shown = GrownShown.Whole;
        for (int i = 0; i <= 16; i++) RigShapes.Spar(g, Edge(i / 16f, 0f), Edge(i / 16f, 0.88f), 0.06f, 0.06f, trim, 5);
        for (int k = 0; k < 4; k++)
        {
            float t = 0.08f + 0.28f * k;
            var root = mid + h.abeam * Mathf.Lerp(-w, w, t) - Vector3.up * 0.85f + way * (-0.16f * 0.85f + 0.02f);
            g.Tube(new[] { root, root + Vector3.up * 0.35f + way * 0.16f, Edge(t, -0.14f) - way * 0.1f }, _ => 0.075f, 5, (_, _) => trim);
        }
        g.shown = GrownShown.Always;
    }

    static void Stern(KitRecipe r, Grown g, HullForm h, SettlementBuilding b, HulkLandingPlan plan)
    {
        float low = Freeboard(b.kit), xc = b.wide * 0.5f, deck = DeckOf(b);
        bool rich = b.household.standing == Standing.High, inn = b.household.name == "the inn";
        string trim = b.wall == Tar ? Bleached : b.wall == Bleached ? OldTar : OldPlank;
        float from = h.length * 0.66f, cabin = low + deck, top = cabin + (rich ? 2.65f : 2.4f), ports = h.length * 0.14f;
        var gates = HulkLanding.GatesOf(b, h, plan);
        var holes = new List<HullHole>(gates);
        var side = new List<(float s, float hand)>();
        foreach (float hand in new[] { -1f, 1f })
            for (float s = ports; s < h.length * 0.95f; s += 2.4f) side.Add((s, hand));
        var at = DoorAt(b);
        var lowHoles = new List<HullHole> { new(0f, 0f, 0.5f, low - 0.1f, low + DoorHigh + 0.12f) };
        var who = HulkHousehold.Of(b.household.name);
        var plumb = HulkInside.Plumb(b);
        var look = (HulkInside.Side)(int)(2.99f * U(b.seed, 17, 9601));
        float hand0 = U(b.seed, 18, 9601) < 0.5f ? -1f : 1f, first = h.length - (who.People > 3 || inn ? 8.6f : who.People > 1 ? 7.8f : 7f), high = deck - 0.26f, over = top - cabin - 0.14f;
        var climb = new HulkLadder(new Vector3(xc + hand0 * 2.02f, 0.02f, 3.5f), new Vector2(0f, 1f), deck);
        var low0 = new HulkRoom("below", HulkInside.Edge(h, first + 0.06f, h.length - 0.42f, low + 0.12f, look == HulkInside.Side.Ribbed ? 0.2f : 0.29f), 0.02f, high, new Vector2(xc, 1.9f));
        var up0 = new HulkRoom("in the stern cabin", HulkInside.Edge(h, from + 0.08f, h.length - 0.34f, cabin + 0.1f, 0.28f), deck + 0.02f, over, climb.On(climb.Long + 0.4f));
        low0.Doorway(xc, 0.86f, 0.98f);
        low0.Leave(new Vector2(xc, 1.6f), Vector2.right, 0.8f, 0.72f);
        var out_ = h.On(from + 0.5f, cabin, CabinDoor);
        up0.Leave(new Vector2(out_.x, out_.z), Vector2.right, 0.48f, 0.5f);
        up0.Use("the way out on deck", new Vector2(out_.x, out_.z));
        HulkInside.Climb(low0, up0, climb);
        Vector2? pipe;
        if (inn)
        {
            HulkInside.TapRoom(low0, who, b.seed, new Vector2(xc, 9f));
            pipe = HulkInside.InnRooms(up0, b.seed, xc);
        }
        else
        {
            up0.Put(HulkThings.WindowSeat(who.second), new Vector2(xc, 0f), true, false);
            HulkInside.Below(low0, who, b.seed, new Vector2(0f, -1f), new Vector2(1f, 0f), true);
            pipe = HulkInside.Above(up0, who, b.seed, new Vector2(xc - hand0 * 2.8f, 2.6f), new Vector2(xc - hand0 * 2.6f, 7f), b.chimney, true);
        }
        HullHole Opening(float s, float hand) => new(hand, s, 0.3f, low + 1f, low + 1.55f);
        bool ShutAbove(HullHole o) => Shut(plan, b, h, up0, o);
        foreach (var (s, hand) in side.Where(q => !Shut(plan, b, h, low0, Opening(q.s, q.hand)))) holes.Add(Opening(s, hand));
        Hull(g, h, b.wall, h.length, holes.Concat(CastlePorts(h, from, cabin, ShutAbove)).ToList(), striped: U(b.seed, 11, 9601) < 0.5f);
        int n = 0;
        foreach (var (s, hand) in side) Port(r, g, h, s, low + 1f, hand, 0.3f, 0.55f, U(b.seed, n, 9602) < 0.4f ? Plank : OldTar, U(b.seed, n++, 9603) < 0.7f && !Shut(plan, b, h, low0, Opening(s, hand)), n % 3 == 0);
        Hung(g, h, b, holes);
        var lit0 = HulkInside.Storey(r, low0);
        var lit1 = HulkInside.Storey(r, up0);
        lit0.doors.Add(new Vector3(xc, 1.1f, 0.9f));
        lit1.doors.Add(new Vector3(out_.x, deck + 1.1f, out_.z + 0.45f));
        var gap = HulkInside.GapOf(h, climb);
        HulkInside.Hold(g, h, first, h.length - 0.05f, low, high, holes.Where(o => o.lo < low + 1.2f).ToList(), look, gap, true, true, false);
        HulkInside.Hold(g, h, from + 0.04f, h.length - 0.3f, cabin + 0.02f, over, CastlePorts(h, from, cabin, ShutAbove), rich ? HulkInside.Side.Washed : HulkInside.Side.Lined, null, false, true, false, gap);
        SternWall(g, h, cabin, top, cabin + 0.62f, rich ? 5 : 4, rich ? CityLooks.OldLimewash : Plank);
        g.within = true;
        g.shown = GrownShown.Whole;
        for (int k = 0; k < 22; k++)
        {
            float half = h.Wide(h.length, low + 1.4f) - 0.1f, x = -half + 2f * half * (k + 0.5f) / 22f, foot = Mathf.Abs(x) < 0.6f ? low + DoorHigh + 0.08f : low;
            RigShapes.Beam(g, k % 3 == 0 ? OldPlank : look == HulkInside.Side.Washed ? CityLooks.OldLimewash : Plank, h.On(h.length, foot, x) + h.fore * 0.13f, h.On(h.length, low + high + 0.05f, x) + h.fore * 0.13f, 2f * half / 22f + 0.002f, 0.04f);
        }
        g.within = false;
        g.shown = GrownShown.Always;
        HulkInside.Daylight(lit0, h, holes.Where(o => o.lo < low + 1.2f && o.lo > low + 0.5f), first, h.length - 0.3f);
        HulkInside.Daylight(lit1, h, CastlePorts(h, from, cabin, ShutAbove), from, h.length);
        for (int k = -1; k <= 1; k++) lit1.windows.Add((h.On(h.length, cabin + 1.15f, 1.7f * k) + h.fore * 0.35f, 1.3f, RigShapes.Sail));
        HulkInside.Ladder(r, g, climb, 0.34f, true);
        HulkInside.Fill(r, g, low0, lit0, plumb, b.seed, true);
        HulkInside.Fill(r, g, up0, lit1, plumb, b.seed + 1, false);
        var shut = side.Where(q => q.s > first).Select(q => h.Skin(q.s, low + 1.3f, q.hand, -0.25f)).Select(q => new Vector2(q.x, q.z)).Append(new Vector2(xc, 1f)).Append(climb.On(climb.Long * 0.6f, -0.4f)).Append(climb.On(climb.Long * 0.6f, 0.4f)).ToList();
        HulkInside.Walls(r, g, low0, lit0, plumb, shut, b.seed, 4);
        HulkInside.Lamps(r, g, low0, lit0, plumb, new Vector2(xc - 0.5f * hand0, 3.4f), new Vector2(xc - 0.4f * hand0, 7f));
        HulkInside.Lamps(r, g, up0, lit1, plumb, new Vector2(xc - 0.5f * hand0, 3.4f), new Vector2(xc, 6.6f));
        HulkInside.Overhead(r, g, low0, lit0, plumb, b.seed, 4, climb);
        HulkInside.Floorcloth(g, low0, new Vector2(xc, 3.6f), 1.8f, 2.7f, who.cover, OldTar, b.seed);
        HulkInside.Floorcloth(g, up0, new Vector2(xc - 0.3f * hand0, 3.9f), 2.4f, 2.7f, rich ? CityLooks.Madder : who.second, rich ? CityLooks.Woad : Brown, b.seed);
        Castle(r, g, h, b.wall, from, top, cabin, pipe, new[] { cabin + 0.62f }, rich ? 5 : 4, rich, lowHoles, trim, shut: ShutAbove);
        Gallery(r, g, h, cabin + 0.02f, rich ? 0.95f : 0.62f, trim, b.wall);
        foreach (float x in new[] { -2.1f, 2.1f })
        {
            var p = h.On(h.length, low + 0.95f, x);
            RigShapes.Slab(g, trim, p + Vector3.up * 0.3f + h.fore * -0.04f, new Vector3(0.72f, 0.72f, 0.14f), Quaternion.identity);
            RigShapes.Slab(g, Lamp, p + Vector3.up * 0.3f + h.fore * -0.12f, new Vector3(0.52f, 0.52f, 0.04f), Quaternion.identity);
            RigShapes.Slab(g, OldTar, p + Vector3.up * 0.3f + h.fore * -0.15f, new Vector3(0.05f, 0.52f, 0.03f), Quaternion.identity);
        }
        Decked(g, h, 0.5f, from, s => h.Rail(s) - HulkShapes.Bulwark);
        Entered(r, g, xc, at.y, 0.86f, 0.98f, trim, b.wall == Tar ? Fresh : Plank);
        if (b.rise > 1f) Mast(r, g, h, b, h.length * 0.3f, b.rise, inn ? 6 : 3);
        if (b.rise > 20f) Mizzen(r, g, h, from + 2.2f, top, b.rise * 0.52f, b.seed);
        Bowsprit(r, g, h, b.seed, 1.8f + 1.4f * U(b.seed, 13, 9601), inn ? Fresh : rich ? Bleached : Brown, U(b.seed, 15, 9601) < 0.6f);
        if (b.household.name == Family) FamilyYard(r, g, h, b, from);
        else OnDeck(r, g, h, b, h.length * 0.35f, from - 0.4f, plan);
        Name(g, h, b.seed);
        if (inn) Sign(r, g, new Vector3(0.1f, 2.9f, 0.1f));
    }

    static void Sign(KitRecipe r, Grown g, Vector3 at)
    {
        RigShapes.Spar(g, at + new Vector3(0.5f, -0.5f, 0.5f), at + new Vector3(-0.5f, 0.5f, -1f), 0.13f, 0.09f, Fresh, 6);
        var end = at + new Vector3(-0.4f, 0.4f, -0.85f);
        RigShapes.Lantern(r, g, end, 0.3f, 0.36f);
        RigShapes.Slab(g, OldTar, end - Vector3.up * 1.45f, new Vector3(1.1f, 0.4f, 0.06f), Quaternion.identity);
        for (int k = 0; k < 5; k++) RigShapes.Slab(g, Bleached, end + new Vector3(0.18f * (k - 2), -1.45f, -0.045f), new Vector3(k % 2 == 0 ? 0.1f : 0.05f, 0.22f, 0.02f), Quaternion.identity);
        foreach (float x in new[] { -0.4f, 0.4f }) RigShapes.Line(g, end + new Vector3(x, -1.25f, 0f), end + new Vector3(x * 0.3f, -0.95f, 0f), 0f, 0.025f, 1);
    }

    static void Sunk(KitRecipe r, Grown g, HullForm h, SettlementBuilding b)
    {
        float low = Freeboard(b.kit), xc = b.wide * 0.5f;
        var holes = new List<HullHole>();
        int count = Mathf.RoundToInt((h.side + 0.1f) / 0.3f);
        foreach (float hand in new[] { -1f, 1f })
            for (int j = 0; j < count; j++)
            {
                float gone = 0.15f + 2.2f * U(b.seed + j, hand > 0f ? 1 : 2, 9701) * (0.4f + j / (float)count);
                holes.Add(new HullHole(hand, h.length - gone * 0.5f, gone * 0.5f, h.side * j / count - 0.02f, h.side * (j + 1) / count + (j == count - 1 ? 3f : 0f)));
            }
        g.shown = GrownShown.Whole;
        HulkSkin.Sides(g, h, 0f, h.length, _ => -h.draw, h.Rail, HulkSkin.Of(b.wall), 0f, count, 0f, holes, 0.9f, 0.5f);
        HulkSkin.Lining(g, h, 0f, h.length - 1.2f, _ => 0.4f, h.Rail, 0.1f);
        for (int k = 0; k < 5; k++)
            foreach (float hand in new[] { -1f, 1f })
            {
                float s = h.length - 0.3f - 0.75f * k;
                g.Tube(new[] { h.Skin(s, 0.2f, hand, -0.12f), h.Skin(s, h.side * 0.6f, hand, -0.1f), h.Skin(s, h.side + 0.35f * U(b.seed, k, 9703) + 0.1f, hand, -0.06f) }, _ => 0.07f, 5, (_, _) => OldTar);
            }
        g.shown = GrownShown.Plain;
        HulkSkin.Sides(g, h, 0f, h.length - 0.8f, _ => -0.4f, h.Rail, HulkSkin.Of(b.wall), 0f, count, 0f, null, 2.4f, 9f);
        g.shown = GrownShown.Always;
        HulkShapes.Ribbon(g, h, 0f, h.length - 2.4f, h.Rail, 0.09f, 0.07f, OldPlank, null, 1.6f, 0.14f);
        HulkShapes.Stem(g, h, OldTar, 0.5f);
        Decked(g, h, 0.6f, h.length, _ => low - 0.005f);
        float ridge = 3.2f, eave = 0.98f, z1 = Mathf.Min(b.deep - 2.9f, SunkAt + 7.6f), half = b.wide * 0.5f - 0.12f;
        float Roof(float x) => Mathf.Lerp(ridge - 0.34f, eave - 0.2f, Mathf.Abs(x - xc) / (half + 0.1f));
        r.Begin(KitPart.Panel, Plank);
        const int boards = 14;
        for (int k = 0; k < boards; k++)
        {
            float x0 = -half + 2f * half * k / boards, x1 = x0 + 2f * half / boards, xm = (x0 + x1) * 0.5f, high = Roof(xc + xm) + 0.24f;
            if (Mathf.Abs(xm) < 0.5f) r.Box(k % 2 == 0 ? OldPlank : Plank, new Vector3(xc + x0, DoorHigh + 0.05f, SunkAt), new Vector3(xc + x1 - 0.01f, high, SunkAt + 0.07f));
            else r.Box(U(b.seed, k, 9704) < 0.3f ? Fresh : U(b.seed, k, 9705) < 0.4f ? OldPlank : Plank, new Vector3(xc + x0, 0f, SunkAt), new Vector3(xc + x1 - 0.01f, high, SunkAt + 0.07f));
        }
        var top = new[] { new Vector3(xc, ridge, SunkAt - 0.75f), new Vector3(xc, ridge + 0.1f, z1) };
        foreach (float s in new[] { -1f, 1f })
        {
            Vector3 e0 = new(xc + s * (half + 0.24f), eave, SunkAt - 0.55f), e1 = new(xc + s * (half + 0.12f), eave + 0.03f, z1);
            RigShapes.Awning(g, top[0], top[1], e1, e0, 0.05f, b.seed + (int)s, s > 0f ? b.roof : b.roof == RigShapes.Sail ? RigShapes.OldSail : RigShapes.Sail, 6, 0.08f);
        }
        g.shown = GrownShown.Whole;
        foreach (float s in new[] { -1f, 1f })
            for (int k = 0; k < 3; k++) RigShapes.Beam(g, U(b.seed + k, (int)s + 2, 9707) < 0.4f ? Fresh : OldPlank, h.Skin(h.length - b.deep + 0.3f + b.deep - SunkAt, h.side + 0.09f + 0.13f * k, s, -0.02f), new Vector3(xc + s * (half + 0.02f), h.side - low + 0.09f + 0.13f * k, z1), 0.04f, 0.125f);
        g.shown = GrownShown.Always;
        g.Leaf(4, 5, (i, j) => Vector3.Lerp(new Vector3(xc + Mathf.Lerp(-half, half, i / 4f), 0f, z1), new Vector3(xc + Mathf.Lerp(-half, half, i / 4f) * 0.98f, Roof(xc + Mathf.Lerp(-half, half, i / 4f)) + 0.28f, z1), j / 5f), b.seed % 2 == 0 ? RigShapes.TanSail : RigShapes.OldSail);
        RigShapes.Spar(g, new Vector3(xc, 0f, SunkAt - 0.7f) + Vector3.right * 0.95f, top[0] + new Vector3(-0.1f, 0.25f, 0f), 0.11f, 0.08f, OldPlank, 6);
        RigShapes.Spar(g, new Vector3(xc, 0f, SunkAt - 0.7f) - Vector3.right * 0.95f, top[0] + new Vector3(0.1f, 0.25f, 0f), 0.11f, 0.08f, OldPlank, 6);
        RigShapes.Spar(g, new Vector3(xc, 0f, z1 + 0.5f), new Vector3(xc + 0.25f, ridge + b.rise, z1 + 0.35f), 0.3f, 0.18f, OldTar, 7);
        RigShapes.Line(g, top[0], new Vector3(xc, h.Rail(0f) - low, b.deep), 0.1f, 0.05f, 3);
        var who = HulkHousehold.Of(b.household.name);
        var plumb = HulkInside.Plumb(b);
        float inner = h.Wide(b.deep - SunkAt - 0.3f, low + 0.15f) - 0.16f, inner1 = h.Wide(b.deep - z1 + 0.1f, low + 0.15f) - 0.16f;
        var room = new HulkRoom("under the sail", new[] { new Vector2(xc - inner, SunkAt + 0.16f), new Vector2(xc + inner, SunkAt + 0.16f), new Vector2(xc + inner1, z1 - 0.06f), new Vector2(xc - inner1, z1 - 0.06f) }, 0.02f, ridge - 0.3f, new Vector2(xc, SunkAt + 1.3f)) { roof = p => Roof(p.x) };
        room.Doorway(xc, SunkAt + 0.14f, 0.86f);
        room.Leave(new Vector2(xc, SunkAt + 0.85f), Vector2.right, 0.66f, 0.72f);
        HulkInside.UnderSail(room, who, b.seed, z1);
        var lit = HulkInside.Storey(r, room);
        lit.doors.Add(new Vector3(xc, 1.1f, SunkAt));
        g.within = true;
        g.shown = GrownShown.Whole;
        foreach (float s in new[] { -1f, 1f })
            g.Sheet(8, 5, (i, j) => Vector3.Lerp(new Vector3(xc, ridge - 0.24f, Mathf.Lerp(SunkAt + 0.06f, z1, i / 8f)), new Vector3(xc + s * (half - 0.05f), eave + 0.02f, Mathf.Lerp(SunkAt + 0.06f, z1, i / 8f)), j / 5f) - Vector3.up * (0.1f * Mathf.Sin(Mathf.PI * j / 5f) * (0.6f + 0.4f * Mathf.Sin(3f * i))), (i, j) => U(b.seed + i, j + (s > 0f ? 9 : 0), 9708) is var u && u < 0.14f ? RigShapes.TanSail : u < 0.24f ? CityLooks.Linen : s > 0f ? RigShapes.OldSail : RigShapes.Sail, false, s > 0f);
        for (int k = 0; k < 14; k++)
        {
            float x = -half + 2f * half * (k + 0.5f) / 14f, under = Roof(xc + Mathf.Abs(x) + half / 14f) + 0.08f;
            RigShapes.Slab(g, k % 5 == 1 ? RigShapes.TanSail : k % 5 == 3 ? RigShapes.OldSail : CityLooks.Cloth, new Vector3(xc + x, under * 0.5f, z1 - 0.03f), new Vector3(2f * half / 14f + 0.002f, under, 0.02f), Quaternion.identity);
        }
        RigShapes.Spar(g, new Vector3(xc, ridge - 0.2f, SunkAt), new Vector3(xc, ridge - 0.2f, z1), 0.09f, 0.08f, OldPlank, 6);
        for (float z = SunkAt + 1.1f; z < z1; z += 1.25f)
            foreach (float s in new[] { -1f, 1f })
            {
                float w = h.Wide(b.deep - z, low + 0.4f) - 0.12f;
                g.Tube(new[] { new Vector3(xc + s * (w - 0.3f), 0f, z), new Vector3(xc + s * w, 0.3f, z), new Vector3(xc + s * (w + 0.08f), eave, z) }, _ => 0.055f, 5, (_, _) => OldTar);
            }
        HulkShapes.Deck(g, h, b.deep - z1 + 0.04f, b.deep - SunkAt, _ => low + 0.01f, 0.26f, (k, i) => (k * 3 + i) % 7 == 0 ? Fresh : (k + i) % 3 == 0 ? OldPlank : Plank, 0.12f, 1.4f);
        for (float z = SunkAt + 0.56f; z < z1 - 0.4f; z += 0.9f) foreach (float s in new[] { -1f, 1f }) RigShapes.Beam(g, U(b.seed, (int)(z * 7f) + (s > 0f ? 1 : 0), 9709) < 0.4f ? OldPlank : Brown, new Vector3(xc + s * (h.Wide(b.deep - z, low + 0.5f) - 0.15f), 0.46f, z - 0.44f), new Vector3(xc + s * (h.Wide(b.deep - z - 0.44f, low + 0.5f) - 0.15f), 0.46f, z + 0.44f), 0.03f, 0.92f);
        g.within = false;
        g.shown = GrownShown.Always;
        HulkInside.Fill(r, g, room, lit, plumb, b.seed, true);
        HulkInside.Lamps(r, g, room, lit, plumb, new Vector2(xc, SunkAt + 3.4f));
        HulkInside.Floorcloth(g, room, new Vector2(xc, SunkAt + 3.6f), 1.2f, 2.1f, who.second, CityLooks.OldRope, b.seed);
        lit.windows.Add((new Vector3(xc + 0.8f, 1.9f, SunkAt + 4f), 0.9f, RigShapes.Sail));
        Entered(r, g, xc, SunkAt, SunkAt + 0.14f, 0.86f, OldPlank, U(b.seed, 6, 9704) < 0.5f ? Plank : Fresh, true);
        g.shown = GrownShown.Whole;
        if (b.lean) RigShapes.Awning(g, new Vector3(xc - 1.7f, 2.35f, 0.3f), new Vector3(xc + 1.7f, 2.2f, 0.1f), new Vector3(xc + 1.6f, 2.6f, SunkAt - 0.2f), new Vector3(xc - 1.6f, 2.6f, SunkAt - 0.2f), 0.25f, b.seed + 9, RigShapes.TanSail, 3);
        RigShapes.Cask(g, new Vector3(xc + 1.35f, 0f, 1.9f), 0.7f, 0.25f, false, 0f, Brown, Weed);
        Pump(g, new Vector3(xc - 1.3f, 0f, 1.6f), 90f);
        for (int k = 0; k < 3; k++) HulkLandingWorks.Pot(g, new Vector3(xc + 1.45f - 0.1f * k, k == 2 ? 0.36f : 0f, 0.55f + 0.62f * (k % 2)), 0.85f, 20f * k);
        Vector3 lineA = new(xc + 0.2f, ridge - 0.25f, z1 + 0.5f), lineB = new(xc, h.Rail(0.6f) - low + 1.1f, b.deep - 0.5f);
        RigShapes.Spar(g, new Vector3(xc, h.Rail(0.6f) - low - 0.4f, b.deep - 0.5f), lineB + Vector3.up * 0.1f, 0.09f, 0.07f, OldPlank, 5);
        RigShapes.Line(g, lineA, lineB, 0.12f, 0.03f, 4);
        string[] washed = { CityLooks.Linen, RigShapes.TanSail, CityLooks.Woad, RigShapes.OldSail };
        for (int k = 0; k < 4; k++) RigShapes.Cloth(g, Vector3.Lerp(lineA, lineB, 0.1f + 0.2f * k) - Vector3.up * 0.1f, Vector3.Lerp(lineA, lineB, 0.25f + 0.2f * k) - Vector3.up * 0.1f, 0.55f + 0.3f * U(b.seed, k, 9706), k, washed[(k + Mathf.Abs(b.seed)) % 4]);
        if (U(b.seed, 9, 9706) < 0.6f) RigShapes.Net(g, new Vector3(xc - half - 0.1f, 1.3f, 4f), new Vector3(xc - half - 0.1f, 1.2f, 6.4f), new Vector3(xc - half - 0.25f, 0.3f, 6.2f), new Vector3(xc - half - 0.25f, 0.25f, 4.2f), 0.2f, 0.19f);
        var tray = room.placed.FirstOrDefault(q => q.thing.name.Contains("embers"));
        if (b.chimney && tray.thing != null) Pipe(r, g, new Vector3(tray.at.x, Roof(tray.at.x) + 0.05f, tray.at.y), 1.1f, 0.08f, 0.24f);
        g.shown = GrownShown.Always;
    }

    public static void Pump(Grown g, Vector3 at, float turn)
    {
        var q = Quaternion.Euler(0f, turn, 0f);
        RigShapes.Spar(g, at, at + Vector3.up * 1.05f, 0.24f, 0.2f, OldTar, 8);
        RigShapes.Beam(g, Fresh, at + q * new Vector3(0f, 1.1f, -0.8f), at + q * new Vector3(0f, 1.3f, 0.8f), 0.09f, 0.1f);
        foreach (float z in new[] { -0.78f, 0.78f }) RigShapes.Spar(g, at + q * new Vector3(-0.25f, z < 0f ? 1.1f : 1.3f, z), at + q * new Vector3(0.25f, z < 0f ? 1.1f : 1.3f, z), 0.05f, 0.05f, Plank, 5);
        RigShapes.Spar(g, at + q * new Vector3(0f, 0.6f, 0f), at + q * new Vector3(0.45f, 0.45f, 0f), 0.09f, 0.07f, OldTar, 6);
    }

    static void Turned(KitRecipe r, Grown g, HullForm h, SettlementBuilding b)
    {
        float w = b.wide, d = b.deep, water = -Freeboard(b.kit);
        g.shown = GrownShown.Whole;
        for (float x = 0.1f; x < w - 0.15f; x += 0.32f) RigShapes.Slab(g, DeckTone(b.seed, (int)(x * 3f), 1), new Vector3(x + 0.15f, -0.05f - 0.012f * U(b.seed, (int)(x * 7f), 9711), d * 0.5f), new Vector3(0.305f, 0.1f, d + 0.24f * U(b.seed, (int)(x * 5f), 9712)), Quaternion.identity);
        for (int k = 0; k < 7; k++)
            foreach (float z in new[] { 0.55f, d - 0.55f }) RigShapes.Cask(g, new Vector3(1.1f + (w - 2.2f) * k / 6f, water - 0.25f, z), 1.5f, 0.48f, true, 0f, OldTar);
        g.shown = GrownShown.Plain;
        RigShapes.Slab(g, Plank, new Vector3(w * 0.5f, -0.1f, d * 0.5f), new Vector3(w, 0.2f, d), Quaternion.identity);
        g.shown = GrownShown.Always;
        foreach (float z in new[] { 0.25f, d * 0.5f, d - 0.25f }) RigShapes.Beam(g, OldTar, new Vector3(0f, -0.25f, z), new Vector3(w, -0.25f, z), 0.3f, 0.3f);
        int count = 9;
        g.shown = GrownShown.Whole;
        HulkSkin.Sides(g, h, 0f, h.length, _ => -h.draw + 0.001f, h.Rail, HulkSkin.Of(b.wall), 3f, count, float.NaN, null, 1.1f, 0.5f);
        HulkShapes.Deck(g, h, 0.3f, h.length, _ => -h.draw + 0.14f, 0.9f, (k, _) => k % 2 == 0 ? OldPlank : Brown, 0f, 1.6f, true, null, 0f);
        HulkSkin.Stern(g, h, -h.draw * 0.8f, h.Rail(h.length), HulkSkin.Of(OldTar), 3f, 6f, -h.draw * 0.8f);
        HulkSkin.Lining(g, h, 0.2f, h.length, _ => -h.draw + 0.12f, h.Rail, 0.12f);
        for (float s = 1.4f; s < h.length - 0.6f; s += 1.5f)
            foreach (float hand in new[] { -1f, 1f }) g.Tube(Enumerable.Range(0, 6).Select(i => h.Skin(s, Mathf.Lerp(-h.draw + 0.1f, h.Rail(s), i / 5f), hand, -0.17f)).ToArray(), _ => 0.07f, 5, (_, _) => Plank);
        g.shown = GrownShown.Plain;
        HulkSkin.Sides(g, h, 0f, h.length, _ => -h.draw + 0.02f, h.Rail, HulkSkin.Of(b.wall), 3f, count, float.NaN, null, 2.2f, 1f);
        HulkSkin.Stern(g, h, -h.draw * 0.8f, h.Rail(h.length), HulkSkin.Of(OldTar), 3f, 6f, -h.draw * 0.8f);
        g.shown = GrownShown.Always;
        g.Tube(new[] { h.On(0.2f, -h.draw * 0.35f, 0f) + Vector3.right * 0.2f, h.On(1.2f, -h.draw - 0.02f, 0f), h.On(h.length * 0.5f, -h.draw - 0.06f, 0f), h.On(h.length, -h.draw, 0f) }, _ => 0.24f, 6, (_, _) => OldTar);
        RigShapes.Slab(g, OldTar, h.On(h.length - 0.7f, -h.draw - 0.35f, 0f), new Vector3(1.5f, 0.75f, 0.12f), Quaternion.identity);
        for (int k = 0; k < 5; k++)
            foreach (float z in new[] { LoftFace + 0.1f, d - LoftFace })
            {
                float x = 0.7f + (w - 1.4f) * k / 4f, off = x - LoftDoor;
                if (z < d * 0.5f && Mathf.Abs(off) < BesideTheDoor) x = LoftDoor + BesideTheDoor * (off < 0f ? -1f : 1f);
                RigShapes.Spar(g, new Vector3(x, -0.05f, z), new Vector3(x, 2.75f, z), 0.24f, 0.2f, k % 2 == 0 ? OldTar : OldPlank, 7);
            }
        float x1 = w * 0.52f;
        r.Begin(KitPart.Panel, Plank);
        void Wall(float ax, float az, float bx, float bz, bool door)
        {
            float l = Vector2.Distance(new Vector2(ax, az), new Vector2(bx, bz));
            int n = Mathf.RoundToInt(l / 0.28f);
            for (int k = 0; k < n; k++)
            {
                float a = Mathf.Lerp(ax, bx, k / (float)n), c = Mathf.Lerp(az, bz, k / (float)n), a1 = Mathf.Lerp(ax, bx, (k + 1f) / n), c1 = Mathf.Lerp(az, bz, (k + 1f) / n), lowest = door && a1 > LoftDoor - 0.49f && a < LoftDoor + 0.49f ? DoorHigh + 0.06f : 0f;
                string look = U(b.seed + (int)(az * 3f + ax), k, 9714) is var u && u < 0.12f ? Fresh : u < 0.45f ? OldPlank : Plank;
                r.Box(look, new Vector3(Mathf.Min(a, a1) - (ax == bx ? 0.03f : 0f), lowest, Mathf.Min(c, c1) - (az == bz ? 0.03f : 0f)), new Vector3(Mathf.Max(a, a1) + (ax == bx ? 0.03f : -0.012f), 2.72f, Mathf.Max(c, c1) + (az == bz ? 0.03f : -0.012f)));
            }
        }
        Wall(0.7f, LoftFace, x1, LoftFace, true);
        Wall(0.7f, d - LoftFace, x1, d - LoftFace, false);
        Wall(0.7f, LoftFace, 0.7f, d - LoftFace, false);
        Wall(x1, LoftFace, x1, d - LoftFace, false);
        Entered(r, g, LoftDoor, LoftFace - 0.05f, LoftFace + 0.12f, 0.94f, OldTar, Fresh);
        var plumb = HulkInside.Plumb(b);
        const float up = 2.78f;
        float Under(float z)
        {
            float y = 1.9f;
            while (y > -1f && h.Wide(h.length * 0.6f, -y) < Mathf.Abs(z - d * 0.5f) + 0.2f) y -= 0.05f;
            return h.stem.y + y - 0.14f - up;
        }
        var climb = new HulkLadder(new Vector3(6.66f, 0.02f, d * 0.5f + 1.2f), new Vector2(-1f, 0f), up - 0.02f);
        float reach = h.Wide(h.length * 0.6f, -0.35f) - 0.2f;
        var low0 = new HulkRoom("in the loft's room", HulkInside.Box(0.78f, LoftFace + 0.16f, x1 - 0.08f, d - LoftFace - 0.05f), 0.02f, 2.64f, new Vector2(LoftDoor, LoftFace + 1.3f));
        var up0 = new HulkRoom("under the turned hull", HulkInside.Box(1f, d * 0.5f - reach, x1 - 0.1f, d * 0.5f + reach), up, 2.7f, climb.On(climb.Long + 0.4f)) { roof = p => Under(p.y) };
        low0.Doorway(LoftDoor, LoftFace + 0.12f, 0.94f);
        low0.Leave(new Vector2(LoftDoor, LoftFace + 0.8f), Vector2.right, 0.75f, 0.72f);
        HulkInside.Climb(low0, up0, climb);
        HulkInside.Workshop(low0, up0, b.household.name, b.seed);
        var lit0 = HulkInside.Storey(r, low0);
        var lit1 = HulkInside.Storey(r, up0);
        lit0.doors.Add(new Vector3(LoftDoor, 1.1f, LoftFace));
        lit1.doors.Add(new Vector3(x1 - 0.1f, up + 1.3f, d * 0.5f));
        lit0.windows.Add((new Vector3(2f, 1.45f, LoftFace + 0.3f), 0.9f, RigShapes.Sail));
        lit1.windows.Add((new Vector3(1.3f, up + 1.5f, d * 0.5f), 1.2f, RigShapes.Sail));
        Floored(g, 0.7f, LoftFace, x1, d - LoftFace, up, climb, b.seed);
        g.within = true;
        g.shown = GrownShown.Whole;
        for (int k = 0; k < 24; k++) RigShapes.Slab(g, U(b.seed, k, 9716) < 0.35f ? OldPlank : Plank, new Vector3(0.7f + (x1 - 0.7f) * (k + 0.5f) / 24f, 0.012f, d * 0.5f), new Vector3((x1 - 0.7f) / 24f - 0.01f, 0.02f, d - 2f * LoftFace), Quaternion.identity);
        for (float x = 1.4f; x < x1; x += 1.2f)
        {
            float cutZ = x > climb.head.x - 0.1f && x < climb.foot.x - climb.HoleFrom + 0.1f ? d * 0.5f + 0.75f : d - LoftFace;
            RigShapes.Beam(g, Brown, new Vector3(x, 2.63f, LoftFace), new Vector3(x, 2.63f, cutZ), 0.16f, 0.18f);
        }
        g.within = false;
        foreach (float x in new[] { 0.86f, x1 })
            for (int k = 0; k < 21; k++)
            {
                float z = d * 0.5f - reach - 0.1f + (2f * reach + 0.2f) * (k + 0.5f) / 21f, top = Under(z) + 0.1f, sill = x < 1f && Mathf.Abs(z - d * 0.5f) < 0.55f ? 1f : 0f;
                if (sill > 0f) RigShapes.Slab(g, OldPlank, new Vector3(x, up + 0.5f, z), new Vector3(0.05f, 1f, (2f * reach + 0.2f) / 21f - 0.01f), Quaternion.identity);
                if (top > sill + 0.75f || sill == 0f) RigShapes.Slab(g, U(b.seed + (int)x, k, 9717) < 0.4f ? OldPlank : Plank, new Vector3(x, up + (sill > 0f ? (1.8f + top) * 0.5f : top * 0.5f), z), new Vector3(0.05f, sill > 0f ? top - 1.8f : top, (2f * reach + 0.2f) / 21f - 0.01f), Quaternion.identity);
            }
        g.shown = GrownShown.Always;
        HulkInside.Ladder(r, g, climb, 0.16f, true);
        HulkInside.Fill(r, g, low0, lit0, plumb, b.seed, true);
        HulkInside.Fill(r, g, up0, lit1, plumb, b.seed + 1, false);
        HulkInside.Lamps(r, g, low0, lit0, plumb, new Vector2(3.4f, d * 0.45f), new Vector2(5.9f, d * 0.5f));
        HulkInside.Lamps(r, g, up0, lit1, plumb, new Vector2(3.6f, d * 0.5f));
        foreach (float x in new[] { 2f })
        {
            RigShapes.Slab(g, OldTar, new Vector3(x, 1.45f, LoftFace - 0.06f), new Vector3(0.9f, 0.76f, 0.08f), Quaternion.identity);
            RigShapes.Slab(g, Lamp, new Vector3(x, 1.45f, LoftFace - 0.11f), new Vector3(0.7f, 0.56f, 0.04f), Quaternion.identity);
            r.Glow(SolidShape.Box, Lamp, new Vector3(x, 1.45f, LoftFace - 0.4f), Vector3.one * 0.6f, Quaternion.identity);
        }
        RigShapes.Lantern(r, g, new Vector3(w * 0.76f, 2.7f, d * 0.4f), 0.3f, 0.2f);
        g.shown = GrownShown.Whole;
        string name = b.household.name;
        if (name.Contains("sail"))
        {
            g.Leaf(8, 5, (i, j) => new Vector3(Mathf.Lerp(x1 + 0.4f, w - 0.8f, i / 8f), 0.86f - (j == 0 || j == 5 ? 0.7f : 0f) + 0.05f * Mathf.Sin(2.3f * i + j), Mathf.Lerp(1.5f, 3.4f, j / 5f)), RigShapes.Sail);
            RigShapes.Slab(g, OldPlank, new Vector3((x1 + w) * 0.5f, 0.76f, 2.45f), new Vector3(w - x1 - 1.5f, 0.08f, 1.5f), Quaternion.identity);
            for (int k = 0; k < 4; k++) RigShapes.Furled(g, new Vector3(x1 + 0.6f, 0.2f + 0.25f * (k / 2), d - 1.5f - 0.35f * (k % 2)), new Vector3(w - 0.7f, 0.2f + 0.25f * (k / 2), d - 1.5f - 0.35f * (k % 2)), 0.16f, k, k % 2 == 0 ? RigShapes.OldSail : RigShapes.TanSail);
        }
        else if (name.Contains("rope"))
        {
            for (int k = 0; k < 6; k++) RigShapes.Line(g, new Vector3(x1 + 0.2f, 1.35f + 0.1f * (k % 3), 2f + 0.5f * k), new Vector3(w - 0.4f, 1.15f, 3f + 0.12f * k), 0.12f, 0.05f, 5);
            RigShapes.Fender(g, new Vector3(w - 0.4f, 1.15f, 3.3f), Vector3.right, 0.5f, 0.07f, 1);
            for (int k = 0; k < 5; k++) RigShapes.Coil(g, new Vector3(x1 + 0.9f + 1.15f * k, 0f, d - 1.5f - 0.3f * (k % 2)), 0.45f, 5 + k % 3);
        }
        else
        {
            for (int k = 0; k < 3; k++) RigShapes.Net(g, new Vector3(x1 + 0.3f + 2.2f * k, 2.6f, 0.65f), new Vector3(x1 + 2.3f + 2.2f * k, 2.6f, 0.65f), new Vector3(x1 + 2.2f + 2.2f * k, 0.7f + 0.3f * k, 0.55f), new Vector3(x1 + 0.4f + 2.2f * k, 0.5f, 0.55f), 0.35f, 0.2f);
            g.Tube(new[] { new Vector3(x1 + 0.8f, 0.15f, 3.4f), new Vector3(x1 + 2f, 0.4f, 3.6f), new Vector3(w - 1f, 0.15f, 3.2f) }, t => 0.2f + 0.45f * Mathf.Sin(Mathf.PI * t), 9, (i, j) => (i + j) % 2 == 0 ? RigShapes.OldTar : CityLooks.Net);
        }
        g.shown = GrownShown.Always;
    }

    static void Cut(KitRecipe r, Grown g, HullForm h, SettlementBuilding b)
    {
        float low = Freeboard(b.kit), cut = b.deep - 1f, xc = b.wide * 0.5f, deck = DeckOf(b), xd = DoorAt(b).x;
        Hull(g, h, b.wall, cut, null);
        var climb = new HulkLadder(new Vector3(xc + 2.02f, 0.02f, 2.7f), new Vector2(0f, 1f), deck);
        var gap = HulkInside.GapOf(h, climb);
        Decked(g, h, 0.5f, cut, _ => low + deck, gap);
        float w = h.Wide(cut, low + 1f);
        r.Begin(KitPart.Panel, Plank);
        int n = Mathf.RoundToInt(2f * w / 0.28f);
        for (int k = 0; k < n; k++)
        {
            float x0 = xc - w + 2f * w * k / n, x1 = x0 + 2f * w / n, foot = x1 > xd - 0.49f && x0 < xd + 0.49f ? DoorHigh + 0.05f : -low - 0.3f;
            r.Box(U(b.seed, k, 9721) is var u && u < 0.14f ? Fresh : u < 0.5f ? OldPlank : Plank, new Vector3(x0, foot, 1f), new Vector3(x1 - 0.012f, deck + 0.9f + 0.25f * U(b.seed, k, 9722), 1.1f));
        }
        r.Box(OldPlank, new Vector3(xd - 0.62f, -low - 0.3f, 1f), new Vector3(xd + 0.62f, -0.2f, 1.09f));
        foreach (float y in new[] { 0.35f, 2.5f }) r.Box(OldTar, new Vector3(y < 1f ? xd + 0.7f : xc - w, y, 0.9f), new Vector3(xc + w, y + 0.2f, 1f));
        Entered(r, g, xd, 1f, 1.17f, 0.94f, OldTar, OldPlank);
        var plumb = HulkInside.Plumb(b);
        var room = new HulkRoom("in the fore hold", HulkInside.Edge(h, cut - 6f, cut - 0.2f, low + 0.12f, 0.2f), 0.02f, deck - 0.26f, new Vector2(xd, 2.2f));
        room.Doorway(xd, 1.17f, 0.94f);
        room.Leave(new Vector2(xd, 1.8f), Vector2.right, 0.75f, 0.7f);
        HulkInside.Climb(room, null, climb);
        HulkInside.Workshop(room, null, b.household.name, b.seed);
        var lit = HulkInside.Storey(r, room);
        lit.doors.Add(new Vector3(xd, 1.1f, 1f));
        lit.windows.Add((new Vector3(climb.On(climb.Long).x, deck - 0.3f, climb.On(climb.Long - 0.8f).y), 0.9f, RigShapes.Sail));
        HulkInside.Hold(g, h, cut - 6f, cut - 0.12f, low, deck - 0.26f, null, HulkInside.Side.Ribbed, gap, true, true, false);
        HulkInside.Ladder(r, g, climb, 0.32f, true);
        HulkInside.Fill(r, g, room, lit, plumb, b.seed, true);
        HulkInside.Lamps(r, g, room, lit, plumb, new Vector2(xc - 0.6f, 3.4f), new Vector2(xc - 0.3f, 6f));
        bool smoke = b.household.name == "the smokehouse";
        float zc = 5.2f;
        if (smoke)
        {
            float half = 1.35f, high = b.rise;
            r.Begin(KitPart.Tower, OldTar);
            for (int side = 0; side < 4; side++)
            {
                var f = TimberFace.Round(xc - half, zc - half, xc + half, zc + half)[side];
                for (int k = 0; k < 10; k++) f.Box(r, U(b.seed + side, k, 9723) < 0.25f ? Brown : k % 3 == 0 ? OldTar : Tar, f.length * k / 10f, f.length * (k + 1) / 10f - 0.015f, deck, deck + high - 1.5f, 0f, 0.07f);
                for (int j = 0; j < 5; j++) f.Box(r, OldTar, 0f, f.length, deck + high - 1.42f + 0.27f * j, deck + high - 1.3f + 0.27f * j, -0.05f, 0.02f, 32f);
                f.Box(r, OldPlank, -0.06f, 0.1f, deck, deck + high, -0.06f, 0.1f);
            }
            Cambered(g, new Vector3(xc - half, deck, zc - half), new Vector3(xc + half, deck + high, zc + half), Tar, true, b.seed);
            r.Glow(SolidShape.Cone, CityLooks.SmokeHole, new Vector3(xc, deck + high - 0.5f, zc), Vector3.one * 1.5f, Quaternion.identity);
            r.Glow(SolidShape.Box, Lamp, new Vector3(xc, deck + 1f, zc - half - 0.5f), Vector3.one * 0.7f, Quaternion.identity);
            g.shown = GrownShown.Whole;
            FishRack(g, new Vector3(xc - 2f, deck, zc + 2.4f), new Vector3(xc + 2f, deck, zc + 2.4f), 1.9f, b.seed);
            for (int k = 0; k < 7; k++) RigShapes.Spar(g, new Vector3(xc - 2.4f, deck + 0.12f + 0.2f * (k / 3), 2f + 0.22f * (k % 3)), new Vector3(xc - 1.5f, deck + 0.12f + 0.2f * (k / 3), 2f + 0.22f * (k % 3)), 0.19f, 0.17f, OldPlank, 6);
            g.shown = GrownShown.Always;
        }
        else
        {
            r.Begin(KitPart.Wall, CityLooks.Smoked);
            for (int ring = 0; ring < 5; ring++)
                for (int k = 0; k < 9; k++)
                {
                    float a = RigShapes.Round * (k + 0.5f * (ring % 2)) / 9f, reach = 1.12f - 0.05f * ring;
                    if (ring < 3 && k == 6) continue;
                    r.Add(SolidShape.Box, (k + ring) % 3 == 0 ? CityLooks.Soot : CityLooks.Smoked, new Vector3(xc + Mathf.Cos(a) * reach, deck + 0.12f + 0.23f * ring, zc + Mathf.Sin(a) * reach), new Vector3(0.36f, 0.22f, 0.76f), Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f));
                }
            g.Tube(new[] { new Vector3(xc, deck + 0.9f, zc), new Vector3(xc, deck + 1.35f, zc), new Vector3(xc, deck + 1.85f, zc), new Vector3(xc, deck + 1.95f, zc) }, t => 0.75f + 0.4f * Mathf.Sin(Mathf.PI * 0.5f * Mathf.Min(1f, t * 1.3f)), 14, (_, j) => j > 3 ? Tar : Iron);
            r.Glow(SolidShape.Dome, Lamp, new Vector3(xc, deck + 0.5f, zc - 1.5f), Vector3.one * 1.5f, Quaternion.identity);
            g.Tube(new[] { new Vector3(xc + 1.5f, deck, zc + 1.6f), new Vector3(xc + 1.5f, deck + 2.6f, zc + 1.6f), new Vector3(xc + 1.55f, deck + b.rise, zc + 1.55f) }, t => 0.42f - 0.12f * t, 10, (_, j) => j == 2 ? Iron : CityLooks.Smoked);
            r.Glow(SolidShape.Cone, CityLooks.SmokeHole, new Vector3(xc + 1.55f, deck + b.rise + 0.3f, zc + 1.55f), Vector3.one * 1.1f, Quaternion.identity);
            r.Glow(SolidShape.Cone, CityLooks.SmokeHole, new Vector3(xc, deck + 2f, zc), Vector3.one * 0.7f, Quaternion.identity);
            g.Tube(new[] { new Vector3(xc + 1.55f, deck + b.rise - 0.05f, zc + 1.55f), new Vector3(xc + 1.55f, deck + b.rise + 0.25f, zc + 1.55f) }, _ => 0.38f, 10, (_, _) => Iron);
            RigShapes.Spar(g, new Vector3(xc - 2.2f, deck, zc - 1.2f), new Vector3(xc - 2.2f, deck + 2.7f, zc - 1.2f), 0.2f, 0.16f, OldPlank, 7);
            RigShapes.Spar(g, new Vector3(xc - 2.5f, deck + 2.2f, zc - 3f), new Vector3(xc - 0.3f, deck + 3.6f, zc), 0.13f, 0.08f, Fresh, 6);
            RigShapes.Line(g, new Vector3(xc - 0.3f, deck + 3.6f, zc), new Vector3(xc - 0.3f, deck + 1.9f, zc), 0f, 0.03f, 1);
            g.shown = GrownShown.Whole;
            for (int k = 0; k < 7; k++) RigShapes.Cask(g, new Vector3(xc + (k < 4 ? -1.7f + 0.66f * k : -1.4f + 0.66f * (k - 4)), deck + (k < 4 ? 0f : 0.8f), k < 4 ? 2f : 2.05f), 0.8f, 0.3f, false, 0f, k % 3 == 0 ? OldTar : Brown, Tar);
            g.shown = GrownShown.Always;
        }
        Bowsprit(r, g, h, b.seed, 1.2f, Brown, false);
    }

    public static void FishRack(Grown g, Vector3 a, Vector3 b, float high, int number)
    {
        var out_ = Vector3.Cross((b - a).normalized, Vector3.up);
        foreach (var e in new[] { a, b })
            foreach (float s in new[] { -1f, 1f }) RigShapes.Spar(g, e + out_ * 0.4f * s, e + Vector3.up * (high + 0.15f) - out_ * 0.05f * s, 0.08f, 0.06f, OldPlank, 5);
        int n = Mathf.RoundToInt(Vector3.Distance(a, b) / 0.2f);
        foreach (float up in new[] { high, high * 0.62f })
        {
            RigShapes.Spar(g, a + Vector3.up * up, b + Vector3.up * up, 0.06f, 0.06f, Plank, 5);
            for (int k = 1; k < n; k++)
            {
                if (U(number, k, 9731) < 0.12f) continue;
                var at = Vector3.Lerp(a, b, k / (float)n) + Vector3.up * (up - 0.03f);
                float l = 0.42f + 0.14f * U(number, k, 9732);
                foreach (float s in new[] { -0.035f, 0.035f }) g.Leaf(1, 2, (i, j) => at + (b - a).normalized * ((i - 0.5f) * (j == 0 ? 0.03f : j == 1 ? 0.15f : 0.02f)) + out_ * (s * (0.5f + 1.5f * j)) - Vector3.up * (l * j / 2f), CityLooks.Stockfish);
            }
        }
    }

    public static void Stall(KitRecipe r, Grown g, Vector3 at, float turn, int kind, int number)
    {
        var q = Quaternion.Euler(0f, turn, 0f);
        Vector3 P(float x, float y, float z) => at + q * new Vector3(x, y, z);
        g.shown = GrownShown.Whole;
        foreach (float x in new[] { -0.75f, 0.75f }) RigShapes.Cask(g, P(x, 0f, 0f), 0.78f, 0.27f, false, 0f, x < 0f ? Plank : Brown);
        for (int k = 0; k < 4; k++) RigShapes.Slab(g, k == 1 ? OldPlank : Plank, P(0f, 0.83f, -0.42f + 0.28f * k), new Vector3(2.3f, 0.07f, 0.27f), q);
        foreach (float x in new[] { -0.8f, 0.8f }) RigShapes.Slab(g, OldTar, P(x, 0.88f, 0f), new Vector3(0.1f, 0.05f, 1.1f), q);
        foreach (var (x, z, up) in new[] { (-1.15f, 0.7f, 2.65f), (1.15f, 0.7f, 2.5f), (-1.1f, -0.9f, 2.1f), (1.1f, -0.9f, 2.15f) }) RigShapes.Spar(g, P(x, 0f, z), P(x, up, z), 0.08f, 0.065f, OldPlank, 5);
        g.shown = GrownShown.Always;
        string[] sails = { RigShapes.Sail, RigShapes.TanSail, RigShapes.OldSail };
        RigShapes.Awning(g, P(-1.35f, 2.68f, 0.85f), P(1.35f, 2.53f, 0.85f), P(1.3f, 2.1f, -1.15f), P(-1.3f, 2.05f, -1.15f), 0.2f, number, sails[number % 3], 4);
        RigShapes.Lantern(r, g, P(0.9f, 2.2f, -0.7f), 0.12f, 0.14f);
        g.shown = GrownShown.Whole;
        const float top = 0.87f;
        for (int k = 0; k < 7; k++)
        {
            var hook = P(-1f + 0.3f * k, 2.1f, -0.98f);
            RigShapes.Line(g, hook, hook - Vector3.up * 0.25f, 0f, 0.015f, 1);
            if ((number + k) % 3 == 0) Crock(g, hook - Vector3.up * 0.46f, 0.2f, CityLooks.Cob);
            else if ((number + k) % 3 == 1) RigShapes.Fender(g, hook - Vector3.up * 0.34f, q * Vector3.forward, 0.09f, 0.025f, k);
            else RigShapes.Slab(g, k % 2 == 0 ? Brown : OldPlank, hook - Vector3.up * 0.36f, new Vector3(0.12f, 0.2f, 0.08f), q);
        }
        for (int k = 0; k < 3; k++) g.Tube(new[] { P(-1.55f + 0.05f * k, 0f, -0.55f + 0.5f * k), P(-1.55f + 0.05f * k, 0.36f, -0.55f + 0.5f * k), P(-1.55f + 0.05f * k, 0.38f, -0.55f + 0.5f * k) }, t => 0.2f + 0.06f * t, 9, (_, j) => j > 2 ? (number + k) % 3 == 0 ? Gilt : (number + k) % 3 == 1 ? Weed : CityLooks.Cob : k % 2 == 0 ? Plank : OldPlank);
        switch (kind % 6)
        {
            case 0:
                for (int k = 0; k < 11; k++)
                {
                    var f = P(-0.95f + 0.19f * k, top + 0.05f, -0.1f + 0.1f * (k % 3));
                    g.Tube(new[] { f - q * Vector3.forward * 0.28f, f, f + q * Vector3.forward * 0.2f, f + q * Vector3.forward * 0.32f }, t => 0.075f * Mathf.Sin(Mathf.PI * (0.12f + 0.76f * t)) + 0.012f, 6, (_, _) => k % 3 == 0 ? CityLooks.Stockfish : CityLooks.Dulled);
                }
                break;
            case 1:
                for (int k = 0; k < 4; k++) RigShapes.Coil(g, P(-0.8f + 0.52f * k, top, 0.05f * (k % 2)), 0.22f, 3 + k % 2, 0.055f);
                RigShapes.Coil(g, P(1.6f, 0f, 0.1f), 0.42f, 6);
                break;
            case 2:
                for (int k = 0; k < 5; k++) RigShapes.Lantern(r, g, P(-0.85f + 0.42f * k, top + 0.36f, 0.08f * (k % 2)), 0f, 0.15f);
                break;
            case 3:
                for (int k = 0; k < 6; k++) Crock(g, P(-0.9f + 0.36f * k, top, 0.12f * (k % 2 * 2 - 1)), 0.34f + 0.1f * (k % 3), k % 3 == 0 ? CityLooks.Cob : k % 3 == 1 ? CityLooks.Smoked : Brown);
                break;
            case 4:
                for (int k = 0; k < 5; k++) RigShapes.Slab(g, k % 2 == 0 ? OldTar : OldPlank, P(-0.85f + 0.42f * k, top + 0.13f, 0.02f), new Vector3(0.2f, 0.26f, 0.14f), q * Quaternion.Euler(0f, 23f * k, 0f));
                Anchor(g, P(1.65f, 0f, 0.2f), q, 1.5f);
                break;
            default:
                for (int k = 0; k < 4; k++) RigShapes.Cloth(g, P(-1f + 0.52f * k, 2.05f, 0.6f), P(-0.56f + 0.52f * k, 2.04f, 0.6f), 1f, number + k, new[] { CityLooks.Linen, CityLooks.Woad, RigShapes.TanSail, CityLooks.Cloth }[k]);
                for (int k = 0; k < 4; k++) g.Tube(new[] { P(-0.8f + 0.5f * k, top + 0.1f, -0.35f), P(-0.8f + 0.5f * k, top + 0.1f, 0.3f) }, _ => 0.1f, 8, (_, _) => new[] { CityLooks.Linen, RigShapes.OldSail, CityLooks.Woad, RigShapes.TanSail }[k]);
                break;
        }
        g.shown = GrownShown.Always;
    }

    static readonly (float up, float round)[] crock = { (0f, 0.24f), (0.12f, 0.34f), (0.34f, 0.43f), (0.56f, 0.42f), (0.74f, 0.31f), (0.85f, 0.22f), (0.95f, 0.22f), (1f, 0.27f) };

    public static void Crock(Grown g, Vector3 at, float high, string look) => g.Tube(crock.Select(c => at + Vector3.up * high * c.up).ToArray(), t => high * crock[Mathf.RoundToInt(t * (crock.Length - 1))].round, 12, (_, j) => j > crock.Length - 1 ? OldTar : look);

    public static void Anchor(Grown g, Vector3 foot, Quaternion q, float high)
    {
        var lean = q * Quaternion.Euler(-14f, 0f, 0f);
        Vector3 P(float x, float y) => foot + lean * new Vector3(x * high, y * high, 0f);
        RigShapes.Spar(g, P(0f, 0.06f), P(0f, 1f), 0.09f * high, 0.07f * high, Iron, 6);
        g.Tube(new[] { P(-0.36f, 0.3f), P(-0.25f, 0.12f), P(0f, 0.04f), P(0.25f, 0.12f), P(0.36f, 0.3f) }, _ => 0.045f * high, 6, (_, _) => Iron);
        foreach (float s in new[] { -1f, 1f }) RigShapes.Slab(g, Iron, P(0.34f * s, 0.25f), new Vector3(0.13f, 0.16f, 0.03f) * high, lean * Quaternion.Euler(0f, 0f, -38f * s));
        RigShapes.Spar(g, P(0f, 0.86f) + lean * Vector3.forward * 0.32f * high, P(0f, 0.86f) - lean * Vector3.forward * 0.32f * high, 0.1f * high, 0.07f * high, OldPlank, 6);
        RigShapes.Fender(g, P(0f, 1.06f), lean * Vector3.forward, 0.08f * high, 0.018f * high, 1);
    }

    static void Stairs(Grown g, Vector3 foot, Vector3 head, float wide, string look, bool rail = true)
    {
        int n = Mathf.Max(2, Mathf.RoundToInt((head.y - foot.y) / 0.21f));
        var run = new Vector3(head.x - foot.x, 0f, head.z - foot.z);
        var way = run.normalized;
        var side = Vector3.Cross(Vector3.up, way);
        var turn = Quaternion.LookRotation(way, Vector3.up);
        g.shown = GrownShown.Whole;
        for (int k = 0; k < n; k++) RigShapes.Slab(g, k % 4 == 1 ? OldPlank : look, Vector3.Lerp(foot, head, (k + 0.6f) / n) + Vector3.up * 0.06f, new Vector3(wide, 0.06f, run.magnitude / n + 0.05f), turn);
        g.shown = GrownShown.Plain;
        RigShapes.Beam(g, look, foot, head, wide, 0.1f);
        g.shown = GrownShown.Always;
        foreach (float s in new[] { -0.5f, 0.5f })
        {
            RigShapes.Beam(g, OldTar, foot + side * s * wide, head + side * s * wide, 0.07f, 0.24f);
            if (!rail) continue;
            g.Rail(foot + side * s * wide, head + side * s * wide);
            foreach (float t in new[] { 0.02f, 0.5f, 0.98f }) RigShapes.Spar(g, Vector3.Lerp(foot, head, t) + side * s * wide, Vector3.Lerp(foot, head, t) + side * s * wide + Vector3.up * 1f, 0.07f, 0.06f, OldPlank, 5);
            RigShapes.Line(g, foot + side * s * wide + Vector3.up * 0.95f, head + side * s * wide + Vector3.up * 0.95f, 0.06f, 0.05f, 4);
        }
    }

    static void Flag(KitRecipe r, Grown g, HullForm h, SettlementBuilding b, HulkLandingPlan plan)
    {
        float low = Freeboard(b.kit), xc = b.wide * 0.5f, L = h.length;
        var gates = HulkLanding.GatesOf(b, h, plan);
        Hull(g, h, b.wall, L, gates.Concat(FlagPorts(h, b)).Concat(CastlePorts(h, CabinAt, low)).ToList(), 0.42f, 1f, true);
        g.shown = GrownShown.Whole;
        HulkShapes.Ribbon(g, h, 0f, L, s => 3.1f + 0.5f * (h.Rail(s) - h.side), 0.3f, 0.16f, OldTar);
        g.shown = GrownShown.Always;
        int port = 0;
        foreach (var o in FlagPorts(h, b)) Port(r, g, h, o.at, o.lo, o.hand, 0.42f, 0.8f, Red, true, port++ % 7 == 1);
        for (int row = 0; row < 2; row++)
            for (int k = 0; k < 13; k++)
                foreach (float hand in new[] { -1f, 1f })
                {
                    var (s, y) = FlagPort(h, row, k);
                    if (s < L * 0.92f && !FlagOpen(b, row, k, hand)) Port(r, g, h, s, y, hand, 0.42f, 0.8f, Red, false, false);
                }
        float deck = low;
        Decked(g, h, 10.4f, CabinAt + 0.4f, _ => deck);
        float foreTop = low + 1.95f;
        g.shown = GrownShown.Whole;
        HulkSkin.Sides(g, h, 0f, 10.5f, h.Rail, s => Mathf.Max(h.Rail(s) + 0.05f, foreTop + 0.85f), HulkSkin.Of(OldTar), Raised, 2f);
        HulkSkin.Lining(g, h, 0f, 10.5f, h.Rail, s => Mathf.Max(h.Rail(s) + 0.05f, foreTop + 0.85f), 0.1f);
        g.shown = GrownShown.Always;
        Decked(g, h, 0.8f, 10.5f, _ => foreTop);
        Bulkhead(g, h, 10.5f, deck, foreTop, OldPlank);
        Stairs(g, new Vector3(xc - 3.6f, 0f, 13.1f), new Vector3(xc - 3.6f, 1.95f, 10.5f), 1.1f, Plank);
        Castle(r, g, h, b.wall, CabinAt, low + Quarter, low, null, new[] { low + 0.75f }, 7, false, null, Bleached, false, decked: 41.05f);
        Upper(r, g, h, b);
        Gallery(r, g, h, low + 0.05f, 1.3f, Bleached, b.wall);
        Gallery(r, g, h, low + Quarter + 0.05f, 1f, Bleached, b.wall);
        HulkHall.Make(r, g, h, b);
        CabinFront(r, g, xc);
        Stairs(g, new Vector3(xc + 4f, 0f, CabinAt - 3.3f), new Vector3(xc + 4f, Quarter, CabinAt), 1.1f, Plank);
        Stairs(g, new Vector3(xc - 2.9f, Quarter, 41f - 3f), new Vector3(xc - 2.9f, Poop, 41f), 1f, Plank);
        Main(r, g, h, b, xc);
        var fore = h.On(7.4f, foreTop, 0f);
        FullMast(r, g, h, fore, 25f, 0.62f, 7.4f, foreTop, b.seed + 1, new[] { (0.5f, 6f, 6, true), (0.8f, 3.6f, 3, true) });
        var mizzen = h.On(39f, low + Quarter, 0f);
        FullMast(r, g, h, mizzen, 17f, 0.5f, 38.5f, low + Quarter + 0.9f, b.seed + 2, new[] { (0.6f, 4.2f, 4, false) });
        var foot = h.On(3f, h.Rail(3f) - 0.2f, 0f);
        var tip = h.On(0f, h.Rail(0f) + 0.6f, 0f) + h.fore * 9f + Vector3.up * 3.6f;
        RigShapes.Spar(g, foot, tip, 0.62f, 0.26f, OldTar, 9, 3);
        RigShapes.Yard(r, g, Vector3.Lerp(foot, tip, 0.78f) - Vector3.up * 0.2f, Vector3.right, 2.4f, 0.16f, 0f, false, 3, 5);
        RigShapes.Line(g, Vector3.Lerp(foot, tip, 0.95f), h.On(0f, 2f, 0f) + h.fore * 0.3f, 0f, 0.09f, 1);
        RigShapes.Line(g, fore + Vector3.up * 20f, tip, 0.5f, 0.07f, 5);
        RigShapes.Line(g, fore + Vector3.up * 13f, Vector3.Lerp(foot, tip, 0.7f), 0.3f, 0.08f, 4);
        Mark(g, h);
        Lady(r, g, h);
        int n = 0;
        foreach (var (x, z, turn) in MarketStalls) Stall(r, g, new Vector3(xc + x, 0f, z), turn, n, 31 + n++);
        g.shown = GrownShown.Whole;
        for (int k = 0; k < 4; k++) RigShapes.Cask(g, new Vector3(xc - 4.9f + 0.62f * (k % 2), 0f, 30.4f + 0.62f * (k / 2)), 0.9f, 0.31f, false, 0f, k == 1 ? Brown : Plank, k == 0 ? Weed : null);
        g.shown = GrownShown.Always;
        float reach = 5f;
        RigShapes.Awning(g, new Vector3(xc - reach, 4.3f, 23.8f), new Vector3(xc + reach, 4.6f, 23.8f), new Vector3(xc + reach, 4.1f, 31.2f), new Vector3(xc - reach, 4f, 31.2f), 0.9f, 71, RigShapes.Sail, 11, 0.2f);
        foreach (float x in new[] { -reach, reach })
            foreach (float z in new[] { 23.8f, 31.2f }) RigShapes.Spar(g, new Vector3(xc + x, 0f, z), new Vector3(xc + x, 4.6f, z), 0.16f, 0.12f, OldPlank, 7);
        for (int k = 0; k < 9; k++)
        {
            Vector3 p = new(xc, 7.4f, 21.3f), q = new(xc, 6.8f, 8.2f);
            float t = (k + 0.5f) / 9f;
            RigShapes.Lantern(r, g, Vector3.Lerp(p, q, t) - Vector3.up * (4f * 0.8f * t * (1f - t)), 0.05f, 0.18f);
        }
        RigShapes.Line(g, new Vector3(xc, 7.4f, 21.3f), new Vector3(xc, 6.8f, 8.2f), 0.8f, 0.04f, 8);
        foreach (float x in new[] { -1f, 1f })
        {
            RigShapes.Bunting(g, new Vector3(xc + 0.5f * x, 6.6f, 21.6f), new Vector3(xc + 5.6f * x, 3f, 11f), 0.7f, 5 + (int)x);
            RigShapes.Bunting(g, new Vector3(xc + 0.5f * x, 9.4f, 22.4f), new Vector3(xc + 5f * x, Quarter + 1f, CabinAt), 0.8f, 15 + (int)x);
        }
        r.canopies.Add(new KitCanopy(new Vector3(xc, 4f, 27.5f), 4f));
    }

    static void Bulkhead(Grown g, HullForm h, float s, float y0, float y1, string look)
    {
        float w = h.Wide(s, y0 + 0.5f);
        int n = Mathf.RoundToInt(2f * w / 0.3f);
        for (int k = 0; k < n; k++) RigShapes.Slab(g, k % 4 == 0 ? Plank : look, h.On(s, (y0 + y1) * 0.5f, -w + 2f * w * (k + 0.5f) / n), new Vector3(2f * w / n - 0.012f, y1 - y0, 0.08f), Quaternion.identity);
    }

    static void Upper(KitRecipe r, Grown g, HullForm h, SettlementBuilding b)
    {
        float low = Freeboard(b.kit), from = 41f;
        Castle(r, g, h, b.wall, from, low + Poop, low + Quarter, HulkHall.Upper(r, g, h, b, from), new[] { low + Quarter + 0.75f }, 6, true, null, Bleached, true, low + Quarter + 0.1f, 0.4f);
        SternWall(g, h, low + Quarter, low + Poop, low + Quarter + 0.75f, 6, CityLooks.OldLimewash);
    }

    static (float s, float y) FlagPort(HullForm h, int row, int k)
    {
        float s = 7.4f + 2.75f * k + 1.3f * row;
        return (s, 1.75f + 1.95f * row + 0.5f * (h.Rail(s) - h.side));
    }

    static bool FlagOpen(SettlementBuilding b, int row, int k, float hand) => U(b.seed + k, row * 2 + (hand > 0f ? 1 : 0), 9741) < 0.55f;

    public static List<HullHole> FlagPorts(HullForm h, SettlementBuilding b)
    {
        var holes = new List<HullHole>();
        for (int row = 0; row < 2; row++)
            for (int k = 0; k < 13; k++)
                foreach (float hand in new[] { -1f, 1f })
                {
                    var (s, y) = FlagPort(h, row, k);
                    if (s < h.length * 0.92f && FlagOpen(b, row, k, hand)) holes.Add(new HullHole(hand, s, 0.42f, y, y + 0.8f));
                }
        return holes;
    }

    public static List<HullHole> CabinPorts(HullForm h, float low) => CastlePorts(h, CabinAt, low);

    public static List<HullHole> UpperPorts(HullForm h, float from, float cabin) => CastlePorts(h, from, cabin);

    public static void SternWallOf(Grown g, HullForm h, float low) => SternWall(g, h, low, low + Quarter - 0.1f, low + 0.75f, 7, CityLooks.OldLimewash, 0.34f);

    static void CabinFront(KitRecipe r, Grown g, float xc)
    {
        r.Door(xc, 1.5f, 2.2f, CabinAt - 0.12f, 0.02f);
        r.Threshold(new Vector3(xc - 0.7f, 0.02f, CabinAt - 0.12f), new Vector3(xc + 0.7f, 2.1f, CabinAt + 1.1f), CabinAt - 0.12f);
        r.Begin(KitPart.Post, Red);
        foreach (float s in new[] { -1f, 1f }) r.Box(Red, new Vector3(xc + s * 0.87f - 0.11f, 0f, CabinAt - 0.25f), new Vector3(xc + s * 0.87f + 0.11f, 2.24f, CabinAt + 0.1f));
        r.Box(Red, new Vector3(xc - 1.1f, 2.2f, CabinAt - 0.3f), new Vector3(xc + 1.1f, 2.46f, CabinAt + 0.1f));
        TimberParts.Hang(r, Fresh, xc, CabinAt + 0.14f, 1.48f, 2.2f, 0f, CabinAt - 0.12f, 1, true);
        foreach (float s in new[] { -1f, 1f }) RigShapes.Lantern(r, g, new Vector3(xc + s * 1.35f, 2.35f, CabinAt - 0.4f), 0.1f, 0.2f);
    }

    static void FullMast(KitRecipe r, Grown g, HullForm h, Vector3 foot, float high, float thick, float s, float rail, int number, (float at, float half, int lamps, bool sail)[] yards)
    {
        var head = foot + Vector3.up * high - h.fore * 0.02f * high;
        RigShapes.Spar(g, foot - Vector3.up * 0.2f, head, thick, thick * 0.34f, OldTar, 10, 4);
        int k = 0;
        foreach (var (at, half, lamps, sail) in yards) RigShapes.Yard(r, g, Vector3.Lerp(foot, head, at) + h.fore * thick * 0.6f, Vector3.right, half, 0.32f - 0.08f * k, 3f * (k % 2 == 0 ? 1f : -1f), sail, lamps, number + k++);
        var top = Vector3.Lerp(foot, head, yards[0].at + 0.12f);
        RigShapes.Top(g, top, 1.1f, thick);
        foreach (float hand in new[] { -1f, 1f }) RigShapes.Shrouds(g, top, new[] { h.Skin(s - 0.9f, rail, hand, 0.12f), h.Skin(s + 0.2f, rail, hand, 0.12f), h.Skin(s + 1.3f, rail, hand, 0.12f), h.Skin(s + 2.4f, rail, hand, 0.12f) });
        foreach (float hand in new[] { -1f, 1f }) RigShapes.Line(g, head - Vector3.up * high * 0.05f, top + new Vector3(hand, 0f, 0.2f), 0f, 0.05f, 1);
        Pennant(g, head, number, 2.6f, CityLooks.Linen);
    }

    static void Main(KitRecipe r, Grown g, HullForm h, SettlementBuilding b, float xc)
    {
        var foot = new Vector3(xc, 0f, MainAt);
        var head = foot + new Vector3(0f, 36f, 0.5f);
        g.Tube(new[] { foot - Vector3.up * 0.2f, foot + Vector3.up * 6f, foot + Vector3.up * TopHigh, foot + Vector3.up * (TopHigh + 0.4f), foot + Vector3.up * 22f, head }, t => t < 0.45f ? 0.56f : t < 0.65f ? 0.42f : 0.36f - 0.25f * (t - 0.65f) / 0.35f, 12, (_, j) => j % 2 == 0 ? OldTar : OldPlank);
        for (int k = 0; k < 6; k++) RigShapes.Wrap(g, foot + Vector3.up * (1.6f + 2.1f * k), Vector3.up, 0.54f, 0.06f, 3, 12);
        var top = foot + Vector3.up * TopHigh;
        int steps = Mathf.RoundToInt(TopHigh / 0.21f);
        float turns = 2.6f, end = -0.5f * Mathf.PI;
        Vector3 At(float t, float reach, float up = 0f)
        {
            float a = end - RigShapes.Round * turns * (1f - t);
            return foot + new Vector3(Mathf.Cos(a) * reach, TopHigh * t + up, Mathf.Sin(a) * reach);
        }
        g.shown = GrownShown.Whole;
        for (int k = 0; k < steps; k++)
        {
            float t = (k + 0.5f) / steps, a = end - RigShapes.Round * turns * (1f - t);
            RigShapes.Slab(g, k % 5 == 2 ? Fresh : k % 3 == 0 ? OldPlank : Plank, At(t, 1.15f), new Vector3(1.3f, 0.07f, 0.4f), Quaternion.Euler(0f, -a * Mathf.Rad2Deg, 0f));
            if (k % 3 == 0) RigShapes.Spar(g, At(t, StairReach), At(t, StairReach, 0.98f), 0.06f, 0.05f, OldPlank, 5);
        }
        r.climbs.Add(new KitClimb("the stair round the mast", Enumerable.Range(0, steps).Select(k => At((k + 0.5f) / steps, 1.15f, 0.035f)).Append(top + new Vector3(Mathf.Cos(end + 0.45f), 0f, Mathf.Sin(end + 0.45f)) * 1.25f)));
        g.shown = GrownShown.Always;
        g.Tube(Enumerable.Range(0, 49).Select(i => At(i / 48f, StairReach, 0.95f)).ToArray(), _ => 0.03f, 5, (_, _) => Rope, null, false);
        g.Tube(Enumerable.Range(0, 49).Select(i => At(i / 48f, StairReach, -0.08f)).ToArray(), _ => 0.07f, 5, (_, _) => OldTar, null, false);
        const float reach = 2.7f;
        const float opened = 140f;
        bool Way(float a) => Mathf.Repeat(end * Mathf.Rad2Deg - a * Mathf.Rad2Deg, 360f) < opened;
        g.Sheet(26, 5, (i, j) =>
        {
            float a = RigShapes.Round * i / 26f, q = j switch { 0 => 0.4f, 1 => 0.55f, 2 => reach, 3 => reach, 4 => 1.95f, _ => 0.4f };
            return top + new Vector3(Mathf.Cos(a) * q, j switch { 0 => -1.3f, 1 => -0.16f, 2 => -0.16f, _ => 0f }, Mathf.Sin(a) * q);
        }, (i, j) => j == 2 ? Red : j < 2 ? OldTar : i % 3 == 0 ? OldPlank : Plank, true, false, (i, j) => j is 1 or 4 && Way(RigShapes.Round * (i + 0.5f) / 26f));
        g.Tube(Enumerable.Range(0, 27).Select(i => top + new Vector3(Mathf.Cos(RigShapes.Round * i / 26f) * (reach - 0.08f), 1.02f, Mathf.Sin(RigShapes.Round * i / 26f) * (reach - 0.08f))).ToArray(), _ => 0.05f, 6, (_, _) => Plank, null, false);
        Vector3 Lip(float back, float up) => top + new Vector3(Mathf.Cos(end - back * Mathf.Deg2Rad) * 1.99f, up, Mathf.Sin(end - back * Mathf.Deg2Rad) * 1.99f);
        g.Tube(Enumerable.Range(0, 13).Select(i => Lip(12f + (opened - 12f) * i / 12f, 0.95f)).Append(top + new Vector3(Mathf.Cos(end - opened * Mathf.Deg2Rad) * 0.5f, 0.95f, Mathf.Sin(end - opened * Mathf.Deg2Rad) * 0.5f)).ToArray(), _ => 0.03f, 5, (_, _) => Rope, null, false);
        for (int i = 0; i < 5; i++) RigShapes.Spar(g, Lip(12f + (opened - 12f) * i / 4f, 0f), Lip(12f + (opened - 12f) * i / 4f, 1f), 0.06f, 0.05f, OldPlank, 5);
        for (int i = 0; i < 20; i++)
        {
            float a = RigShapes.Round * i / 20f;
            var p = top + new Vector3(Mathf.Cos(a) * (reach - 0.08f), 0f, Mathf.Sin(a) * (reach - 0.08f));
            RigShapes.Spar(g, p, p + Vector3.up * 1.02f, 0.07f, 0.06f, OldPlank, 5);
        }
        RigShapes.Yard(r, g, foot + new Vector3(0f, 17.2f, -0.6f), Vector3.right, 9f, 0.46f, 2.5f, true, 9, b.seed + 3);
        RigShapes.Yard(r, g, foot + new Vector3(0f, 26.6f, -0.5f), Vector3.right, 6.4f, 0.34f, -2f, false, 6, b.seed + 4);
        MarkSail(g, foot + new Vector3(0f, 26.3f, -0.8f));
        foreach (float hand in new[] { -1f, 1f })
        {
            RigShapes.Shrouds(g, top + new Vector3(hand * 1.6f, -0.3f, 0.6f), Enumerable.Range(0, 5).Select(k => h.Skin(MainAt + 0.2f + 1.15f * k, h.side + 0.1f, hand, 0.18f)).ToArray());
            RigShapes.Shrouds(g, foot + new Vector3(0f, 24.6f, 0.2f), new[] { top + new Vector3(hand * 2.6f, 0.1f, 0.2f), top + new Vector3(hand * 2.4f, 0.1f, 1.1f) }, 0.6f);
        }
        RigShapes.Line(g, foot + Vector3.up * 31f, new Vector3(xc, 1.95f + 23f, 7.6f), 0.6f, 0.06f, 5);
        RigShapes.Line(g, foot + Vector3.up * 24f, new Vector3(xc, Quarter + 15f, 39.2f), 0.6f, 0.06f, 5);
        Pennant(g, head, 3, 4.6f, Red);
    }

    static void MarkSail(Grown g, Vector3 head)
    {
        const float half = 5.3f, drop = 7.4f;
        Vector3 At(float u, float v) => head + new Vector3((u - 0.5f) * 2f * half * (1f + 0.09f * v), -drop * v + 0.5f * v * v * (4f * (u - 0.5f) * (u - 0.5f) - 0f), -1.5f * Mathf.Sin(Mathf.PI * u) * Mathf.Sin(Mathf.PI * Mathf.Min(1f, 0.12f + v * 0.8f)));
        string[] pieces = { "ooosssssstttss", "ooosssssstttss", "ooosssssssssss", "ssssssssssssss", "ssssssssssssss", "sssssssssssooo", "llllsssssssooo", "llllsssssssooo", "llllsssttttooo", "sssssssttttsss" };
        RigShapes.Spread(g, 14, 10, (i, j) => At(i / 14f, j / 10f), (i, j) => pieces[j][i] switch { 'o' => RigShapes.OldSail, 't' => RigShapes.TanSail, 'l' => CityLooks.Linen, _ => RigShapes.Sail }, Vector3.back);
        var knot = Enumerable.Range(0, 49).Select(i =>
        {
            float t = i / 48f * RigShapes.Round;
            return At(0.5f + 0.3f * Mathf.Sin(t), 0.47f - 0.17f * Mathf.Sin(2f * t)) + Vector3.back * (0.16f + 0.12f * Mathf.Cos(3f * t));
        }).ToArray();
        g.Tube(knot, _ => 0.3f, 6, (_, _) => Tar, null, false);
        foreach (float u in new[] { 0f, 1f }) RigShapes.Line(g, At(u, 1f), head + new Vector3((u - 0.5f) * 13f, -9f, 0.6f), 0.1f, 0.06f, 3);
    }

    static void Mark(Grown g, HullForm h)
    {
        var way = -h.fore;
        float y = 5.6f + 2.1f;
        Vector3 P(float x, float up) => h.On(h.length, y + up, x) + way * 0.14f;
        g.shown = GrownShown.Whole;
        for (int k = 0; k < 11; k++)
        {
            if (k == 5) continue;
            var at = P(0.62f * (k - 5), -3.75f + 0.05f * (k - 5) * (k - 5) * 0.2f);
            RigShapes.Slab(g, Bleached, at, new Vector3(0.1f, 0.66f, 0.05f), Quaternion.identity);
            foreach (float v in new[] { -0.28f, 0f, 0.28f })
                if (U(k, (int)(v * 10f) + 5, 9751) < 0.5f) RigShapes.Slab(g, Bleached, at + new Vector3(0.15f, v, 0f), new Vector3(0.3f, 0.1f, 0.05f), Quaternion.identity);
            if (U(k, 9, 9751) < 0.45f) RigShapes.Slab(g, Bleached, at + new Vector3(0.3f, 0.14f, 0f), new Vector3(0.1f, 0.36f, 0.05f), Quaternion.identity);
        }
        g.shown = GrownShown.Always;
        g.Tube(Enumerable.Range(0, 33).Select(i =>
        {
            float t = i / 32f * RigShapes.Round;
            return P(1.5f * Mathf.Sin(t), 0.36f * Mathf.Sin(2f * t) * 0.75f) + way * (0.07f * Mathf.Cos(3f * t));
        }).ToArray(), _ => 0.085f, 6, (_, _) => Gilt, null, false);
    }

    static void Lady(KitRecipe r, Grown g, HullForm h)
    {
        var at = h.On(0f, h.Rail(0f) - 1.9f, 0f) + h.fore * 1f;
        Vector3 P(float f, float y, float s = 0f) => at + (h.fore * f + Vector3.up * y + Vector3.right * s) * 2.15f;
        g.Tube(new[] { P(-0.75f, -1.35f), P(-0.35f, -1f), P(-0.02f, -0.5f), P(0.12f, -0.12f), P(0.2f, 0.2f), P(0.25f, 0.42f), P(0.28f, 0.5f) }, t => 2.15f * (t < 0.35f ? 0.1f + 0.75f * t : t < 0.62f ? 0.36f - 0.6f * (t - 0.35f) : t < 0.86f ? 0.2f + 0.12f * (t - 0.62f) : 0.13f), 16, (_, j) => j > 5 ? Fresh : Red, (a, t) => 1f + 0.14f * Mathf.Sin(a * 8f) * Mathf.Clamp01(1f - 1.7f * t));
        g.Tube(new[] { P(0.29f, 0.46f), P(0.32f, 0.6f), P(0.35f, 0.72f), P(0.37f, 0.86f), P(0.37f, 0.94f) }, t => 2.15f * (t < 0.3f ? 0.065f + 0.12f * t : 0.115f - 0.05f * Mathf.Abs(2f * t - 1.3f)), 12, (_, _) => Fresh);
        g.Tube(new[] { P(0.36f, 0.95f), P(0.24f, 0.9f), P(0.16f, 0.66f), P(0.02f, 0.3f), P(-0.2f, -0.02f), P(-0.5f, -0.14f) }, t => 2.15f * (0.12f + 0.05f * Mathf.Sin(Mathf.PI * t) - 0.07f * t), 9, (_, _) => Gilt, (a, t) => 1f + 0.12f * Mathf.Sin(5f * a + 9f * t));
        g.Tube(new[] { P(0.22f, 0.34f, 0.17f), P(0.42f, 0.5f, 0.34f), P(0.66f, 0.84f, 0.44f) }, t => 2.15f * (0.068f - 0.025f * t), 8, (_, _) => Fresh);
        g.Tube(new[] { P(0.2f, 0.34f, -0.17f), P(0.05f, 0.05f, -0.3f), P(0.26f, -0.14f, -0.2f) }, t => 2.15f * (0.068f - 0.025f * t), 8, (_, _) => Fresh);
        RigShapes.Lantern(r, g, P(0.67f, 0.82f, 0.45f), 0.12f, 0.36f, Gilt);
        foreach (float s in new[] { -1f, 1f }) g.Tube(new[] { P(-0.35f, -0.7f, 0.16f * s), h.Skin(1.6f, h.Rail(1.6f) - 2.4f, s, 0.1f), h.Skin(4.6f, h.Rail(4.6f) - 2.1f, s, 0.12f) }, t => 0.17f - 0.08f * t, 7, (_, _) => Gilt);
    }
}
