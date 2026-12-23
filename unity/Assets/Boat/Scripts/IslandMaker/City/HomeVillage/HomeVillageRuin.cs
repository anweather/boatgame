using System;
using System.Collections.Generic;
using UnityEngine;

// What the ruining storm leaves of the starting village (S06, D8), worked out from the village's own plan and never a roll: each building whole, torn (its thatch gone), bare (its frame standing) or down, by the wind's load on it (how much land the wind has crossed, what stands upwind of it: the hill, the other homes; how high it stands) against its make (reed or woven, on a footing, a platform or stilts, its age), and by the sea's reach over its ground; the dock's deck, the canoes, the racks and the nets strewn along the strand; the palms about the village down. It takes them in two halves (#1648, StormShape): the first wind off the sea, and after the still eye the wind back from the land, which throws down what the first left racked and finds what it left torn or tired; first is each building as the eye shows it, left as the morning does. And where its people are: each leaves home before it, sits the first wind out in the lee of the hill, crosses the ridge in the eye to the lee of the second where the hollow would not hide them from it, and comes down after to the beach; but one, old, is late, in a home that loses its thatch in the first half, so far from the lee that the eye is just too short at their own pace and just long enough with help. Times are seconds from the moment its wall strikes. Text says it in a line; the same plan and storm leave the same village.
public enum HomeLeft
{
    Whole,
    Torn,
    Bare,
    Down,
}

public sealed class HomeRuined
{
    public HomeHut hut;
    public HomeLeft first, left;
    public float felt, load, stands, wet, goesAt, feltBack, strainBack, worseAt = float.PositiveInfinity;
    public bool racked;

    public float Strain => load / stands;

    public bool Roofed => left == HomeLeft.Whole;

    public HomeLeft At(float since) => since >= worseAt ? left : since >= goesAt ? first : HomeLeft.Whole;
}

public sealed class HomeStrewn
{
    public string name;
    public Vector2 from, at;
    public float lng, wide, turn, goesAt;
    public bool board;
}

public struct HomePalmDown
{
    public Vector2 foot;
    public float height, turn, goesAt;
    public bool second;
}

public enum HomeAge
{
    Grown,
    Old,
    Child,
}

public struct HomeLeg
{
    public float from, to;
    public Vector2[] way;

    public readonly float Length => HomeVillageRuin.Length(way);
}

public sealed class HomeSheltered
{
    public int hut;
    public HomeAge age;
    public bool late;
    public Vector2 door, refuge, across, beach;
    public Vector2[] up;
    public float leaves, arrives, comesDown, back;
    public readonly List<HomeLeg> legs = new();

    public bool Indoors(float since) => since < leaves;

    public Vector2 At(float since) => On(legs, door, since);

    public static Vector2 On(List<HomeLeg> legs, Vector2 door, float since)
    {
        for (int k = legs.Count - 1; k >= 0; k--)
            if (since >= legs[k].from) return HomeVillageRuin.Along(legs[k].way, (since - legs[k].from) / Mathf.Max(0.01f, legs[k].to - legs[k].from));
        return door;
    }
}

public sealed class HomeLate
{
    public HomeSheltered who;
    public HomeRuined home;
    public Vector2[] run, back;
    public float eyeFrom, eyeTo, pace, getsOut;
    public readonly List<HomeLeg> fetched = new();

    public float AtTheDoor => eyeFrom + HomeVillageRuin.Length(run) / HomeVillageRuin.Runs;

    public float Helped => AtTheDoor + getsOut + HomeVillageRuin.Length(back) / (pace * HomeVillageRuin.ArmHelps);

    public float AtTheirOwnPace => AtTheDoor + getsOut + HomeVillageRuin.Length(back) / pace;

    public float Alone => eyeFrom + getsOut + HomeVillageRuin.Length(back) / pace;

