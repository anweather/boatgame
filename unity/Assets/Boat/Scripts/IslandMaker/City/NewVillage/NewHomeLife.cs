using System;
using System.Collections.Generic;
using System.Runtime.CompilerServices;
using UnityEngine;

// What comes to the new village once its people have roofs (#1631, 206): a thing every second day from the eighth to the fortieth, each made by one of them as they made its like at home, with the reason it is there. When: a plain sum of the deeds and the clock (Of): one after another from the day after the last home, never before the eighth, slower with fewer hands or with no timber brought, and never by somebody who did not come. Where: found once on any plan (Places), clear of the homes, the ways, the shore and each other, with the trails feet make to them. How far along a thing is, is its days (Days) and its stage (Stage), so a garden is dug, planted and green, a canoe grows and a lookout's path is worn. Also what ages: a roof by its own days, the smoke at its ridge, the moss on its stones, the plants by its wall.
public enum LifeKind { Garden, WashingLine, FishRacks, Swing, YoungPalms, Canoe, OldBench, Lookout, Gourds, Bell, OldBoard, Den, Shade, Cradle, NetFrame, WhiteStones, WayLamp }

public sealed class LifeThing
{
    public LifeKind kind;
    public string name, why;
    public int hut, person;
    public bool timber, solid;
    public Vector2 half;
    public float days;
}

public sealed class LifePlace
{
    public LifeThing thing;
    public Vector2 at;
    public float turn;
    public readonly List<Vector2> points = new();

    public Vector2 Front => HomeVillageSite.Compass(turn);

    public Vector2 Across => new(Front.y, -Front.x);

    public Vector2 World(float x, float z) => at + Across * x + Front * z;

    public float Outside(Vector2 p)
    {
        if (points.Count > 0)
        {
            float least = float.MaxValue;
            foreach (var q in points) least = Mathf.Min(least, (p - q).magnitude - thing.half.x);
            return least;
        }
        var d = p - at;
        float qx = Mathf.Abs(Vector2.Dot(d, Across)) - thing.half.x, qz = Mathf.Abs(Vector2.Dot(d, Front)) - thing.half.y;
        return new Vector2(Mathf.Max(qx, 0f), Mathf.Max(qz, 0f)).magnitude + Mathf.Min(Mathf.Max(qx, qz), 0f);
    }
}

public sealed class LifeTrail
{
    public LifeKind kind;
    public Vector2[] line;
    public float wide;
}

public sealed class LifeNow
{
    public LifePlace place;
    public double begun, done;
    public double now;

    public LifeThing Thing => place.thing;

    public bool Begun => begun <= now;

    public bool Whole => done <= now;

    public float Days => (float)((now - done) / RisingSettings.Default.daySeconds);
}

public sealed class NewHomeLife
{
    public const float From = 8f, AfterTheLast = 1f, EachDays = 2f, NoTimberDays = 1f, FullHands = 11f, WideWay = 0.55f;
    public const int TimberEnough = 10, Palms = 7, Stumps = 6, GreensMost = 110;
    public const float LampsApart = 3f;
    public const float RoofYoung = -0.3f, RoofHoney = 0.42f, RoofOld = 1.02f, HoneyBy = 16f, OldBy = 36f, RoofSteps = 3f, MossFrom = 48f, MossBy = 110f, SootBy = 34f;

