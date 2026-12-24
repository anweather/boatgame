using System.Collections.Generic;
using UnityEngine;

// The city's doors and furnished rooms measured (C64; tools/measure/city/doors.mjs and tools/make/net.mjs's citydoors): LookIn opens a building's first doorway and gives an eye in its inner end looking at the place to stand in its room (a room pictured from its door); Film, at FilmHour, walks LanePoints of the lane with the most houses as a player's own feet go, then the walk-in's own way (CityWalk.WalkInto) into FilmedKinds (a kelp hut, a low rib house, a tall one with its back room, the oil seller): each door opened by hand, in, against its walls and its nearest solid piece, out, and last a locked door pushed and walked into, logging each (CITY FILM); C66: then, at DuskHour, into a tall rib house (DuskKinds), and last the lane looked down from where the film's walk began with every other doorway along it opened (DownTheLane: the far ones dark, the near ones open); a game started with -city-doors-test (two machines) has the crew member open the nearest home door to the market that is shut and unlocked by hand at a shared moment, each machine saying every SaysEvery what it sees of that door (CITY DOOR TEST), and the host, watching for ReachWatched, how near the crew member's hand as it shows it came to the middle of the leaf pushed (C69: the hand seen by the other player), beside CityIndoorsShown's CITY DOORS lines.
public static class CityDoorsFilm
{
    static readonly ISky theSky = SkyInScene.Handed;

    public const int LanePoints = 8;
    public const string TestFlag = "-city-doors-test", FilmFlag = "-city-doors-film";
    public const float ReachWatched = 12f;
    public static readonly string[] DuskKinds = { "rib house 1" };
    public const float DuskHour = 18.6f, LaneDoorsWithin = 12f, LaneLookFor = 6f, LaneLooksAlong = 60f;
    public const float FilmHour = 10.5f, StuckUnder = 0.3f, StuckFor = 3f, Settles = 0.5f;
    public const float Before = 5f, Reach = 0.25f, WalkFor = 15f, LookFor = 1.2f, SaysEvery = 2f, TestAfter = 40f, InTheDoor = 0.25f;

    public static string said = "";
    public static bool filming;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Listen()
    {
        var args = CommandLine.Given;
        if (System.Array.IndexOf(args, TestFlag) < 0 && System.Array.IndexOf(args, FilmFlag) < 0) return;
        CityScene.Ready -= OnReady;
        CityScene.Ready += OnReady;
    }

    static bool begun;

    static void OnReady(CityScene c)
    {
        if (!c.Arrived || begun) return;
        begun = true;
        if (CommandLine.Has(FilmFlag)) CityWalk.Begin(new List<Vector3>()).StartCoroutine(Timed(c));
        else CityWalk.Begin(new List<Vector3>()).StartCoroutine(TwoPlayers(c));
    }

    public static int FirstDoorway(CityScene c, int kit)
    {
        var doors = CityIndoorsShown.Instance;
        KitRecipe r = c.Blocks.kits[kit].recipe;
        if (doors == null || !doors.Ready || r.thresholds.Count == 0) return -1;
        var t0 = r.thresholds[0];
        foreach (var t in r.thresholds) if (t.lo.z < t0.lo.z) t0 = t;
        return doors.Indoors.DoorwayOf(kit, (t0.lo.x + t0.hi.x) * 0.5f);
    }

    public static Vector3 StandIn(CityScene c, int kit)
    {
        var doors = CityIndoorsShown.Instance;
        var k = c.Blocks.kits[kit];
        KitRoom big = k.recipe.rooms.Find(q => q.walled);
        float most = 0f;
        foreach (var q in k.recipe.rooms)
            if (q.walled && (q.hi.x - q.lo.x) * (q.hi.z - q.lo.z) > most)
            {
                most = (q.hi.x - q.lo.x) * (q.hi.z - q.lo.z);
                big = q;
            }
        int dw = FirstDoorway(c, kit);
        float mx = dw >= 0 ? doors.Indoors.doorways[dw].middle : (big.lo.x + big.hi.x) * 0.5f, inner = big.lo.z;
        foreach (var t in k.recipe.thresholds)
            if (mx > t.lo.x - 0.1f && mx < t.hi.x + 0.1f) inner = Mathf.Max(inner, t.hi.z + CityWalk.InPast);
        var at = doors.Indoors.StandIn(kit, big, new Vector3(mx, big.lo.y, inner));
        var p = CityBlocks.Placed(k.recipe, k.corner, new Vector2(-(k.turn * Vector3.forward).x, -(k.turn * Vector3.forward).z), k.mirrored, at.x, at.z);
        return c.World(new Vector3(p.x, k.corner.y + at.y, p.y));
    }

