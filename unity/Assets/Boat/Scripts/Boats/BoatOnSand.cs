// A boat's time on the sand in play (#1705, behind -pulled-up, off: nothing here runs): the hands that heave her (this machine's player and friends' from theirs), her body held still while she comes in tugs or lies pulled up, the slip and the knock of one left half in the water, her way round the island once the sea has her, and what each of these sounds like on every machine. The rules are PulledUp's and RaftRound's; the raft on the waking cay is never taken.
using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

public sealed class BoatOnSand
{
    const float HandsLast = 0.2f, SwimsNear = 80f, MovedElsewhere = 2f, Heard = 60f, Near = 5f;
    public const string SandHisses = "Raft: over the sand", LogsKnock = "Raft: logs knock", SetDown = "Raft: set down";

    readonly Boat boat;
    readonly PulledUp rules;
    readonly bool anothersFloat;
    readonly Dictionary<object, (Vector2 way, float until)> hands = new();
    readonly List<object> open = new();
    static readonly List<IslandPlan> near = new();
    RaftRound round;
    Task<RaftRound.Shore[]> shore;
    IslandPlan shoreOf;
    float roundFor;
    bool held;
    ushort tugs, knocks, thuds, tugsHeard, knocksHeard, thudsHeard;
    bool listening;

    public BoatOnSand(Boat boat)
    {
        this.boat = boat;
        rules = new PulledUp(boat.design);
        anothersFloat = boat.TryGetComponent(out LashedAtStart _);
        seaAt = p => asked.HeightAt(new Vector3(p.x, 0f, p.y));
    }

    public bool Able => PulledUp.On && PulledUp.Can(boat.design) && !anothersFloat;
    public bool Still => held && !boat.remote;
    public bool LiesUp => boat.remote ? toldUp : rules.Now == PulledUp.Lies.Up;
    public bool GoesRound => round != null;
    public ushort Thuds => thuds;
    bool toldUp;

    public int Told => (int)(round != null ? PulledUp.Lies.Taken : rules.Now == PulledUp.Lies.Heaved ? PulledUp.Lies.Free : rules.Now);

    public void Take(object by, Vector2 way) => hands[by] = (way, GameClock.Time + HandsLast);

    (int people, Vector2 way) Hands()
    {
        if (hands.Count == 0) return default;
        int people = 0;
        var way = Vector2.zero;
        foreach (var h in hands)
        {
            if (GameClock.Time > h.Value.until) { open.Add(h.Key); continue; }
            people++;
            way += h.Value.way;
        }
        foreach (var k in open) hands.Remove(k);
        open.Clear();
        return (people, way);
    }

    static float Bed(Vector2 at)
    {
        float high = Boat.islands != null ? Boat.islands.HeightAt(at) : float.NegativeInfinity;
        return high > -200f ? high : -200f;
    }

    static bool Blocked(Vector2 at)
    {
        var p = new Vector3(at.x, Bed(at), at.y);
        return (SolidTrunks.Out(p) - p).sqrMagnitude > 1e-4f;
    }

    static readonly System.Func<Vector2, float> bed = Bed;
    static readonly System.Func<Vector2, bool> blocked = Blocked;
    readonly System.Func<Vector2, float> seaAt;
    ISea asked;

    PulledUp.Sand Sand(ISea sea)
    {
        asked = sea;
        return new(bed, seaAt, sea.Level, rules.Floats(boat.Hull.Water, boat.Body.mass), blocked);
    }

