using System.Collections.Generic;
using UnityEngine;
using static YardPlan;

// The yard plan's things as they are laid, home by home: a thing only where it is clear of walls, ways, bounds, doors and what lies there already, on ground not too steep; and for each home its woodpile, a seat in the sun, its trade's things, the washing and the children's toys.
public sealed class YardLaying
{
    readonly YardSite site;
    public readonly List<YardThing> things = new();
    public readonly List<(int home, ThingKind kind)> missed = new();
    readonly List<YardBuilding> walls = new();

    public YardLaying(YardSite site)
    {
        this.site = site;
        foreach (var h in site.homes) walls.Add(Building(h));
        walls.AddRange(site.buildings);
    }

    float U(YardHome h, int k) => Seeded.Unit(h.seed, Salt + k);

    bool Had(int home, ThingKind kind)
    {
        var h = site.homes[home];
        foreach (var (at, _, k) in site.laid)
            if (k == kind && Vector2.Distance(at, h.door) < 7f && Nearest(site, at) == home) return true;
        return false;
    }

    public bool Free(int home, ThingKind kind, Vector2 a, Vector2 b, float r, bool wall, out float grade)
    {
        grade = 0f;
        var mid = (a + b) * 0.5f;
        float g = site.height(mid.x, mid.y);
        if (g < site.water(mid.x, mid.y) + 0.15f) return false;
        float room = wall ? 0.02f : WallRoom;
        foreach (var w in walls)
            if (Into(w, a, b, r) < room) return false;
        foreach (var (line, half) in site.ways)
            if (ToWay(line, a, b) < half + r + WayRoom) return false;
        foreach (var line in site.bounds)
            if (ToWay(line, a, b) < r + BoundRoom) return false;
        foreach (var h in site.homes)
        {
            var (d0, d1) = DoorWay(h);
            if (YardSite.SegmentToSegment(a, b, d0, d1) < r + DoorHalf) return false;
        }
        foreach (var t in things)
        {
            if (t.use == YardUse.Stuck) continue;
            var (c, d, s) = t.Body;
            if (t.kind == ThingKind.Washline)
            {
                if (Vector2.Distance(c, mid) < s + r + Apart || Vector2.Distance(d, mid) < s + r + Apart) return false;
                continue;
            }
            if (YardSite.SegmentToSegment(a, b, c, d) < r + s + Apart) return false;
        }
        foreach (var (at, reach, _) in site.laid)
            if (YardSite.ToSegment(at, a, b) < reach + r + Apart) return false;
        if (Nearest(site, mid) != home) return false;
        if (Building(site.homes[home]).Outside(mid) > HomeReach) return false;
        grade = Grade(site, a, b, r);
        if (grade > Steepest) return false;
        return !(YardSizes.Small(kind) && grade > Chock);
    }

    public bool Put(int home, ThingKind kind, Vector2 at, float turn, YardUse use, bool wall = false, float lean = 0f, Vector2? slide = null)
    {
        var h = YardSizes.Half(kind);
        float r = Mathf.Min(h.x, h.y);
        var along = new Vector2(Mathf.Cos(turn * Mathf.Deg2Rad), -Mathf.Sin(turn * Mathf.Deg2Rad));
        var reach = h.y > h.x ? new Vector2(-along.y, along.x) * (h.y - r) : along * (h.x - r);
        for (int pass = 0; pass < 2; pass++)
            for (int ring = 0; ring <= Rings; ring++)
            {
                int ways = ring == 0 ? 1 : slide.HasValue ? 2 : 8;
                for (int k = 0; k < ways; k++)
                {
                    Vector2 off;
                    if (ring == 0) off = Vector2.zero;
                    else if (slide.HasValue) off = slide.Value * (Ring * ring * (k == 0 ? 1f : -1f));
                    else
                    {
                        float a = (k * 45f + ring * 17f) * Mathf.Deg2Rad;
                        off = new Vector2(Mathf.Cos(a), Mathf.Sin(a)) * (Ring * ring);
                    }
                    var p = at + off;
                    if (!Free(home, kind, p - reach, p + reach, r, wall, out float grade) || (pass == 0 && grade > Chock)) continue;
                    things.Add(new YardThing(kind, p, turn, use, home, grade, wall, default, lean));
                    return true;
                }
            }
        if (!quiet) missed.Add((home, kind));
        return false;
    }

    bool quiet;

    bool First(params System.Func<bool>[] tries)
    {
        quiet = true;
        bool laid = false;
        for (int k = 0; k < tries.Length && !laid; k++)
        {
            if (k == tries.Length - 1) quiet = false;
            laid = tries[k]();
        }
        quiet = false;
        return laid;
    }

