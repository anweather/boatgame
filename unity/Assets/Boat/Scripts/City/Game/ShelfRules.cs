using System.Collections.Generic;
using UnityEngine;

// What the machine that keeps the world decides about the crew's wall (-our-shelf; ShelfBook, ShelfVisits), in whichever village it stands: when the first thing hangs there, whom of home it sends for a thing and where to (Helps: the crew's first thing hung for them; Saves: two or three out of the storm's wreck, laid where home keeps them; HangsAgain: those hung on the wall of the new home, or what one of home who went along with the crew brought back, by nobody else), which thing each one who stands there takes into the hand and how it goes back, a little otherwise (Step), and what is asked, told wrong and wondered at of it (Asks, Wrong, Lacks). It is given what lies on the wall and near it, and answers with what is to be done to the things (Deed); it draws and moves nothing itself.
public sealed class ShelfRules
{
    public const float LeavesIn = 7f, FindsWithin = 45f, CrewWithin = 60f, StandsFrom = 6.5f, StandsTo = 18f, HangsBefore = 0.4f, WonderHour = 7f, NextAfter = 24f, SavesFrom = 7.2f, SavesTo = 16.8f, WreckWithin = 6f, TakenWithin = 1.5f;
    public const int WondersEvery = 3, SavesLeast = 2, SavesMost = 3;
    const int Salt = 6031;

    public struct Thing
    {
        public int id;
        public LooseKind kind;
        public ShelfRest rest;
        public TakenUpAt from;
    }

    public readonly struct Deed
    {
        public readonly int id, slot;
        public readonly Vector3 at;
        public readonly Quaternion turn;

        public Deed(int id, int slot, Vector3 at, Quaternion turn) => (this.id, this.slot, this.at, this.turn) = (id, slot, at, turn);
    }

    public ShelfBook book = new();
    readonly HashSet<(int who, float from)> had = new();
    readonly List<Deed> deeds = new();

    public void Of(IReadOnlyList<Thing> there)
    {
        book.rows.Clear();
        foreach (var t in there) book.rows.Add(new ShelfRow { thing = t.id, kind = t.kind, from = t.from });
    }

    public IReadOnlyList<Deed> Step(LiveVillage alive, ShelfAtHome.Place? wall, double world, float t, IReadOnlyList<Thing> there, System.Func<int, Thing?> lying)
    {
        deeds.Clear();
        Of(there);
        GoesBack(world);
        foreach (var o in there)
            if (book.HeldOf(o.id) == null)
            {
                book.Begins(alive.day, t);
                break;
            }
        foreach (var errand in book.errands)
            if (errand.day == alive.day) Picks(alive, wall, errand, world, t, there, lying);
        if (wall is { } at && there.Count > 0) Handled(alive, at, world, t, there);
        return deeds;
    }

    void GoesBack(double world)
    {
        for (int k = book.held.Count - 1; k >= 0; k--)
        {
            var h = book.held[k];
            if (world >= h.to - ShelfReach.Takes && !h.back)
            {
                h.back = true;
                book.held[k] = h;
                deeds.Add(new Deed(h.thing, WallRests.Slot, h.goesAt, h.goesTurn));
            }
            if (world >= h.to) book.held.RemoveAt(k);
        }
    }

    void Handled(LiveVillage alive, ShelfAtHome.Place wall, double world, float t, IReadOnlyList<Thing> there)
    {
        foreach (var p in alive.life.people)
        {
            if (PassengersKept.Now.Elsewhere(alive, p.index) || p.StayAt(t) is not { } s || !ShelfVisits.Is(s, ShelfVisits.InHand) || s.to - t < ShelfReach.Takes * 4f || t - s.from > ShelfReach.Takes || !had.Add((alive.day * 64 + p.index, s.from))) continue;
            bool child = HomeCast.All[p.index].mother >= 0;
            if (Picked(alive, wall, p.index, s, there, child) is not { } thing) continue;
            var others = new List<ShelfRest>();
            foreach (var o in there)
                if (o.id != thing.id) others.Add(o.rest);
            float U(int k) => Seeded.Unit(alive.life.seed, (int)(world * 4.0) & 0xFFFFFF, p.index, Salt + k);
            var back = WallRests.PutBack(thing.rest, others, U(0), U(1));
            book.held.Add(new ShelfHeld
            {
                thing = thing.id, who = p.index, from = world, to = world + (s.to - t), worn = child, at = wall.World(thing.rest.at), turn = wall.Turn * thing.rest.turn, goesAt = wall.World(back.at), goesTurn = wall.Turn * back.turn,
            });
        }
    }