    public bool Step(ISea sea, float dt)
    {
        if (!Able) return false;
        if (boat.LashedTo != null || boat.Lashing.Lashed.Count > 0 || boat.Afloat.TiedTo != null || boat.Afloat.Settled)
        {
            if (held) LetGo();
            Forget();
            return false;
        }
        var body = boat.Body;
        if (rules.Kinematic && (body.position - rules.At).sqrMagnitude > MovedElsewhere * MovedElsewhere) Forget();
        var sand = Sand(sea);
        if (held && Floated(sand)) Forget();
        var (people, way) = Hands();
        if (boat.Anchor is { } anchor)
        {
            if (people > 0 && anchor.Holding) anchor.Restore(PulledUp.StoneFollows(anchor.Stone, boat.transform.TransformPoint(anchor.cleat), anchor.Out, Bed), anchor.Out, true);
            anchor.DugIn = people == 0 && anchor.Holding && PulledUp.StoneDugIn(anchor.Stone.y - 0.15f, sea.Level);
        }
        if (round != null)
        {
            if (people == 0 && boat.Crew.Count == 0) return Goes(sand, sea, dt);
            Forget();
        }
        int tugsWere = rules.Tugs, knocksWere = rules.Knocks, thudsWere = rules.Thuds;
        if (boat.Crew.Count > 0 && rules.Now == PulledUp.Lies.Taken) Forget();
        var pull = rules.Step(body.position, body.rotation, people, way, sand, dt, body.linearVelocity);
        if (!rules.Kinematic)
        {
            if (held) LetGo();
            bool alone = people == 0 && boat.Crew.Count == 0 && !boat.Afloat.Shoved && !boat.Anchor.Holding && BoatRope.RopedTo(boat) == null;
            var (push, turn) = rules.HalfIn(body.position, body.rotation, body.linearVelocity, body.angularVelocity.y, alone, boat.Afloat.Aground, OnTheWakingCay(), sand, dt);
            body.AddForce(pull);
            body.AddForce(push, ForceMode.Acceleration);
            body.AddTorque(Vector3.up * turn, ForceMode.Acceleration);
            if (rules.GoesRound(alone, boat.Afloat.Aground, SwimmerNear(body.position), Flat(body.position), sand, dt) || alone && shore != null) SetOff(sea);
            if (!alone) shore = null;
        }
        else Hold(rules.At, rules.Turned, sea, dt);
        tugs += (ushort)(rules.Tugs - tugsWere);
        knocks += (ushort)(rules.Knocks - knocksWere);
        thuds += (ushort)(rules.Thuds - thudsWere);
        return rules.Kinematic;
    }

    public const float AWave = 0.3f, OverHer = 0.1f;

    bool Floated(in PulledUp.Sand sand)
    {
        var at = boat.Body.position;
        return SeaHeightSources.HeightAt(at, GameClock.World) > AWave && sand.sea(Flat(at)) + sand.floats > at.y + OverHer;
    }

