using System.Collections.Generic;
using UnityEngine;

// A scripted walk through the city in its own scene (C38; tools/measure/city/city.mjs --walk): the player walks a list of points on the ground (the core's route, CityNetwork.Route), looking at the next and moving ahead until within Reached of it; counts the metres walked over the ground, the samples off the streets (not on the city's bare ground, IslandPlan.bare: CityBare) and in the water (swimming), and stops as stuck when it has moved under StuckUnder in StuckFor seconds. A game started with -city-walk walks the city's route (RouteOf: from the quay by the core's route to the place farthest from the market and on to the place farthest from that) once it has arrived, and logs the end with the slowest frame since arriving (CITY WALK). One started with -city-stand instead stands (flown), at noon (StandHour) once the city's people are made, on the main street's middle, 300 m off the quay's end and in the market, StandFor seconds each after StandSettle, and logs each one's frames and its people in view (CITY STAND); one started with -city-walk-street walks the route's first StreetMetres to a street and then says every SaysEvery where it stands and where it sees each other player (CITY STREET; tools/make/net.mjs's citywalk, two players walking to the same street); WalkInto (C59; city.mjs --walk-in) walks into one of each kind made to be entered nearest the market (a rib house by each form) from OutsideBy before its door, through the door to its room's middle, against its back and side walls for PushFor each and out again, as a player's own feet go, and logs each (CITY WALK IN): stuck before a mark, or through a wall (the feet more than PastMost outside its rooms and thresholds); one started with -city-sail carries the raft, the player aboard, once round the island SailOff past its ground at SailSpeed, looking at the city, and logs the frames (CITY SAIL).
public class CityWalk : MonoBehaviour
{
    public const float Reached = 1.6f, StuckFor = 6f, StuckUnder = 0.5f, SampleEvery = 0.5f;

    public static CityWalk Current { get; private set; }

