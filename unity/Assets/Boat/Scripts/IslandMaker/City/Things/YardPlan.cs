using System.Collections.Generic;
using UnityEngine;

// The yard plan (C148, furniture-brief.md part 3): for each home of a site, the things outside it by its household and trade, used and not arranged. A table and a bench by the door on the sunny side (one stool for one alone), a bench against the sunniest wall; the woodpile against the lee wall with the chopping block before it and the axe in it; the trade's work things by the door where they were last used (a fisher's net heap, floats and pots, a farmer's spade leant by the door and barrow tipped, a smith's anvil block and quench bucket); a bucket, a broom, a water butt under a back corner; the wash tub under a line between two posts where a household is two or more; and toys strayed before the door, toward the lane and to the corners where children live (seen from the gate), none where none do. Every place comes from the plan and Seeded, slid a ring at a time until it keeps off every way, door, building, bound and thing; on a slope it is chocked, and too steep it is not laid.
public enum YardUse { Set, PushedBack, Tipped, Leant, Dropped, Strayed, Stuck }

public readonly struct YardThing
{
    public readonly ThingKind kind;
    public readonly Vector2 at, to;
    public readonly float turn, lean, sink, trodden, grade;
    public readonly YardUse use;
    public readonly bool chocked, onWall;
    public readonly int home;

    public YardThing(ThingKind kind, Vector2 at, float turn, YardUse use, int home, float grade, bool onWall, Vector2 to = default, float lean = 0f)
    {
        this.kind = kind;
        this.at = at;
        this.turn = turn;
        this.use = use;
        this.home = home;
        this.grade = grade;
        this.onWall = onWall;
        this.to = to;
        this.lean = lean;
        chocked = grade > YardPlan.Chock && !YardSizes.Small(kind) && use != YardUse.Stuck;
        sink = YardSizes.Sink(kind);
        trodden = YardSizes.Trodden(kind);
    }

    public Vector2 Along => new(Mathf.Cos(turn * Mathf.Deg2Rad), -Mathf.Sin(turn * Mathf.Deg2Rad));

    public (Vector2 a, Vector2 b, float r) Body
    {
        get
        {
            if (kind == ThingKind.Washline) return (at, to, YardSizes.Half(kind).y);
            var h = YardSizes.Half(kind);
            float r = Mathf.Min(h.x, h.y);
            var reach = Along * Mathf.Max(0f, h.x - r);
            if (h.y > h.x) reach = new Vector2(-Along.y, Along.x) * (h.y - r);
            return (at - reach, at + reach, r);
        }
    }
}

public static class YardPlan
{
    public const float Chock = 0.12f, Steepest = 0.35f, WayRoom = 0.3f, BoundRoom = 0.12f, WallRoom = 0.2f, Apart = 0.12f, DoorOut = 1.6f, DoorHalf = 0.6f, HomeReach = 9f, Ring = 0.35f;
    public const int Rings = 9, Salt = 14900, WashFrom = 2;

    public static List<YardThing> Lay(YardSite site)
    {
        var laying = new Laying(site);
        for (int i = 0; i < site.homes.Count; i++) laying.Home(i);
        return laying.things;
    }

    public static List<(int home, ThingKind kind)> Missed(YardSite site)
    {
        var laying = new Laying(site);
        for (int i = 0; i < site.homes.Count; i++) laying.Home(i);
        return laying.missed;
    }

    public static Dictionary<ThingKind, int> Count(IEnumerable<YardThing> things)
    {
        var count = new Dictionary<ThingKind, int>();
        foreach (var t in things) count[t.kind] = count.TryGetValue(t.kind, out int n) ? n + 1 : 1;
        return count;
    }

    public static float Grade(YardSite site, Vector2 a, Vector2 b, float r)
    {
        var along = (b - a).sqrMagnitude > 1e-6f ? (b - a).normalized : Vector2.right;
        var across = new Vector2(-along.y, along.x);
        float lo = float.MaxValue, hi = float.MinValue;
        foreach (var p in new[] { a - along * r + across * r, a - along * r - across * r, b + along * r + across * r, b + along * r - across * r })
        {
            float h = site.height(p.x, p.y);
            lo = Mathf.Min(lo, h);
            hi = Mathf.Max(hi, h);
        }
        return (hi - lo) / Mathf.Max(0.3f, Vector2.Distance(a, b) + 2f * r);
    }

    public static float Into(YardBuilding b, Vector2 a, Vector2 c, float r)
    {
        float least = float.MaxValue;
        for (int k = 0; k <= 4; k++) least = Mathf.Min(least, b.Outside(Vector2.Lerp(a, c, k / 4f)) - r);
        return least;
    }

