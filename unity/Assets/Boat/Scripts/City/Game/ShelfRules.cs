using System.Collections.Generic;
using UnityEngine;

// What the machine that keeps the world decides about the crew's wall (-our-shelf; ShelfBook, ShelfVisits): when the first thing hangs there, whom of home it sends to hang the crew's first thing for them (Helps), which thing somebody who stands there takes into the hand and how it goes back, a little otherwise (Step), and what is asked, told wrong and wondered at of it (Asks, Wrong, Lacks). It is given what lies on the wall and near it, and answers with what is to be done to the things (Deed); it draws and moves nothing itself.
public sealed class ShelfRules
{
    public const float LeavesIn = 7f, FindsWithin = 45f, CrewWithin = 60f, StandsFrom = 6.5f, StandsTo = 18f, HangsBefore = 0.7f, WonderHour = 7f;
    public const int WondersEvery = 3;
    const int Salt = 6031;

    public struct Thing
    {
        public int id;
        public LooseKind kind;
        public ShelfRest rest;
        public ShelfFrom from;
    }

    public readonly struct Deed
    {
        public readonly int id;
        public readonly ShelfRest rest;

        public Deed(int id, ShelfRest rest) => (this.id, this.rest) = (id, rest);
    }

    public ShelfBook book = new();
    readonly HashSet<(int who, float from)> had = new();
    readonly List<Deed> deeds = new();

    public void Of(IReadOnlyList<Thing> there)
    {
        book.rows.Clear();
        foreach (var t in there) book.rows.Add(new ShelfRow { thing = t.id, kind = t.kind, from = t.from });
    }

    public IReadOnlyList<Deed> Step(HomeVillageAlive alive, double world, float t, IReadOnlyList<Thing> there, System.Func<int, Thing?> lying)
    {
        deeds.Clear();
        Of(there);
        if (there.Count > 0 && !book.held.At(world) && book.held.thing == 0) book.Begins(alive.day, t);
        GoesBack(alive, world, there);
        if (book.held.thing != 0) return deeds;
        if (book.errand.Any && book.errand.day == alive.day) HangsUp(alive, world, t, there, lying);
        else if (there.Count > 0) Handled(alive, world, t, there);
        return deeds;
    }

    void GoesBack(HomeVillageAlive alive, double world, IReadOnlyList<Thing> there)
    {
        var held = book.held;
        if (held.thing == 0 || held.At(world) && Find(there, held.thing) != null) return;
        book.held = default;
        if (Find(there, held.thing) is not { } thing || world < held.to || book.errand.thing == held.thing && !book.Any) return;
        var others = new List<ShelfRest>();
        foreach (var o in there)
            if (o.id != held.thing) others.Add(o.rest);
        float U(int k) => Seeded.Unit(alive.plan.site.seed, (int)(held.from * 4.0) & 0xFFFFFF, held.who, Salt + k);
        deeds.Add(new Deed(held.thing, ShelfWall.PutBack(thing.rest, others, U(0), U(1))));
    }

    static Thing? Find(IReadOnlyList<Thing> there, int id)
    {
        foreach (var t in there)
            if (t.id == id) return t;
        return null;
    }

    void Handled(HomeVillageAlive alive, double world, float t, IReadOnlyList<Thing> there)
    {
        foreach (var p in alive.life.people)
        {
            if (p.StayAt(t) is not { } s || !ShelfVisits.Is(s, ShelfVisits.InHand) || s.to - t < 3f || !had.Add((alive.day * 64 + p.index, s.from))) continue;
            bool child = HomeCast.All[p.index].mother >= 0;
            if (Picked(alive, p.index, s, there, child) is not { } id) continue;
            book.held = new ShelfHeld { thing = id, who = p.index, from = world, to = world + (s.to - t), worn = child };
            return;
        }
    }

    static bool Handy(LooseKind kind) => ShelfWall.WayOf(kind) is ShelfWay.Lies or ShelfWay.Stands or ShelfWay.Hangs;

