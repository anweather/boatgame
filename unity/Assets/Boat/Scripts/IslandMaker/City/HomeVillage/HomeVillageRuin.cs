using System;
using System.Collections.Generic;
using UnityEngine;

// What the ruining storm leaves of the starting village (S06, D8), worked out from the village's own plan and never a roll: each building whole, torn (its thatch gone), bare (its frame standing) or down, by the wind's load on it (how much land the wind has crossed, what stands upwind of it: the hill, the other homes; how high it stands) against its make (reed or woven, on a footing, a platform or stilts, its age), and by the sea's reach over its ground; the dock's deck, the canoes, the racks and the nets strewn along the strand; the palms about the village down. And where its people are: each leaves home before it, sits it out in the lee of the hill and comes down after to the beach. Times are seconds from the moment it is overhead. Text says it in a line; the same plan and storm leave the same village.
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
    public HomeLeft left;
    public float felt, load, stands, wet, goesAt;

    public float Strain => load / stands;

    public bool Roofed => left == HomeLeft.Whole;
}

public sealed class HomeStrewn
{
    public string name;
    public Vector2 from, at;
    public float lng, wide, turn;
    public bool board;
}

public struct HomePalmDown
{
    public Vector2 foot;
    public float height, turn;
}

public enum HomeAge
{
    Grown,
    Old,
    Child,
}

public sealed class HomeSheltered
{
    public int hut;
    public HomeAge age;
    public Vector2 door, refuge, beach;
    public Vector2[] up;
    public float leaves, arrives, comesDown, back;

    public bool Indoors(float since) => since < leaves;

    public Vector2 At(float since)
    {
        if (since <= leaves) return door;
        if (since < arrives) return HomeVillageRuin.Along(up, (since - leaves) / (arrives - leaves));
        if (since <= comesDown) return refuge;
        if (since >= back) return beach;
        float u = (since - comesDown) / (back - comesDown), down = 0.9f;
        return u < down ? HomeVillageRuin.Along(up, 1f - u / down) : Vector2.Lerp(door, beach, (u - down) / (1f - down));
    }
}

public sealed class HomeRuinStorm
{
    public Vector2 way;
    public float over, wind = 35f;
}

public sealed class HomeVillageRuin
{
    public const float SeaReach = 2.2f, SeaRises = 300f, SeaFalls = 600f;
    public const float Roughens = 35f, RoughMost = 0.22f, HomesHide = 0.4f, HomesReach = 8f, HillHides = 0.6f, HillFrom = 0.05f, HillFull = 0.3f, HillLooks = 400f, HigherBlows = 0.012f, StandsHigh = 2.4f, WindMade = 30f, WideMade = 6.2f;
    public const float ReedStands = 0.96f, WovenStands = 0.78f, OpenStands = 0.62f, StiltsStand = 0.92f, PlatformStands = 1.05f, AgeTakes = 0.35f, MendedGives = 0.1f;
    public const float TornFrom = 1f, BareFrom = 1.22f, DownFrom = 1.5f, WetBare = 0.2f, WetDown = 0.9f, WetStrains = 0.25f;
    public const float PalmsWithin = 70f, BoardLong = 1.2f, RefugeFrom = 60f, RefugeTo = 800f, RefugeOverSea = 6f, RefugeSlope = 0.35f, InBefore = 600f, Apart = 1.2f, GrownWalk = 1.2f, SlowWalk = 0.8f, HouseholdsApart = 45f;
    public const int Salt = 15260;
    const string First = "v1:";

    public HomeVillagePlan plan;
    public HomeRuinStorm storm;
    public readonly List<HomeRuined> buildings = new();
    public readonly List<HomeStrewn> strewn = new();
    public readonly List<HomePalmDown> palms = new();
    public readonly List<HomeSheltered> people = new();
    public Vector2 refuge;
    public float refugeLee;

    public string Text => First + string.Concat(buildings.ConvertAll(b => ((int)b.left).ToString()));

    public int Roofed => buildings.FindAll(b => b.Roofed).Count;