    public void Paced()
    {
        float walk = HomeVillageRuin.Length(back), eye = eyeTo - eyeFrom + HomeVillageRuin.TooShort;
        pace = Mathf.Clamp(walk / (eye - HomeVillageRuin.GetsUp), HomeVillageRuin.OldSlowest, HomeVillageRuin.OldQuickest);
        getsOut = Mathf.Max(HomeVillageRuin.GetsUp, eye - walk / pace);
    }

    public bool HoldsToTheEye => Helped + HomeVillageRuin.Spare <= eyeTo && Alone > eyeTo;

    public Vector2 AtFetched(float since) => HomeSheltered.On(fetched, who.door, since);
}

public sealed class HomeRuinStorm
{
    public Vector2 way;
    public float wind = 35f;
    public StormShape shape = StormShape.Default;

    public float Over => shape.Over;
}

public sealed class HomeVillageRuin
{
    public const float SeaReach = 2.2f, SeaRises = 300f, SeaFalls = 600f;
    public const float Roughens = 35f, RoughMost = 0.22f, HomesHide = 0.4f, HomesReach = 8f, HillHides = 0.6f, HillFrom = 0.05f, HillFull = 0.3f, HillLooks = 400f, HigherBlows = 0.012f, StandsHigh = 2.4f, WindMade = 30f, WideMade = 6.2f;
    public const float ReedStands = 0.96f, WovenStands = 0.78f, OpenStands = 0.62f, StiltsStand = 0.92f, PlatformStands = 1.05f, AgeTakes = 0.35f, MendedGives = 0.1f;
    public const float TornFrom = 1f, BareFrom = 1.22f, DownFrom = 1.5f, WetBare = 0.2f, WetDown = 0.9f, WetStrains = 0.25f;
    public const float PalmsWithin = 70f, BoardLong = 1.2f, RefugeFrom = 60f, RefugeTo = 800f, RefugeOverSea = 6f, RefugeSlope = 0.35f, InBefore = 600f, Apart = 1.2f, GrownWalk = 1.2f, SlowWalk = 0.8f, HouseholdsApart = 45f, DownApart = 8f;
    public const float DownAtOnce = 2f, TiredTakes = 0.35f, TornKeeps = 0.45f, BareKeeps = 0.3f, RackedFalls = 0.1f, WearFrom = 0.7f, PalmStands = 0.83f;
    public const float AcrossFrom = 0.6f, AcrossMost = 100f, WaitsInTheEye = 10f, Runs = 5.6f, GetsUp = 20f, Spare = 4f, Creeps = 0.35f, BackHides = 0.5f, BackBorne = 0.68f, BackBorneSitting = 0.85f, CrestGives = 1.6f, CrestMost = 1.6f, WetGrip = 0.4f, SlopeCounts = 0.15f, ArmHelps = 1.5f, TooShort = 12f, OldSlowest = 0.6f, OldQuickest = 1f, NearestLate = 50f;
    public const int Salt = 15260;
    const string First = "v1:";

    public HomeVillagePlan plan;
    public HomeRuinStorm storm;
    public readonly List<HomeRuined> buildings = new();
    public readonly List<HomeStrewn> strewn = new();
    public readonly List<HomePalmDown> palms = new();
    public readonly List<HomeSheltered> people = new();
    public Vector2 refuge;
    public Vector2 across;
    public float refugeLee, acrossLee;
    public HomeLate late;

    public string Text => First + string.Concat(buildings.ConvertAll(b => ((int)b.left).ToString()));

    public int Roofed => buildings.FindAll(b => b.Roofed).Count;

