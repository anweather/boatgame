using System.Collections.Generic;
using System.Globalization;
using Unity.Netcode;
using UnityEngine;

// Hurrying a passage in play (B131): on the host (or alone), each frame counts the players aboard the host's boat and those sitting, finds whether the crew must act (the gust's band or a weather's first signs coming, land, a reef or surf ahead within the safe distance at the boat's speed, the hull touching, tipping, water coming aboard, dawn or dusk), steps Hurry and sets the whole game's multiplier from it (its top eased down when this machine's frames cannot keep up, B195); the crew's machines follow the host's clock (NetWorld). HURRY lines in the log say when it is at its top and when and where it stopped, and why. Passing time while resting (L16) is worked out here too when no passage is hurried: every player sitting or lying (ashore, or aboard a boat tied up), those lying on a bed (Sailor.InBed), a storm's first signs at the village looked for every PassingTime.LooksEvery of the world's time, dawn and dusk as the mark; PassingTime gives the world's pace and the host moves the world's time ahead by it (GameClock.MoveAhead), which every crew machine follows (NetWorld's worldAhead). PASSING lines in the log.
public class Hurrying : MonoBehaviour
{
    public static Hurrying Instance { get; private set; }

    public readonly Hurry hurry = new();
    public readonly PassingTime passing = new();
    public PassingTime.Why PassingStopped { get; private set; }
    public double PassingStoppedWhen { get; private set; } = double.NaN;
    public Vector3 StoppedAt { get; private set; }
    public double StoppedWhen { get; private set; } = double.NaN;
    public Hurry.Why Reason { get; private set; }

    public const float LooksEvery = 10f, LooksStep = 60f, LooksFurthest = 1800f;

    bool owns, atTop, signsNear, passingWas, villageSigns;
    float hourWas = -1f, bilgeLeast = float.PositiveInfinity, nextLook, mostWas = Hurry.Top;
    static readonly List<IslandPlan> near = new();

    void OnEnable() => Instance = this;

    void OnDisable()
    {
        if (Instance == this) Instance = null;
    }

    void LateUpdate()
    {
        using var cost = Cost.Of("Hurrying.LateUpdate");
        Sounds.Lifted(Hurry.Lift(GameClock.Multiplier));
    }

    void Update()
    {
        using var cost = Cost.Of("Hurrying.Update");
        var net = NetworkManager.Singleton;
        bool shared = net != null && net.IsListening;
        if (shared && !net.IsServer) return;
        var me = Sailor.Mine;
        if (me == null) return;
        int players = shared ? net.ConnectedClientsIds.Count : 1;
        var boat = me.boat;
        int aboard = 0, seated = 0;
        if (boat != null)
            foreach (var c in boat.Crew)
            {
                if (c is Sailor s) { aboard++; if (Rest.Seated(s.Pose)) seated++; }
                else if (c is NetSailor n) { aboard++; if (Rest.Seated(n.Pose)) seated++; }
            }
        bool all = players > 0 && aboard >= players && seated >= players;
        var why = all ? Why(boat) : Hurry.Why.None;
        if (!all) bilgeLeast = float.PositiveInfinity;
        bool stopped = hurry.Step(players, aboard, seated, why, GameClock.FrameTookSeconds);
        if (hurry.Hurrying || owns)
        {
            float times = Mathf.Round(hurry.Times * 20f) / 20f;
            if (GameClock.Multiplier != times) GameClock.SetMultiplier(times);
            owns = hurry.Hurrying;
        }
        if (hurry.Most < mostWas) Debug.Log(Said("HURRY eased to " + hurry.Most.ToString("0.0", CultureInfo.InvariantCulture) + " times: each frame carried over " + Hurry.FrameCarries.ToString("0.00", CultureInfo.InvariantCulture) + " s of the world", boat));
        mostWas = hurry.Most;
        if (!atTop && hurry.Times >= hurry.Most)
        {
            atTop = true;
            Debug.Log(Said("HURRY at the top, the whole game " + hurry.Most.ToString("0.#", CultureInfo.InvariantCulture) + " times as fast", boat));
        }
        if (hurry.Times < hurry.Most) atTop = false;
        if (!hurry.Hurrying && !owns) PassTime(net, shared, players);
        if (stopped)
        {
            Reason = hurry.Stopped;
            StoppedAt = boat != null ? boat.transform.position : me.transform.position;
            StoppedWhen = GameClock.World;
            Debug.Log(Said("HURRY stopped: " + hurry.Stopped, boat));
        }
    }

