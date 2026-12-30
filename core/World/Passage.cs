using System;
using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// A passage from the start to off a great city's quay's end, sailed in the core (C67, C65.1's plan; C70): the way by sea from the starting island and from the village's dock head, on a grid kept clear of every island's ground shoaler than 3 m and then drawn straight between the turns it needs; the islands it passes; then, for a boat whose speed at each angle off the wind and wind level is given (the core's own sailing, QuickRun.SailsAt), the way sailed in the world's own wind (CrossingSea) from a moment: the world's time it takes, the real minutes plain and hurried, by C70's rules (only real dangers stop it: land within Hurry.Ahead, a storm's first signs, a trader under way within Hurry.BoatStops; at Hurry.TopFor, eight times on open sea easing to four as land or a boat closes; an ordinary weather's signs, a change of wind, dawn and dusk told) and by C67's (four times, every weather's signs a stop), with the stops by their causes and the minutes at each top. A passage may be laid to any island with a city's order of any kind (C70's study of a nearer city), the world itself unchanged.
public sealed class Passage
{
    public const float Cell = 100f, Clear = 120f, Shoaler = -3f, OffQuay = 60f, Margin = 8000f, PassedWithin = 600f, Smoothed = 20f, HarbourCells = 3f, HarbourDeeper = -1f;
    public const float Step = 10f, WindEvery = 60f, StopCosts = 6f, Stalled = 0.05f;
    public const float SignsEvery = 10f, SignsStep = 60f, SignsFurthest = 1800f;
    public const float MetresAKnot = 0.514444f;

    public int seed;
    public string city, theme;
    public Vector2 startingIsland, dockHead, from, fromDock, goal, quayEnd, seaward;
    public float straightFromIsland, straightFromDock;
    public readonly List<Vector2> way = new(), wayFromDock = new();
    public readonly List<string> passed = new();
    public Func<Vector2, float> ground;
    public CityPlan plan;
    public IslandShape cityShape;
    public Vector2 cityCentre;
    public WorldSites sites;

    [ThreadStatic] static List<TraderPlace> nearNow;

    public float TraderNear(Vector2 at, double world)
    {
        var near = nearNow ??= new List<TraderPlace>();
        float nearest = float.PositiveInfinity;
        if (sites == null) return nearest;
        sites.TradersNear(at, Hurry.BoatSlows, world, near);
        foreach (var ship in near)
            if (!ship.docked) nearest = Mathf.Min(nearest, World.Distance(ship.at, at));
        return nearest;
    }

    public float Length => LengthOf(way);
    public float LengthFromDock => LengthOf(wayFromDock);
    public float Bearing => BearingOf(goal - from);

    public static float BearingOf(Vector2 d)
    {
        float b = Mathf.Atan2(d.x, d.y) * Mathf.Rad2Deg;
        return b < 0f ? b + 360f : b;
    }

    public static float LengthOf(List<Vector2> w)
    {
        float m = 0f;
        for (int i = 1; i < w.Count; i++) m += (w[i] - w[i - 1]).magnitude;
        return m;
    }

    public static Passage To(int seed, string theme)
    {
        var (placed, ws) = WorldOf(seed);
        int key = ws.cityKeys.FirstOrDefault(k => ws.ThemeOf(k).id == theme, -1);
        if (key < 0) return null;
        var cp = placed.First(x => x.key == key);
        return To(seed, placed, ws, cp, ws.OrderOf(cp));
    }

    public static (List<PlacedIsland> placed, WorldSites sites) WorldOf(int seed)
    {
        var avoid = IslandWorld.Current.HandMade(seed);
        var placed = IslandLayout.All(seed, avoid);
        var sites = WorldSites.Make(seed, placed);
        sites.LayWays(avoid);
        return (placed, sites);
    }