    bool Line(int home, Vector2 from, Vector2 to)
    {
        float r = YardSizes.Half(ThingKind.Washline).y;
        if (!Free(home, ThingKind.Washline, from, from, r, false, out float g0) || !Free(home, ThingKind.Washline, to, to, r, false, out float g1)) return false;
        if (Nearest(site, (from + to) * 0.5f) != home) return false;
        foreach (var w in walls)
            if (Into(w, from, to, 0f) < 0.3f) return false;
        foreach (var (line, half) in site.ways)
            if (ToWay(line, from, to) < half + WayRoom) return false;
        foreach (var line in site.bounds)
            for (int i = 1; i < line.Length; i++)
                if (YardSite.Crosses(from, to, line[i - 1], line[i])) return false;
        things.Add(new YardThing(ThingKind.Washline, from, YardSite.Bearing(to - from), YardUse.Set, home, Mathf.Max(g0, g1), false, to));
        return true;
    }

    bool Against(int i, ThingKind kind, int first, float along, float outward, YardUse use, float lean, float turn = 0f)
    {
        var h = site.homes[i];
        var sides = new List<int> { first };
        foreach (int s in new[] { 3, 2, 1, 0 })
            if (!sides.Contains(s)) sides.Add(s);
        var tries = new List<System.Func<bool>>();
        foreach (int s in sides)
        {
            var normal = h.Wall(s);
            var slide = new Vector2(-normal.y, normal.x);
            float a = s == first ? along : 0f;
            tries.Add(() => Put(i, kind, h.at + normal * (h.HalfOf(s) + outward) + slide * a, YardSite.Bearing(normal) + turn, use, true, lean, slide));
        }
        return First(tries.ToArray());
    }

    public void Home(int i)
    {
        var h = site.homes[i];
        int sunny = 0, lee = 0;
        for (int s = 1; s < 4; s++)
        {
            if (Vector2.Dot(h.Wall(s), YardSite.Sun) > Vector2.Dot(h.Wall(sunny), YardSite.Sun)) sunny = s;
            if (Vector2.Dot(h.Wall(s), YardSite.WindFrom) < Vector2.Dot(h.Wall(lee), YardSite.WindFrom)) lee = s;
        }
        float side = Vector2.Dot(h.Across, YardSite.Sun) >= 0f ? 1f : -1f;
        if (Mathf.Abs(Vector2.Dot(h.Across, YardSite.Sun)) < 0.2f) side = DoorAlong(h) > 0f ? -1f : 1f;
        float byDoor = DoorAlong(h);

        if (!Had(i, ThingKind.Woodpile)) Woodpile(i, h, lee, side);
        if (h.household.Lone) Put(i, ThingKind.Stool, h.FrontAt(side * 1.3f, 0.75f), h.FrontTurn + 25f * (U(h, 1) - 0.5f), YardUse.PushedBack);
        else SeatsInTheSun(i, h, sunny, side);
        TradeThings(i, h, -side);

        if (!Had(i, ThingKind.Bucket)) Put(i, ThingKind.Bucket, h.FrontAt(-side * 1.1f, 0.45f), 0f, U(h, 20) < 0.3f ? YardUse.Tipped : YardUse.Set);
        if (U(h, 21) < 0.55f) Against(i, ThingKind.Broom, 0, byDoor + side * 0.85f, 0.1f, YardUse.Leant, 12f);
        if (U(h, 22) < 0.5f && !Had(i, ThingKind.WaterButt)) Against(i, ThingKind.WaterButt, U(h, 23) < 0.5f ? 2 : 3, h.deep * 0.5f - 0.5f, 0.38f, YardUse.Set, 0f);
        if (h.household.People >= WashFrom) Wash(i, h, lee, sunny);
        Toys(i, h);
    }

    static float DoorAlong(YardHome h) => Vector2.Dot(h.door - h.at, h.Across);

