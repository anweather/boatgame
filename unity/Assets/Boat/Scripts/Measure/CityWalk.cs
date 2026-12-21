using System.Collections.Generic;
using UnityEngine;

// A scripted walk through the city in its own scene (C38; tools/measure/city/city.mjs --walk): the player walks a list of points on the ground (the core's route, CityNetwork.Route), looking at the next and moving ahead until within Reached of it (or the walk's own reach: a terrace stair's way is followed to TerraceFlights.WayReach, C91); counts the metres walked over the ground, the samples off the streets (not on the city's bare ground, IslandPlan.bare: CityBare) and in the water (swimming), and stops as stuck when it has moved under StuckUnder in StuckFor seconds. A game started with -city-walk walks the city's route (RouteOf: from the quay by the core's route to the place farthest from the market and on to the place farthest from that) once it has arrived, and logs the end with the slowest frame since arriving (CITY WALK). One started with -city-stand instead stands (flown), at noon (StandHour) once the city's people are made, on the main street's middle, 300 m off the quay's end and in the market, StandFor seconds each after StandSettle, and logs each one's frames and its people in view (CITY STAND); one started with -city-above pictures the city from above at noon (or -city-stand-hour's hour, each picture taken on it) in fair weather held (C109: HoldFair, AboveWeather, as the clock's hour is; before, a fresh world's weather, half overcast at Tonos, dimmed it) (CITY ABOVE); one started with -city-walk-street walks the route's first StreetMetres to a street and then says every SaysEvery where it stands and where it sees each other player (CITY STREET; tools/make/net.mjs's citywalk, two players walking to the same street); WalkInto (C59; city.mjs --walk-in) walks into one of each kind made to be entered nearest the market (a rib house by each form; C64: its door not locked, one shut first, opened by a hand, PushByHand) from OutsideBy before its door, through the door to its room's middle (C64: a place in it clear of its solid pieces and reached straight from the door, then into its nearest solid piece), against its back and side walls for PushFor each and out again, as a player's own feet go, and logs each (CITY WALK IN): stuck before a mark, or through a wall (the feet more than PastMost outside its rooms and thresholds); one started with -city-sail carries the raft, the player aboard, once round the island SailOff past its ground at SailSpeed, looking at the city, and logs the frames (CITY SAIL).
public class CityWalk : MonoBehaviour
{
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const float Reached = 1.6f, StuckFor = 6f, StuckUnder = 0.5f, SampleEvery = 0.5f;

    public static CityWalk Current { get; private set; }

    public List<Vector3> way = new();
    public float reach = Reached;
    public int next;
    public float walked, seconds;
    public int samples, offStreet, wet;
    public bool Done { get; private set; }
    public bool Stuck { get; private set; }
    public Vector3 StuckAt { get; private set; }

    Vector3 last, anchor;
    float anchorSince, nextSample;
    bool begun;

    public const string Flag = "-city-walk";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Listen()
    {
        var args = CommandLine.Given;
        if (System.Array.IndexOf(args, Flag) < 0 && System.Array.IndexOf(args, StandFlag) < 0 && System.Array.IndexOf(args, SailFlag) < 0 && System.Array.IndexOf(args, StreetFlag) < 0 && System.Array.IndexOf(args, AboveFlag) < 0) return;
        CityScene.Ready -= OnReady;
        CityScene.Ready += OnReady;
    }

    public const string StandFlag = "-city-stand", StandHourFlag = "-city-stand-hour";
    public const float StandHour = 12f;