    public static Passage To(int seed, List<PlacedIsland> placed, WorldSites ws, PlacedIsland cp, CityOrder order)
    {
        var home = IslandPlan.Home(seed);
        var wreck = IslandPlan.Wreck(seed);
        var forest = IslandPlan.Forest(seed);
        int key = cp.key;
        string theme = order.theme.id;
        var (cityShape, citySites) = IslandsKeptInTheCore.Settled(seed, cp, SiteGrant.City, order);
        var plan = citySites.city;
        var r = new Passage { seed = seed, city = plan.name, theme = theme, startingIsland = wreck.centre, dockHead = home.DockHead, plan = plan, cityShape = cityShape, cityCentre = cp.centre, sites = ws };
        r.quayEnd = cp.centre + plan.quayEnd;
        r.seaward = plan.seaward.normalized;
        r.goal = r.quayEnd + r.seaward * OffQuay;
        r.straightFromIsland = (r.goal - wreck.centre).magnitude;
        r.straightFromDock = (r.goal - home.DockHead).magnitude;

        Vector2 lo = Vector2.Min(Vector2.Min(wreck.centre, home.DockHead), r.goal) - new Vector2(Margin, Margin);
        Vector2 hi = Vector2.Max(Vector2.Max(wreck.centre, home.DockHead), r.goal) + new Vector2(Margin, Margin);
        var lands = new List<(Vector2 centre, float reach, string name, Func<Vector2, float> height)>
        {
            (home.centre, home.half + PassedWithin, "home", home.Height),
            (wreck.centre, wreck.half + PassedWithin, "the starting island", wreck.Height),
            (forest.centre, forest.half + PassedWithin, "the forest island", forest.Height),
        };
        foreach (var p in placed)
        {
            if (p.centre.x < lo.x - p.recipe.Reach || p.centre.x > hi.x + p.recipe.Reach || p.centre.y < lo.y - p.recipe.Reach || p.centre.y > hi.y + p.recipe.Reach) continue;
            var shape = p.key == key ? cityShape : IslandMaker.Fitted(p.recipe, out _);
            var c = p.centre;
            lands.Add((c, p.recipe.Reach, ws.NameOf(p.key), q => shape.Height(q - c)));
        }
        r.ground = q =>
        {
            float most = -1000f;
            foreach (var l in lands)
                if ((q - l.centre).sqrMagnitude < l.reach * l.reach) most = Mathf.Max(most, l.height(q));
            return most;
        };

        int nx = (int)((hi.x - lo.x) / Cell), nz = (int)((hi.y - lo.y) / Cell);
        Vector2 At(int i, int j) => lo + new Vector2((i + 0.5f) * Cell, (j + 0.5f) * Cell);
        (int, int) CellOf(Vector2 w) => ((int)((w.x - lo.x) / Cell), (int)((w.y - lo.y) / Cell));
        var blocked = new bool[nx, nz];
        System.Threading.Tasks.Parallel.For(0, nx, i =>
        {
            for (int j = 0; j < nz; j++) blocked[i, j] = r.Shoal(At(i, j));
        });
        var (gi, gj) = CellOf(r.goal);
        for (int i = gi - (int)HarbourCells; i <= gi + (int)HarbourCells; i++)
            for (int j = gj - (int)HarbourCells; j <= gj + (int)HarbourCells; j++)
                if (new Vector2(i - gi, j - gj).magnitude <= HarbourCells && r.ground(At(i, j)) < HarbourDeeper) blocked[i, j] = false;
        bool Free(Vector2 w)
        {
            var (i, j) = CellOf(w);
            return i >= 0 && j >= 0 && i < nx && j < nz && !blocked[i, j];
        }
        Vector2 OffShore(Vector2 start)
        {
            var d = (r.goal - start).normalized;
            for (float m = 0f; m < Margin; m += Cell * 0.5f)
                if (Free(start + d * m)) return At(CellOf(start + d * m).Item1, CellOf(start + d * m).Item2);
            return start;
        }
        r.from = OffShore(wreck.centre);
        r.fromDock = OffShore(home.DockHead);
        foreach (var (start, into) in new[] { (r.from, r.way), (r.fromDock, r.wayFromDock) })
        {
            var cells = Search(blocked, CellOf(start), (gi, gj));
            var points = cells.Select(c => At(c.Item1, c.Item2)).ToList();
            if (points.Count > 0) points[points.Count - 1] = r.goal;
            into.AddRange(Straightened(points, Free));
        }
        var passed = new HashSet<string>();
        foreach (var q in Along(r.way, Cell))
            foreach (var l in lands)
                if (l.name != r.city && (q - l.centre).magnitude < l.reach) passed.Add(l.name);
        r.passed.AddRange(lands.Select(l => l.name).Where(passed.Contains));
        return r;
    }