    void Woodpile(int i, YardHome h, int lee, float side)
    {
        float along = (U(h, 11) - 0.5f) * Mathf.Max(0f, h.LengthOf(lee) - 2.4f);
        if (lee == 0) along = DoorAlong(h) > 0f ? -h.wide * 0.25f : h.wide * 0.25f;
        int stack = lee;
        bool Pile(int s, float a)
        {
            stack = s;
            return Put(i, ThingKind.Woodpile, h.WallAt(s, a, 0.38f), h.WallTurn(s), YardUse.Set, true, 0f, h.WallAlong(s));
        }
        var others = new List<int> { 1, 2, 3, 0 };
        others.Remove(lee);
        bool Loose()
        {
            stack = 1;
            var corner = h.Corner(side > 0f ? 2 : 3);
            return Put(i, ThingKind.Woodpile, corner + (corner - h.at).normalized * 1.6f, h.WallTurn(1) + 20f * (U(h, 16) - 0.5f), YardUse.Set);
        }
        if (First(() => Pile(lee, along), () => Pile(others[0], 0f), () => Pile(others[1], 0f), () => Pile(others[2], others[2] == 0 ? (DoorAlong(h) > 0f ? -h.wide * 0.3f : h.wide * 0.3f) : 0f), Loose))
        {
            var pile = things[^1];
            var block = pile.at + h.Wall(stack) * (1.4f + 0.4f * U(h, 12)) + h.WallAlong(stack) * (0.6f * (U(h, 13) - 0.5f));
            if (Put(i, ThingKind.ChoppingBlock, block, 360f * U(h, 14), YardUse.Set))
                things.Add(new YardThing(ThingKind.Axe, things[^1].at, 360f * U(h, 15), YardUse.Stuck, i, things[^1].grade, false, default, 35f));
        }
    }

    void SeatsInTheSun(int i, YardHome h, int sunny, float side)
    {
        var hh = h.household;
        int warm = sunny == 0 ? (side > 0f ? 3 : 2) : sunny;
        float tableTurn = 24f * (U(h, 4) - 0.5f);
        if (!Had(i, ThingKind.Table) && First(
            () => Put(i, ThingKind.Table, h.FrontAt(side * (1.9f + 0.6f * U(h, 2)), 1.9f + 0.4f * U(h, 3)), h.FrontTurn + tableTurn, YardUse.Set),
            () => Put(i, ThingKind.Table, h.WallAt(warm, h.LengthOf(warm) * 0.2f, 1.8f), h.WallTurn(warm) + tableTurn, YardUse.Set),
            () => Put(i, ThingKind.Table, h.WallAt(1, 0f, 1.8f), h.WallTurn(1) + tableTurn, YardUse.Set)))
        {
            var table = things[^1];
            var toWall = (Building(h).Outside(table.at) < 3f ? h.at - table.at : h.door - table.at).normalized;
            var seatAway = Vector2.Dot(table.Along, toWall) * table.Along;
            var outFromTable = (toWall - seatAway).normalized;
            Put(i, ThingKind.Bench, table.at - outFromTable * (0.62f + 0.35f * U(h, 5)) + table.Along * (0.3f * (U(h, 17) - 0.5f)), table.turn + 22f * (U(h, 6) - 0.5f), YardUse.PushedBack);
            if (hh.People >= 4) Put(i, ThingKind.Stool, table.at + table.Along * (1.05f + 0.2f * U(h, 7)) + outFromTable * 0.2f, table.turn + 30f * U(h, 8), hh.children > 1 && U(h, 9) < 0.4f ? YardUse.Tipped : YardUse.PushedBack);
            if (hh.trade == YardTrade.Gentry) Put(i, ThingKind.Chair, table.at - table.Along * 1.1f, table.turn + 90f, YardUse.Set);
        }
        if (!Had(i, ThingKind.Bench))
        {
            float along = sunny == 0 ? DoorAlong(h) + side * 1.6f : (U(h, 10) - 0.5f) * (h.LengthOf(sunny) - 1.8f);
            Against(i, ThingKind.Bench, sunny, along, 0.2f, YardUse.Set, 0f);
        }
    }

    static int Gable(float side) => side > 0f ? 3 : 2;

    void LeantByTheDoor(int i, YardHome h, float side, ThingKind kind, float along, int k) => Against(i, kind, 0, DoorAlong(h) + side * along, 0.12f, U(h, k) < 0.25f ? YardUse.Dropped : YardUse.Leant, 10f + 10f * U(h, k + 1));

    void LeantOnTheGable(int i, YardHome h, float side, ThingKind kind, float along) => Against(i, kind, Gable(side), along, 0.15f, YardUse.Leant, 15f);

    void TradeThings(int i, YardHome h, float side)
    {
        switch (h.household.trade)
        {
            case YardTrade.Fisher:
                FishingThings(i, h, side);
                break;
            case YardTrade.Farmer:
                FarmingThings(i, h, side);
                break;
            case YardTrade.Smith:
                SmithingThings(i, h, side);
                break;
            case YardTrade.Miller:
            case YardTrade.Baker:
                MillingThings(i, h, side);
                break;
            case YardTrade.Woodman:
                WoodcuttingThings(i, h, side);
                break;
            case YardTrade.Quarryman:
                QuarryingThings(i, h, side);
                break;
            case YardTrade.Cottager:
                CottagersThings(i, h, side);
                break;
            case YardTrade.Gentry:
                Against(i, ThingKind.Trough, Gable(side), 0f, 0.45f, YardUse.Set, 0f);
                break;
        }
    }