    public static float StandHourAsked
    {
        get
        {
            var args = CommandLine.Given;
            int i = System.Array.IndexOf(args, StandHourFlag);
            return i >= 0 && i + 1 < args.Length && float.TryParse(args[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out float h) ? h : StandHour;
        }
    }
    public const float StandFor = 20f, StandSettle = 5f, SailOff = 200f, SailSpeed = 12f;
    public const string SailFlag = "-city-sail";
    public const string AboveFlag = "-city-above";
    public const string AboveAtFlag = "-city-above-at";
    public const float AboveHigh = 30f, AboveBack = 25f, AboveSettle = 6f;
    public const string StreetFlag = "-city-walk-street";
    public const float StreetMetres = 300f, SaysEvery = 2f;

    static void OnReady(CityScene city)
    {
        if (!city.Arrived || Current != null) return;
        if (CommandLine.Has(SailFlag))
        {
            Begin(new List<Vector3>()).StartCoroutine(SailRound(city));
            return;
        }
        int above = System.Array.IndexOf(CommandLine.Given, AboveFlag);
        if (above >= 0)
        {
            var given = CommandLine.Given;
            Begin(new List<Vector3>()).StartCoroutine(Above(city, above + 1 < given.Length ? given[above + 1] : "city-above"));
            return;
        }
        if (CommandLine.Has(StandFlag))
        {
            Begin(new List<Vector3>()).StartCoroutine(Stands(city));
            return;
        }
        if (CommandLine.Has(StreetFlag))
        {
            var toStreet = Begin(Within(RouteOf(city), StreetMetres));
            toStreet.logs = true;
            toStreet.StartCoroutine(SaySeen(city, toStreet));
            Debug.Log("CITY STREET begun: " + toStreet.way.Count + " points, to " + StreetAt(city, toStreet.way[toStreet.way.Count - 1]));
            return;
        }
        var walk = Begin(RouteOf(city));
        walk.logs = true;
        Debug.Log("CITY WALK begun: " + walk.way.Count + " points");
    }

    public static IslandPlan IslandOf(CityScene c)
    {
        var near = new List<IslandPlan>();
        IslandPlan.Near(c.seed, c.Centre, 1f, near);
        return near.Find(p => (p.centre - c.Centre).sqrMagnitude < 1f && p.made != null);
    }

    public static List<Vector3> Within(List<Vector3> way, float metres)
    {
        var kept = new List<Vector3>();
        float walked = 0f;
        for (int i = 0; i < way.Count; i++)
        {
            if (i > 0) walked += Vector3.Distance(way[i - 1], way[i]);
            kept.Add(way[i]);
            if (walked >= metres) break;
        }
        return kept;
    }

    public static string StreetAt(CityScene c, Vector3 at)
    {
        var local = new Vector2(at.x - c.Centre.x, at.z - c.Centre.y);
        CityStreet near = null;
        float most = float.MaxValue;
        foreach (var st in c.Plan.streets)
        {
            float d = st.way.Nearest(local, out _);
            if (d < most)
            {
                most = d;
                near = st;
            }
        }
        return near != null ? (near.name ?? "a street without a name") : "no street";
    }

    static System.Collections.IEnumerator SaySeen(CityScene c, CityWalk walk)
    {
        while (!walk.Done && !walk.Stuck) yield return null;
        while (true)
        {
            var me = Sailor.Mine;
            var sb = new System.Text.StringBuilder();
            if (me != null) sb.AppendFormat(System.Globalization.CultureInfo.InvariantCulture, "CITY STREET {0}: me at ({1:0.00}, {2:0.00}) on {3}", walk.Done ? "reached" : "STUCK", me.transform.position.x, me.transform.position.z, StreetAt(c, me.transform.position));
            foreach (var n in Crews.Shared)
                if (Crews.Alive(n) && !n.IsOwner) sb.AppendFormat(System.Globalization.CultureInfo.InvariantCulture, "; another at ({0:0.00}, {1:0.00}) on {2}", n.Feet.x, n.Feet.z, StreetAt(c, n.Feet));
            Debug.Log(sb.ToString());
            float until = GameClock.Time + SaysEvery;
            while (GameClock.Time < until) yield return null;
        }
    }

    public static List<Vector3> RouteOf(CityScene c)
    {
        var p = c.Plan;
        var net = new CityNetwork(p);
        var (a, b, _) = net.Farthest();
        var route = net.Route(net.Nearest(p.quay), a);
        var ab = net.Route(a, b);
        for (int k = 1; k < ab.Count; k++) route.Add(ab[k]);
        var way = new List<Vector3>();
        var (qf, _) = CityPaving.QuayLine(p);
        way.Add(c.World(new Vector3(qf.x, c.GroundLocal(qf), qf.y)));
        foreach (var r in c.Blocks.RoundTheMarket(route)) way.Add(c.World(new Vector3(r.x, c.GroundLocal(r), r.y)));
        return way;
    }

    bool logs;

    static System.Collections.IEnumerator SailRound(CityScene c)
    {
        var raft = CityBoats.Raft;
        var s = Sailor.Mine;
        if (raft == null || s == null) yield break;
        float sea = SeaInScene.Handed.Level;
        var island = IslandOf(c);
        float round = island != null ? island.half + SailOff : 900f;
        s.Board(raft, raft.transform.position + Vector3.up * 0.3f);
        raft.Body.isKinematic = true;
        float start = Mathf.Atan2(raft.transform.position.z - c.Centre.y, raft.transform.position.x - c.Centre.x);
        float travelled = 0f, whole = 2f * Mathf.PI * round;
        var ms = new List<float>();
        Cost.Report();
        int hitchesBefore = c.Hitches.Count;
        while (travelled < whole)
        {
            yield return null;
            ms.Add(GameClock.FrameTookSeconds * 1000f);
            travelled += SailSpeed * GameClock.Step;
            float a = start + travelled / round;
            var at = new Vector3(c.Centre.x + Mathf.Cos(a) * round, sea + 0.2f, c.Centre.y + Mathf.Sin(a) * round);
            var ahead = new Vector3(-Mathf.Sin(a), 0f, Mathf.Cos(a));
            raft.Body.position = at;
            raft.transform.SetPositionAndRotation(at, Quaternion.LookRotation(ahead));
            s.TestLook(() => new Vector3(c.Centre.x, sea + 20f, c.Centre.y));
        }
        raft.Body.isKinematic = false;
        ms.Sort();
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY SAIL round the island {0:0} m off its middle at {1:0} m/s, {2:0} m: {3} frames, the middle {4:0.0} ms, the 99th percentile {5:0.0} ms, the worst {6:0.0} ms, over 16.6 ms {7:0.0}%, frames over 33 ms {8}", round, SailSpeed, whole, ms.Count, ms[ms.Count / 2], ms[(int)(ms.Count * 0.99f)], ms[ms.Count - 1], 100f * ms.FindAll(x => x > 16.6f).Count / ms.Count, c.Hitches.Count - hitchesBefore));
        var costs = Cost.Report().Split('\n');
        Debug.Log("CITY SAIL costs: " + string.Join("\n", costs, 0, Mathf.Min(costs.Length, 14)));
        Debug.Log("CITY SAIL done");
    }

    static System.Collections.IEnumerator Above(CityScene c, string folder)
    {
        var p = c.Plan;
        System.IO.Directory.CreateDirectory(folder);
        if (SkyInScene.Handed.Here) SkyInScene.Handed.ShiftHour(Mathf.Repeat(StandHourAsked - SkyInScene.Handed.Hour, 24f));
        HoldFair(SkyInScene.Handed.InScene);
        float waitDoors = GameClock.Time + 120f;
        while (GameClock.Time < waitDoors && (CityIndoorsShown.Instance == null || !CityIndoorsShown.Instance.Ready)) yield return null;
        var places = new List<(string name, Vector2 at)> { ("middle", p.centre), ("market", p.market) };
        if (p.wall != null && p.wall.gates.Count > 0)
        {
            var gate = p.wall.gates[0];
            foreach (var g in p.wall.gates) if (g.street != null && g.street.rank == RoadRank.Major) { gate = g; break; }
            places.Add(("gate", gate.at));
        }
        places.AddRange(AboveAt(CommandLine.Given, p.market));
        foreach (var (name, at) in places)
        {
            var inland = at - p.quay;
            if (inland.sqrMagnitude < 1f) inland = -p.seaward;
            inland.Normalize();
            var target = c.World(new Vector3(at.x, c.GroundLocal(at), at.y));
            foreach (var (view, back) in new[] { ("", AboveBack), ("-down", 0.5f) })
            {
                var e2 = at - inland * back;
                var eye = c.World(new Vector3(e2.x, c.GroundLocal(at) + AboveHigh, e2.y));
                var s = Sailor.Mine;
                if (s == null) yield break;
                s.Fly(true);
                var look = target - eye;
                s.Strand(eye - Vector3.up * s.standHeight, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
                s.TestLook(() => target);
                if (SkyInScene.Handed.Here) SkyInScene.Handed.ShiftHour(Mathf.Repeat(StandHourAsked - AboveSettle * 24f / (float)GameDay.Seconds - SkyInScene.Handed.Hour, 24f));
                float until = GameClock.Time + AboveSettle;
                while (GameClock.Time < until) yield return null;
                string file = System.IO.Path.Combine(folder, name + view + ".png");
                ScreenCapture.CaptureScreenshot(file);
                for (int k = 0; k < 5; k++) yield return null;
                Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY ABOVE {0}{1}: {2}, the eye {3:0.0} m over the ground at {4:0},{5:0}", name, view, file, AboveHigh, at.x, at.y));
            }
        }
        Debug.Log("CITY ABOVE done");
    }

    public static readonly ViewWeather AboveWeather = ViewWeather.Fair(2f, 0f);

    public static void HoldFair(Sky sky)
    {
        if (sky == null) return;
        int seed = sky.seed;
        sky.force = AboveWeather.sky;
        sky.held = (at, into) => AboveWeather.Hold(seed, at, into);
    }

    public static List<(string name, Vector2 at)> AboveAt(string[] args, Vector2 market)
    {
        var at = new List<(string, Vector2)>();
        int i = System.Array.IndexOf(args, AboveAtFlag);
        if (i < 0 || i + 1 >= args.Length) return at;
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        foreach (var one in args[i + 1].Split(';'))
        {
            var parts = one.Split('@');
            if (parts.Length != 2) continue;
            var xz = parts[1].Split(',');
            at.Add((parts[0], market + new Vector2(float.Parse(xz[0], inv), float.Parse(xz[1], inv))));
        }
        return at;
    }

    static System.Collections.IEnumerator Stands(CityScene c)
    {
        var p = c.Plan;
        float sea = SeaInScene.Handed.Level;
        if (SkyInScene.Handed.Here) SkyInScene.Handed.ShiftHour(Mathf.Repeat(StandHourAsked - SkyInScene.Handed.Hour, 24f));
        float waitPeople = GameClock.Time + 120f;
        while (GameClock.Time < waitPeople && (CityFaces.People == null || !CityFaces.People.Ready)) yield return null;
        while (GameClock.Time < waitPeople && (CityIndoorsShown.Instance == null || !CityIndoorsShown.Instance.Ready)) yield return null;
        if (CityScene.Weighs) Debug.Log("CITY WEIGHED with its people, doors and rooms, " + p.name + "'s meshes: " + CityWeighed.Of(c.transform) + "; " + CityWeighed.Memory());
        var main = p.Main ?? p.streets[0];
        var mp = main.way.points[main.way.points.Count / 2];
        var mp2 = main.way.points[Mathf.Min(main.way.points.Count - 1, main.way.points.Count / 2 + 3)];
        var e2 = p.quayEnd + p.seaward * 300f;
        var stands = new (string name, Vector3 eye, Vector3 at)[]
        {
            ("main street", c.World(new Vector3(mp.x, c.GroundLocal(new Vector2(mp.x, mp.z)) + 1.7f, mp.z)), c.World(new Vector3(mp2.x, c.GroundLocal(new Vector2(mp2.x, mp2.z)) + 1.7f, mp2.z))),
            ("the sea 300 m off", c.World(new Vector3(e2.x, sea + 4f, e2.y)), c.World(new Vector3(p.centre.x, sea + 10f, p.centre.y))),
            ("the market", c.World(new Vector3(p.market.x - (p.market - p.quay).normalized.x * p.marketRadius * 0.8f, c.GroundLocal(p.market - (p.market - p.quay).normalized * p.marketRadius * 0.8f) + 1.7f, p.market.y - (p.market - p.quay).normalized.y * p.marketRadius * 0.8f)), c.World(new Vector3(p.market.x, c.GroundLocal(p.market) + 1.2f, p.market.y))),
        };
        foreach (var (name, eye, at) in stands)
        {
            var s = Sailor.Mine;
            if (s == null) yield break;
            s.Fly(true);
            var look = at - eye;
            s.Strand(eye - Vector3.up * s.standHeight, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
            s.TestLook(() => at);
            float until = GameClock.Time + StandSettle;
            while (GameClock.Time < until) yield return null;
            var ms = new List<float>();
            Cost.WeighsGarbage = true;
            Cost.Report();
            int collectionsFrom = System.GC.CollectionCount(0), collectionsWas = collectionsFrom, counted = 0;
            long heapWas = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong(), made = 0L;
            until = GameClock.Time + StandFor;
            while (GameClock.Time < until)
            {
                yield return null;
                ms.Add(GameClock.FrameTookSeconds * 1000f);
                long heap = UnityEngine.Profiling.Profiler.GetMonoUsedSizeLong();
                int collections = System.GC.CollectionCount(0);
                if (collections == collectionsWas)
                {
                    made += System.Math.Max(0L, heap - heapWas);
                    counted++;
                }
                heapWas = heap;
                collectionsWas = collections;
            }
            ms.Sort();
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY STAND {0}: {1} frames in {2:0} s, the middle {3:0.0} ms ({4:0} fps), the 99th percentile {5:0.0} ms, the worst {6:0.0} ms, over 16.6 ms {7:0.0}%", name, ms.Count, StandFor, ms[ms.Count / 2], 1000f / ms[ms.Count / 2], ms[(int)(ms.Count * 0.99f)], ms[ms.Count - 1], 100f * ms.FindAll(x => x > 16.6f).Count / ms.Count));
            var rows = Cost.Report().Split('\n');
            Cost.WeighsGarbage = false;
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY STAND {0}'s heap: {1:0.0} KB of garbage a frame (the heap's growth over {2} frames with no collection), {3} collections in {4:0} s; {5}", name, made / 1024.0 / System.Math.Max(1, counted), counted, System.GC.CollectionCount(0) - collectionsFrom, StandFor, CityWeighed.Heap()));
            var people = c.People;
            if (people != null) Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY STAND {0}'s people at {1:0.0} h: {2} in view of {3} drawn ({4} near, {5} far), at most {6}", name, SkyInScene.Handed.Here ? SkyInScene.Handed.Hour : -1f, people.InView(Camera.main), people.shown, people.near, people.far, CityPeople.Most));
            Debug.Log("CITY STAND " + name + "'s costs: " + string.Join("\n", rows, 0, Mathf.Min(rows.Length, 15)));
        }
        Debug.Log("CITY STAND done");
    }

    public static int walkedIn, walkedInFailed;
    public static readonly List<string> walkedInSaid = new();
    public static bool walkingIn;
    public const float InReached = 0.3f, InDoorReached = 0.12f, InPast = 0.25f, InFor = 15f, PushFor = 2.5f, OutsideBy = 1.8f;

    public static System.Collections.IEnumerator WalkInto(CityScene c)
    {
        walkingIn = true;
        walkedIn = walkedInFailed = 0;
        walkedInSaid.Clear();
        var s = Sailor.Mine;
        var chosen = new Dictionary<string, int>();
        var doors = CityIndoorsShown.Instance;
        float wait = GameClock.Time + 180f;
        while (doors != null && !doors.Ready && GameClock.Time < wait) yield return null;
        int FirstDoorway(int ki)
        {
            var r = c.Blocks.kits[ki].recipe;
            if (doors == null || !doors.Ready || r.thresholds.Count == 0) return -1;
            var t0 = r.thresholds[0];
            foreach (var t in r.thresholds) if (t.lo.z < t0.lo.z) t0 = t;
            return doors.Indoors.DoorwayOf(ki, (t0.lo.x + t0.hi.x) * 0.5f);
        }
        for (int pass = 0; pass < 2; pass++)
        {
            var shutOnes = new HashSet<string>(chosen.Keys);
            for (int ki = 0; ki < c.Blocks.kits.Count; ki++)
            {
                var k = c.Blocks.kits[ki];
                if (!k.recipe.Walled || k.recipe.thresholds.Count == 0) continue;
                int dw = FirstDoorway(ki);
                if (dw >= 0 && doors.UnderNow(dw).Locked && !doors.Indoors.Open(dw, doors.UnderNow(dw))) continue;
                if (pass == 0 && dw >= 0 && doors.Indoors.Open(dw, doors.UnderNow(dw))) continue;
                string kind = k.recipe.type + (KitBlueprints.Has(k.recipe.type) ? " " + (k.recipe.variant.tall * 2 + k.recipe.variant.extra) : "");
                if (shutOnes.Contains(kind)) continue;
                float d = (new Vector2(k.corner.x, k.corner.z) - c.Plan.market).sqrMagnitude;
                if (!chosen.TryGetValue(kind, out var had) || d < (new Vector2(c.Blocks.kits[had].corner.x, c.Blocks.kits[had].corner.z) - c.Plan.market).sqrMagnitude) chosen[kind] = ki;
            }
        }
        foreach (var (kind, ki) in chosen)
        {
            if (s == null) break;
            if (onlyKinds != null && !onlyKinds.Contains(kind)) continue;
            var k = c.Blocks.kits[ki];
            var r = k.recipe;
            int doorway = FirstDoorway(ki);
            string opened = doorway < 0 ? "no leaf" : "";
            var front = new Vector2(-(k.turn * Vector3.forward).x, -(k.turn * Vector3.forward).z);
            Vector3 At(float x, float z)
            {
                var p = CityBlocks.Placed(r, k.corner, front, k.mirrored, x, z);
                return c.World(new Vector3(p.x, c.GroundLocal(p), p.y));
            }
            var all = new List<KitRoom>(r.thresholds);
            all.Sort((a, b) => a.lo.z.CompareTo(b.lo.z));
            var ways = new List<KitRoom> { all[0] };
            foreach (var w in all)
                if (w.lo.z > ways[ways.Count - 1].hi.z) ways.Add(w);
            var t = ways[0];
            float tx = (t.lo.x + t.hi.x) * 0.5f;
            var last = ways[ways.Count - 1];
            var big = r.rooms.Find(q => q.walled);
            float bestFrom = float.MaxValue;
            foreach (var q in r.rooms)
            {
                if (!q.walled) continue;
                float from = Off(q, (last.lo.x + last.hi.x) * 0.5f, last.hi.z) * 100f - (q.hi.x - q.lo.x) * (q.hi.z - q.lo.z);
                if (from < bestFrom) { bestFrom = from; big = q; }
            }
            var outside = At(tx, t.Face - OutsideBy);
            var steps = new List<(Vector3, string, Vector3)>();
            foreach (var w in ways) steps.Add((At((w.lo.x + w.hi.x) * 0.5f, w.hi.z + InPast), "the door", Vector3.zero));
            var inDoor = steps[steps.Count - 1].Item1;
            var stand = doors != null && doors.Ready ? doors.Indoors.StandIn(ki, big, new Vector3((last.lo.x + last.hi.x) * 0.5f, big.lo.y, last.hi.z + InPast)) : new Vector3((big.lo.x + big.hi.x) * 0.5f, 0f, (big.lo.z + big.hi.z) * 0.5f);
            var mid = At(stand.x, stand.z);
            float Past()
            {
                var f = s.transform.position - c.World(Vector3.zero);
                var d = new Vector2(f.x - k.corner.x, f.z - k.corner.z);
                var side = new Vector2(front.y, -front.x);
                float x = -Vector2.Dot(d, side), z = -Vector2.Dot(d, front);
                if (k.mirrored) x = r.frontage - x;
                float most = float.MaxValue;
                foreach (var q in r.rooms) most = Mathf.Min(most, Off(q, x, z));
                foreach (var q in r.thresholds) most = Mathf.Min(most, Off(q, x, z));
                return most;
            }
            s.TestMove(Vector2.zero);
            s.Fly(false);
            var look = mid - outside;
            s.Strand(outside, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
            float settle = GameClock.Time + 1f;
            while (GameClock.Time < settle) yield return null;
            if (doorway >= 0)
            {
                var before = At(tx, t.Face - BeforeTheDoor);
                s.TestLook(() => before + Vector3.up * 1.6f);
                s.TestMove(Vector2.up);
                float until = GameClock.Time + InFor;
                while (GameClock.Time < until && new Vector2(s.transform.position.x - before.x, s.transform.position.z - before.z).magnitude > InDoorReached) yield return null;
                s.TestMove(Vector2.zero);
                if (!doors.Indoors.Open(doorway, doors.UnderNow(doorway)))
                {
                    yield return PushByHand(doors, doorway);
                    opened = doors.OpenOf(doorway) ? string.Format(System.Globalization.CultureInfo.InvariantCulture, "its door opened by a hand to {0:0} degrees", doors.AngleOf(doorway)) : "its door NOT opened by a hand";
                }
                else opened = "its door already open";
            }
            bool ok = true;
            float past = 0f;
            string where = "";
            var room = doors != null && doors.Ready ? doors.Indoors.RoomOf(ki) : null;
            Vector3 plo = Vector3.zero, phi = Vector3.zero;
            string piece = null;
            float inside = float.MinValue;
            if (room != null && room.solid.Count > 0)
            {
                float near2 = float.MaxValue;
                foreach (var q in room.solid)
                {
                    var qm = (q.lo + q.hi) * 0.5f;
                    float dd = new Vector2(qm.x - stand.x, qm.z - stand.z).sqrMagnitude;
                    if (dd < near2) { near2 = dd; (plo, phi, piece) = q; }
                }
            }
            steps.Add((mid, "the room's middle", Vector3.zero));
            if (piece != null) steps.Add((mid, "a piece", At((plo.x + phi.x) * 0.5f, (plo.z + phi.z) * 0.5f) - mid));
            steps.AddRange(new (Vector3, string, Vector3)[] { (mid, "the back wall", (mid - outside).normalized * 20f), (mid, "a side wall", Vector3.Cross(Vector3.up, mid - outside).normalized * 20f), (mid, "the other side wall", -Vector3.Cross(Vector3.up, mid - outside).normalized * 20f), (inDoor, "the door", Vector3.zero) });
            for (int w = ways.Count - 2; w >= 0; w--) steps.Add((At((ways[w].lo.x + ways[w].hi.x) * 0.5f, ways[w].hi.z + InPast), "the door", Vector3.zero));
            steps.Add((At(tx, (t.Face + t.hi.z) * 0.5f), "the doorway", Vector3.zero));
            steps.Add((outside, "outside", Vector3.zero));
            foreach (var (to, name, push) in steps)
            {
                var target = to + push;
                s.TestLook(() => target + Vector3.up * 1.6f);
                s.TestMove(Vector2.up);
                float until = GameClock.Time + (push != Vector3.zero ? PushFor : InFor);
                bool got = push != Vector3.zero;
                while (GameClock.Time < until)
                {
                    yield return null;
                    if (name != "outside" && name != "the door" && name != "the doorway") past = Mathf.Max(past, Past());
                    if (name == "a piece")
                    {
                        var f2 = s.transform.position - c.World(Vector3.zero);
                        var d2 = new Vector2(f2.x - k.corner.x, f2.z - k.corner.z);
                        var side2 = new Vector2(front.y, -front.x);
                        float x2 = -Vector2.Dot(d2, side2), z2 = -Vector2.Dot(d2, front);
                        if (k.mirrored) x2 = r.frontage - x2;
                        inside = Mathf.Max(inside, Mathf.Min(Mathf.Min(x2 - plo.x, phi.x - x2), Mathf.Min(z2 - plo.z, phi.z - z2)));
                    }
                    var f = s.transform.position;
                    if (push == Vector3.zero && new Vector2(f.x - to.x, f.z - to.z).magnitude < (name == "the room's middle" || name == "outside" ? InReached : InDoorReached)) { got = true; break; }
                }
                s.TestMove(Vector2.zero);
                if (push != Vector3.zero)
                {
                    s.TestLook(() => mid + Vector3.up * 1.6f);
                    s.TestMove(Vector2.up);
                    float back = GameClock.Time + InFor;
                    while (GameClock.Time < back && new Vector2(s.transform.position.x - mid.x, s.transform.position.z - mid.z).magnitude >= InReached) yield return null;
                    s.TestMove(Vector2.zero);
                }
                if (!got)
                {
                    ok = false;
                    var f = s.transform.position - c.World(Vector3.zero);
                    var d = new Vector2(f.x - k.corner.x, f.z - k.corner.z);
                    var side = new Vector2(front.y, -front.x);
                    float x = -Vector2.Dot(d, side), z = -Vector2.Dot(d, front);
                    if (k.mirrored) x = r.frontage - x;
                    where = string.Format(System.Globalization.CultureInfo.InvariantCulture, "stuck before {0} at ({1:0.00}, {2:0.00}) in its plot, feet {3:0.00} m over its floor, the door's threshold from {4:0.00} to {5:0.00}, across {7:0.00} to {8:0.00}; {6}", name, x, z, f.y - k.corner.y, t.lo.z, t.hi.z, Ahead(s, target), t.lo.x, t.hi.x);
                    break;
                }
            }
            string kept = piece == null ? "" : inside == float.MinValue ? "; its " + piece + " not reached" : string.Format(System.Globalization.CultureInfo.InvariantCulture, "; walked into its {0}: {1}", piece, inside > PieceIn ? string.Format(System.Globalization.CultureInfo.InvariantCulture, "INTO it {0:0.00} m", inside) : string.Format(System.Globalization.CultureInfo.InvariantCulture, "held {0:0.00} m off it", -inside));
            if (piece != null && inside > PieceIn) ok = false;
            if (past > PastMost)
            {
                ok = false;
                where = string.Format(System.Globalization.CultureInfo.InvariantCulture, "through a wall ({0:0.00} m past it)", past);
            }
            walkedIn++;
            if (!ok) walkedInFailed++;
            var line = string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY WALK IN {0}: {1}; {2:0.00} m past its walls at most; its floor {3:0.00} m over the ground before its door; {4}; {5} solid pieces in its room", kind, (ok ? "in, held by its walls, out" : where) + kept, past, k.corner.y + t.lo.y - c.GroundLocal(CityBlocks.Placed(r, k.corner, front, k.mirrored, tx, t.Face - 0.3f)), opened, doors != null && doors.Ready && doors.Indoors.RoomOf(ki) != null ? doors.Indoors.RoomOf(ki).solid.Count : 0);
            walkedInSaid.Add(line);
            Debug.Log(line);
        }
        if (doors != null && doors.Ready && s != null) yield return TryLocked(c, doors);
        s?.TestLook(() => null);
        s?.TestMove(Vector2.zero);
        Debug.Log(string.Format("CITY WALK IN done: {0} walked, {1} failed", walkedIn, walkedInFailed));
        walkingIn = false;
    }

    static string Ahead(Sailor s, Vector3 target)
    {
        var feet = s.transform.position;
        var way = new Vector3(target.x - feet.x, 0f, target.z - feet.z).normalized;
        var said = new List<string>();
        foreach (var h in Physics.SphereCastAll(feet + Vector3.up * s.standHeight, Sailor.AfootRound, way, 0.5f, ~0, QueryTriggerInteraction.Ignore))
            said.Add(string.Format(System.Globalization.CultureInfo.InvariantCulture, "at the eyes {0}/{1} {2:0.00} m", h.collider.transform.parent != null ? h.collider.transform.parent.name : "", h.collider.name, h.distance));
        if (Physics.Raycast(feet + way * 0.1f + Vector3.up * 3f, Vector3.down, out var g, 6f, ~0, QueryTriggerInteraction.Ignore))
            said.Add(string.Format(System.Globalization.CultureInfo.InvariantCulture, "the ground 0.1 m ahead {0}/{1} {2:0.00} m over the feet", g.collider.transform.parent != null ? g.collider.transform.parent.name : "", g.collider.name, g.point.y - feet.y));
        return string.Join("; ", said);
    }

    public const float PastMost = 0.1f, PieceIn = 0.05f, BeforeTheDoor = 0.8f, PushedFor = 3f, LockedFor = 4f, ClearWithin = 4f;

    public static System.Collections.IEnumerator PushByHand(CityIndoorsShown doors, int doorway)
    {
        var s = Sailor.Mine;
        var leaf = doors.LeafOf(doorway);
        if (s == null || leaf == null) yield break;
        var at = leaf.bounds.center;
        s.TestLook(() => at);
        float until = GameClock.Time + 0.4f;
        while (GameClock.Time < until) yield return null;
        string inTheWay = InTheWay(s, leaf);
        if (inTheWay != null)
        {
            float blockedFrom = GameClock.Time;
            until = GameClock.Time + ClearWithin;
            while (GameClock.Time < until && InTheWay(s, leaf) != null) yield return null;
            string still = InTheWay(s, leaf);
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY WALK door {0}: the hand's way to it {1}, {2}", doorway, inTheWay, still == null ? $"clear after {GameClock.Time - blockedFrom:0.0} s" : $"still {still} after {ClearWithin:0} s"));
        }
        s.TestClose(true);
        yield return null;
        yield return null;
        s.TestClose(false);
        until = GameClock.Time + PushedFor;
        while (GameClock.Time < until && doors.OpenOf(doorway) && doors.AngleOf(doorway) < doors.Indoors.doorways[doorway].leaves[0].opens - 1f) yield return null;
        if (!doors.OpenOf(doorway))
        {
            until = GameClock.Time + 0.6f;
            while (GameClock.Time < until) yield return null;
        }
    }

    static string InTheWay(Sailor s, Collider leaf)
    {
        var cam = Camera.main;
        if (cam == null) return "seen by no camera";
        float reach = s.ArmsReach + CityIndoorsShown.ReachOver;
        if (!Physics.Raycast(cam.transform.position, cam.transform.forward, out var hit, reach, ~0, QueryTriggerInteraction.Ignore))
            return string.Format(System.Globalization.CultureInfo.InvariantCulture, "out of reach ({0:0.00} m to the leaf, the hand reaches {1:0.00} m)", Vector3.Distance(cam.transform.position, leaf.ClosestPoint(cam.transform.position)), reach);
        if (hit.collider == leaf) return null;
        return string.Format(System.Globalization.CultureInfo.InvariantCulture, "blocked by {0} at {1:0.00} m", hit.collider.name, hit.distance);
    }

    public static string lockedTried = "";
    public static HashSet<string> onlyKinds;

    static System.Collections.IEnumerator TryLocked(CityScene c, CityIndoorsShown doors)
    {
        var s = Sailor.Mine;
        int best = -1;
        float near = float.MaxValue;
        foreach (var d in doors.Indoors.doorways)
        {
            var r = doors.Indoors.kits[d.kit].recipe;
            if (r.type != "rib house" || !doors.UnderNow(d.index).Locked || doors.Indoors.Open(d.index, doors.UnderNow(d.index))) continue;
            float dd = (d.at - c.Plan.market).sqrMagnitude;
            if (dd < near)
            {
                near = dd;
                best = d.index;
            }
        }
        if (best < 0)
        {
            lockedTried = "CITY WALK IN a locked door: none locked now";
            Debug.Log(lockedTried);
            yield break;
        }
        var w = doors.Indoors.doorways[best];
        var kit = doors.Indoors.kits[w.kit];
        var outside = doors.DoorwayWorld(best, OutsideBy);
        var before = doors.DoorwayWorld(best, BeforeTheDoor);
        var inside = doors.DoorwayWorld(best, -2f);
        s.Fly(false);
        var look = before - outside;
        s.Strand(outside, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
        float until = GameClock.Time + 1f;
        while (GameClock.Time < until) yield return null;
        s.TestLook(() => before + Vector3.up * 1.6f);
        s.TestMove(Vector2.up);
        until = GameClock.Time + InFor;
        while (GameClock.Time < until && new Vector2(s.transform.position.x - before.x, s.transform.position.z - before.z).magnitude > InDoorReached * 2f) yield return null;
        s.TestMove(Vector2.zero);
        int rattles = doors.Rattles;
        yield return PushByHand(doors, best);
        bool rattled = doors.Rattles > rattles;
        s.TestLook(() => inside + Vector3.up * 1.6f);
        s.TestMove(Vector2.up);
        until = GameClock.Time + LockedFor;
        float deepest = float.MaxValue;
        while (GameClock.Time < until)
        {
            yield return null;
            var local = kit.Local(s.transform.position - c.World(Vector3.zero));
            deepest = Mathf.Min(deepest, w.face - local.z);
        }
        s.TestMove(Vector2.zero);
        bool held = deepest > -0.05f;
        lockedTried = string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY WALK IN a locked door ({0}, {1}): pushed by a hand, {2}; walked into for {3:0} s, {4} (the feet {5:0.00} m before its face at the nearest)", kit.recipe.type, doors.UnderNow(best), rattled ? "it rattled and stayed shut" : "it did NOT rattle", LockedFor, held ? "not passed" : "PASSED", deepest);
        if (!rattled || !held) walkedInFailed++;
        walkedInSaid.Add(lockedTried);
        Debug.Log(lockedTried);
    }

    static float Off(KitRoom q, float x, float z)
    {
        float ux = Mathf.Max(0f, Mathf.Max(q.lo.x - x, x - q.hi.x)), uz = Mathf.Max(0f, Mathf.Max(q.lo.z - z, z - q.hi.z));
        return Mathf.Sqrt(ux * ux + uz * uz);
    }

    public static CityWalk Begin(List<Vector3> way)
    {
        if (Current != null) Destroy(Current.gameObject);
        var go = new GameObject("City walk");
        Current = go.AddComponent<CityWalk>();
        Current.way = way;
        return Current;
    }

    public static CityWalk Logged(List<Vector3> way)
    {
        var walk = Begin(way);
        walk.logs = true;
        return walk;
    }

    void OnDestroy()
    {
        if (Current == this) Current = null;
        var s = Sailor.Mine;
        if (s != null)
        {
            s.TestMove(Vector2.zero);
            s.TestLook(() => null);
        }
    }

    void Update()
    {
        using var cost = Cost.Of("CityWalk.Update");
        var s = Sailor.Mine;
        var city = CityScene.Instance;
        if (s == null || city == null || Done || Stuck || way.Count == 0) return;
        var feet = s.transform.position;
        if (!begun)
        {
            begun = true;
            last = anchor = feet;
            anchorSince = GameClock.Time;
        }
        var flat = new Vector2(feet.x - last.x, feet.z - last.z);
        walked += flat.magnitude;
        seconds += GameClock.Step;
        last = feet;
        while (next < way.Count && new Vector2(way[next].x - feet.x, way[next].z - feet.z).magnitude < reach) next++;
        if (next >= way.Count)
        {
            Done = true;
            s.TestMove(Vector2.zero);
            if (logs) Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY WALK reached the end: {0:0} m walked, off the streets {1} of {2} half-seconds, in the water {3}; the slowest frame since arriving: {4}; frames over 16.6 ms since the start {5}", walked, offStreet, samples, wet, city.SlowestSince, city.FramesOver));
            return;
        }
        var target = way[next];
        s.TestLook(() => target + Vector3.up * 1.6f);
        s.TestMove(Vector2.up);
        if (GameClock.Reached(nextSample))
        {
            nextSample = GameClock.Next(SampleEvery);
            samples++;
            if (s.Swimming) wet++;
            var isle = IslandOf(city);
            if (isle == null || isle.bare == null || !isle.bare(new Vector2(feet.x - city.Centre.x, feet.z - city.Centre.y))) offStreet++;
        }
        if ((feet - anchor).magnitude > StuckUnder)
        {
            anchor = feet;
            anchorSince = GameClock.Time;
        }
        else if (GameClock.Time - anchorSince > StuckFor)
        {
            Stuck = true;
            StuckAt = feet;
            s.TestMove(Vector2.zero);
            if (logs) Debug.Log("CITY WALK stuck at " + feet + " after " + walked.ToString("0") + " m, before point " + next + " of " + way.Count + " at " + target + ": " + Ahead(s, target));
        }
    }
}