    public bool Shoal(Vector2 q)
    {
        if (ground(q) > Shoaler) return true;
        for (int k = 0; k < 8; k++)
        {
            float a = k * Mathf.PI / 4f;
            if (ground(q + Clear * new Vector2(Mathf.Cos(a), Mathf.Sin(a))) > Shoaler) return true;
        }
        return false;
    }

    public static IEnumerable<Vector2> Along(List<Vector2> w, float every)
    {
        for (int i = 1; i < w.Count; i++)
        {
            var d = w[i] - w[i - 1];
            int n = Mathf.Max(1, Mathf.CeilToInt(d.magnitude / every));
            for (int k = 0; k < n; k++) yield return w[i - 1] + d * (k / (float)n);
        }
        if (w.Count > 0) yield return w[w.Count - 1];
    }

    static List<(int, int)> Search(bool[,] blocked, (int, int) start, (int, int) goal)
    {
        int nx = blocked.GetLength(0), nz = blocked.GetLength(1);
        var dist = new float[nx, nz];
        for (int i = 0; i < nx; i++)
            for (int j = 0; j < nz; j++) dist[i, j] = float.MaxValue;
        var prev = new Dictionary<(int, int), (int, int)>();
        var open = new PriorityQueue<(int, int), float>();
        dist[start.Item1, start.Item2] = 0f;
        open.Enqueue(start, 0f);
        while (open.Count > 0)
        {
            var (i, j) = open.Dequeue();
            if ((i, j) == goal) break;
            for (int di = -1; di <= 1; di++)
                for (int dj = -1; dj <= 1; dj++)
                {
                    int a = i + di, b = j + dj;
                    if ((di == 0 && dj == 0) || a < 0 || b < 0 || a >= nx || b >= nz || blocked[a, b]) continue;
                    float d = dist[i, j] + Cell * Mathf.Sqrt(di * di + dj * dj);
                    if (d >= dist[a, b]) continue;
                    dist[a, b] = d;
                    prev[(a, b)] = (i, j);
                    open.Enqueue((a, b), d + new Vector2(a - goal.Item1, b - goal.Item2).magnitude * Cell);
                }
        }
        var path = new List<(int, int)>();
        if (!prev.ContainsKey(goal)) return path;
        for (var c = goal; ; c = prev[c])
        {
            path.Add(c);
            if (!prev.ContainsKey(c)) break;
        }
        path.Reverse();
        return path;
    }

    static List<Vector2> Straightened(List<Vector2> points, Func<Vector2, bool> free)
    {
        var w = new List<Vector2>();
        if (points.Count == 0) return w;
        bool Clear(Vector2 a, Vector2 b)
        {
            int n = Mathf.Max(1, Mathf.CeilToInt((b - a).magnitude / Smoothed));
            for (int k = 1; k < n; k++)
                if (!free(Vector2.Lerp(a, b, k / (float)n))) return false;
            return true;
        }
        int at = 0;
        w.Add(points[0]);
        while (at < points.Count - 1)
        {
            int next = at + 1;
            for (int k = points.Count - 1; k > at + 1; k--)
                if (Clear(points[at], points[k]))
                {
                    next = k;
                    break;
                }
            w.Add(points[next]);
            at = next;
        }
        return w;
    }