    void FishingThings(int i, YardHome h, float side)
    {
        if (Put(i, ThingKind.NetHeap, h.FrontAt(side * 2.3f, 2f), 360f * U(h, 30), YardUse.Dropped))
        {
            var heap = things[^1].at;
            int floats = 1 + (int)(3f * U(h, 31));
            for (int k = 0; k < floats; k++) Put(i, ThingKind.NetFloat, heap + new Vector2(Mathf.Cos(k * 2.1f + 6f * U(h, 32)), Mathf.Sin(k * 2.1f + 6f * U(h, 32))) * (0.9f + 0.5f * k), 0f, YardUse.Strayed);
        }
        int pots = U(h, 33) < 0.6f ? 2 : 1;
        for (int k = 0; k < pots; k++) Against(i, ThingKind.CrabPot, Gable(side), -h.deep * 0.25f + 0.65f * k, 0.3f, YardUse.Set, 0f, 10f * k);
        Put(i, ThingKind.FishBasket, h.FrontAt(side * 1.2f, 0.9f), 360f * U(h, 34), U(h, 35) < 0.3f ? YardUse.Tipped : YardUse.Set);
        if (U(h, 36) < 0.6f) LeantOnTheGable(i, h, side, ThingKind.Oar, 0.4f);
    }

    void FarmingThings(int i, YardHome h, float side)
    {
        LeantByTheDoor(i, h, side, ThingKind.Spade, 1.2f, 40);
        LeantByTheDoor(i, h, side, ThingKind.Hoe, 1.55f, 42);
        if (U(h, 44) < 0.6f) LeantOnTheGable(i, h, side, ThingKind.Pitchfork, 0.3f);
        if (U(h, 45) < 0.4f) LeantOnTheGable(i, h, side, ThingKind.Scythe, -0.5f);
        if (U(h, 46) < 0.5f) LeantOnTheGable(i, h, side, ThingKind.Rake, 1.1f);
        Put(i, ThingKind.Barrow, h.FrontAt(side * 2.6f, 2.2f), h.FrontTurn + 60f + 40f * U(h, 47), U(h, 48) < 0.4f ? YardUse.Tipped : YardUse.Set);
        if (U(h, 49) < 0.6f) Against(i, ThingKind.HenCoop, 1, (U(h, 50) - 0.5f) * (h.wide - 1.2f), 0.45f, YardUse.Set, 0f);
    }

    void SmithingThings(int i, YardHome h, float side)
    {
        if (Put(i, ThingKind.Anvil, h.FrontAt(side * 2.4f, 2.3f), h.FrontTurn + 20f * (U(h, 60) - 0.5f), YardUse.Set))
            Put(i, ThingKind.Bucket, things[^1].at + h.Across * side * 0.75f, 0f, YardUse.Set);
        LeantByTheDoor(i, h, side, ThingKind.Shovel, 1.3f, 61);
        Against(i, ThingKind.Barrel, Gable(side), h.deep * 0.2f, 0.35f, YardUse.Set, 0f);
    }

    void MillingThings(int i, YardHome h, float side)
    {
        Put(i, ThingKind.Sack, h.FrontAt(side * 1.4f, 0.4f), h.FrontTurn, YardUse.Set, false, 0f, h.Across);
        Put(i, ThingKind.Sack, h.FrontAt(side * 1.95f, 0.45f), h.FrontTurn + 70f, YardUse.Tipped, false, 0f, h.Across);
        LeantByTheDoor(i, h, side, ThingKind.Shovel, 2.6f, 70);
        if (h.household.trade == YardTrade.Miller) Put(i, ThingKind.Barrow, h.FrontAt(side * 2.8f, 2.2f), h.FrontTurn + 70f, YardUse.Set);
    }

    void WoodcuttingThings(int i, YardHome h, float side)
    {
        LeantOnTheGable(i, h, side, ThingKind.Ladder, 0f);
        Put(i, ThingKind.Barrow, h.FrontAt(side * 2.6f, 2.2f), h.FrontTurn + 50f + 40f * U(h, 80), U(h, 81) < 0.4f ? YardUse.Tipped : YardUse.Set);
        Put(i, ThingKind.Basket, h.FrontAt(side * 1.3f, 0.8f), 0f, YardUse.Set);
        if (U(h, 82) < 0.5f) LeantByTheDoor(i, h, side, ThingKind.Spade, 1.6f, 83);
    }