    public static HomeVillageRuin Of(HomeVillagePlan plan, HomeRuinStorm storm, IEnumerable<(Vector2 foot, float height)> standing = null, string text = null, IReadOnlyList<(int hut, HomeAge age)> guests = null)
    {
        var r = new HomeVillageRuin { plan = plan, storm = storm, guests = guests ?? Array.Empty<(int, HomeAge)>() };
        foreach (var h in plan.huts) r.buildings.Add(r.Fared(h));
        r.BlowBack();
        if (text != null && text.StartsWith(First, StringComparison.Ordinal) && text.Length == First.Length + r.buildings.Count)
        {
            for (int k = 0; k < r.buildings.Count; k++) r.buildings[k].left = (HomeLeft)Mathf.Clamp(text[First.Length + k] - '0', 0, (int)HomeLeft.Down);
            r.Settle();
        }
        r.Strew();
        if (standing != null)
            foreach (var p in standing)
                if ((p.foot - plan.site.middle).magnitude < PalmsWithin) r.palms.Add(r.Felled(p.foot, p.height, r.palms.Count));
        r.Shelter();
        return r;
    }

    float Ground(Vector2 p) => plan.Ground(p);

    float U(int i, int k) => Seeded.Unit(plan.site.seed, i, Salt + k);

    public static float SeaAt(float since, float over) => SeaReach * Edge(-SeaRises, over * 0.25f, since) * (1f - Edge(over * 0.8f, over + SeaFalls, since));

    public float SeaAt(float since) => SeaAt(since, storm.Over);

    static float Edge(float a, float b, float x)
    {
        float t = Mathf.Clamp01((x - a) / (b - a));
        return t * t * (3f - 2f * t);
    }

    public static float HillLee(Func<Vector2, float> ground, Vector2 at, float up, Vector2 way)
    {
        float most = 0f;
        for (float d = 4f; d <= HillLooks; d += d < 60f ? 4f : 10f) most = Mathf.Max(most, (ground(at - way * d) - up) / d);
        return Edge(HillFrom, HillFull, most);
    }

    public float FeltShare(HomeHut h) => FeltShare(h, storm.way);

    float Rough(Vector2 at, Vector2 way)
    {
        float land = 0f;
        while (land < 200f && Ground(at - way * land) > 0f) land += 2f;
        return 1f - RoughMost * (1f - Mathf.Exp(-land / Roughens));
    }

    public float FeltShare(HomeHut h, Vector2 way, Func<HomeHut, bool> stands = null)
    {
        float roof = h.floor + h.eaves, rough = Rough(h.at, way), homes = 0f;
        var across = new Vector2(way.y, -way.x);
        foreach (var o in plan.huts)
        {
            if (o == h || stands != null && !stands(o)) continue;
            var off = o.at - h.at;
            float upwind = -Vector2.Dot(off, way), reach = HomesReach * Mathf.Max(1f, Top(o) - o.groundLow);
            if (upwind <= 0f || upwind >= reach) continue;
            float cover = Mathf.Clamp01(1.5f - Mathf.Abs(Vector2.Dot(off, across)) / (0.5f * (Mathf.Max(o.wide, o.deep) + Mathf.Max(h.wide, h.deep))));
            homes = Mathf.Max(homes, HomesHide * cover * (1f - upwind / reach));
        }
        return rough * (1f - homes) * (1f - HillHides * HillLee(Ground, h.at, roof, way)) * (1f + HigherBlows * Mathf.Max(0f, h.groundHigh - SeaReach));
    }

    static float Top(HomeHut h) => h.floor + h.peak;

    public static float Stands(HomeHut h)
    {
        float make = h.walls switch { HomeWalls.Reed => ReedStands, HomeWalls.Woven => WovenStands, _ => OpenStands };
        make *= h.raise switch { HomeRaise.Stilts => StiltsStand, HomeRaise.Platform => PlatformStands, _ => 1f };
        return make * (1f - AgeTakes * h.age) + (h.mended ? MendedGives : 0f);
    }

    public static HomeLeft Leaves(float strain, float wet, bool stilts)
    {
        var left = strain < TornFrom ? HomeLeft.Whole : strain < BareFrom ? HomeLeft.Torn : strain < DownFrom ? HomeLeft.Bare : HomeLeft.Down;
        if (stilts || wet < WetBare) return left;
        return wet >= WetDown ? HomeLeft.Down : left > HomeLeft.Bare ? left : HomeLeft.Bare;
    }