    static bool SwimmerNear(Vector3 at)
    {
        if (Crews.Here is { } me && me.Swimming && (me.transform.position - at).sqrMagnitude < SwimsNear * SwimsNear) return true;
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner && c.InWater && (c.Feet - at).sqrMagnitude < SwimsNear * SwimsNear) return true;
        return false;
    }

    void SetOff(ISea sea)
    {
        var at = Flat(boat.Body.position);
        if (Island(at) is not { } island) return;
        if (shore == null || shoreOf != island)
        {
            float level = sea.Level;
            (shoreOf, shore) = (island, Task.Run(() => RaftRound.ShoreOf(island, level)));
        }
        if (!shore.IsCompleted && !GameClock.FramesFixed) return;
        var found = shore.Result;
        shore = null;
        round = RaftRound.From(island, found, at, Flat(sea.SteadyFlow(boat.Body.position)), sea.Level, Taken);
        roundFor = 0f;
        boat.SetSails(0f);
        Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "RAFT taken off the sand at ({0:0}, {1:0}): round to ({2:0}, {3:0}) in {4:0} s, {5:0} m on foot", at.x, at.y, round.Ends.x, round.Ends.y, round.Takes, round.Walk));
    }

    bool Goes(in PulledUp.Sand sand, ISea sea, float dt)
    {
        roundFor += dt;
        var (at, yaw, there) = round.After(roundFor);
        var (to, turned) = rules.Pose(at, yaw, sand);
        if (there)
        {
            round = null;
            rules.Lay(PulledUp.Lies.Up, to, turned);
            boat.SetSails(RaftRound.SailLoose);
            Debug.Log(string.Format(System.Globalization.CultureInfo.InvariantCulture, "RAFT lies on the sand at ({0:0.0}, {1:0.0}), her sail loose", to.x, to.z));
        }
        Hold(to, turned, sea, dt);
        return true;
    }

    void Hold(Vector3 at, Quaternion turned, ISea sea, float dt)
    {
        var body = boat.Body;
        if (!held)
        {
            held = true;
            boat.Hull.enabled = false;
            if (!body.isKinematic) body.linearVelocity = body.angularVelocity = Vector3.zero;
        }
        if (!body.isKinematic) body.isKinematic = true;
        body.MovePosition(at);
        body.MoveRotation(turned);
        var wind = sea.WindAt(at);
        foreach (var s in boat.Step.Sails)
        {
            s.Spilled = s.Flaps = true;
            s.Apply(boat.forces, wind, dt);
        }
        float anchoring = 0f;
        foreach (var c in boat.Crew) anchoring += c.Anchoring;
        boat.Anchor.Step(boat.forces, Mathf.Clamp(anchoring, -1f, 1f), boat.bedAt, dt);
    }

    void LetGo()
    {
        held = false;
        if (boat.Hull != null) boat.Hull.enabled = true;
        var body = boat.Body;
        if (body == null || boat.remote || boat.Stowed) return;
        body.isKinematic = false;
        body.linearVelocity = body.angularVelocity = Vector3.zero;
    }

    public void Forget()
    {
        round = null;
        shore = null;
        if (rules.Now != PulledUp.Lies.Free) rules.Lay(PulledUp.Lies.Free, boat.transform.position, boat.transform.rotation);
        if (held) LetGo();
    }

    public void Lay(int told, Vector3 at, Quaternion turned)
    {
        if (!Able) return;
        round = null;
        rules.Lay(told <= (int)PulledUp.Lies.Taken ? (PulledUp.Lies)told : PulledUp.Lies.Free, at, turned);
        if (held && !rules.Kinematic) LetGo();
    }

    public void LayAsSaved(int told, Vector3 at, Quaternion turned)
    {
        if (!Able || told == (int)PulledUp.Lies.Free) return;
        Lay(told, at, turned);
        if (told != (int)PulledUp.Lies.Up) return;
        boat.Body.position = at;
        boat.Body.rotation = turned;
        boat.transform.SetPositionAndRotation(at, turned);
        boat.Afloat.laid = true;
    }

    public void GivenAway()
    {
        held = false;
        round = null;
        if (boat.Hull != null && !boat.Stowed) boat.Hull.enabled = true;
    }

    public void Into(ref BoatKeepings k)
    {
        k.sand = (byte)Told;
        k.sandTugs = tugs;
        k.sandKnocks = knocks;
        k.sandThuds = thuds;
    }

    public void Hear(in BoatKeepings k)
    {
        toldUp = k.sand == (byte)PulledUp.Lies.Up;
        tugs = k.sandTugs;
        knocks = k.sandKnocks;
        thuds = k.sandThuds;
    }

    public void Sound()
    {
        if (!Able) return;
        if (!listening)
        {
            listening = true;
            Sounds.Ready(SandHisses);
            Sounds.Ready(LogsKnock);
            Sounds.Ready(SetDown);
        }
        else
        {
            var at = boat.transform.position;
            if (tugs != tugsHeard) Sounds.Once(SandHisses, at, 0.5f, 0.94f + 0.04f * (tugs % 4), 2f, 40f);
            if (knocks != knocksHeard) Sounds.Once(LogsKnock, at, 0.75f, 0.92f + 0.05f * (knocks % 4), Near, Heard);
            if (thuds != thudsHeard) Sounds.Once(SetDown, at, 0.9f, 1f, Near, Heard);
        }
        (tugsHeard, knocksHeard, thudsHeard) = (tugs, knocks, thuds);
    }

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    static int Seed => Boat.islands != null ? Boat.islands.seed : 1;

    static IslandPlan Island(Vector2 at)
    {
        IslandPlan.Near(Seed, at, 80f, near);
        IslandPlan best = null;
        float least = float.MaxValue;
        foreach (var p in near)
        {
            float off = (p.centre - at).magnitude - p.half;
            if (off >= least) continue;
            least = off;
            best = p;
        }
        return best;
    }

    bool OnTheWakingCay()
    {
        var wreck = IslandPlan.Wreck(Seed);
        return (wreck.centre - Flat(boat.Body.position)).sqrMagnitude < wreck.half * wreck.half;
    }

    bool Taken(Vector2 spot)
    {
        foreach (var b in Every<Boat>.All)
            if (b != boat && !b.Stowed && (Flat(b.transform.position) - spot).sqrMagnitude < RaftAshore.Clear * RaftAshore.Clear) return true;
        return Blocked(spot);
    }
}