    void QuarryingThings(int i, YardHome h, float side)
    {
        LeantByTheDoor(i, h, side, ThingKind.Shovel, 1.2f, 90);
        if (U(h, 92) < 0.6f) LeantByTheDoor(i, h, side, ThingKind.Spade, 1.55f, 93);
        Put(i, ThingKind.Barrow, h.FrontAt(side * 2.6f, 2.2f), h.FrontTurn + 60f + 40f * U(h, 95), YardUse.Tipped);
    }

    void CottagersThings(int i, YardHome h, float side)
    {
        LeantByTheDoor(i, h, side, ThingKind.Spade, 1.2f, 100);
        if (U(h, 102) < 0.6f) LeantByTheDoor(i, h, side, ThingKind.Hoe, 1.55f, 103);
        Put(i, ThingKind.Basket, h.FrontAt(side * 1.4f, 0.9f), 0f, U(h, 105) < 0.3f ? YardUse.Tipped : YardUse.Set);
    }

    void Wash(int i, YardHome h, int lee, int sunny)
    {
        int[] tries = { sunny == 0 ? 1 : sunny, lee == 0 ? 1 : lee, 1, 2, 3 };
        foreach (int s in tries)
        {
            if (s == 0) continue;
            var normal = h.Wall(s);
            var along = new Vector2(-normal.y, normal.x);
            for (int k = 0; k < 4; k++)
            {
                float out0 = 0.5f + 0.5f * k;
                float length = 4.5f + 1.5f * U(h, 110 + k);
                var from = h.WallAt(s, h.LengthOf(s) * 0.5f - 0.3f, out0);
                var dir = (normal * 0.5f - along).normalized;
                if ((k & 1) == 1) { from = h.WallAt(s, -h.LengthOf(s) * 0.5f + 0.3f, out0); dir = (normal * 0.5f + along).normalized; }
                var to = from + dir * length;
                if (!Line(i, from, to)) continue;
                var mid = Vector2.Lerp(from, to, 0.4f + 0.2f * U(h, 115));
                Put(i, ThingKind.WashTub, mid + new Vector2(-dir.y, dir.x) * 0.6f, 0f, YardUse.Set);
                return;
            }
        }
    }

    void Toys(int i, YardHome h)
    {
        int n = h.household.children;
        if (n == 0) return;
        var kinds = new List<ThingKind>();
        if (h.household.trade == YardTrade.Fisher) kinds.Add(ThingKind.ToyBoat);
        kinds.Add(ThingKind.Ball);
        kinds.Add(U(h, 120) < 0.5f ? ThingKind.Hoop : ThingKind.Doll);
        kinds.Add(U(h, 121) < 0.5f ? ThingKind.SpinningTop : ThingKind.Doll);
        if (n >= 3) kinds.Add(ThingKind.Skittles);
        if (n >= 2 && U(h, 122) < 0.4f) kinds.Add(ThingKind.Kite);
        int count = Mathf.Min(kinds.Count, Mathf.Min(n + 1, 2 + n / 2));
        var lane = site.WayNear(h.door, out float half);
        for (int k = 0; k < count; k++)
        {
            var kind = kinds[k];
            var use = kind == ThingKind.Skittles ? YardUse.Set : YardUse.Strayed;
            float turn = 360f * U(h, 140 + k);
            var tries = new List<System.Func<bool>>();
            if (k % 2 == 0 && lane != h.door)
            {
                var toLane = lane - h.door;
                float d = toLane.magnitude;
                float stop = Mathf.Max(0.8f, d - half - WayRoom - 0.35f - 0.6f * k);
                var at = h.door + toLane / Mathf.Max(d, 1e-4f) * stop + h.Across * ((U(h, 124 + k) - 0.5f) * 3f);
                tries.Add(() => Put(i, kind, at, turn, use));
            }
            float aside = (k % 2 == 0 ? 1f : -1f) * (1.3f + 1.6f * U(h, 126 + k));
            var before = h.door + h.front * (1.8f + 1.5f * U(h, 128 + k)) + h.Across * aside;
            tries.Insert(k % 2 == 0 ? tries.Count : 0, () => Put(i, kind, before, turn, use));
            int first = (int)(4f * U(h, 130 + k)) % 4;
            for (int c = 0; c < 4; c++)
            {
                var corner = h.Corner((first + c) % 4);
                var at = corner + (corner - h.at).normalized * (1.1f + 0.8f * U(h, 135 + k));
                tries.Add(() => Put(i, kind, at, turn, use));
            }
            First(tries.ToArray());
        }
    }
}