    public static HomeVillageRuin Of(HomeVillagePlan plan, HomeRuinStorm storm, IEnumerable<(Vector2 foot, float height)> standing = null, string text = null)
    {
        var r = new HomeVillageRuin { plan = plan, storm = storm };
        foreach (var h in plan.huts) r.buildings.Add(r.Fared(h));
        if (text != null && text.StartsWith(First, StringComparison.Ordinal) && text.Length == First.Length + r.buildings.Count)
            for (int k = 0; k < r.buildings.Count; k++) r.buildings[k].left = (HomeLeft)Mathf.Clamp(text[First.Length + k] - '0', 0, (int)HomeLeft.Down);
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

    public float SeaAt(float since) => SeaAt(since, storm.over);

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

    public float FeltShare(HomeHut h)
    {
        float land = 0f;
        while (land < 200f && Ground(h.at - storm.way * land) > 0f) land += 2f;
        float roof = h.floor + h.eaves, rough = 1f - RoughMost * (1f - Mathf.Exp(-land / Roughens)), homes = 0f;
        var across = new Vector2(storm.way.y, -storm.way.x);
        foreach (var o in plan.huts)
        {
            if (o == h) continue;
            var off = o.at - h.at;
            float upwind = -Vector2.Dot(off, storm.way), reach = HomesReach * Mathf.Max(1f, Top(o) - o.groundLow);
            if (upwind <= 0f || upwind >= reach) continue;
            float cover = Mathf.Clamp01(1.5f - Mathf.Abs(Vector2.Dot(off, across)) / (0.5f * (Mathf.Max(o.wide, o.deep) + Mathf.Max(h.wide, h.deep))));
            homes = Mathf.Max(homes, HomesHide * cover * (1f - upwind / reach));
        }
        return rough * (1f - homes) * (1f - HillHides * HillLee(Ground, h.at, roof, storm.way)) * (1f + HigherBlows * Mathf.Max(0f, h.groundHigh - SeaReach));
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
        float speed = felt * storm.wind / WindMade;
        var b = new HomeRuined { hut = h, felt = felt, wet = Mathf.Max(0f, SeaReach - h.groundLow), stands = Stands(h) };
        b.load = speed * speed * Mathf.Pow(Mathf.Max(1f, h.floor + h.eaves - h.groundLow) / StandsHigh, 0.25f) * Mathf.Sqrt(Mathf.Max(h.wide, h.deep) / WideMade);
        if (h.raise == HomeRaise.Stilts) b.load += WetStrains * b.wet * speed * speed;
        b.left = Leaves(b.Strain, b.wet, h.raise == HomeRaise.Stilts);
        b.goesAt = b.left == HomeLeft.Whole ? float.PositiveInfinity : storm.over * 0.5f * Mathf.Clamp01(1f / Mathf.Max(1f, b.Strain));
        return b;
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
        strewn.Add(new HomeStrewn { name = name, from = from, at = at, lng = lng, wide = wide, board = board, turn = strand + (U(i, 4) - 0.5f) * (board ? 140f : 80f) });
    }

    HomePalmDown Felled(Vector2 foot, float height, int i)
    {
        float turn = Mathf.Atan2(storm.way.x, storm.way.y) * Mathf.Rad2Deg + (U(i, 5) - 0.5f) * 40f;
        for (int k = 0; k < 12; k++)
        {
            float t = turn + (k % 2 == 0 ? 1f : -1f) * ((k + 1) / 2) * 15f;
            bool clear = true;
            for (float d = 1f; d <= height && clear; d += 1f) clear = !OnAStandingHome(foot + HomeVillageSite.Compass(t) * d, 0.3f);
            if (!clear) continue;
            turn = t;
            break;
        }
        return new HomePalmDown { foot = foot, height = height, turn = turn };
    }

    void Shelter()
    {
        var spots = Refuge();
        var order = new List<HomeHut>(plan.huts.FindAll(h => h.household.People > 0));
        order.Sort((a, b) => Slow(b) != Slow(a) ? Slow(b).CompareTo(Slow(a)) : a.index.CompareTo(b.index));
        var beach = Beach();
        for (int k = 0; k < order.Count; k++)
        {
            var h = order[k];
            var up = Up(h.DoorOut);
            float walk = Length(up) / (Slow(h) > 0 ? SlowWalk : GrownWalk);
            for (int n = 0; n < h.household.People; n++)
            {
                int i = people.Count;
                float arrives = -InBefore - (order.Count - 1 - k) * HouseholdsApart, down = storm.over + SeaFalls + k * HouseholdsApart;
                var mine = (Vector2[])up.Clone();
                mine[mine.Length - 1] = spots[i];
                people.Add(new HomeSheltered
                {
                    hut = h.index, age = n < h.household.grown ? HomeAge.Grown : n < h.household.grown + h.household.old ? HomeAge.Old : HomeAge.Child,
                    door = h.DoorOut, refuge = spots[i], beach = beach[i], up = mine, arrives = arrives, leaves = arrives - walk, comesDown = down, back = down + walk / 0.9f,
                });
            }
        }
    }

    static int Slow(HomeHut h) => h.household.old + h.household.children;

    Vector2[] Up(Vector2 door)
    {
        var way = WayFinder.Find(Ground, door, refuge, WayKind.Path);
        if (way == null) return new[] { door, refuge };
        var line = way.points.ConvertAll(p => new Vector2(p.x, p.z));
        if ((line[0] - door).sqrMagnitude > (line[line.Count - 1] - door).sqrMagnitude) line.Reverse();
        line[0] = door;
        return line.ToArray();
    }

    static float Length(Vector2[] line)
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