    public static Vector3 InTheDoorway(CityScene c, int kit, int doorway)
    {
        var w = CityIndoorsShown.Instance.Indoors.doorways[doorway];
        var k = c.Blocks.kits[kit];
        float inner = w.face + InTheDoor, floor = k.recipe.rooms.Count > 0 ? k.recipe.rooms[0].lo.y : 0f;
        foreach (var t in k.recipe.thresholds)
            if (w.middle > t.lo.x - 0.1f && w.middle < t.hi.x + 0.1f) inner = Mathf.Max(inner, t.hi.z - InTheDoor);
        var e = CityBlocks.Placed(k.recipe, k.corner, new Vector2(-(k.turn * Vector3.forward).x, -(k.turn * Vector3.forward).z), k.mirrored, w.middle, inner);
        return c.World(new Vector3(e.x, k.corner.y + floor, e.y));
    }

    public static string LookIn(CityScene c, int kit, out Vector3 eye, out Vector3 at)
    {
        var doors = CityIndoorsShown.Instance;
        int d = FirstDoorway(c, kit);
        eye = at = Vector3.zero;
        if (d < 0) return "no doorway";
        var now = doors.UnderNow(d);
        doors.Indoors.Swung(d, true, CityIndoors.Code(now));
        eye = InTheDoorway(c, kit, d) + Vector3.up * 1.6f;
        at = StandIn(c, kit) + Vector3.up * 0.7f;
        var room = doors.Indoors.RoomOf(kit);
        return string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} ({1}{2}): {3}, its door {4}", c.Blocks.kits[kit].recipe.type, room != null ? room.furnished.layout : "not furnished", room != null && room.furnished.mirrored ? ", the other hand" : "", room != null ? room.furnished.Pieces : "", now);
    }

    static bool reached;

    static System.Collections.IEnumerator WalkTo(Vector3 to, float reach = Reach, float within = WalkFor)
    {
        var s = Sailor.Mine;
        s.TestLook(() => to + Vector3.up * 1.6f);
        s.TestMove(Vector2.up);
        float until = GameClock.Time + within, since = GameClock.Time;
        var anchor = s.transform.position;
        reached = false;
        while (GameClock.Time < until)
        {
            if (new Vector2(s.transform.position.x - to.x, s.transform.position.z - to.z).magnitude <= reach)
            {
                reached = true;
                break;
            }
            if ((s.transform.position - anchor).magnitude > StuckUnder)
            {
                anchor = s.transform.position;
                since = GameClock.Time;
            }
            else if (GameClock.Time - since > StuckFor) break;
            yield return null;
        }
        s.TestMove(Vector2.zero);
    }

    static void Cut(Vector3 to, Vector3 facing)
    {
        var s = Sailor.Mine;
        var look = facing - to;
        s.Strand(to, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
        cuts++;
    }

    static int cuts;

    static void Hour(float h)
    {
        if (theSky.Here) theSky.ShiftHour(Mathf.Repeat(h - theSky.Hour, 24f));
    }

    static System.Collections.IEnumerator WalkLane(CityScene c, CityStreet lane, Vector2 to)
    {
        var s = Sailor.Mine;
        var here = new Vector2(s.transform.position.x - c.Centre.x, s.transform.position.z - c.Centre.y);
        int from = NearestPoint(lane, here), end = NearestPoint(lane, to), step = end >= from ? 1 : -1;
        for (int i = from; i != end + step; i += step)
        {
            var q = lane.way.points[i];
            var at = c.World(new Vector3(q.x, c.GroundLocal(new Vector2(q.x, q.z)), q.z));
            yield return WalkTo(at, 0.9f, 30f);
            if (reached) continue;
            var last = lane.way.points[end];
            var stop = c.World(new Vector3(last.x, c.GroundLocal(new Vector2(last.x, last.z)), last.z));
            Cut(stop, stop + (stop - at));
            yield break;
        }
    }

    static int NearestPoint(CityStreet lane, Vector2 near)
    {
        int best = 0;
        float most = float.MaxValue;
        for (int i = 0; i < lane.way.points.Count; i++)
        {
            float d = (new Vector2(lane.way.points[i].x, lane.way.points[i].z) - near).sqrMagnitude;
            if (d < most)
            {
                most = d;
                best = i;
            }
        }
        return best;
    }

    static void Say(string line)
    {
        said += line + " ~ ";
        Debug.Log("CITY FILM " + line);
    }

    public static CityStreet HouseLane(CityPlan p)
    {
        CityStreet lane = null;
        int most = -1;
        foreach (var st in p.streets)
        {
            if (st.rank != RoadRank.Lane || st.way.points.Count < 6) continue;
            int n = 0;
            foreach (var pl in p.plots)
            {
                if (pl.type.role != BuildingRole.House && pl.type.role != BuildingRole.PoorHouse) continue;
                foreach (var q in st.way.points)
                    if ((new Vector2(q.x, q.z) - pl.at).sqrMagnitude < 144f)
                    {
                        n++;
                        break;
                    }
            }
            if (n > most)
            {
                most = n;
                lane = st;
            }
        }
        return lane;
    }

    public static readonly string[] FilmedKinds = { "kelp hut 0", "rib house 0", "rib house 3", "oil seller" };

    public static System.Collections.IEnumerator Film(CityScene c)
    {
        filming = true;
        said = "";
        cuts = 0;
        Hour(FilmHour);
        var s = Sailor.Mine;
        var lane = HouseLane(c.Plan);
        int from = Mathf.Max(0, lane.way.points.Count / 2 - LanePoints);
        var q = lane.way.points[from];
        var start = c.World(new Vector3(q.x, c.GroundLocal(new Vector2(q.x, q.z)), q.z));
        var end = lane.way.points[Mathf.Min(lane.way.points.Count - 1, from + LanePoints)];
        s.Fly(false);
        Cut(start, c.World(new Vector3(end.x, 0f, end.z)));
        float settle = GameClock.Time + 1f;
        while (GameClock.Time < settle) yield return null;
        yield return WalkLane(c, lane, new Vector2(end.x, end.z));
        Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "walked {0} along {1}", lane.name, cuts == 0 ? "without a cut" : "with a cut"));
        Hour(FilmHour);
        CityWalk.onlyKinds = new HashSet<string>(FilmedKinds);
        yield return CityWalk.WalkInto(c);
        CityWalk.onlyKinds = null;
        foreach (var line in CityWalk.walkedInSaid) Say(line);
        Hour(DuskHour);
        CityWalk.onlyKinds = new HashSet<string>(DuskKinds);
        yield return CityWalk.WalkInto(c);
        CityWalk.onlyKinds = null;
        foreach (var line in CityWalk.walkedInSaid) Say("at dusk: " + line);
        Hour(FilmHour);
        yield return DownTheLane(c, lane);
        s.TestLook(() => null);
        s.TestMove(Vector2.zero);
        filming = false;
    }

    static System.Collections.IEnumerator DownTheLane(CityScene c, CityStreet lane)
    {
        var doors = CityIndoorsShown.Instance;
        var s = Sailor.Mine;
        int start = Mathf.Max(0, lane.way.points.Count / 2 - LanePoints);
        var a = lane.way.points[start];
        var b = lane.way.points[lane.way.points.Count - 1];
        for (int i = start; i < lane.way.points.Count; i++)
            if ((new Vector2(lane.way.points[i].x - a.x, lane.way.points[i].z - a.z)).magnitude >= LaneLooksAlong)
            {
                b = lane.way.points[i];
                break;
            }
        var from = c.World(new Vector3(a.x, c.GroundLocal(new Vector2(a.x, a.z)), a.z));
        var to = c.World(new Vector3(b.x, c.GroundLocal(new Vector2(b.x, b.z)), b.z));
        int opened = 0;
        foreach (var d in doors.Indoors.doorways)
        {
            if (d.store || d.index % 2 != 0) continue;
            foreach (var q in lane.way.points)
                if ((new Vector2(q.x, q.z) - d.at).sqrMagnitude < LaneDoorsWithin * LaneDoorsWithin)
                {
                    doors.Indoors.Swung(d.index, true, CityIndoors.Code(doors.UnderNow(d.index)));
                    opened++;
                    break;
                }
        }
        Cut(from, to);
        s.TestLook(() => to + Vector3.up * 1.4f);
        float until = GameClock.Time + LaneLookFor;
        while (GameClock.Time < until) yield return null;
        Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "looked down {0} from where the walk began, {1:0} m along it, {2} doorways along it opened", lane.name, (to - from).magnitude, opened));
    }

    static System.Collections.IEnumerator Timed(CityScene c)
    {
        float wait = GameClock.Time + 240f;
        while ((CityIndoorsShown.Instance == null || !CityIndoorsShown.Instance.Ready) && GameClock.Time < wait) yield return null;
        Hour(FilmHour);
        float settle = GameClock.Time + 3f;
        while (GameClock.Time < settle) yield return null;
        var ms = new List<float>();
        Cost.Report();
        string worstAt = "";
        float worst = 0f;
        CityWalk.Current.StartCoroutine(Film(c));
        yield return null;
        while (filming)
        {
            yield return null;
            float took = GameClock.FrameTookSeconds * 1000f;
            ms.Add(took);
            if (took > worst)
            {
                worst = took;
                worstAt = said.Length > 0 ? said.Substring(System.Math.Max(0, said.Length - 160)) : "before the first door";
            }
        }
        ms.Sort();
        if (ms.Count == 0) yield break;
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY DOORS FILM frames walking through doors into rooms: {0}, the middle {1:0.0} ms, the 99th percentile {2:0.0} ms, the worst {3:0.0} ms (after: {4}), over 16.6 ms {5:0.0}%", ms.Count, ms[ms.Count / 2], ms[(int)(ms.Count * 0.99f)], ms[ms.Count - 1], worstAt, 100f * ms.FindAll(x => x > 16.6f).Count / ms.Count));
        var rows = Cost.Report().Split('\n');
        Debug.Log("CITY DOORS FILM costs: " + string.Join("\n", rows, 0, Mathf.Min(rows.Length, 14)));
        Debug.Log("CITY DOORS FILM done");
    }

    static System.Collections.IEnumerator TwoPlayers(CityScene c)
    {
        float wait = GameClock.Time + 240f;
        while ((CityIndoorsShown.Instance == null || !CityIndoorsShown.Instance.Ready) && GameClock.Time < wait) yield return null;
        var doors = CityIndoorsShown.Instance;
        if (doors == null || !doors.Ready) yield break;
        double at = System.Math.Ceiling((GameClock.World + TestAfter) / 30.0) * 30.0;
        while (GameClock.World < at) yield return null;
        int chosen = NearestShutHome(doors, c.Plan.market);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY DOOR TEST chosen at {0:0} s: doorway {1} ({2}), {3}", at, chosen, chosen >= 0 ? doors.Indoors.kits[doors.Indoors.doorways[chosen].kit].recipe.type : "none", chosen >= 0 ? doors.UnderNow(chosen).ToString() : ""));
        if (chosen < 0) yield break;
        var s = Sailor.Mine;
        s.Fly(false);
        bool crew = Shared.Crew;
        var stand = doors.DoorwayWorld(chosen, crew ? CityWalk.BeforeTheDoor : 3.5f);
        var look = doors.DoorwayWorld(chosen, 0f) - stand;
        s.Strand(stand, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
        float settle = GameClock.Time + 3f;
        while (GameClock.Time < settle) yield return null;
        if (crew)
        {
            yield return CityWalk.PushByHand(doors, chosen);
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY DOOR TEST the crew member pushed doorway {0}: open {1}, {2:0} degrees", chosen, doors.OpenOf(chosen), doors.AngleOf(chosen)));
        }
        else
        {
            s.TestLook(() => doors.DoorwayWorld(chosen, 0f) + Vector3.up * 1.2f);
            var leaf = doors.LeafOf(chosen);
            float watch = GameClock.Time + ReachWatched, nearest = float.MaxValue;
            while (GameClock.Time < watch)
            {
                foreach (var n in NetSailor.All)
                {
                    if (n == null || n.IsOwner || leaf == null) continue;
                    float d = (n.ReachShown - leaf.bounds.center).magnitude;
                    if (GameClock.Time - n.ReachShownAt < 0.1f) nearest = Mathf.Min(nearest, d);
                }
                yield return null;
            }
            Debug.Log(nearest < float.MaxValue
                ? string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY DOOR TEST the host saw the crew member's hand reach to {0:0.00} m from the middle of the leaf it pushed", nearest)
                : "CITY DOOR TEST the host never saw the crew member's hand reach");
        }
        while (true)
        {
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "CITY DOOR TEST {0} sees doorway {1} {2} at {3:0} degrees ({4}) at {5:0.0} s, {6:0.000} h", crew ? "the crew member" : "the host", chosen, doors.OpenOf(chosen) ? "open" : "shut", doors.AngleOf(chosen), doors.UnderNow(chosen), GameClock.World, CityFaces.Hour));
            float until = GameClock.Time + SaysEvery;
            while (GameClock.Time < until) yield return null;
        }
    }

    static int NearestShutHome(CityIndoorsShown doors, Vector2 market)
    {
        int chosen = -1;
        float best = float.MaxValue;
        foreach (var d in doors.Indoors.doorways)
        {
            if (d.door == null || d.door.keeping != DoorKeeping.Home) continue;
            var now = doors.UnderNow(d.index);
            if (now.state != DoorState.Shut || doors.Indoors.Open(d.index, now)) continue;
            float dd = (d.at - market).sqrMagnitude;
            if (dd < best)
            {
                best = dd;
                chosen = d.index;
            }
        }
        return chosen;
    }
}