    public static readonly LifeThing[] All =
    {
        T(LifeKind.Garden, "Nel's garden", "Nel has never let anybody go hungry off her patch, and there was no patch", HomeVillageData.Kept, 0, false, 3.1f, 2.3f, solid: true),
        T(LifeKind.WashingLine, "Sano's washing line", "three children, washed or not", HomeVillageData.FisherFamily, 9, false, 2.7f, 0.35f, solid: true),
        T(LifeKind.FishRacks, "the fish racks", "more fish than twenty-four can eat in a day", HomeVillageData.FisherPair, 13, true, 2.5f, 1.05f, solid: true),
        T(LifeKind.Swing, "Pogok's swing", "Pogok has eleven rules for a swing and had no swing", HomeVillageData.Kept, 3, true, 1.35f, 0.75f, solid: true),
        T(LifeKind.YoungPalms, "the young palms", "Kas counted the ones that were felled, and brought seedlings in the hat", HomeVillageData.Kept, 1, false, 0.55f, 0.55f, solid: true),
        T(LifeKind.Canoe, "the canoe on its blocks", "Loth had it drawn in the sand on the first morning", HomeVillageData.Boatwright, 15, true, 1.75f, 3.6f, solid: true),
        T(LifeKind.OldBench, "the old ones' bench", "Zer looks at the view from it, and counts the canoes", HomeVillageData.Elders, 18, true, 1.2f, 0.3f, solid: true),
        T(LifeKind.Lookout, "Kal's lookout", "if they all went, somebody has to watch for who comes", HomeVillageData.FisherFamily, 11, false, 0.95f, 0.8f, solid: true),
        T(LifeKind.Gourds, "the gourds on their frame", "Vikir waters them now, and not the path", HomeVillageData.Kept, 4, true, 1.35f, 1.05f, solid: true),
        T(LifeKind.Bell, "the ship's bell", "rung for a sail in the arch, in a fog, and once when the last lamp is lit", HomeVillageData.Boatwright, 16, true, 0.6f, 0.2f, solid: true),
        T(LifeKind.OldBoard, "the old board", "Viri left it up in case somebody came, and then went back for it", HomeVillageData.ReefFamily, 21, false, 0.9f, 0.2f),
        T(LifeKind.Den, "Potath's house of leaves", "it is tidier than her mother's, and Pono holds the ground under it", HomeVillageData.ReefFamily, 23, false, 1.05f, 1.05f, solid: true),
        T(LifeKind.Shade, "the shade of the five sails", "Nek could not leave a sail lying that had kept somebody dry", HomeVillageData.Weaver, 5, true, 2.3f, 1.6f, solid: true),
        T(LifeKind.Cradle, "Rar's fish basket", "it rocks; fish like that", HomeVillageData.FisherPair, 13, true, 0.5f, 0.45f, solid: true),
        T(LifeKind.NetFrame, "Famer's net frame", "there is always a hole", HomeVillageData.NetMender, 7, true, 1.5f, 0.25f, solid: true),
        T(LifeKind.WhiteStones, "the white stones", "the small ones laid them, so nobody comes up in the dark and misses", HomeVillageData.FisherFamily, 10, false, 0.2f, 0.2f),
        T(LifeKind.WayLamp, "the lamp at the landing", "lit every night there is somebody at sea, and it is always somebody", HomeVillageData.Elders, 19, true, 0.2f, 0.2f, solid: true),
    };

    static LifeThing T(LifeKind kind, string name, string why, int hut, int person, bool timber, float halfWide, float halfDeep, bool solid = false) => new() { kind = kind, name = name, why = why, hut = hut, person = person, timber = timber, solid = solid, half = new Vector2(halfWide, halfDeep), days = EachDays };

    static readonly ConditionalWeakTable<NewVillagePlan, NewHomeLife> known = new();

    public static NewHomeLife On(NewVillagePlan plan)
    {
        lock (known) return known.GetValue(plan, p => new NewHomeLife(p));
    }

    public readonly List<LifePlace> places = new();
    public readonly List<LifeTrail> trails = new();
    public readonly List<Vector2> stumps = new();
    public readonly Vector2?[] lamps;
    public readonly List<(Vector2 at, int kind)>[] plants;
    public readonly List<(Vector2 at, int kind)> greens = new();
    public readonly List<string> leftOut = new();
    readonly HomeVillagePlan plan;
    readonly NewCamp camp;
    readonly Vector2? hops;
    readonly Vector2 seenFrom;

    public LifePlace Place(LifeKind kind) => places.Find(p => p.thing.kind == kind);

    NewHomeLife(NewVillagePlan laid)
    {
        plan = laid.village;
        camp = laid.camp;
        hops = NewHomeStands.HopsAt(plan);
        lamps = new Vector2?[plan.huts.Count];
        plants = new List<(Vector2, int)>[plan.huts.Count];
        seenFrom = laid.seenFrom ?? Site.middle + Site.toSea * 700f;
        Lamps();
        Lay();
        for (int i = 0; i < plants.Length; i++) Plants(plan.huts[i]);
        Greens();
        Trails();
    }