    int? Picked(HomeVillageAlive alive, int who, LiveStay s, IReadOnlyList<Thing> there, bool child)
    {
        int best = -1;
        float least = float.MaxValue;
        float x = alive.wallAt is { } at ? at.Own(s.post.at).x : 0f;
        foreach (var t in there)
        {
            if (child != (t.kind == LooseKind.Hat) || !Handy(t.kind)) continue;
            float far = Mathf.Abs(t.rest.at.x - x) + (t.from.Known ? 0f : 1.2f) + 0.9f * Seeded.Unit(alive.plan.site.seed, alive.day * 64 + who, t.id, Salt + 5);
            if (far < least && (child || Mathf.Abs(t.rest.at.x - x) < 1.6f)) (best, least) = (t.id, far);
        }
        return best < 0 ? null : best;
    }

    void HangsUp(HomeVillageAlive alive, double world, float t, IReadOnlyList<Thing> there, System.Func<int, Thing?> lying)
    {
        var errand = book.errand;
        var one = alive.life.people[errand.who];
        if (book.Any || one.StayAt(t) is not { } s || !ShelfVisits.Is(s, ShelfVisits.Picks) || t < s.from + ShelfVisits.PickFor * 0.5f || !had.Add((alive.day * 64 + errand.who, s.from))) return;
        var hangs = one.stays.Find(o => o.from > t && ShelfVisits.Is(o, ShelfVisits.Hangs));
        if (hangs == null || lying(errand.thing) is not { } thing || (new Vector2(thing.rest.at.x, thing.rest.at.z) - errand.lies).magnitude > 1.5f)
        {
            book.helped = false;
            return;
        }
        if (First(thing.kind) is not { } rest) return;
        book.held = new ShelfHeld { thing = errand.thing, who = errand.who, from = world, to = world + (hangs.to - HangsBefore - t) };
        deeds.Add(new Deed(errand.thing, rest));
    }

    public static ShelfRest? First(LooseKind kind) => ShelfWall.Goes(kind, new Vector3(0.05f, 1.6f, 1.6f), new Vector3(0f, -0.35f, -1f).normalized, 163f, 3f, System.Array.Empty<ShelfRest>());

    public bool Helps(HomeVillageAlive alive, float t, IReadOnlyList<Thing> near, IReadOnlyList<Vector2> crew)
    {
        float hour = alive.HourAt(t);
        if (book.helped || book.Any || alive.wallAt is not { } wall || book.errand.Any && book.errand.day == alive.day || hour < StandsFrom || hour > StandsTo || alive.WetAt(hour)) return false;
        var foot = new Vector2(wall.foot.x, wall.foot.z);
        foreach (var thing in near)
        {
            var lies = new Vector2(thing.rest.at.x, thing.rest.at.z);
            if (!thing.from.Known || thing.from.land == ShelfFrom.Home || !Handy(thing.kind) || (lies - foot).magnitude > FindsWithin || !Near(crew, lies) || First(thing.kind) == null) continue;
            if (WhoGoes(alive, t + LeavesIn, lies) is not (>= 0 and var who)) return false;
            book.errand = new ShelfErrand { thing = thing.id, who = who, day = alive.day, leaves = t + LeavesIn, lies = lies };
            book.helped = true;
            return true;
        }
        return false;
    }

    static bool Near(IReadOnlyList<Vector2> crew, Vector2 to)
    {
        foreach (var c in crew)
            if ((c - to).magnitude < CrewWithin) return true;
        return false;
    }

    static int WhoGoes(HomeVillageAlive alive, float t, Vector2 to)
    {
        if (ShelfVisits.MayGo(alive.life.people[HomeCast.Neth], t)) return HomeCast.Neth;
        int best = -1;
        float least = float.MaxValue;
        foreach (var p in alive.life.people)
            if (ShelfVisits.MayGo(p, t) && (HomeVillageAlive.Foot(p.StayAt(t).post) - to).magnitude is var far && far < least) (best, least) = (p.index, far);
        return best;
    }

    static bool Worth(ShelfRow r) => r.from.Known && r.from.land != ShelfFrom.Home;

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