    public static float ToWay(Vector2[] line, Vector2 a, Vector2 b)
    {
        if (line.Length == 1) return YardSite.ToSegment(line[0], a, b);
        float best = float.MaxValue;
        for (int i = 1; i < line.Length; i++) best = Mathf.Min(best, YardSite.SegmentToSegment(a, b, line[i - 1], line[i]));
        return best;
    }

    public static (Vector2 from, Vector2 to) DoorWay(YardHome h) => (h.door, h.door + h.front * DoorOut);

    public static int Nearest(YardSite site, Vector2 p)
    {
        int best = -1;
        float d = float.MaxValue;
        for (int i = 0; i < site.homes.Count; i++)
        {
            float e = Building(site.homes[i]).Outside(p);
            if (e < d) { d = e; best = i; }
        }
        return best;
    }

    public static YardBuilding Building(YardHome h) => new(h.at, h.front, h.wide, h.deep);

    sealed class Laying
    {
        readonly YardSite site;
        public readonly List<YardThing> things = new();
        public readonly List<(int home, ThingKind kind)> missed = new();
        readonly List<YardBuilding> walls = new();

        public Laying(YardSite site)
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

        Vector2 WayNear(Vector2 p, out float half)
        {
            var best = p;
            float d = float.MaxValue;
            half = 0f;
            foreach (var (line, h) in site.ways)
                for (int i = 1; i < line.Length; i++)
                {
                    var a = line[i - 1];
                    var ab = line[i] - a;
                    float t = Mathf.Clamp01(Vector2.Dot(p - a, ab) / Mathf.Max(ab.sqrMagnitude, 1e-6f));
                    var q = a + ab * t;
                    float e = Vector2.Distance(p, q) - h;
                    if (e < d && e > 0.5f) { d = e; best = q; half = h; }
                }
            return best;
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
            var hh = h.household;
            int sunny = 0, lee = 0;
            for (int s = 1; s < 4; s++)
            {
                if (Vector2.Dot(h.Wall(s), YardSite.Sun) > Vector2.Dot(h.Wall(sunny), YardSite.Sun)) sunny = s;
                if (Vector2.Dot(h.Wall(s), YardSite.WindFrom) < Vector2.Dot(h.Wall(lee), YardSite.WindFrom)) lee = s;
            }
            float side = Vector2.Dot(h.Across, YardSite.Sun) >= 0f ? 1f : -1f;
            if (Mathf.Abs(Vector2.Dot(h.Across, YardSite.Sun)) < 0.2f) side = Vector2.Dot(h.door - h.at, h.Across) > 0f ? -1f : 1f;
            var front = h.front;
            var across = h.Across;
            float frontTurn = YardSite.Bearing(front);
            Vector2 FrontAt(float along, float outward) => h.door + across * along + front * outward;
            Vector2 WallAt(int s, float along, float outward) => h.at + h.Wall(s) * (h.HalfOf(s) + outward) + new Vector2(-h.Wall(s).y, h.Wall(s).x) * along;
            float WallTurn(int s) => YardSite.Bearing(h.Wall(s));
            Vector2 WallAlong(int s) => new(-h.Wall(s).y, h.Wall(s).x);

            if (!Had(i, ThingKind.Woodpile))
            {
                float along = (U(h, 11) - 0.5f) * Mathf.Max(0f, h.LengthOf(lee) - 2.4f);
                if (lee == 0) along = Vector2.Dot(h.door - h.at, across) > 0f ? -h.wide * 0.25f : h.wide * 0.25f;
                int stack = lee;
                bool Pile(int s, float a)
                {
                    stack = s;
                    return Put(i, ThingKind.Woodpile, WallAt(s, a, 0.38f), WallTurn(s), YardUse.Set, true, 0f, WallAlong(s));
                }
                var others = new List<int> { 1, 2, 3, 0 };
                others.Remove(lee);
                bool Loose()
                {
                    stack = 1;
                    var corner = h.Corner(side > 0f ? 2 : 3);
                    return Put(i, ThingKind.Woodpile, corner + (corner - h.at).normalized * 1.6f, WallTurn(1) + 20f * (U(h, 16) - 0.5f), YardUse.Set);
                }
                if (First(() => Pile(lee, along), () => Pile(others[0], 0f), () => Pile(others[1], 0f), () => Pile(others[2], others[2] == 0 ? (Vector2.Dot(h.door - h.at, across) > 0f ? -h.wide * 0.3f : h.wide * 0.3f) : 0f), Loose))
                {
                    var pile = things[^1];
                    var block = pile.at + h.Wall(stack) * (1.4f + 0.4f * U(h, 12)) + WallAlong(stack) * (0.6f * (U(h, 13) - 0.5f));
                    if (Put(i, ThingKind.ChoppingBlock, block, 360f * U(h, 14), YardUse.Set))
                        things.Add(new YardThing(ThingKind.Axe, things[^1].at, 360f * U(h, 15), YardUse.Stuck, i, things[^1].grade, false, default, 35f));
                }
            }

            if (hh.Lone)
                Put(i, ThingKind.Stool, FrontAt(side * 1.3f, 0.75f), frontTurn + 25f * (U(h, 1) - 0.5f), YardUse.PushedBack);
            else
            {
                int warm = sunny == 0 ? (side > 0f ? 3 : 2) : sunny;
                float tableTurn = 24f * (U(h, 4) - 0.5f);
                if (!Had(i, ThingKind.Table) && First(
                    () => Put(i, ThingKind.Table, FrontAt(side * (1.9f + 0.6f * U(h, 2)), 1.9f + 0.4f * U(h, 3)), frontTurn + tableTurn, YardUse.Set),
                    () => Put(i, ThingKind.Table, WallAt(warm, h.LengthOf(warm) * 0.2f, 1.8f), WallTurn(warm) + tableTurn, YardUse.Set),
                    () => Put(i, ThingKind.Table, WallAt(1, 0f, 1.8f), WallTurn(1) + tableTurn, YardUse.Set)))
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
                    float along = sunny == 0 ? Vector2.Dot(h.door - h.at, across) + side * 1.6f : (U(h, 10) - 0.5f) * (h.LengthOf(sunny) - 1.8f);
                    Against(i, ThingKind.Bench, sunny, along, 0.2f, YardUse.Set, 0f);
                }
            }