    public bool NothingLeft(VillageRising rising)
    {
        int whole = 0, theirs = 0;
        foreach (var n in Of(rising)) whole += n.Whole ? 1 : 0;
        foreach (var p in places) theirs += rising.Landed(p.thing.hut) ? 1 : 0;
        return theirs > 0 && whole == theirs;
    }

    public List<LifeNow> Of(VillageRising rising)
    {
        var all = new List<LifeNow>();
        var deeds = rising.deeds;
        double day = RisingSettings.Default.daySeconds, at = double.NegativeInfinity;
        if (double.IsInfinity(deeds.FirstLanding)) return all;
        var roofs = VillageRising.At(Math.Max(rising.now, deeds.FirstLanding) + 400.0 * day, deeds, rising.settings, HomeVillageData.Huts);
        double hands = 0.0;
        for (int i = 0; i < plan.huts.Count; i++)
        {
            if (double.IsInfinity(deeds.LandedAt(i))) continue;
            hands += plan.huts[i].household.grown;
            if (roofs.Thing(RisingKind.Home, i) is { } home) at = Math.Max(at, home.done);
        }
        if (double.IsInfinity(at) || hands <= 0.0) return all;
        at = Math.Max(at + AfterTheLast * day, deeds.FirstLanding + From * day);
        int timber = 0;
        foreach (var (when, count) in deeds.timber)
            if (when <= at) timber += count;
        double each = Math.Max(1.0, FullHands / hands);
        double done = at;
        bool first = true;
        foreach (var p in places)
        {
            if (double.IsInfinity(deeds.LandedAt(p.thing.hut))) continue;
            double takes = (p.thing.days * each + (p.thing.timber && timber < TimberEnough ? NoTimberDays : 0f)) * day;
            if (!first) done += takes;
            first = false;
            var n = new LifeNow { place = p, done = done, begun = done - Math.Min(takes, 1.5 * day), now = rising.now };
            if (n.Begun) all.Add(n);
        }
        return all;
    }

    public static float RoofAge(float days, int hut)
    {
        float own = 0.05f * (HomeParts.U(1631, hut, 8571) - 0.5f), d = Mathf.Floor(Mathf.Max(0f, days) / RoofSteps) * RoofSteps;
        float age = d <= 6f ? RoofYoung : d < HoneyBy ? Mathf.Lerp(RoofYoung, RoofHoney, (d - 6f) / (HoneyBy - 6f)) : Mathf.Lerp(RoofHoney, RoofOld, Mathf.Clamp01((d - HoneyBy) / (OldBy - HoneyBy)));
        return age + own;
    }

    public static int RoofStage(float days) => Mathf.FloorToInt(Mathf.Clamp(days, 0f, MossBy) / RoofSteps);

    public static float Soot(float days) => Mathf.Clamp01(Mathf.Floor(days / RoofSteps) * RoofSteps / SootBy);

    public static float Moss(float days) => Mathf.Clamp01((Mathf.Floor(days / RoofSteps) * RoofSteps - MossFrom) / (MossBy - MossFrom));

    public static int Stage(LifeKind kind, float days) => kind switch
    {
        LifeKind.Garden => days < 2f ? 0 : days < 5f ? 1 : days < 9f ? 2 : days < 14f ? 3 : days < 20f ? 4 : 5,
        LifeKind.Gourds => days < 2f ? 0 : days < 5f ? 1 : days < 9f ? 2 : days < 14f ? 3 : 4,
        LifeKind.YoungPalms => Mathf.Clamp(Mathf.FloorToInt(days / 5f), 0, 8),
        LifeKind.Canoe => Mathf.Clamp(Mathf.FloorToInt(days / 2f), 0, 9),
        LifeKind.WashingLine => Mathf.FloorToInt(Mathf.Max(0f, days)) % 3,
        _ => 0,
    };

    public static int PlantStage(float days) => Mathf.Clamp(Mathf.FloorToInt(days / 6f), 0, 5);

    HomeVillageSite Site => plan.site;

    float Grade(Vector2 at, float round)
    {
        float lo = float.MaxValue, hi = float.MinValue;
        for (int k = 0; k < 8; k++)
        {
            float g = plan.Ground(at + HomeVillageSite.Compass(k * 45f) * round);
            lo = Mathf.Min(lo, g);
            hi = Mathf.Max(hi, g);
        }
        return hi - lo;
    }