    public HomeRuined Fared(HomeHut h) => Fared(h, FeltShare(h));

    public HomeRuined Fared(HomeHut h, float felt)
    {
        var b = new HomeRuined { hut = h, felt = felt, wet = Mathf.Max(0f, SeaReach - h.groundLow), stands = Stands(h) };
        b.load = Load(h, felt, b.wet);
        b.left = b.first = Leaves(b.Strain, b.wet, h.raise == HomeRaise.Stilts);
        b.racked = b.left == HomeLeft.Down && b.Strain < DownAtOnce && b.wet < WetDown;
        if (b.racked) b.first = HomeLeft.Bare;
        b.goesAt = Goes(b.first, b.Strain, 0f, storm.shape.EyeFrom);
        return b;
    }

    float Load(HomeHut h, float felt, float wet)
    {
        float speed = felt * storm.wind / WindMade, load = speed * speed * Mathf.Pow(Mathf.Max(1f, h.floor + h.eaves - h.groundLow) / StandsHigh, 0.25f) * Mathf.Sqrt(Mathf.Max(h.wide, h.deep) / WideMade);
        return h.raise == HomeRaise.Stilts ? load + WetStrains * wet * speed * speed : load;
    }

    float Goes(HomeLeft left, float strain, float from, float to)
    {
        if (left == HomeLeft.Whole) return float.PositiveInfinity;
        float last = from;
        for (float t = from; t < to; t += 1f)
        {
            float blow = storm.shape.Blow(t);
            if (blow > 0.99f) last = t;
            if (strain * blow * blow * Mathf.Lerp(WearFrom, 1f, (t - from) / (to - from)) >= 1f) return t;
        }
        return last;
    }

    void BlowBack()
    {
        var up = new HashSet<HomeHut>();
        foreach (var b in buildings)
            if (b.first != HomeLeft.Down) up.Add(b.hut);
        foreach (var b in buildings)
        {
            b.feltBack = FeltShare(b.hut, -storm.way, up.Contains);
            float keeps = b.first switch { HomeLeft.Whole => 1f - TiredTakes * Mathf.Clamp01(b.Strain * b.Strain), HomeLeft.Torn => TornKeeps, _ => BareKeeps };
            b.strainBack = Load(b.hut, b.feltBack, 0f) / (b.stands * keeps);
            if (b.first == HomeLeft.Down) continue;
            var then = Leaves(b.strainBack, 0f, false);
            b.left = b.first == HomeLeft.Whole ? then : b.racked && b.strainBack >= RackedFalls || then == HomeLeft.Down ? HomeLeft.Down : then == HomeLeft.Whole ? b.first : (HomeLeft)Mathf.Max((int)b.first, Mathf.Min((int)HomeLeft.Down, (int)b.first + 1));
        }
        Settle();
    }

    void Settle()
    {
        foreach (var b in buildings)
        {
            if (b.left < b.first) b.first = b.left;
            if (b.first == HomeLeft.Whole) b.goesAt = float.PositiveInfinity;
            b.worseAt = b.left == b.first ? float.PositiveInfinity : Goes(b.left, b.racked ? DownAtOnce : b.strainBack, storm.shape.EyeTo, storm.shape.SecondTo);
        }
    }

    bool OnAStandingHome(Vector2 p, float room)
    {
        foreach (var b in buildings)
            if (b.left != HomeLeft.Down && b.hut.Outside(p) < room) return true;
        return false;
    }

    void Strew()
    {
        var site = plan.site;
        int n = Mathf.FloorToInt((site.dockLength + HomeVillageSite.HeadLong) / BoardLong);
        for (int k = 0; k < n; k++)
        {
            float out_ = (k + 0.5f) * BoardLong;
            float wide = out_ > site.dockLength ? HomeVillageSite.HeadHalfWide * 2f : HomeVillageSite.DockWide;
            Cast("a board of the dock", site.dockFrom + site.toSea * out_, wide, BoardLong * 0.4f, true);
        }
        foreach (var s in plan.shore)
        {
            if (s.hut == HomeVillageData.Boatwright && buildings[HomeVillageData.Shed].Roofed) continue;
            Cast(s.name, s.at, s.lng, s.wide, false);
        }
    }