    void PassTime(NetworkManager net, bool shared, int players)
    {
        int resting = 0, inBed = 0, underway = 0;
        void Count(Rest.Pose pose, Vector3 feet, Boat on)
        {
            if (!Rest.Seated(pose)) return;
            resting++;
            if (on == null && Sailor.InBed(feet, pose)) inBed++;
            if (on != null && on.TiedTo == null) underway++;
        }
        var me = Sailor.Mine;
        Count(me.Pose, me.transform.position, me.boat);
        if (shared)
            foreach (var c in Crews.Shared)
                if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) Count(Rest.PoseOf(c.RestCode), c.Feet, c.Deck != null ? c.Deck.GetComponentInParent<Boat>() : null);
        var sky = Sky.Instance;
        var village = Village.Instance;
        int seed = Islands.Instance != null ? Islands.Instance.seed : 1;
        float shift = sky != null ? sky.HourShift : 0f;
        var pace = Pace.Settings;
        double world = GameClock.World;
        float dt = GameClock.Step;
        if (passing.Passing && village != null && PassingTime.LooksNow(world - dt, world))
            villageSigns = PassingTime.StormSigns(seed, new Vector2(village.Fire.x, village.Fire.z), world, pace, shift);
        if (!passing.Passing && !passing.Held) villageSigns = false;
        var reason = villageSigns ? PassingTime.Why.Sign : GamePost.AnyPlaying ? PassingTime.Why.Playing : PassingTime.Why.None;
        double to = passing.Step(players, resting, inBed, underway, reason, dt, float.NaN, world - dt, PassingTime.NextLight(world - dt, pace, shift));
        double extra = to - world;
        if (extra > 0.0) GameClock.MoveAhead(extra);
        if (passing.Passing && !passingWas)
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "PASSING the world's time runs on, {0} of {1} resting, {2} in bed, at {3:0.00} h", resting, players, inBed, sky != null ? sky.hour : -1f));
        if (!passing.Passing && passingWas)
        {
            PassingStopped = passing.Stopped;
            PassingStoppedWhen = GameClock.World;
            Debug.Log(string.Format(CultureInfo.InvariantCulture, "PASSING stopped: {0} at {1:0.00} h, the world's clock {2:0.0} s", passing.Stopped, sky != null ? sky.hour : -1f, GameClock.World));
        }
        passingWas = passing.Passing;
    }

    Hurry.Why Why(Boat boat)
    {
        var sky = Sky.Instance;
        float hour = sky != null ? sky.hour : -1f;
        bool light = Hurry.LightTurns(hourWas, hour);
        hourWas = hour;
        if (sky != null && sky.GustComing > 0f) return Hurry.Why.Warning;
        if (Signs(boat)) return Hurry.Why.Warning;
        if (boat.Aground || GameClock.Time - boat.StruckAt < 2f) return Hurry.Why.Touched;
        if (Hurry.Tipped(Vector3.Angle(boat.transform.up, Vector3.up))) return Hurry.Why.Tipped;
        var bilge = boat.Bilge;
        if (bilge != null)
        {
            bilgeLeast = Mathf.Min(bilgeLeast, bilge.Water);
            if (bilge.Water - bilgeLeast > Hurry.WaterAt) return Hurry.Why.Water;
        }
        if (LandAhead(boat)) return Hurry.Why.Land;
        return light ? Hurry.Why.Light : Hurry.Why.None;
    }

    bool Signs(Boat boat)
    {
        if (!GameClock.Reached(nextLook)) return signsNear;
        nextLook = GameClock.Next(LooksEvery);
        var sky = Sky.Instance;
        var islands = Islands.Instance;
        int seed = islands != null ? islands.seed : 1;
        var at = new Vector2(boat.transform.position.x, boat.transform.position.z);
        var pace = Pace.Settings;
        signsNear = false;
        foreach (var kind in WeatherKinds.All)
        {
            float lead = Mathf.Min(kind.Lead(pace), LooksFurthest);
            if (lead <= 0f) continue;
            if (!double.IsNaN(WeatherKinds.Next(kind, seed, at, GameClock.World, 0f, pace, lead, LooksStep, sky != null ? sky.HourShift : 0f)))
            {
                signsNear = true;
                break;
            }
        }
        return signsNear;
    }

    static bool LandAhead(Boat boat)
    {
        var islands = Islands.Instance;
        int seed = islands != null ? islands.seed : 1;
        var v = boat.Body.linearVelocity;
        var heading = new Vector2(v.x, v.z);
        float speed = heading.magnitude;
        if (speed < 0.3f) heading = new Vector2(boat.transform.forward.x, boat.transform.forward.z);
        var at = new Vector2(boat.transform.position.x, boat.transform.position.z);
        IslandPlan.Near(seed, at, Hurry.Ahead(speed) + 600f, near);
        if (near.Count == 0) return false;
        return Hurry.LandAhead(Highest, at, heading, speed);
    }

    static float Highest(Vector2 at)
    {
        float most = -1000f;
        foreach (var plan in near) most = Mathf.Max(most, plan.Height(at));
        return most;
    }

    static string Said(string what, Boat boat)
    {
        var p = boat != null ? boat.transform.position : Vector3.zero;
        var sky = Sky.Instance;
        return string.Format(CultureInfo.InvariantCulture, "{0} at ({1:0}, {2:0}), the world's clock {3:0.0} s, {4:00.00} h", what, p.x, p.z, GameClock.World, sky != null ? sky.hour : -1f);
    }
}