    float Room(Vector2 p, bool ways = true)
    {
        float least = float.MaxValue;
        foreach (var h in plan.huts)
        {
            least = Mathf.Min(least, h.Outside(p) - 0.9f);
            if (h.form != HomeForm.Shed) least = Mathf.Min(least, HomeWay.Segment(p, h.Door, h.DoorOut + h.Front * 1.2f) - 0.9f);
        }
        foreach (var piece in plan.pieces)
            if (piece.keep > 0f && NewVillage.WorkOf(piece.kind) < 0 && piece.kind != HomePieceKind.CanoeYard) least = Mathf.Min(least, piece.Outside(p) - 0.8f);
        foreach (var s in plan.shore) least = Mathf.Min(least, s.Outside(p) - 0.9f);
        if (ways)
            foreach (var w in plan.ways) least = Mathf.Min(least, w.Distance(p) - w.wide * 0.5f - 0.45f);
        foreach (var o in places)
            if (o.thing.kind != LifeKind.WhiteStones) least = Mathf.Min(least, o.Outside(p) - 0.9f);
        foreach (var l in lamps)
            if (l is { } lamp) least = Mathf.Min(least, (lamp - p).magnitude - 0.6f);
        foreach (var stump in stumps) least = Mathf.Min(least, (stump - p).magnitude - 0.8f);
        if (hops is { } h0) least = Mathf.Min(least, (h0 - p).magnitude - 2.6f);
        least = Mathf.Min(least, (camp.fire - p).magnitude - NewCamp.Round);
        return Mathf.Min(least, (Site.middle - p).magnitude - 6.4f);
    }

    static bool Fits(LifePlace p, Func<Vector2, float> room)
    {
        float w = p.thing.half.x, d = p.thing.half.y;
        for (int i = -2; i <= 2; i++)
            for (int j = -2; j <= 2; j++)
                if (room(p.World(w * i * 0.5f, d * j * 0.5f)) < 0f) return false;
        return true;
    }

    bool Find(LifeThing t, Vector2 wish, Func<Vector2, float> turn, float within, out LifePlace best, float lowest = NewHomeRules.LowestGround, float fall = 1.2f)
    {
        best = null;
        float least = float.MaxValue;
        for (float r = 0f; r <= within && r < least; r += 0.75f)
        {
            int n = r < 0.1f ? 1 : Mathf.CeilToInt(2f * Mathf.PI * r / 1.2f);
            for (int k = 0; k < n; k++)
            {
                var at = wish + HomeVillageSite.Compass(k * 360f / n) * r;
                if (plan.Ground(at) < lowest) continue;
                float g = Grade(at, Mathf.Max(t.half.x, t.half.y)), cost = r + 4f * g;
                if (g > fall || cost >= least) continue;
                var p = new LifePlace { thing = t, at = at, turn = turn(at) };
                if (!Fits(p, q => Room(q))) continue;
                (best, least) = (p, cost);
            }
        }
        return best != null;
    }

    static float To(Vector2 a, Vector2 b) => Mathf.Atan2(b.x - a.x, b.y - a.y) * Mathf.Rad2Deg;

    Vector2 Mid(float back, float side) => Site.middle - Site.toSea * back + Site.Side * side;

    Vector2 By(int hut, float side, float back)
    {
        var h = plan.huts[hut];
        return h.at + h.Across * side - h.Front * back;
    }