    static bool Handy(LooseKind kind) => WallRests.WayOf(kind) is ShelfWay.Lies or ShelfWay.Stands or ShelfWay.Hangs;

    Thing? Picked(LiveVillage alive, ShelfAtHome.Place wall, int who, LiveStay s, IReadOnlyList<Thing> there, bool child)
    {
        Thing? best = null;
        float least = float.MaxValue, x = wall.Own(s.post.at).x;
        foreach (var t in there)
        {
            if (child != (t.kind == LooseKind.Hat) || !Handy(t.kind) || book.HeldOf(t.id) != null) continue;
            float off = Mathf.Abs(t.rest.at.x - x), far = off + (t.from.Known ? 0f : 0.3f) + 0.3f * Seeded.Unit(alive.life.seed, alive.day * 64 + who, t.id, Salt + 5);
            if (far < least && off < 0.75f) (best, least) = (t, far);
        }
        return best;
    }

    void Picks(LiveVillage alive, ShelfAtHome.Place? wall, ShelfErrand errand, double world, float t, IReadOnlyList<Thing> there, System.Func<int, Thing?> lying)
    {
        var one = alive.life.people[errand.who];
        if (one.StayAt(t) is not { } s || !ShelfVisits.Is(s, ShelfVisits.Picks + " " + errand.thing) || t - s.from > ShelfReach.Takes || !had.Add((alive.day * 64 + errand.who, s.from))) return;
        var last = one.stays.Find(o => o.from > t && (ShelfVisits.Is(o, ShelfVisits.Hangs) || ShelfVisits.Is(o, ShelfVisits.Puts)));
        if (PassengersKept.Now.Elsewhere(alive, errand.who) || last == null || lying(errand.thing) is not { } thing || (new Vector2(thing.rest.at.x, thing.rest.at.z) - errand.lies).magnitude > TakenWithin || errand.job == ShelfJob.HangsTheFirst && book.Any)
        {
            if (errand.job == ShelfJob.HangsTheFirst) book.helped = false;
            return;
        }
        var (goesAt, goesTurn, slot) = (errand.goesAt, errand.goesTurn, WallRests.Saved);
        if (errand.job != ShelfJob.SavesIt)
        {
            if (wall is not { } at || Hung(thing.kind, at.Own(errand.goesAt), there) is not { } rest) return;
            (goesAt, goesTurn, slot) = (at.World(rest.at), at.Turn * rest.turn, WallRests.Slot);
        }
        var held = new ShelfHeld { back = true, thing = errand.thing, who = errand.who, from = world, to = world + (last.to - HangsBefore - t), at = thing.rest.at, turn = thing.rest.turn, goesAt = goesAt, goesTurn = goesTurn };
        book.held.Add(held);
        if (errand.job == ShelfJob.SavesIt) book.brought++;
        deeds.Add(new Deed(errand.thing, slot, goesAt, goesTurn));
    }

    static ShelfRest? Hung(LooseKind kind, Vector3 on, IReadOnlyList<Thing> there)
    {
        var others = new List<ShelfRest>();
        foreach (var o in there) others.Add(o.rest);
        var eye = new Vector3(on.x, 1.6f, 1.6f);
        return WallRests.Goes(kind, eye, (new Vector3(on.x, Mathf.Min(on.y, WallRests.PegsUp), WallRests.Deep * 0.5f) - eye).normalized, 163f, 3f, others);
    }

    public static ShelfRest? First(LooseKind kind) => Hung(kind, new Vector3(0.05f, 1.02f, 0f), System.Array.Empty<Thing>());

    bool Waits(LiveVillage alive, float t)
    {
        foreach (var e in book.errands)
            if (e.day == alive.day && t < e.leaves + NextAfter) return true;
        return false;
    }