    void Cast(string name, Vector2 from, float lng, float wide, bool board)
    {
        int i = strewn.Count;
        var along = new Vector2(storm.way.y, -storm.way.x);
        float reach = SeaReach * Mathf.Lerp(0.5f, 0.98f, U(i, 1)), side = (U(i, 2) - 0.5f) * (board ? 44f : 18f);
        var at = from;
        for (int tries = 0; tries < 24; tries++)
        {
            at = from + along * side;
            if (Ground(at) < reach)
                for (float t = 0f; t < 120f && Ground(at) < reach; t += 0.25f) at += storm.way * 0.25f;
            else at += storm.way * Mathf.Lerp(1.5f, 5f, U(i, 3));
            if (!OnAStandingHome(at, lng * 0.5f)) break;
            side += side < 0f ? -1.5f : 1.5f;
        }
        float strand = Mathf.Atan2(along.x, along.y) * Mathf.Rad2Deg;
        strewn.Add(new HomeStrewn { name = name, from = from, at = at, lng = lng, wide = wide, board = board, goesAt = Mathf.Lerp(0.3f, 0.9f, U(i, 8)) * storm.shape.EyeFrom, turn = strand + (U(i, 4) - 0.5f) * (board ? 140f : 80f) });
    }

    HomePalmDown Felled(Vector2 foot, float height, int i)
    {
        bool second = Rough(foot, storm.way) * (1f - HillHides * HillLee(Ground, foot, Ground(foot) + StandsHigh, storm.way)) < PalmStands;
        var way = second ? -storm.way : storm.way;
        float turn = Mathf.Atan2(way.x, way.y) * Mathf.Rad2Deg + (U(i, 5) - 0.5f) * 40f;
        for (int k = 0; k < 12; k++)
        {
            float t = turn + (k % 2 == 0 ? 1f : -1f) * ((k + 1) / 2) * 15f;
            bool clear = true;
            for (float d = 1f; d <= height && clear; d += 1f) clear = !OnAStandingHome(foot + HomeVillageSite.Compass(t) * d, 0.3f);
            if (!clear) continue;
            turn = t;
            break;
        }
        var shape = storm.shape;
        int many = second ? shape.pushesAfter : shape.pushes, push = Mathf.Min(many - 1, (int)(U(i, 6) * many));
        float each = (second ? shape.second : shape.height - StormShape.Edge) / (2 * many - 1), latest = second ? shape.SecondTo : shape.EyeFrom - StormShape.Edge;
        float goes = Mathf.Min(latest, shape.PushFrom(second ? shape.pushes + push : push) + StormShape.Edge + U(i, 7) * Mathf.Max(0f, each - StormShape.Edge));
        return new HomePalmDown { foot = foot, height = height, turn = turn, second = second, goesAt = goes };
    }

    IReadOnlyList<(int hut, HomeAge age)> guests;

