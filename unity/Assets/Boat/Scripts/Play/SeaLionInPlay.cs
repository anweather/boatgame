using System.Collections.Generic;
using System.Globalization;
using UnityEngine;

// The sea lion on a crew's oars in play (#1782, -sea-lion, off): the machine that keeps the world lets one come where SeaLionDays says so and the raft lies left on the sand, lays her two oars under it, hands SeaLionRule who is where and how loud and what landed near, also when it has gone far off itself and left a friend there, and tells what it does; every machine draws it from that (SeaLionDrawn), keeps the oar it lies on out of reach, takes the oars off the raft's pins while they lie about, and lays its own player down when it is shoved.
public sealed class SeaLionInPlay : MonoBehaviour
{
    public const float LooksEvery = 1f, TellsAgainEvery = 3f, StillFor = 10f, DownFor = 1.8f, ShovedBy = 3.4f, OnSandFrom = -0.35f, MovedBy = 3f;

    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    readonly SeaLionRule rule = new();
    readonly SeaLionDrawn drawn = new();
    readonly List<SeaLionHears> crew = new();
    readonly List<SeaLionThing> landed = new();
    readonly Dictionary<int, Vector3> was = new();
    readonly SeaLionLandings landings = new();
    readonly bool[] lay = new bool[2];
    bool left;
    Boat raft;
    AshoreAnimals animals;
    LooseThings things;
    Vector3 raftWas;
    float still, nextFind, nextLook, nextTell, stepped;
    double felt = double.NegativeInfinity;
    string sent = "";

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.AfterSceneLoad)]
    static void Begin()
    {
        if (SeaLionSwitch.On) new GameObject("Sea lion").AddComponent<SeaLionInPlay>();
    }

    void OnEnable()
    {
        SeaLionKept.Now.text = Text;
        Shared.SeaLion.told = text =>
        {
            if (!Shared.Keeper && SeaLionSaid.Read(text, out var said)) rule.said = said;
        };
    }

    void OnDisable()
    {
        SeaLionKept.Now.text = null;
        Shared.SeaLion.told = null;
        drawn.Forget();
    }

    void Update()
    {
        using var cost = Cost.Of("SeaLionInPlay.Update");
        if ((animals == null || things == null) && !Found()) return;
        double clock = GameClock.World;
        if (raft == null || raft.Stowed) raft = TheRaft();
        if (Shared.Keeper) Keeps(clock);
        Oars(clock);
        if (!rule.said.Here || !animals.LionsOn(rule.said.island, out var ground, out var centre)) return;
        Felt(clock);
        if (Camera.main is { } cam) drawn.Show(rule.said, ground, centre, animals.material, cam.transform.position, After(centre), clock, GameClock.Step);
    }

    bool Found()
    {
        if (!GameClock.Reached(nextFind)) return false;
        nextFind = GameClock.Next(LooksEvery);
        animals = FindAnyObjectByType<AshoreAnimals>();
        things = FindAnyObjectByType<LooseThings>();
        return animals != null && things != null;
    }

    static Boat TheRaft()
    {
        foreach (var b in Every<Boat>.All)
            if (b != null && b.IsTheRaft && !b.Stowed) return b;
        return null;
    }

    Vector2? After(Vector2 centre)
    {
        if (rule.said.who < 0) return null;
        foreach (var mate in Crews.Shared)
            if (Crews.Alive(mate) && mate.IsSpawned && AshoreTrack.Seat(mate.Who) == rule.said.who) return new Vector2(mate.Feet.x, mate.Feet.z) - centre;
        return Crews.Here is { } here && !Shared.Joined ? new Vector2(here.transform.position.x, here.transform.position.z) - centre : null;
    }

    void Keeps(double clock)
    {
        if (SeaLionKept.Now.loaded != null) Loads();
        if (GameClock.Reached(nextLook))
        {
            nextLook = GameClock.Next(LooksEvery);
            Looks(clock);
        }
        if (rule.said.Here)
        {
            bool raised = On(rule.said.island, out var ground, out var centre);
            rule.height = raised ? ground.Height : null;
            Hears(centre);
            if (rule.Step(clock, crew, landed, left && raised)) landed.Clear();
            if (rule.laid) LaysTheOars();
            if (rule.ate >= 0 && things.Find(rule.ate) is { } fish) things.Remove(fish);
        }
        if (!Shared.Together || !Shared.Joined) return;
        string text = rule.said.Text;
        if (text == sent && !GameClock.Reached(nextTell)) return;
        sent = text;
        nextTell = GameClock.Next(TellsAgainEvery);
        Shared.Send.SeaLionText(text);
    }

    bool On(long island, out AshoreGround ground, out Vector2 centre)
    {
        if (animals.LionsOn(island, out ground, out centre)) return true;
        centre = SeaLionSaid.CentreOf(island);
        return false;
    }

    void Looks(double clock)
    {
        var at = raft != null ? raft.transform.position : Vector3.zero;
        still = raft != null && (at - raftWas).magnitude < 0.15f ? still + LooksEvery : 0f;
        raftWas = at;
        left = false;
        bool near = animals.LionsNear(at, out long island, out var ground, out var centre) && raft != null;
        var here = new Vector2(at.x, at.z) - centre;
        if (near) left = still >= StillFor && (raft.OnSand.LiesUp || ground.Height(here) > OnSandFrom);
        if (rule.said.does is not (SeaLionDoes.Away or SeaLionDoes.Watches)) return;
        if (!near)
        {
            if (rule.said.Here) rule.Gone(clock);
            return;
        }
        float hour = theSky.Here ? SlowSun.Now.ClockHour(theSky.HourAt(clock, centre)) : 12f;
        long day = (long)System.Math.Round((clock / Pace.HourSeconds - hour) / 24.0);
        int seed = AshoreAnimals.WorldSeed;
        bool been = rule.said.island == island && rule.said.day == day && rule.said.until > 0.0;
        if (been || !SeaLionDays.Now(seed, island, day, hour) || OarsAbout())
        {
            if (rule.said.Here) rule.Gone(clock);
            return;
        }
        var by = left ? here : ground.landing;
        if (rule.said.Here && (rule.said.raft - by).magnitude < MovedBy) return;
        if (SeaLionBed.Lay(ground.Height, ground.Clear, by, raft.design.length * 0.5f) is not { } laid) return;
        rule.Watches(island, day, laid, clock);
        Debug.Log(string.Format(CultureInfo.InvariantCulture, "SEA LION watches {0} from ({1:0}, {2:0}) on day {3}", left ? "the raft" : "the landing", laid.watch.x, laid.watch.y, day));
    }

    bool OarsAbout() => things.Find(SeaLionOars.PortId) != null || things.Find(SeaLionOars.StarboardId) != null;

    void Hears(Vector2 centre)
    {
        float dt = Mathf.Max(GameClock.Time - stepped, 0.001f);
        if (dt < SeaLionRule.Tick) return;
        stepped = GameClock.Time;
        crew.Clear();
        bool any = false;
        foreach (var mate in Crews.Shared)
        {
            if (!Crews.Alive(mate) || !mate.IsSpawned) continue;
            any = true;
            bool lying = Rest.PoseOf(mate.RestCode) == Rest.Pose.Lying;
            One(AshoreTrack.Seat(mate.Who), mate.Who, mate.Feet, centre, dt, mate.HandRaised, !lying && !mate.InWater, mate.Deck != null);
        }
        if (!any && Sailor.Mine is { } me) One(0, Shared.Me, me.Feet, centre, dt, me.HandRaised, !me.Knocked.Down && !me.Swimming, me.Aboard);
        foreach (var x in things.All)
        {
            if (x == null || !x.OneHanded || SeaLionOars.Is(x.Id)) continue;
            float pace = x.Body != null && !x.Body.isKinematic ? x.Body.linearVelocity.magnitude : 0f;
            if (landings.Lands(x.Id, x.State == LooseState.Thrown, x.State == LooseState.Free, pace, x.IsFish)) landed.Add(new SeaLionThing { id = x.Id, at = new Vector2(x.transform.position.x, x.transform.position.z) - centre, fish = x.IsFish });
        }
    }

    void One(int seat, int who, Vector3 feet, Vector2 centre, float dt, bool waves, bool able, bool high)
    {
        var moved = was.TryGetValue(seat, out var last) ? feet - last : Vector3.zero;
        was[seat] = feet;
        float pace = Mathf.Min(new Vector2(moved.x, moved.z).magnitude / dt, 8f);
        crew.Add(new SeaLionHears { who = seat, at = new Vector2(feet.x, feet.z) - centre, able = able, high = high, loud = SeaLionRule.Loud(pace, Mathf.Abs(moved.y) / dt > 2.2f, waves, Carries(who), Shared.SeaLion.loud?.Invoke(who) ?? 0f) });
    }

    bool Carries(int who)
    {
        for (int side = -1; side <= 1; side += 2)
            if (things.Find(SeaLionOars.Id(side)) is { State: LooseState.Held } oar && oar.Who == who) return true;
        return false;
    }

    void LaysTheOars()
    {
        if (raft == null || !animals.LionsOn(rule.said.island, out var ground, out var centre)) return;
        var down = (rule.said.sea - rule.said.bed).normalized;
        for (int side = -1; side <= 1; side += 2)
        {
            if (things.Find(SeaLionOars.Id(side)) != null) continue;
            var (at, yaw) = SeaLionBed.Oar(rule.said.bed, down, side);
            var up = ground.Up(at);
            var turn = Quaternion.LookRotation(Vector3.ProjectOnPlane(new Vector3(Mathf.Sin(yaw), 0f, Mathf.Cos(yaw)), up), up);
            var lies = new Vector3(at.x + centre.x, ground.Height(at) + Poles.Thick * (side < 0 ? 0.6f : 1.5f), at.y + centre.y);
            things.PlaceStill(things.MakePole(LooseKind.Oar, SeaLionOars.Id(side), lies, turn), lies, turn);
        }
        Debug.Log("SEA LION lies on the raft's oars");
    }

    void Oars(double clock)
    {
        if (raft == null) return;
        var centre = Vector2.zero;
        bool here = rule.said.Ashore;
        if (here) On(rule.said.island, out _, out centre);
        for (int side = -1; side <= 1; side += 2)
        {
            int k = side < 0 ? 0 : 1;
            var x = things.Find(SeaLionOars.Id(side));
            raft.Rowing.Away(side, x != null);
            if (x == null)
            {
                lay[k] = false;
                continue;
            }
            var at = new Vector2(x.transform.position.x, x.transform.position.z) - centre;
            bool held = x.State == LooseState.Held;
            x.Pinned = here && !held && !rule.Clear(at, clock);
            if (!Shared.Keeper) continue;
            if (held && lay[k] && here) rule.Lifted(AshoreTrack.Seat(x.Who), things.Find(SeaLionOars.Id(-side)) == null);
            lay[k] = !held;
            var her = raft.transform.InverseTransformPoint(held ? HolderOf(x) : x.transform.position);
            float off = new Vector2(Mathf.Max(0f, Mathf.Abs(her.x) - raft.design.beam * 0.5f), Mathf.Max(0f, Mathf.Abs(her.z) - raft.design.length * 0.5f)).magnitude, bed = here ? (at - rule.said.bed).magnitude : float.MaxValue;
            if (!SeaLionOars.Home(held, x.State == LooseState.Aboard && ReferenceEquals(x.On, raft), off, bed, Nearest(x.transform.position))) continue;
            things.Remove(x);
            raft.Rowing.Away(side, false);
            Debug.Log($"SEA LION the raft's {(side < 0 ? "port" : "starboard")} oar is on its pins again");
        }
    }

    static Vector3 HolderOf(Loose x)
    {
        foreach (var mate in Crews.Shared)
            if (Crews.Alive(mate) && mate.IsSpawned && mate.Who == x.Who) return mate.Feet;
        return x.Who == Shared.Me && Crews.Here is { } here ? here.transform.position : x.transform.position;
    }

    static float Nearest(Vector3 p)
    {
        float best = Crews.Here is { } here ? (here.transform.position - p).magnitude : float.MaxValue;
        foreach (var mate in Crews.Shared)
            if (Crews.Alive(mate) && mate.IsSpawned) best = Mathf.Min(best, (mate.Feet - p).magnitude);
        return best;
    }

    void Felt(double clock)
    {
        if (rule.said.does != SeaLionDoes.Shoves || rule.said.since == felt) return;
        felt = rule.said.since;
        if (clock - felt > 1.0 || rule.said.who != AshoreTrack.Seat(Shared.Me) || Sailor.Mine is not { } me) return;
        var way = rule.said.to - rule.said.from;
        var push = way.sqrMagnitude > 1e-4f ? way.normalized * ShovedBy : Vector2.up * ShovedBy;
        me.Pushed(new Vector3(push.x, 0f, push.y));
        me.KnockDown(DownFor);
    }

    string Text()
    {
        if (things == null || !rule.said.Ashore && !OarsAbout() && rule.said.until <= 0.0) return "";
        var text = new System.Text.StringBuilder(rule.said.Text);
        for (int side = -1; side <= 1; side += 2)
            if (things.Find(SeaLionOars.Id(side)) is { } oar)
            {
                var at = oar.State == LooseState.Aboard ? oar.transform.localPosition : oar.transform.position;
                text.Append(string.Format(CultureInfo.InvariantCulture, "|{0} {1:0.###} {2:0.###} {3:0.###}", side, at.x, at.y, at.z));
            }
        return text.ToString();
    }

    void Loads()
    {
        var parts = SeaLionKept.Now.loaded.Split('|');
        SeaLionKept.Now.loaded = null;
        rule.Gone(GameClock.World);
        rule.said = SeaLionSaid.Read(parts[0], out var said) ? said : default;
        for (int i = 1; i < parts.Length; i++)
        {
            var w = parts[i].Split(' ');
            var n = new float[4];
            bool reads = w.Length == 4;
            for (int j = 0; j < 4 && reads; j++) reads = float.TryParse(w[j], NumberStyles.Float, CultureInfo.InvariantCulture, out n[j]);
            if (reads) Numbers(n[0] < 0f ? -1 : 1, new Vector3(n[1], n[2], n[3]));
        }
    }

    void Numbers(int side, Vector3 at)
    {
        foreach (var x in things.All)
        {
            if (x == null || x.Kind != LooseKind.Oar || SeaLionOars.Is(x.Id)) continue;
            if (((x.State == LooseState.Aboard ? x.transform.localPosition : x.transform.position) - at).magnitude > 0.7f) continue;
            x.Id = SeaLionOars.Id(side);
            return;
        }
    }
}