            Trade(i, h, -side, FrontAt, WallAt, WallTurn, WallAlong, frontTurn, sunny, lee);

            if (!Had(i, ThingKind.Bucket)) Put(i, ThingKind.Bucket, FrontAt(-side * 1.1f, 0.45f), 0f, U(h, 20) < 0.3f ? YardUse.Tipped : YardUse.Set);
            if (U(h, 21) < 0.55f) Against(i, ThingKind.Broom, 0, Vector2.Dot(h.door - h.at, across) + side * 0.85f, 0.1f, YardUse.Leant, 12f);
            if (U(h, 22) < 0.5f && !Had(i, ThingKind.WaterButt))
            {
                int s = U(h, 23) < 0.5f ? 2 : 3;
                Against(i, ThingKind.WaterButt, s, h.deep * 0.5f - 0.5f, 0.38f, YardUse.Set, 0f);
            }
            if (hh.People >= WashFrom) Wash(i, h, lee, sunny, WallAt);
            Toys(i, h, side);
        }

        void Trade(int i, YardHome h, float side, System.Func<float, float, Vector2> frontAt, System.Func<int, float, float, Vector2> wallAt, System.Func<int, float> wallTurn, System.Func<int, Vector2> wallAlong, float frontTurn, int sunny, int lee)
        {
            var across = h.Across;
            int gable = side > 0f ? 3 : 2;
            float doorAlong = Vector2.Dot(h.door - h.at, across);
            void Leant(ThingKind kind, float along, int k) => Against(i, kind, 0, doorAlong + side * along, 0.12f, U(h, k) < 0.25f ? YardUse.Dropped : YardUse.Leant, 10f + 10f * U(h, k + 1));
            void Gable(ThingKind kind, float along, YardUse use) => Against(i, kind, gable, along, 0.15f, use, 15f);
            switch (h.household.trade)
            {
                case YardTrade.Fisher:
                    if (Put(i, ThingKind.NetHeap, frontAt(side * 2.3f, 2f), 360f * U(h, 30), YardUse.Dropped))
                    {
                        var heap = things[^1].at;
                        int floats = 1 + (int)(3f * U(h, 31));
                        for (int k = 0; k < floats; k++) Put(i, ThingKind.NetFloat, heap + new Vector2(Mathf.Cos(k * 2.1f + 6f * U(h, 32)), Mathf.Sin(k * 2.1f + 6f * U(h, 32))) * (0.9f + 0.5f * k), 0f, YardUse.Strayed);
                    }
                    int pots = U(h, 33) < 0.6f ? 2 : 1;
                    for (int k = 0; k < pots; k++) Against(i, ThingKind.CrabPot, gable, -h.deep * 0.25f + 0.65f * k, 0.3f, YardUse.Set, 0f, 10f * k);
                    Put(i, ThingKind.FishBasket, frontAt(side * 1.2f, 0.9f), 360f * U(h, 34), U(h, 35) < 0.3f ? YardUse.Tipped : YardUse.Set);
                    if (U(h, 36) < 0.6f) Gable(ThingKind.Oar, 0.4f, YardUse.Leant);
                    break;
                case YardTrade.Farmer:
                    Leant(ThingKind.Spade, 1.2f, 40);
                    Leant(ThingKind.Hoe, 1.55f, 42);
                    if (U(h, 44) < 0.6f) Gable(ThingKind.Pitchfork, 0.3f, YardUse.Leant);
                    if (U(h, 45) < 0.4f) Gable(ThingKind.Scythe, -0.5f, YardUse.Leant);
                    if (U(h, 46) < 0.5f) Gable(ThingKind.Rake, 1.1f, YardUse.Leant);
                    Put(i, ThingKind.Barrow, frontAt(side * 2.6f, 2.2f), frontTurn + 60f + 40f * U(h, 47), U(h, 48) < 0.4f ? YardUse.Tipped : YardUse.Set);
                    if (U(h, 49) < 0.6f) Against(i, ThingKind.HenCoop, 1, (U(h, 50) - 0.5f) * (h.wide - 1.2f), 0.45f, YardUse.Set, 0f);
                    break;
                case YardTrade.Smith:
                    if (Put(i, ThingKind.Anvil, frontAt(side * 2.4f, 2.3f), frontTurn + 20f * (U(h, 60) - 0.5f), YardUse.Set))
                        Put(i, ThingKind.Bucket, things[^1].at + across * side * 0.75f, 0f, YardUse.Set);
                    Leant(ThingKind.Shovel, 1.3f, 61);
                    Against(i, ThingKind.Barrel, gable, h.deep * 0.2f, 0.35f, YardUse.Set, 0f);
                    break;
                case YardTrade.Miller:
                case YardTrade.Baker:
                    Put(i, ThingKind.Sack, frontAt(side * 1.4f, 0.4f), frontTurn, YardUse.Set, false, 0f, across);
                    Put(i, ThingKind.Sack, frontAt(side * 1.95f, 0.45f), frontTurn + 70f, YardUse.Tipped, false, 0f, across);
                    Leant(ThingKind.Shovel, 2.6f, 70);
                    if (h.household.trade == YardTrade.Miller) Put(i, ThingKind.Barrow, frontAt(side * 2.8f, 2.2f), frontTurn + 70f, YardUse.Set);
                    break;
                case YardTrade.Woodman:
                    Gable(ThingKind.Ladder, 0f, YardUse.Leant);
                    Put(i, ThingKind.Barrow, frontAt(side * 2.6f, 2.2f), frontTurn + 50f + 40f * U(h, 80), U(h, 81) < 0.4f ? YardUse.Tipped : YardUse.Set);
                    Put(i, ThingKind.Basket, frontAt(side * 1.3f, 0.8f), 0f, YardUse.Set);
                    if (U(h, 82) < 0.5f) Leant(ThingKind.Spade, 1.6f, 83);
                    break;
                case YardTrade.Quarryman:
                    Leant(ThingKind.Shovel, 1.2f, 90);
                    if (U(h, 92) < 0.6f) Leant(ThingKind.Spade, 1.55f, 93);
                    Put(i, ThingKind.Barrow, frontAt(side * 2.6f, 2.2f), frontTurn + 60f + 40f * U(h, 95), YardUse.Tipped);
                    break;
                case YardTrade.Cottager:
                    Leant(ThingKind.Spade, 1.2f, 100);
                    if (U(h, 102) < 0.6f) Leant(ThingKind.Hoe, 1.55f, 103);
                    Put(i, ThingKind.Basket, frontAt(side * 1.4f, 0.9f), 0f, U(h, 105) < 0.3f ? YardUse.Tipped : YardUse.Set);
                    break;
                case YardTrade.Gentry:
                    Against(i, ThingKind.Trough, gable, 0f, 0.45f, YardUse.Set, 0f);
                    break;
            }
        }

        void Wash(int i, YardHome h, int lee, int sunny, System.Func<int, float, float, Vector2> wallAt)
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
                    var from = wallAt(s, h.LengthOf(s) * 0.5f - 0.3f, out0);
                    var dir = (normal * 0.5f - along).normalized;
                    if ((k & 1) == 1) { from = wallAt(s, -h.LengthOf(s) * 0.5f + 0.3f, out0); dir = (normal * 0.5f + along).normalized; }
                    var to = from + dir * length;
                    if (!Line(i, from, to)) continue;
                    var mid = Vector2.Lerp(from, to, 0.4f + 0.2f * U(h, 115));
                    Put(i, ThingKind.WashTub, mid + new Vector2(-dir.y, dir.x) * 0.6f, 0f, YardUse.Set);
                    return;
                }
            }
        }

        void Toys(int i, YardHome h, float side)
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
            var lane = WayNear(h.door, out float half);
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
}