    void Shelter()
    {
        var spots = Refuge();
        var shape = storm.shape;
        var order = new List<HomeHut>(plan.huts.FindAll(h => h.household.People > 0));
        order.Sort((a, b) => Slow(b) != Slow(a) ? Slow(b).CompareTo(Slow(a)) : a.index.CompareTo(b.index));
        var lates = Lates(order);
        var beyond = Across(spots, lates, out var last);
        var beach = Beach();
        var over = Way(refuge, across);
        bool moves = (across - refuge).sqrMagnitude > 1f;
        for (int k = 0; k < order.Count; k++)
        {
            var h = order[k];
            var up = Way(h.DoorOut, refuge);
            var down = moves ? Way(across, h.DoorOut) : Turned(up);
            float walk = Length(up) / (Slow(h) > 0 ? SlowWalk : GrownWalk), back = Length(down) / (Slow(h) > 0 ? SlowWalk : GrownWalk);
            var staying = new List<HomeAge>();
            foreach (var (hut, age) in guests)
                if (hut == h.index) staying.Add(age);
            for (int n = 0; n < h.household.People + staying.Count; n++)
            {
                int i = people.Count;
                float arrives = -InBefore - (order.Count - 1 - k) * HouseholdsApart, starts = storm.Over + SeaFalls + k * DownApart;
                var p = new HomeSheltered
                {
                    hut = h.index, age = n >= h.household.People ? staying[n - h.household.People] : n < h.household.grown ? HomeAge.Grown : n < h.household.grown + h.household.old ? HomeAge.Old : HomeAge.Child,
                    door = h.DoorOut, refuge = spots[i], across = beyond[i], beach = beach[i], up = Ends(up, h.DoorOut, spots[i]), arrives = arrives, leaves = arrives - walk, comesDown = starts, back = starts + back / 0.9f,
                };
                people.Add(p);
                p.late = last.home != null && late == null && h == last.home.hut && n < h.household.People && p.age == HomeAge.Old;
                if (p.late) IsLate(p, last.home, last.back);
                else
                {
                    p.legs.Add(new HomeLeg { from = p.leaves, to = p.arrives, way = p.up });
                    float sets = shape.EyeFrom + WaitsInTheEye;
                    if (moves) p.legs.Add(new HomeLeg { from = sets, to = sets + Length(over) / SlowWalk, way = Ends(over, p.refuge, p.across) });
                }
                p.legs.Add(new HomeLeg { from = p.comesDown, to = p.comesDown + back, way = Ends(down, p.across, p.door) });
                p.legs.Add(new HomeLeg { from = p.comesDown + back, to = p.back, way = new[] { p.door, p.beach } });
            }
        }
    }

    void IsLate(HomeSheltered p, HomeRuined home, Vector2[] back)
    {
        var shape = storm.shape;
        var way = Ends(back, p.door, p.across);
        late = new HomeLate { who = p, home = home, run = Way(refuge, p.door), back = way, eyeFrom = shape.EyeFrom, eyeTo = shape.EyeTo };
        late.Paced();
        float sets = shape.EyeFrom + late.getsOut, struck = shape.EyeTo + StormShape.Edge * 0.5f, whole = Length(way), share = Mathf.Clamp01((struck - sets) * late.pace / whole);
        var fallen = Along(way, share);
        p.leaves = sets;
        p.arrives = shape.SecondTo + whole * (1f - share) / Creeps;
        p.legs.Add(new HomeLeg { from = sets, to = struck, way = Part(way, 0f, share) });
        p.legs.Add(new HomeLeg { from = shape.SecondTo, to = p.arrives, way = Part(way, share, 1f) });
        late.fetched.Add(new HomeLeg { from = late.AtTheDoor + late.getsOut, to = late.Helped, way = way });
        late.fetched.Add(new HomeLeg { from = p.comesDown, to = p.comesDown + whole / late.pace, way = Turned(way) });
        late.fetched.Add(new HomeLeg { from = p.comesDown + whole / late.pace, to = p.back + 1f, way = new[] { p.door, p.beach } });
    }

    List<HomeRuined> Lates(List<HomeHut> homes)
    {
        var found = buildings.FindAll(b => homes.Contains(b.hut) && b.hut.household.old > 0 && b.wet <= 0f && b.first is HomeLeft.Torn or HomeLeft.Bare);
        found.Sort((a, b) => a.racked != b.racked ? a.racked.CompareTo(b.racked) : a.first != b.first ? a.first.CompareTo(b.first) : U(a.hut.index, 9).CompareTo(U(b.hut.index, 9)));
        return found;
    }

    float BackLee(Vector2 p) => HillLee(Ground, p, Ground(p) + 1f, -storm.way);

    static readonly float[] crestLooks = { 40f, 80f, 160f, 320f };

