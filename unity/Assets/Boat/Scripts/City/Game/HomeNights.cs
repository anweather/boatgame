using System.Collections.Generic;
using UnityEngine;

// The home village after dark: whoever does not stay up (HomeEvenings) goes in through their own door, round the hearth to the mat that is theirs (Beds: a couple shares one, two children share one, the old have their own) and lies there until they get up and come out by the same way. One mat of the walk-in hut is always left for the crew, so the growers' girl sleeps at the weaver's beside the lore keeper. on a cool or wet night under a blanket (Cool); Lay the nights after it, in what the day leaves empty at its two ends; who has no mat lies on the sail house's floor; where the great storm has taken a house's roof nobody lies in it.
public static class HomeNights
{
    public const float Shares = 0.23f, MatThick = 0.05f, HalfDoor = 0.4f, PastTheDeck = 0.4f, PastTheSteps = 0.5f, StepDown = 0.9f, PathStep = 0.25f, PastTheWall = 0.45f, RoundAbout = 14f, IntoTheWall = -0.1f, InTheDoorway = 0.75f;
    public const int UnderTheSailsHut = -1;
    public const float Cell = 0.15f, HearthRound = 0.55f, BodyRound = 0.3f, OffTheWall = 0.25f, OverABody = 30f, BodyUp = 0.75f, BodyDown = 0.85f;
    public const int Salt = Nights.Salt;

    public static bool Wet(DaySky sky)
    {
        for (int h = (int)HomeEvenings.LateFrom; sky != null && h < 24; h++)
            if (sky.signs[h] is TalkSign.Rain or TalkSign.Storm) return true;
        return false;
    }

    public static bool Cool(HomeVillagePlan plan, int day, DaySky sky) => Wet(sky) || Nights.Cool(plan.site.seed, day);

    public static IReadOnlyList<Vector2> Outside(HomeVillagePlan plan, TownRoutes routes, Vector2 from, Vector2 to)
    {
        if ((to - from).magnitude < 1.5f) return new[] { from, to };
        var there = routes.Walk(from, to, true);
        if (HomeGuests.WayIsClear(plan, there)) return there;
        var back = routes.Walk(from, to, false);
        if (HomeGuests.WayIsClear(plan, back)) return back;
        var along = HomeVillageWalks.Line(plan, from, to);
        if (HomeGuests.WayIsClear(plan, along)) return along;
        var round = Round(plan, there);
        return StaysOut(plan, round) ? round : FoundRound(plan, from, to) ?? round;
    }

    static bool StaysOut(HomeVillagePlan plan, IReadOnlyList<Vector2> way)
    {
        for (int i = 1; i < way.Count; i++)
            for (int k = 0; k <= 3; k++)
                if (Vector2.Lerp(way[i - 1], way[i], k / 3f) is var p && plan.huts.Exists(h => h.form != HomeForm.Shed && h.Outside(p) < IntoTheWall && HomeWay.Segment(p, h.at, h.DoorOut) > InTheDoorway)) return false;
        return true;
    }

    static Vector2 FootOf(HomeVillagePlan plan, Vector2 door)
    {
        var h = plan.huts.Find(o => o.form != HomeForm.Shed && (o.Door - door).magnitude < 0.1f);
        return h == null ? door : h.raise == HomeRaise.Stilts ? h.stepFoot + h.Front * PastTheSteps : door + h.Front * StepDown;
    }

    static List<Vector2> FoundRound(HomeVillagePlan plan, Vector2 from, Vector2 to)
    {
        var room = Vector2.one * RoundAbout;
        var ground = new YardGround(Vector2.Min(from, to) - room, Vector2.Max(from, to) + room, p => HomeVillageAlive.Ground(plan, p), p => plan.Ground(p) < HomeVillage.DryFoot * 0.5f || plan.huts.Exists(h => h.form != HomeForm.Shed && h.Outside(p) < PastTheWall - 0.1f));
        return ground.Way(FootOf(plan, from), FootOf(plan, to));
    }

    static List<Vector2> Round(HomeVillagePlan plan, IReadOnlyList<Vector2> way)
    {
        var line = new List<Vector2> { way[0] };
        for (int i = 1; i < way.Count; i++)
        {
            int parts = Mathf.CeilToInt((way[i] - way[i - 1]).magnitude / PathStep);
            for (int k = 1; k <= parts; k++)
            {
                line.Add(OffTheHuts(plan, Vector2.Lerp(way[i - 1], way[i], k / (float)parts)));
            }
        }
        return line;
    }

    static Vector2 OffTheHuts(HomeVillagePlan plan, Vector2 p)
    {
        foreach (var h in plan.huts)
        {
            float round = (h.Round ? h.Radius : new Vector2(h.wide, h.deep).magnitude * 0.5f) + PastTheWall;
            if (h.form != HomeForm.Shed && h.Outside(p) < PastTheWall) p = h.at + (p - h.at).normalized * round;
        }
        return p;
    }

