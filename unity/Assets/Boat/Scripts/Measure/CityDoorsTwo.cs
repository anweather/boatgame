using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// Two players at a great city in the sailing world pushing its doors (C77, a measurer; tools/make/net.mjs citytwo): a game started with -city-doors-two, once the city laid in the world (CitiesInWorld) has its doors made, in each of Pushes rounds, RoundEvery apart from StartsAt of the world's clock (one moment for every machine, whenever its doors were made before it), picks the two home doors nearest the market that are shut and unlocked then and not yet pushed (Free: the same on every machine, the same plan and the same hour), stands the host before the first and the crew member before the second and has each push its own by hand (CityWalk.PushByHand: the crew member's push asked of the host); SaidAfter into each round every machine says each door pushed so far as the day and the hands have it now (CityIndoors.Open, not the leaf last read near the eye), for the tool to set side by side (CITY DOORS TWO round). With -city-doors-away (C80; net.mjs cityaway) the host is then carried seaward from the quay's end, flying over the sea, at least AwayOff and on until PastTheDrop beyond where its city's island is dropped (Reach.DropBeyond past the island's edge; #1419: 6 km was 4157 m past a 1896 m island, short of the 4600 m drop), until its city is let go; the crew member pushes ten more home doors by hand, AwayPushEvery apart, each asked of the host, which keeps it (Shared.DoorsKept) as it has no doors there; the host comes back to where it stood, lays the city again, takes the kept swings as its doors are made, and CheckedAfter after its return each machine says the doors pushed while the host was away as it has them (CITY DOORS TWO away check).
public class CityDoorsTwo : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;

    public const string Flag = "-city-doors-two";
    public const int Pushes = 10;
    public const float StartsAt = 180f, StartAfter = 10f, RoundEvery = 10f, SaidAfter = 7f, ReadyWithin = 300f;
    public const string AwayFlag = "-city-doors-away", AwayJoinerFlag = "-city-doors-away-joiner", HourFlag = "-city-hour";
    public const float HourStep = 10f, HourFound = 0.5f, LeapAhead = 20f;
    public const float AwayAfter = 10f, AwayOff = 6000f, AwayPushesFrom = 30f, AwayPushEvery = 6f, BackAfter = 10f, CheckedAfter = 150f;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Listen()
    {
        if (!CommandLine.Has(Flag) || CityStart.In) return;
        new GameObject("City doors, two players").AddComponent<CityDoorsTwo>();
    }

    static void Say(string line) => Debug.Log("CITY DOORS TWO " + line);

    static bool AskedHour(out float hour)
    {
        var args = CommandLine.Given;
        int i = System.Array.IndexOf(args, HourFlag);
        hour = 0f;
        return i >= 0 && i + 1 < args.Length && float.TryParse(args[i + 1], System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out hour);
    }

    public static double WorldAtHour(System.Func<double, float> hourAt, double from, float hour)
    {
        static float Ahead(float now, float wanted) => ((wanted - now) % 24f + 24f) % 24f;
        double before = from;
        float left = Ahead(hourAt(before), hour);
        if (left < 1e-4f) return before;
        for (double after = from + HourStep; after < from + 3.0 * 86400.0; after += HourStep)
        {
            float leftAfter = Ahead(hourAt(after), hour);
            if (leftAfter > left)
            {
                double lo = before, hi = after;
                while (hi - lo > HourFound)
                {
                    double mid = (lo + hi) / 2.0;
                    if (Ahead(hourAt(mid), hour) > left) hi = mid; else lo = mid;
                }
                return hi;
            }
            before = after;
            left = leftAfter;
        }
        return from;
    }

    static IEnumerator Until(double world)
    {
        while (GameClock.World < world) yield return null;
    }

    static string Now(CityIndoorsShown doors, int d) => doors.Indoors.Open(d, doors.UnderNow(d)) ? "open" : doors.UnderNow(d).Locked ? "locked" : "shut";

    static List<int> Free(CityIndoorsShown doors, CityScene city, List<int> pushed)
    {
        var chosen = new List<(int index, float far)>();
        foreach (var d in doors.Indoors.doorways)
        {
            if (d.door == null || d.door.keeping != DoorKeeping.Home || pushed.Contains(d.index) || !doors.Opens(d.index)) continue;
            var now = doors.UnderNow(d.index);
            if (now.state != DoorState.Shut || now.Locked || doors.Indoors.Open(d.index, now)) continue;
            chosen.Add((d.index, (d.at - city.Plan.market).sqrMagnitude));
        }
        chosen.Sort((a, b) => a.far.CompareTo(b.far) != 0 ? a.far.CompareTo(b.far) : a.index.CompareTo(b.index));
        return chosen.ConvertAll(c => c.index);
    }

    static string EachDoor(CityIndoorsShown doors, List<int> pushed)
    {
        var line = new System.Text.StringBuilder();
        foreach (int d in pushed)
        {
            int held = doors.Indoors.HeldUnder(d);
            var under = doors.UnderNow(d);
            if (line.Length > 0) line.Append(", ");
            line.Append(string.Format(System.Globalization.CultureInfo.InvariantCulture, "{0} {1} held {2} now {3} ({4} {5})", d, doors.Indoors.Open(d, under) ? "open" : "shut", held < 0 ? "-" : held.ToString(System.Globalization.CultureInfo.InvariantCulture), CityIndoors.Code(under), under.state, under.sign));
        }
        return line.ToString();
    }

    static string HomeDoorsNow(CityIndoorsShown doors)
    {
        int open = 0, shut = 0, locked = 0, stuck = 0;
        foreach (var d in doors.Indoors.doorways)
        {
            if (d.door == null || d.door.keeping != DoorKeeping.Home) continue;
            if (!doors.Opens(d.index)) { stuck++; continue; }
            var now = doors.UnderNow(d.index);
            if (doors.Indoors.Open(d.index, now)) open++; else if (now.Locked) locked++; else shut++;
        }
        return string.Format(System.Globalization.CultureInfo.InvariantCulture, "the city's hour {0:0.00}, its home doors {1} open, {2} shut, {3} locked, {4} with no leaf that opens", CityFaces.Hour, open, shut, locked, stuck);
    }

    IEnumerator Start()
    {
        float wait = GameClock.Time + ReadyWithin;
        while (GameClock.Time < wait && (CitiesInWorld.Instance == null || !CitiesInWorld.Instance.LaidHere || CityIndoorsShown.Instance == null || !CityIndoorsShown.Instance.Ready)) yield return null;
        var doors = CityIndoorsShown.Instance;
        var city = CitiesInWorld.Instance != null ? CitiesInWorld.Instance.Laid : null;
        if (doors == null || !doors.Ready || city == null)
        {
            Say("FAILED: no city with its doors made within " + ReadyWithin + " s");
            yield break;
        }
        double at;
        if (AskedHour(out float hour))
        {
            yield return Until(StartsAt);
            var people = CityFaces.People as CityPeopleFace;
            System.Func<double, float> hourAt = w => people != null ? people.HourAt(w) : CityFaces.Hour;
            double reached = WorldAtHour(hourAt, StartsAt + LeapAhead, hour);
            if (!Shared.Crew && reached < GameClock.World + LeapAhead) reached = WorldAtHour(hourAt, GameClock.World + LeapAhead, hour);
            Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "the city's hour {0:0.00} at {1:0} s of the world (now {2:0} s, its hour {3:0.00})", hour, reached, GameClock.World, CityFaces.Hour));
            if (!Shared.Crew && Shared.LeapTogether != null) Shared.LeapTogether(reached, new[] { LeapPlanned.EyeNow() }, () => GameClock.MoveWorldTo(reached));
            else if (!Shared.Crew) GameClock.MoveWorldTo(reached);
            yield return Until(reached);
            at = reached + StartAfter;
            Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "the rounds begin at {0:0} s of the world, the city's hour {1:0.00}", at, CityFaces.Hour));
        }
        else at = System.Math.Max(StartsAt, System.Math.Ceiling((GameClock.World + StartAfter) / 30.0) * 30.0);
        if (!AskedHour(out _) && at > StartsAt) Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "its doors made late: the rounds begin at {0:0} s of the world, not {1:0}", at, StartsAt));
        yield return Until(at);
        var s = Sailor.Mine;
        bool crew = Shared.Crew;
        var pushed = new List<int>();
        for (int r = 0; r < Pushes; r++)
        {
            double begins = at + r * RoundEvery;
            yield return Until(begins);
            var free = Free(doors, city, pushed);
            if (free.Count < 2)
            {
                Say("FAILED: no two shut and unlocked home doors left in round " + r + "; " + HomeDoorsNow(doors));
                yield break;
            }
            int hosts = free[0], crews = free[1], mine = crew ? crews : hosts;
            pushed.Add(hosts);
            pushed.Add(crews);
            Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "round {0} chosen at {1:0} s by {2}: the host's {3}, the crew member's {4}", r, begins, crew ? "the crew member" : "the host", hosts, crews));
            if (s != null)
            {
                s.Fly(false);
                var stand = doors.DoorwayWorld(mine, CityWalk.BeforeTheDoor);
                var look = doors.DoorwayWorld(mine, 0f) - stand;
                s.Strand(stand, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
                float settle = GameClock.Time + 1.5f;
                while (GameClock.Time < settle) yield return null;
                yield return CityWalk.PushByHand(doors, mine);
            }
            yield return Until(begins + SaidAfter);
            var seen = new System.Text.StringBuilder();
            Say("round " + r + " each door: " + EachDoor(doors, pushed));
            foreach (int d in pushed) seen.Append(doors.Indoors.Open(d, doors.UnderNow(d)) ? '1' : '0');
            Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "round {0} {1}: pushed {2}, the host's {3} {4}, the crew member's {5} {6}; every door pushed so far {7} ({8})", r, crew ? "the crew member" : "the host", mine, hosts, Now(doors, hosts), crews, Now(doors, crews), seen, string.Join(",", pushed)));
        }
        if (CommandLine.Has(AwayFlag)) yield return Away(at + Pushes * RoundEvery + AwayAfter, city, crew, pushed);
        Say((crew ? "the crew member" : "the host") + " done");
    }

    public const float AwayLookAfter = 10f;

    public const float PastTheDrop = 500f, OffStep = 250f;

    static float OffPastTheDrop(Vector3 quay, Vector3 seaward)
    {
        var at = new Vector2(quay.x, quay.z);
        RaisedIsland city = null;
        var isles = Islands.Instance;
        if (isles != null)
            foreach (var b in isles.Raised)
                if (city == null || (b.plan.centre - at).sqrMagnitude < (city.plan.centre - at).sqrMagnitude) city = b;
        float off = AwayOff;
        if (city == null) return off;
        var way = new Vector2(seaward.x, seaward.z);
        while ((city.plan.centre - (at + way * off)).magnitude - city.plan.half < Reach.DropBeyond + PastTheDrop) off += OffStep;
        return off;
    }

    static string AwayLook(Sailor s)
    {
        var inv = System.Globalization.CultureInfo.InvariantCulture;
        var eye = Camera.main != null ? Camera.main.transform.position : Vector3.zero;
        var body = s != null ? s.transform.position : Vector3.zero;
        var said = new System.Text.StringBuilder(string.Format(inv, "away look: the body at ({0:0}, {1:0}), the eye at ({2:0}, {3:0}); raised:", body.x, body.z, eye.x, eye.z));
        var isles = Islands.Instance;
        if (isles != null)
            foreach (var b in isles.Raised)
                said.AppendFormat(inv, " ({0:0}, {1:0}) half {2:0}, {3:0} m past its edge;", b.plan.centre.x, b.plan.centre.y, b.plan.half, (b.plan.centre - new Vector2(eye.x, eye.z)).magnitude - b.plan.half);
        said.AppendFormat(inv, " dropped past {0:0} m", Reach.DropBeyond);
        return said.ToString();
    }

    IEnumerator Away(double from, CityScene city, bool crew, List<int> pushed)
    {
        var s = Sailor.Mine;
        double back = from + AwayPushesFrom + Pushes * AwayPushEvery + BackAfter, checkAt = back + CheckedAfter;
        var quay = city.World(new Vector3(city.Plan.quayEnd.x, 0f, city.Plan.quayEnd.y));
        var seaward = new Vector3(city.Plan.seaward.x, 0f, city.Plan.seaward.y).normalized;
        Vector3 stood = s != null ? s.transform.position : quay;
        float yaw = city.FacingInland;
        yield return Until(from);
        var awayPushed = new List<int>();
        bool goes = CommandLine.Has(AwayJoinerFlag) ? crew : !crew;
        string me = crew ? "the crew member" : "the host";
        if (goes)
        {
            float off = OffPastTheDrop(quay, seaward);
            var far = quay + seaward * off;
            far.y = (theSea.Level) + 20f;
            if (s != null)
            {
                s.Strand(far, yaw);
                s.Fly(true);
            }
            float gone = GameClock.Time;
            bool looked = false;
            while (CitiesInWorld.Instance != null && CitiesInWorld.Instance.Laid != null && GameClock.World < back)
            {
                if (!looked && GameClock.Time - gone > AwayLookAfter)
                {
                    looked = true;
                    Say(AwayLook(s));
                }
                yield return null;
            }
            Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "away: " + me + " {0:0} m from the quay's end, its city {1}", off, CitiesInWorld.Instance != null && CitiesInWorld.Instance.Laid == null ? string.Format(System.Globalization.CultureInfo.InvariantCulture, "let go {0:0.0} s after", GameClock.Time - gone) : "STILL laid"));
            yield return Until(back);
            if (s != null)
            {
                s.Fly(false);
                s.Strand(stood, yaw);
            }
            float wait = GameClock.Time + ReadyWithin;
            while (GameClock.Time < wait && (CitiesInWorld.Instance == null || !CitiesInWorld.Instance.LaidHere || CityIndoorsShown.Instance == null || !CityIndoorsShown.Instance.Ready))
            {
                if (s != null && !s.Aboard) s.Strand(stood, yaw);
                yield return null;
            }
            Say("back at " + GameClock.World.ToString("0.0", System.Globalization.CultureInfo.InvariantCulture) + " s of the world: " + me + "'s city " + (CityIndoorsShown.Instance != null && CityIndoorsShown.Instance.Ready ? "laid with its doors made again, " + CityIndoorsShown.Instance.KeptTaken + " doors taken as kept" : "NOT laid again"));
        }
        else
        {
            var doors = CityIndoorsShown.Instance;
            for (int i = 0; i < Pushes && doors != null && doors.Ready; i++)
            {
                yield return Until(from + AwayPushesFrom + i * AwayPushEvery);
                var free = Free(doors, city, pushed);
                if (free.Count == 0)
                {
                    Say("away: FAILED no shut and unlocked home door left");
                    break;
                }
                int d = free[0];
                pushed.Add(d);
                awayPushed.Add(d);
                if (s != null)
                {
                    s.Fly(false);
                    var stand = doors.DoorwayWorld(d, CityWalk.BeforeTheDoor);
                    var look = doors.DoorwayWorld(d, 0f) - stand;
                    s.Strand(stand, Mathf.Atan2(look.x, look.z) * Mathf.Rad2Deg);
                    float settle = GameClock.Time + 1.5f;
                    while (GameClock.Time < settle) yield return null;
                    yield return CityWalk.PushByHand(doors, d);
                }
                Say(string.Format(System.Globalization.CultureInfo.InvariantCulture, "away push {0}: " + me + " pushed {1}, {2}", i, d, Now(doors, d)));
            }
        }
        yield return Until(checkAt);
        var shown = CityIndoorsShown.Instance;
        var list = !goes ? awayPushed : shown != null ? shown.TakenKept : new List<int>();
        var said = new System.Text.StringBuilder();
        foreach (int d in list) said.Append(' ').Append(d).Append(' ').Append(shown != null && shown.Ready ? Now(shown, d) : "none");
        Say((crew ? "away check the crew member's:" : "away check the host's:") + said);
    }
}