    public static float Crest(Func<Vector2, float> ground, Vector2 p, Vector2 way)
    {
        float here = Mathf.Max(0f, ground(p)), most = 0f;
        foreach (float d in crestLooks) most = Mathf.Max(most, 2f * (here - 0.5f * (Mathf.Max(0f, ground(p - way * d)) + Mathf.Max(0f, ground(p + way * d)))) / d);
        return Mathf.Min(CrestMost, 1f + CrestGives * most);
    }

    float FeelsBack(Vector2 p)
    {
        float rise = Mathf.Clamp((Ground(p - storm.way * 2f) - Ground(p + storm.way * 2f)) / 4f, -SlopeCounts, SlopeCounts);
        return (1f - HillHides * BackLee(p)) * Crest(Ground, p, -storm.way) * Mathf.Sqrt(WetGrip / (WetGrip + rise));
    }

    List<Vector2> Across(List<Vector2> spots, List<HomeRuined> lates, out (HomeRuined home, Vector2[] back) last)
    {
        last = default;
        across = refuge;
        acrossLee = BackLee(refuge);
        var beyond = spots;
        var tried = new List<(float score, Vector2 at, float lee)>();
        for (float d = 0f; d <= AcrossMost; d += 6f)
            for (float a = 0f; a < 360f; a += d < 20f ? 30f : 10f)
            {
                var p = refuge + HomeVillageSite.Compass(a) * d;
                float lee = d == 0f ? acrossLee : BackLee(p);
                if (lee < BackHides || !SitsWell(p) || OnAStandingHome(p, 8f) || FeelsBack(p) > BackBorneSitting) continue;
                tried.Add(((FeelsBack(p) > BackBorne ? -4f : 0f) - 2f * Mathf.Max(0.5f, FeelsBack(p)) - d / AcrossMost * 0.6f, p, lee));
                if (d == 0f) a = 360f;
            }
        tried.Sort((a, b) => b.score.CompareTo(a.score));
        bool found = false;
        int looked = 0;
        foreach (var t in tried)
        {
            if (found && looked >= 40) break;
            bool near = lates.Count == 0 || lates.Exists(b => Near(b, t.at));
            if (found && !near) continue;
            var places = t.at == refuge ? spots : Places(t.at, spots.Count, p => SitsWell(p) && FeelsBack(p) <= (t.score < -4f ? BackBorneSitting : BackBorne));
            if (places.Count < spots.Count || (places[places.Count - 1] - t.at).magnitude > 14f || Length(Way(refuge, t.at)) > EyeWalks) continue;
            if (!found)
            {
                found = true;
                across = t.at;
                acrossLee = t.lee;
                beyond = places;
            }
            if (!near) continue;
            looked++;
            foreach (var b in lates)
            {
                if (!Near(b, t.at)) continue;
                var back = Way(b.hut.DoorOut, t.at);
                var trial = new HomeLate { run = Way(refuge, b.hut.DoorOut), back = back, eyeFrom = storm.shape.EyeFrom, eyeTo = storm.shape.EyeTo };
                trial.Paced();
                if (!trial.HoldsToTheEye) continue;
                across = t.at;
                acrossLee = t.lee;
                last = (b, back);
                return places;
            }
            if (lates.Count == 0) break;
        }
        return beyond;
    }

    float EyeWalks => (storm.shape.eye - WaitsInTheEye) * SlowWalk * 0.8f;

    bool Near(HomeRuined b, Vector2 at)
    {
        float straight = (b.hut.DoorOut - at).magnitude, most = (storm.shape.eye - GetsUp + TooShort) * OldQuickest;
        return straight <= most && straight >= NearestLate;
    }

    static Vector2[] Ends(Vector2[] line, Vector2 from, Vector2 to)
    {
        var mine = (Vector2[])line.Clone();
        mine[0] = from;
        mine[mine.Length - 1] = to;
        return mine;
    }