    bool Sends(LiveVillage alive, float t, Thing thing, ShelfJob job, Vector2 to, Vector3 goesAt, Quaternion goesTurn, bool nethFirst, int only = -1)
    {
        var lies = new Vector2(thing.rest.at.x, thing.rest.at.z);
        int who = -1;
        float least = float.MaxValue;
        foreach (var p in alive.life.people)
        {
            if (only >= 0 && p.index != only || PassengersKept.Now.Elsewhere(alive, p.index) || !ShelfVisits.MayGo(p, t + LeavesIn) || book.errands.Exists(e => e.day == alive.day && e.who == p.index)) continue;
            float far = nethFirst && p.index == HomeCast.Neth ? -1f : (HomeVillageAlive.Foot(p.StayAt(t + LeavesIn).post) - lies).magnitude;
            if (far < least) (who, least) = (p.index, far);
        }
        if (who < 0) return false;
        book.errands.RemoveAll(e => e.day != alive.day);
        book.errands.Add(new ShelfErrand { thing = thing.id, who = who, day = alive.day, job = job, leaves = t + LeavesIn, lies = lies, to = to, goesAt = goesAt, goesTurn = goesTurn });
        return true;
    }

    static Vector2 Under(ShelfAtHome.Place wall, ShelfRest rest) => wall.Flat(Mathf.Clamp(rest.at.x, -1.35f, 1.35f), ShelfAtHome.CloseTo);

    public bool Helps(LiveVillage alive, ShelfAtHome.Place wall, float t, IReadOnlyList<Thing> near, IReadOnlyList<Vector2> crew)
    {
        float hour = alive.HourAt(t);
        if (book.helped || book.Any || Waits(alive, t) || hour < StandsFrom || hour > StandsTo || alive.WetAt(hour)) return false;
        var foot = new Vector2(wall.foot.x, wall.foot.z);
        foreach (var thing in near)
        {
            var lies = new Vector2(thing.rest.at.x, thing.rest.at.z);
            if (!thing.from.Known || thing.from.land == TakenUpAt.Home || !Handy(thing.kind) || (lies - foot).magnitude > FindsWithin || !Near(crew, lies) || First(thing.kind) is not { } rest) continue;
            if (!Sends(alive, t, thing, ShelfJob.HangsTheFirst, Under(wall, rest), wall.World(rest.at), wall.Turn * rest.turn, true)) return false;
            book.helped = true;
            return true;
        }
        return false;
    }

    public static int SavesOf(int seed) => Seeded.Unit(seed, Salt + 11) < 0.5f ? SavesLeast : SavesMost;

    public bool Saves(LiveVillage alive, float t, IReadOnlyList<Thing> lies, IReadOnlyList<Thing> saved, IReadOnlyList<(Vector3 at, Quaternion turn)> spots, Vector2 wreck)
    {
        float hour = alive.HourAt(t);
        if (hour < SavesFrom || hour > SavesTo || Waits(alive, t) || alive.WetAt(hour)) return false;
        int free = book.brought + book.errands.FindAll(e => e.day == alive.day && e.job == ShelfJob.SavesIt && book.HeldOf(e.thing) == null && !Has(saved, e.thing) && t < e.leaves + 240f).Count;
        if (free >= Mathf.Min(SavesOf(alive.life.seed), spots.Count)) return false;
        Thing? best = null;
        float least = WreckWithin;
        foreach (var thing in lies)
        {
            float far = (new Vector2(thing.rest.at.x, thing.rest.at.z) - wreck).magnitude + (thing.from.Known ? 0f : 0.7f);
            if (thing.kind == LooseKind.Hat || !Handy(thing.kind) || far >= least || book.errands.Exists(e => e.thing == thing.id && e.day == alive.day)) continue;
            (best, least) = (thing, far);
        }
        if (best is not { } take) return false;
        var (at, turn) = KeptBy(spots[free], take.kind);
        return Sends(alive, t, take, ShelfJob.SavesIt, new Vector2(at.x, at.z), at, turn, false);
    }