    public static List<HomeBed> Beds(HomeVillagePlan plan)
    {
        var all = new List<HomeBed>();
        var own = new Dictionary<int, List<int>>();
        for (int who = 0; who < HomeCast.Count; who++) Of(own, SleepsAt(who)).Add(who);
        foreach (var h in plan.huts)
        {
            if (!own.TryGetValue(h.index, out var people)) continue;
            var mats = plan.Beds(h.index);
            foreach (var two in Together(h.index, people)) Settle(plan, h.index, two, mats, all);
        }
        return all;
    }

    public static void Lay(HomeVillagePlan plan, int hut, IEnumerable<List<int>> groups, List<HomeBed> into)
    {
        var mats = plan.Beds(hut);
        foreach (var group in groups)
        {
            if (mats.Count == 0) return;
            OnOne(plan, hut, group, mats[0], into);
            mats.RemoveAt(0);
        }
    }

    static void Settle(HomeVillagePlan plan, int hut, List<int> two, List<(Vector2 at, float y, float facing)> mats, List<HomeBed> all)
    {
        if (mats.Count == 0)
        {
            foreach (int who in two) all.Add(UnderTheSails(plan, who, all.FindAll(b => b.hut < 0).Count));
            return;
        }
        OnOne(plan, hut, two, mats[0], all);
        mats.RemoveAt(0);
    }

    static void OnOne(HomeVillagePlan plan, int hut, List<int> two, (Vector2 at, float y, float facing) mat, List<HomeBed> all)
    {
        var way = HomeVillageSite.Compass(mat.facing);
        var across = new Vector2(way.y, -way.x);
        for (int k = 0; k < two.Count; k++)
        {
            var p = mat.at + across * (two.Count < 2 ? 0f : k == 0 ? Shares : -Shares);
            all.Add(new HomeBed { who = two[k], hut = hut, at = new Vector3(p.x, mat.y + MatThick, p.y), heading = way, side = two.Count < 2 ? Seeded.Unit(plan.site.seed, two[k], 3, Salt) < 0.5f : k == 1 });
        }
    }

    static HomeBed UnderTheSails(HomeVillagePlan plan, int who, int n)
    {
        var loom = plan.site.Local(plan.Piece(HomePieceKind.Loom).at);
        var at = plan.site.At(loom.x + (n % 2 == 0 ? 2.6f : -2.6f), loom.y + 1.5f - 0.75f * (n / 2));
        return new HomeBed { who = who, hut = UnderTheSailsHut, at = new Vector3(at.x, plan.Ground(at) + HomePosts.SailFloor, at.y), heading = HomeVillageSite.Compass(plan.site.Facing + (n % 2 == 0 ? -90f : 90f)), side = true };
    }

    static List<int> Of(Dictionary<int, List<int>> own, int hut) => own.TryGetValue(hut, out var l) ? l : own[hut] = new List<int>();

    public static int SleepsAt(int who) => who == HomeCast.Pogok ? HomeVillageData.Weaver : HomeCast.All[who].hut;

    static bool Child(int who) => HomeCast.All[who].mother >= 0;

    static List<List<int>> Together(int hut, List<int> people)
    {
        var all = new List<List<int>>();
        var parents = people.FindAll(p => HomeCast.All.Length > p && System.Array.Exists(HomeCast.All, h => h.mother == p || h.father == p));
        if (hut == HomeVillageData.FisherPair) parents = new List<int>(people);
        var children = people.FindAll(Child);
        var alone = people.FindAll(p => !parents.Contains(p) && !Child(p));
        if (parents.Count > 0) all.Add(parents);
        foreach (int p in alone) all.Add(new List<int> { p });
        if (alone.Count > 0 && children.Count == 1) all[^1].Add(children[0]);
        else
            for (int k = 0; k < children.Count; k += 2) all.Add(children.GetRange(k, Mathf.Min(2, children.Count - k)));
        return all;
    }

    public static void Lay(HomeVillageAlive alive, System.Func<int, bool> roofed = null)
    {
        var plan = alive.plan;
        var beds = Beds(plan);
        var ways = new Dictionary<int, HomeIndoors>();
        IReadOnlyList<Vector3> OnTheGround(Vector2 a, Vector2 b) => HomeVillageAlive.Laid(plan, Outside(plan, alive.crowd.folk.routes, a, b)).path;
        foreach (var bed in beds)
        {
            bool housed = bed.hut >= 0;
            if (roofed != null && (!housed || !roofed(bed.hut))) continue;
            HomeIndoors in_ = null;
            if (housed && !ways.TryGetValue(bed.hut, out in_)) ways[bed.hut] = in_ = new HomeIndoors(plan, plan.huts[bed.hut], beds.FindAll(b => b.hut == bed.hut), p => HomeVillageAlive.Ground(plan, p));
            bed.toTheDoor = housed ? in_.ToTheDoor(bed) : new List<Vector3> { bed.at };
            var one = alive.life.people[bed.who];
            var stays = Nights.With(one.stays, bed, Cool(plan, alive.day - 1, null), Cool(plan, alive.day, alive.sky), OnTheGround, alive.secondsAnHour);
            one.stays.Clear();
            one.stays.AddRange(stays);
        }
        alive.life.Again();
    }
}