    static Vector2[] Turned(Vector2[] line)
    {
        var back = (Vector2[])line.Clone();
        Array.Reverse(back);
        return back;
    }

    static Vector2[] Part(Vector2[] line, float from, float to)
    {
        const int Steps = 12;
        var part = new Vector2[Steps + 1];
        for (int k = 0; k <= Steps; k++) part[k] = Along(line, Mathf.Lerp(from, to, (float)k / Steps));
        return part;
    }

    static int Slow(HomeHut h) => h.household.old + h.household.children;

    Vector2[] Way(Vector2 from, Vector2 to)
    {
        var way = (from - to).sqrMagnitude < 4f ? null : WayFinder.Find(Ground, from, to, WayKind.Path);
        if (way == null || way.points.Count < 2) return new[] { from, to };
        var line = way.points.ConvertAll(p => new Vector2(p.x, p.z));
        if ((line[0] - from).sqrMagnitude > (line[line.Count - 1] - from).sqrMagnitude) line.Reverse();
        return Ends(line.ToArray(), from, to);
    }

    public static float Length(Vector2[] line)
    {
        float sum = 0f;
        for (int k = 1; k < line.Length; k++) sum += (line[k] - line[k - 1]).magnitude;
        return sum;
    }

    public static Vector2 Along(Vector2[] line, float share)
    {
        float left = Length(line) * Mathf.Clamp01(share);
        for (int k = 1; k < line.Length; k++)
        {
            float d = (line[k] - line[k - 1]).magnitude;
            if (left <= d && d > 0f) return Vector2.Lerp(line[k - 1], line[k], left / d);
            left -= d;
        }
        return line[line.Length - 1];
    }

    float Steep(Vector2 p) => new Vector2(Ground(p + Vector2.right * 2f) - Ground(p - Vector2.right * 2f), Ground(p + Vector2.up * 2f) - Ground(p - Vector2.up * 2f)).magnitude / 4f;

    List<Vector2> Places(Vector2 middle, int most, Func<Vector2, bool> good)
    {
        var found = new List<Vector2>();
        for (int k = 0; k < 4000 && found.Count < most; k++)
        {
            var p = middle + HomeVillageSite.Compass(k * 137.508f) * (Apart * 0.8f * Mathf.Sqrt(k));
            if (good(p) && found.TrueForAll(q => (q - p).sqrMagnitude >= Apart * Apart)) found.Add(p);
        }
        return found;
    }

    int Count
    {
        get
        {
            int n = 0;
            foreach (var h in plan.huts) n += h.household.People;
            n += guests.Count;
            return n;
        }
    }

    bool SitsWell(Vector2 p) => Ground(p) >= SeaReach + RefugeOverSea && Steep(p) <= RefugeSlope;

    List<Vector2> Refuge()
    {
        float best = float.MinValue;
        List<Vector2> spots = null;
        for (float d = RefugeFrom; d <= RefugeTo; d += 15f)
        {
            if (4f - d / RefugeTo <= best) break;
            for (float a = 0f; a < 360f; a += 6f)
            {
                var p = plan.site.middle + HomeVillageSite.Compass(a) * d;
                if (!SitsWell(p) || OnAStandingHome(p, 8f)) continue;
                float lee = HillLee(Ground, p, Ground(p) + 1f, storm.way), score = 3f * lee + 1f - d / RefugeTo;
                if (score <= best) continue;
                var places = Places(p, Count, SitsWell);
                if (places.Count < Count || (places[places.Count - 1] - p).magnitude > 14f) continue;
                best = score;
                refuge = p;
                refugeLee = lee;
                spots = places;
            }
        }
        return spots ?? Places(refuge = plan.site.middle, Count, p => true);
    }

    List<Vector2> Beach()
    {
        var foot = plan.Piece(HomePieceKind.Landing).at;
        return Places(foot, Count, p => Ground(p) >= 0.8f && !OnAStandingHome(p, 2f) && strewn.TrueForAll(s => (s.at - p).magnitude > 1f));
    }
}