    void Lay()
    {
        var fire = Site.middle;
        var sea = Site.toSea;
        float toSea = Site.Facing;
        foreach (var t in All)
        {
            LifePlace p = null;
            bool found = t.kind switch
            {
                LifeKind.Garden => Find(t, Mid(17f, -3f), at => To(at, fire), 26f, out p),
                LifeKind.WashingLine => Find(t, Mid(-1f, -10.5f), _ => toSea + 90f, 24f, out p),
                LifeKind.FishRacks => Find(t, plan.huts[t.hut].at + sea * 8f, _ => toSea, 26f, out p, 1.6f),
                LifeKind.Swing => Find(t, fire - sea * 11f + Site.Side * 4f, at => To(at, fire), 24f, out p),
                LifeKind.YoungPalms => ThePalms(t, out p),
                LifeKind.Canoe => TheYard(t, out p),
                LifeKind.OldBench => Find(t, Vector2.Lerp(plan.huts[t.hut].DoorOut, Mid(14f, 9f), 0.45f), _ => toSea, 14f, out p),
                LifeKind.Lookout => TheLookout(t, out p),
                LifeKind.Gourds => Find(t, Place(LifeKind.Garden)?.World(0f, -5.5f) ?? By(t.hut, 5f, 6f), at => To(at, fire), 20f, out p),
                LifeKind.Bell => Find(t, fire + sea * 14f + Site.Side * 1.5f, _ => toSea, 18f, out p),
                LifeKind.OldBoard => TheBoard(t, out p),
                LifeKind.Den => Find(t, Mid(13f, 9.5f), at => To(at, fire), 18f, out p),
                LifeKind.Shade => Find(t, Mid(2f, 9.5f), at => To(at, fire), 22f, out p),
                LifeKind.Cradle => Find(t, plan.huts[t.hut].DoorOut + plan.huts[t.hut].Across * 2.4f, at => To(at, fire), 12f, out p),
                LifeKind.NetFrame => Find(t, plan.huts[t.hut].DoorOut - plan.huts[t.hut].Across * 3.4f, at => To(at, fire), 14f, out p),
                LifeKind.WhiteStones => TheStones(t, out p),
                _ => TheWayLamp(t, out p),
            };
            if (found) places.Add(p);
            else leftOut.Add($"{t.name}: no room for it");
        }
    }

    bool ThePalms(LifeThing t, out LifePlace p)
    {
        p = new LifePlace { thing = t, at = Site.middle, turn = Site.Facing };
        var own = p;
        void Ring(List<Vector2> into, int count, float from, float to, float apart, float phase)
        {
            for (int k = 0; k < 96 && into.Count < count; k++)
            {
                float a = phase + k * 137.5f, r = Mathf.Lerp(from, to, (k * 0.618034f) % 1f);
                var at = Site.middle + HomeVillageSite.Compass(a) * r;
                if (plan.Ground(at) < NewHomeRules.LowestGround || Room(at) < 0.8f) continue;
                if (own.points.Exists(q => (q - at).magnitude < 5.5f) || stumps.Exists(q => (q - at).magnitude < apart)) continue;
                into.Add(at);
            }
        }
        Ring(stumps, Stumps, 9f, 26f, 4f, 40f);
        Ring(p.points, Palms, 11f, 30f, 1.6f, 0f);
        return p.points.Count > 2;
    }

    bool TheYard(LifeThing t, out LifePlace p)
    {
        var shed = plan.huts[HomeVillageData.Shed];
        var yard = plan.Has(HomePieceKind.CanoeYard) ? plan.Piece(HomePieceKind.CanoeYard).at : shed.at + shed.Across * 8f;
        return Find(t, yard, _ => Site.Facing + 12f, 16f, out p, 1f, 2.4f) || Find(t, shed.at, _ => Site.Facing + 12f, 40f, out p, 1f, 2.4f);
    }

    bool TheBoard(LifeThing t, out LifePlace p)
    {
        p = null;
        if (!plan.Has(HomePieceKind.AskBoard)) return false;
        var board = plan.Piece(HomePieceKind.AskBoard);
        p = new LifePlace { thing = t, at = board.at, turn = board.turn };
        return true;
    }

    bool TheLookout(LifeThing t, out LifePlace best)
    {
        best = null;
        float most = float.MinValue, home = plan.Ground(Site.middle);
        for (float r = 34f; r <= 92f; r += 4f)
            for (int k = 0; k < 40; k++)
            {
                var at = Site.middle + HomeVillageSite.Compass(k * 9f) * r;
                float up = plan.Ground(at) - home;
                if (up < 0.4f || Grade(at, 1.2f) > 1.6f || Room(at) < 1.2f) continue;
                float worth = Mathf.Min(up, 14f) - 0.035f * r;
                if (worth <= most) continue;
                bool steep = false;
                for (float s = 3f; s <= r && !steep; s += 1.5f) steep = Mathf.Abs(plan.Ground(Vector2.Lerp(Site.middle, at, s / r)) - plan.Ground(Vector2.Lerp(Site.middle, at, (s - 1.5f) / r))) > 0.95f;
                if (steep) continue;
                most = worth;
                best = new LifePlace { thing = t, at = at, turn = Site.Facing };
            }
        return best != null;
    }