    public static float MadeGood(Func<float, float> speedAt, float off)
    {
        off = Mathf.Abs(Mathf.DeltaAngle(0f, off));
        float best = 0f;
        for (float sailed = off; sailed <= 180f; sailed += 1f)
            best = Mathf.Max(best, speedAt(sailed) * Mathf.Cos((sailed - off) * Mathf.Deg2Rad));
        return best;
    }

    public static float Between(float[] offs, float[] speeds, float off)
    {
        if (off < offs[0]) return 0f;
        for (int i = 1; i < offs.Length; i++)
            if (off <= offs[i]) return Mathf.Lerp(speeds[i - 1], speeds[i], Mathf.InverseLerp(offs[i - 1], offs[i], off));
        return speeds[speeds.Length - 1];
    }

    public struct Moment
    {
        public Vector2 at, wind;
        public double world, plain, hurried;
        public float level, off, speed, hour;
        public Hurry.Why signs;
    }

    public Action<Moment> each;

    public sealed class Hour
    {
        public double world;
        public float hour, level, windFrom, off, knots, km, top, landNear;
        public bool signs, storm, land;
    }

    public sealed class Sailed
    {
        public string boat;
        public double worldSeconds;
        public float plainMinutes, hurriedMinutes, hurriedC67Minutes, stalledMinutes, levelLeast = float.MaxValue, levelMost;
        public float openSeaMinutes, easingMinutes, nearMinutes, stoppedMinutes;
        public int landStops, stormStops, boatStops, landStopsC67, signStopsC67, signsTold, windTold, lightPassed;
        public readonly List<Hour> hours = new();
        public bool arrived;
        public int Stops => landStops + stormStops + boatStops;
        public int StopsC67 => landStopsC67 + signStopsC67;
    }