    public static List<Thing> Left(List<Thing> lies, Vector2 wreck, int many)
    {
        float Far(Thing t) => (new Vector2(t.rest.at.x, t.rest.at.z) - wreck).magnitude + (t.from.Known ? 0f : 0.7f);
        var near = lies.FindAll(t => t.kind != LooseKind.Hat && Handy(t.kind) && Far(t) < WreckWithin);
        near.Sort((a, b) => Far(a) != Far(b) ? Far(a).CompareTo(Far(b)) : a.id.CompareTo(b.id));
        return near.GetRange(0, Mathf.Min(near.Count, Mathf.Max(0, many)));
    }

    public static (Vector3 at, Quaternion turn) KeptBy((Vector3 at, Quaternion turn) spot, LooseKind kind) => (spot.at + Vector3.up * (WallRests.SizeOf(kind).y * 0.5f), spot.turn);

    static bool Has(IReadOnlyList<Thing> all, int id)
    {
        foreach (var t in all)
            if (t.id == id) return true;
        return false;
    }

    public bool HangsAgain(LiveVillage alive, ShelfAtHome.Place wall, float t, IReadOnlyList<Thing> saved, IReadOnlyList<Thing> there, System.Func<int, int> whose = null)
    {
        float hour = alive.HourAt(t);
        if (!book.Any || hour < StandsFrom || hour > StandsTo || Waits(alive, t)) return false;
        foreach (var thing in saved)
        {
            if (book.HeldOf(thing.id) != null || book.errands.Exists(e => e.thing == thing.id && e.day == alive.day) || AgainAt(alive.life.seed, thing, there) is not { } rest) continue;
            if (Sends(alive, t, thing, ShelfJob.HangsItAgain, Under(wall, rest), wall.World(rest.at), wall.Turn * rest.turn, false, whose?.Invoke(thing.id) ?? -1)) return true;
        }
        return false;
    }

    public static ShelfRest? AgainAt(int seed, Thing thing, IReadOnlyList<Thing> there) => Hung(thing.kind, new Vector3(Mathf.Lerp(-1.2f, 1.2f, Seeded.Unit(seed, thing.id, Salt + 13)), Seeded.Unit(seed, thing.id, Salt + 15) < 0.5f ? 1f : 1.38f, 0f), there);

    static bool Near(IReadOnlyList<Vector2> crew, Vector2 to)
    {
        foreach (var c in crew)
            if ((c - to).magnitude < CrewWithin) return true;
        return false;
    }

    static bool Worth(ShelfRow r) => r.from.Known && r.from.land != TakenUpAt.Home && r.from.who != TakenUpAt.OneOfHome;

    public int Asks(int day)
    {
        if (book.askedDay >= day) return 0;
        int next = 0, any = 0;
        foreach (var r in book.rows)
        {
            if (!Worth(r)) continue;
            if (r.from.number > book.asked && (next == 0 || r.from.number < next)) next = r.from.number;
            if (r.from.number != book.asked && (any == 0 || Seeded.Unit(day, r.from.number, Salt + 7) < Seeded.Unit(day, any, Salt + 7))) any = r.from.number;
        }
        return next != 0 ? next : any;
    }

    public void Asked(int number, int who, int day) => (book.asked, book.askedBy, book.askedDay) = (number, who, day);

    public (int number, int who) Wrong(int day) => book.askedDay >= 0 && book.askedDay < day && book.toldWrongDay < book.askedDay && book.Of(book.asked) != null ? (book.asked, book.askedBy) : (0, -1);

    public void ToldWrong(int day) => book.toldWrongDay = day;

    public int Lacks(int day, float hour)
    {
        if (book.rows.Count == 0 || hour < WonderHour || day <= book.sinceDay || book.wonderedDay >= 0 && day < book.wonderedDay + WondersEvery) return -1;
        var may = new List<int>();
        for (int k = 0; k < ShelfWords.Kinds; k++)
            if (!book.rows.Exists(r => ShelfWords.KindOf(r) == k)) may.Add(k);
        return may.Count == 0 ? -1 : may[(int)(Seeded.Unit(day, Salt + 9) * may.Count * 0.999f)];
    }

    public void Wondered(int day) => book.wonderedDay = day;
}