    bool TheStones(LifeThing t, out LifePlace p)
    {
        p = new LifePlace { thing = t, at = Site.middle, turn = Site.Facing };
        var way = plan.ways.Find(w => w.kind == HomeWayKind.Landing);
        if (way == null) return false;
        float gone = 0f, next = 5f;
        int side = 1;
        for (int i = 1; i < way.line.Length; i++)
        {
            var d = way.line[i] - way.line[i - 1];
            float l = d.magnitude;
            for (; next <= gone + l; next += 2.3f, side = -side)
            {
                var at = way.line[i - 1] + d * ((next - gone) / l) + new Vector2(d.y, -d.x) / l * (side * (way.wide * 0.5f + 0.3f));
                if (Room(at, false) > -0.2f && plan.ways.TrueForAll(w => w == way || w.Distance(at) > w.wide * 0.5f + 0.1f)) p.points.Add(at);
            }
            gone += l;
        }
        return p.points.Count > 4;
    }

    bool TheWayLamp(LifeThing t, out LifePlace p)
    {
        var foot = plan.Piece(HomePieceKind.Landing).at;
        var up = (Site.middle - foot).normalized;
        return Find(t, foot + up * 5f + new Vector2(up.y, -up.x) * 2.2f, _ => Site.Facing, 14f, out p, 0.9f, 2f);
    }

    void Lamps()
    {
        foreach (var h in plan.huts)
        {
            if (h.form == HomeForm.Shed) continue;
            float least = float.MaxValue;
            for (int k = 0; k < 180; k++)
            {
                var way = HomeVillageSite.Compass(k * 10f);
                float off = 1.35f + 0.7f * (k / 36);
                float out_ = 0.5f;
                while (h.Outside(h.at + way * out_) < off) out_ += 0.1f;
                var at = h.at + way * out_;
                if (Room(at) < 0.25f - 0.9f + 0.35f || h.Outside(at) < 1.3f || HomeWay.Segment(at, h.Door, h.DoorOut + h.Front) < 1.1f) continue;
                if (plan.ways.Exists(w => w.Distance(at) < w.wide * 0.5f + 0.35f) || plan.things.Exists(x => x.hut == h.index && !x.inside && x.Past(at) < 0.5f)) continue;
                float hidden = 0f;
                foreach (var o in plan.huts)
                    if (Vector2.Dot(o.at - at, seenFrom - at) > 0f) hidden += Mathf.Max(0f, Mathf.Max(o.wide, o.deep) * 0.5f + 1.1f - Aside(at, seenFrom, o.at));
                foreach (var other in lamps)
                    if (other is { } near) hidden += 0.05f * Mathf.Max(0f, LampsApart - Aside(at, seenFrom, near));
                float cost = hidden * 40f + 0.6f * (h.Door - at).magnitude;
                if (cost >= least) continue;
                least = cost;
                lamps[h.index] = at;
            }
        }
    }

    static float Aside(Vector2 at, Vector2 from, Vector2 other)
    {
        var way = (from - at).normalized;
        return Mathf.Abs(way.x * (other.y - at.y) - way.y * (other.x - at.x));
    }

    void Plants(HomeHut h)
    {
        var all = plants[h.index] = new List<(Vector2, int)>();
        if (h.form == HomeForm.Shed) return;
        for (int k = 0; k < 36 && all.Count < 7; k++)
        {
            var way = HomeVillageSite.Compass(h.doorTo + 50f + k * 67f % 260f);
            float out_ = 0.5f, off = k % 3 == 2 ? 1.9f : 1.15f;
            while (h.Outside(h.at + way * out_) < off) out_ += 0.1f;
            var at = h.at + way * out_;
            if (all.Exists(q => (q.Item1 - at).magnitude < 1.5f) || lamps[h.index] is { } lamp && (lamp - at).magnitude < 1f) continue;
            bool free = HomeWay.Segment(at, h.Door, h.DoorOut + h.Front) > 1.3f && !plan.things.Exists(x => x.hut == h.index && !x.inside && x.Past(at) < 0.5f);
            foreach (var w in plan.ways) free &= w.Distance(at) > w.wide * 0.5f + 0.5f;
            foreach (var p in places) free &= p.Outside(at) > 1f;
            foreach (var o in plan.huts) free &= o == h || o.Outside(at) > 1.2f;
            if (free) all.Add((at, (h.index + all.Count) % 4));
        }
    }