    public Sailed Sail(string boat, Func<float, float, float> speedAt, Func<Vector2, double, (float level, Vector2 toward)> windAt, Func<Vector2, double, Hurry.Why> signsAt, PaceSettings pace, double depart = 0.0, float hourShift = 0f, double mostWorld = 3600.0 * 48.0, Func<Vector2, double, float> boatNearAt = null)
    {
        var s = new Sailed { boat = boat };
        var points = Along(way, Step).ToList();
        int at = 0;
        float into = 0f;
        double world = depart;
        (float level, Vector2 toward) wind = default;
        double windRead = double.NegativeInfinity, signsRead = double.NegativeInfinity;
        var signs = Hurry.Why.None;
        bool reasonWas = false, reasonWasC67 = false, signWas = false;
        float hourWas = -1f, toldLevel = float.NaN, toldFrom = 0f, landNear = float.PositiveInfinity, boatNear = float.PositiveInfinity;
        int hourRowed = -1;
        double hurried = 0, c67 = 0, plain = 0;
        float sailed = 0f;
        while (at < points.Count - 1 && world - depart < mostWorld)
        {
            var here = Vector2.Lerp(points[at], points[at + 1], into);
            var leg = points[at + 1] - points[at];
            var dir = leg.sqrMagnitude > 1e-6f ? leg.normalized : Vector2.up;
            bool windNow = world - windRead >= WindEvery;
            if (windNow)
            {
                wind = windAt(here, world);
                windRead = world;
                s.levelLeast = Mathf.Min(s.levelLeast, wind.level);
                s.levelMost = Mathf.Max(s.levelMost, wind.level);
                float from = BearingOf(-wind.toward);
                if (float.IsNaN(toldLevel))
                {
                    toldLevel = wind.level;
                    toldFrom = from;
                }
                else if (Hurry.WindTurned(toldLevel, toldFrom, wind.level, from))
                {
                    s.windTold++;
                    toldLevel = wind.level;
                    toldFrom = from;
                }
            }
            if (world - signsRead >= SignsEvery)
            {
                signs = signsAt(here, world);
                signsRead = world;
            }
            float off = Vector2.Angle(dir, -wind.toward);
            float level = wind.level;
            float v = MadeGood(o => speedAt(level, o), off);
            if (windNow)
            {
                landNear = Hurry.LandNear(ground, here, Hurry.OpenFrom(v));
                boatNear = boatNearAt != null ? boatNearAt(here, world) : float.PositiveInfinity;
            }
            float top = Hurry.TopFor(landNear, boatNear, v);
            float hour = pace.HourAt(world, hourShift, here);
            if (Hurry.LightTurns(hourWas, hour)) s.lightPassed++;
            hourWas = hour;
            each?.Invoke(new Moment { at = here, wind = wind.toward, world = world, plain = plain, hurried = hurried, level = level, off = off, speed = v, hour = hour, signs = signs });
            bool land = Hurry.LandAhead(ground, here, dir, v);
            bool storm = signs == Hurry.Why.Storm;
            bool anySign = signs != Hurry.Why.None;
            bool boatClose = Hurry.BoatClose(boatNear);
            if ((int)hour != hourRowed)
            {
                s.hours.Add(new Hour { world = world, hour = hour, level = level, windFrom = BearingOf(-wind.toward), off = off, knots = v / MetresAKnot, km = sailed / 1000f, signs = anySign, storm = storm, land = land, top = top, landNear = landNear });
                hourRowed = (int)hour;
            }
            if (anySign && !storm && !signWas) s.signsTold++;
            signWas = anySign && !storm;
            bool reason = land || storm || boatClose;
            bool reasonC67 = land || anySign;
            if (reason && !reasonWas)
            {
                if (land) s.landStops++;
                else if (storm) s.stormStops++;
                else s.boatStops++;
            }
            if (reasonC67 && !reasonWasC67)
            {
                if (land) s.landStopsC67++;
                else s.signStopsC67++;
            }
            plain += Step;
            hurried += reason ? Step : Step / top;
            c67 += reasonC67 ? Step : Step / Hurry.Top;
            if (reason && !reasonWas) hurried += StopCosts;
            if (reasonC67 && !reasonWasC67) c67 += StopCosts;
            if (reason) s.stoppedMinutes += Step / 60f;
            else if (top >= Hurry.OpenSea) s.openSeaMinutes += Step / 60f;
            else if (top > Hurry.Top) s.easingMinutes += Step / 60f;
            else s.nearMinutes += Step / 60f;
            reasonWas = reason;
            reasonWasC67 = reasonC67;
            if (v < Stalled) s.stalledMinutes += Step / 60f;
            float go = v * Step;
            sailed += go;
            world += Step;
            while (go > 0f && at < points.Count - 1)
            {
                float left = (points[at + 1] - points[at]).magnitude * (1f - into);
                if (go < left)
                {
                    into += go / Mathf.Max(1e-3f, (points[at + 1] - points[at]).magnitude);
                    go = 0f;
                }
                else
                {
                    go -= left;
                    at++;
                    into = 0f;
                }
            }
        }
        s.arrived = at >= points.Count - 1;
        s.worldSeconds = world - depart;
        s.plainMinutes = (float)(plain / 60.0);
        s.hurriedMinutes = (float)(hurried / 60.0);
        s.hurriedC67Minutes = (float)(c67 / 60.0);
        return s;
    }

    public static Hurry.Why SignsAt(int seed, Vector2 at, double world, PaceSettings pace, float hourShift = 0f)
    {
        var seen = Hurry.Why.None;
        foreach (var kind in WeatherKinds.All)
        {
            float lead = Mathf.Min(kind.Lead(pace), SignsFurthest);
            if (lead <= 0f) continue;
            if (double.IsNaN(WeatherKinds.Next(kind, seed, at, world, 0f, pace, lead, SignsStep, hourShift))) continue;
            if (kind == Storms.Weather) return Hurry.Why.Storm;
            seen = Hurry.Why.Sign;
        }
        return seen;
    }
}