    public List<Vector3> way = new();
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
        var args = System.Environment.GetCommandLineArgs();
        if (System.Array.IndexOf(args, Flag) < 0 && System.Array.IndexOf(args, StandFlag) < 0 && System.Array.IndexOf(args, SailFlag) < 0 && System.Array.IndexOf(args, StreetFlag) < 0) return;
        CityScene.Ready -= OnReady;
        CityScene.Ready += OnReady;
    }

    public const string StandFlag = "-city-stand";
    public const float StandHour = 12f;
    public const float StandFor = 20f, StandSettle = 5f, SailOff = 200f, SailSpeed = 12f;
    public const string SailFlag = "-city-sail";
    public const string StreetFlag = "-city-walk-street";
    public const float StreetMetres = 300f, SaysEvery = 2f;

    static void OnReady(CityScene city)
    {
        if (!city.Arrived || Current != null) return;
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), SailFlag) >= 0)
        {
            Begin(new List<Vector3>()).StartCoroutine(SailRound(city));
            return;
        }
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), StandFlag) >= 0)
        {
            Begin(new List<Vector3>()).StartCoroutine(Stands(city));
            return;
        }
        if (System.Array.IndexOf(System.Environment.GetCommandLineArgs(), StreetFlag) >= 0)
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
            foreach (var n in NetSailor.All)
                if (n != null && !n.IsOwner) sb.AppendFormat(System.Globalization.CultureInfo.InvariantCulture, "; another at ({0:0.00}, {1:0.00}) on {2}", n.Feet.x, n.Feet.z, StreetAt(c, n.Feet));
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
        foreach (var r in route) way.Add(c.World(new Vector3(r.x, c.GroundLocal(r), r.y)));
        return way;
    }

    bool logs;

    static System.Collections.IEnumerator SailRound(CityScene c)
    {
        var raft = CityBoats.Raft;
        var s = Sailor.Mine;
        if (raft == null || s == null) yield break;
        float sea = Sea.Instance != null ? Sea.Instance.level : 0f;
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

    static System.Collections.IEnumerator Stands(CityScene c)
    {
        var p = c.Plan;
        float sea = Sea.Instance != null ? Sea.Instance.level : 0f;
        if (Sky.Instance != null) Sky.Instance.ShiftHour(Mathf.Repeat(StandHour - Sky.Instance.hour, 24f));
        float waitPeople = GameClock.Time + 120f;
        while (GameClock.Time < waitPeople && (CityFaces.People == null || !CityFaces.People.Ready)) yield return null;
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
            Cost.Report();
            until = GameClock.Time + StandFor;
            while (GameClock.Time < until)
            {
                yield return null;
                ms.Add(GameClock.FrameTookSeconds * 1000f);
            }
            ms.Sort();
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY STAND {0}: {1} frames in {2:0} s, the middle {3:0.0} ms ({4:0} fps), the 99th percentile {5:0.0} ms, the worst {6:0.0} ms, over 16.6 ms {7:0.0}%", name, ms.Count, StandFor, ms[ms.Count / 2], 1000f / ms[ms.Count / 2], ms[(int)(ms.Count * 0.99f)], ms[ms.Count - 1], 100f * ms.FindAll(x => x > 16.6f).Count / ms.Count));
            var rows = Cost.Report().Split('\n');
            var people = c.People;
            if (people != null) Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY STAND {0}'s people at {1:0.0} h: {2} in view of {3} drawn ({4} near, {5} far), at most {6}", name, Sky.Instance != null ? Sky.Instance.hour : -1f, people.InView(Camera.main), people.shown, people.near, people.far, CityPeople.Most));
            Debug.Log("CITY STAND " + name + "'s costs: " + string.Join("\n", rows, 0, Mathf.Min(rows.Length, 14)));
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
        var chosen = new Dictionary<string, CityBlocks.Laid>();
        float near = float.MaxValue;
        foreach (var k in c.Blocks.kits)
        {
            if (!k.recipe.Walled || k.recipe.thresholds.Count == 0) continue;
            string kind = k.recipe.type + (KitBlueprints.Has(k.recipe.type) ? " " + (k.recipe.variant.tall * 2 + k.recipe.variant.extra) : "");
            float d = (new Vector2(k.corner.x, k.corner.z) - c.Plan.market).sqrMagnitude;
            if (!chosen.TryGetValue(kind, out var had) || d < (new Vector2(had.corner.x, had.corner.z) - c.Plan.market).sqrMagnitude) chosen[kind] = k;
            near = Mathf.Min(near, d);
        }
        foreach (var (kind, k) in chosen)
        {
            if (s == null) break;
            var r = k.recipe;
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
            var mid = At(big.Middle.x, big.Middle.z);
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
            bool ok = true;
            float past = 0f;
            string where = "";
            steps.AddRange(new (Vector3, string, Vector3)[] { (mid, "the room's middle", Vector3.zero), (mid, "the back wall", (mid - outside).normalized * 20f), (mid, "a side wall", Vector3.Cross(Vector3.up, mid - outside).normalized * 20f), (mid, "the other side wall", -Vector3.Cross(Vector3.up, mid - outside).normalized * 20f), (inDoor, "the door", Vector3.zero) });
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
                    where = string.Format(System.Globalization.CultureInfo.InvariantCulture, "stuck before {0} at ({1:0.00}, {2:0.00}) in its plot, feet {3:0.00} m over its floor, the door's threshold from {4:0.00} to {5:0.00}", name, x, z, f.y - k.corner.y, t.lo.z, t.hi.z);
                    break;
                }
            }
            if (past > PastMost)
            {
                ok = false;
                where = string.Format(System.Globalization.CultureInfo.InvariantCulture, "through a wall ({0:0.00} m past it)", past);
            }
            walkedIn++;
            if (!ok) walkedInFailed++;
            var line = string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY WALK IN {0}: {1}; {2:0.00} m past its walls at most; its floor {3:0.00} m over the ground before its door", kind, ok ? "in, held by its walls, out" : where, past, k.corner.y + t.lo.y - c.GroundLocal(CityBlocks.Placed(r, k.corner, front, k.mirrored, tx, t.Face - 0.3f)));
            walkedInSaid.Add(line);
            Debug.Log(line);
        }
        s?.TestLook(() => null);
        s?.TestMove(Vector2.zero);
        Debug.Log(string.Format("CITY WALK IN done: {0} walked, {1} failed", walkedIn, walkedInFailed));
        walkingIn = false;
    }

    public const float PastMost = 0.1f;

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
        while (next < way.Count && new Vector2(way[next].x - feet.x, way[next].z - feet.z).magnitude < Reached) next++;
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
            if (logs) Debug.Log("CITY WALK stuck at " + feet + " after " + walked.ToString("0") + " m");
        }
    }
}