    void Greens()
    {
        for (int k = 0; k < 900 && greens.Count < GreensMost; k++)
        {
            float r = 8.5f + 28f * HomeParts.U(206, k, 8653);
            var at = Site.middle + HomeVillageSite.Compass(360f * HomeParts.U(206, k, 8651)) * r;
            if (plan.Ground(at) < NewHomeRules.LowestGround || Room(at) < 0.45f) continue;
            int near = 0;
            foreach (var g in greens) near += (g.at - at).magnitude < 1.25f ? 9 : (g.at - at).magnitude < 3.4f ? 1 : 0;
            if (near > 4 || greens.Count > 8 && near == 0 && k % 3 != 0) continue;
            bool free = !stumps.Exists(s => (s - at).magnitude < 1f);
            foreach (var h in plan.huts) free &= HomeWay.Segment(at, h.DoorOut, Site.middle) > 1.6f;
            foreach (var p in places) free &= p.points.Count > 0 || HomeWay.Segment(at, p.World(0f, p.thing.half.y), p.World(0f, p.thing.half.y + 2.6f)) > 1.2f;
            foreach (var all in plants)
                if (all != null) free &= !all.Exists(q => (q.at - at).magnitude < 1.2f);
            if (free) greens.Add((at, k % 7 == 0 ? 2 : k % 9 == 0 ? 1 : 3));
        }
    }

    void Trails()
    {
        var feet = NewHomeFeet.On(plan, this, camp);
        void Lead(LifeKind kind, Vector2 from, float past, float wide)
        {
            if (Place(kind) is not { } p) return;
            var to = p.at + (from - p.at).normalized * past;
            trails.Add(new LifeTrail { kind = kind, line = feet.Way(from, to).ToArray(), wide = wide });
        }
        var fire = Site.middle;
        foreach (var p in places.FindAll(p => p.points.Count == 0 && !feet.Joined(fire + (p.at - fire).normalized * 4.6f, p.World(0f, p.thing.half.y + 0.9f))))
        {
            places.Remove(p);
            leftOut.Add($"{p.thing.name}: no way to it on foot");
        }
        Vector2 Round(Vector2 at) => fire + (at - fire).normalized * 4.6f;
        if (Place(LifeKind.Garden) is { } g) Lead(LifeKind.Garden, plan.huts[HomeVillageData.Kept].DoorOut, 3.2f, 0.9f);
        if (Place(LifeKind.Lookout) is { } look) Lead(LifeKind.Lookout, Round(look.at), 1.3f, 0.75f);
        if (Place(LifeKind.Swing) is { } swing) Lead(LifeKind.Swing, Round(swing.at), 1.6f, 0.9f);
        if (Place(LifeKind.OldBench) is { } bench) Lead(LifeKind.OldBench, plan.huts[HomeVillageData.Elders].DoorOut, 0.8f, 0.8f);
        Lead(LifeKind.FishRacks, plan.huts[HomeVillageData.FisherPair].DoorOut, 1.8f, 0.8f);
        Lead(LifeKind.WashingLine, plan.huts[HomeVillageData.FisherFamily].DoorOut, 1.2f, 0.8f);
        Lead(LifeKind.Den, plan.huts[HomeVillageData.ReefFamily].DoorOut, 1.4f, 0.6f);
        Lead(LifeKind.Shade, plan.huts[HomeVillageData.Weaver].DoorOut, 2f, 0.8f);
        Lead(LifeKind.Canoe, plan.huts[HomeVillageData.Shed].Door, 2.6f, 1f);
        Lead(LifeKind.Gourds, plan.huts[HomeVillageData.Kept].DoorOut, 1.8f, 0.7f);
        feet.Take(trails);
    }
}
