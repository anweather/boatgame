using System.Collections;
using System.Collections.Generic;
using UnityEngine;

// The hurried passage itself (CityPassage): the boat sailed to within Arrived of a great city's quay's end (PassageSailing), the player seated and standing and sitting again as a crew would once a hurry's stop has passed, or once it has held them HeldLongest of real time (water aboard that does not go down). Each SaysEvery of real time a PASSAGE line, and at the end the real minutes, the world minutes at each of the hurry's speeds, its stops by their causes and what was told.
public sealed class PassageVoyage
{
    const float Arrived = 300f, QuayOff = 60f, SaysEvery = 60f, LongestReal = 200f * 60f, SitAgainAfter = 3f, HeldLongest = 20f;

    struct TopSeconds
    {
        public float at8, easing, at4, under, stopped;

        public void Add(float times, float step)
        {
            if (times >= 7.95f) at8 += step;
            else if (times > 4.05f) easing += step;
            else if (times >= 3.95f) at4 += step;
            else if (times > 1.01f) under += step;
            else stopped += step;
        }
    }

    readonly MonoBehaviour host;
    readonly Boat boat;
    readonly PassageSailing sailing;
    readonly PlacedIsland placed;
    readonly int seed;
    readonly Hurrying h = Hurrying.Instance;
    readonly Dictionary<Hurry.Why, int> stops = new(), tolds = new();
    readonly float worldFrom = (float)GameClock.World;
    Vector3 target;
    bool quayKnown, sitting;
    TopSeconds tops;
    float real, slowest, sailed, left = float.MaxValue, sinceClear, heldFor, nextSay = SaysEvery, saidAt;
    double saidAtWorld = GameClock.World, stoppedWhen;
    int frames, saidAtFrames, told;

    public PassageVoyage(MonoBehaviour host, Boat boat, Autopilot pilot, PlacedIsland placed, int seed)
    {
        this.host = host;
        this.boat = boat;
        this.placed = placed;
        this.seed = seed;
        sailing = new PassageSailing(boat, pilot);
        target = new Vector3(placed.centre.x, 0f, placed.centre.y);
        told = h.Told;
        stoppedWhen = h.StoppedWhen;
    }

    float WorldMinutes => ((float)GameClock.World - worldFrom) / 60f;

    public IEnumerator Sail(MadeIslands made)
    {
        var last = boat.transform.position;
        yield return PassageCrew.Sit();
        while (real < LongestReal)
        {
            yield return null;
            frames++;
            float took = GameClock.FrameTookSeconds;
            real += took;
            slowest = Mathf.Max(slowest, took * 1000f);
            if (!quayKnown) AimAtTheQuay(made);
            var pos = boat.transform.position;
            var moved = pos - last;
            moved.y = 0f;
            sailed += moved.magnitude;
            last = pos;
            var to = target - pos;
            to.y = 0f;
            left = to.magnitude;
            sailing.Steer(to);
            sailing.Reef();
            float times = GameClock.Multiplier;
            tops.Add(times, GameClock.Step);
            SeeTheHurry(pos);
            KeepSeated(took);
            if (real >= nextSay) SaySoFar(times);
            if (left < Arrived || boat.Afloat.Aground && left < 2f * Arrived) break;
        }
        SayTheEnd();
    }

    void AimAtTheQuay(MadeIslands made)
    {
        if (!(made.SitesOf(seed, placed.key) is { city: { } city })) return;
        quayKnown = true;
        var seaward = new Vector3(city.seaward.x, 0f, city.seaward.y).normalized;
        target = new Vector3(placed.centre.x + city.quayEnd.x, 0f, placed.centre.y + city.quayEnd.y) + seaward * QuayOff;
        CityPassage.Say(CityPassage.F("{0}'s quay's end known: aiming {1:0} m off it at ({2:0}, {3:0})", city.name, QuayOff, target.x, target.z));
    }

    void SeeTheHurry(Vector3 pos)
    {
        if (h.StoppedWhen != stoppedWhen && !double.IsNaN(h.StoppedWhen))
        {
            stoppedWhen = h.StoppedWhen;
            Count(stops, h.Reason);
            CityPassage.Say(CityPassage.F("stopped: {0} at ({1:0}, {2:0}), {3:0} m left, {4:0.0} real min", h.Reason, pos.x, pos.z, left, real / 60f));
        }
        if (h.Told == told) return;
        told = h.Told;
        Count(tolds, h.LastTold);
    }

    static void Count(Dictionary<Hurry.Why, int> into, Hurry.Why why) => into[why] = into.TryGetValue(why, out int n) ? n + 1 : 1;

    void KeepSeated(float took)
    {
        bool seated = Rest.Seated(Sailor.Mine.Pose);
        sinceClear = (!seated || h.hurry.Held) && h.Now == Hurry.Why.None ? sinceClear + took : 0f;
        heldFor = seated && h.hurry.Held ? heldFor + took : 0f;
        if (sitting) return;
        if (heldFor >= HeldLongest)
        {
            heldFor = 0f;
            sinceClear = SitAgainAfter;
            CityPassage.Say(CityPassage.F("still held by {0} after {1:0} real s: the crew stands and sits again", h.Now, HeldLongest));
        }
        if (sinceClear < SitAgainAfter) return;
        sitting = true;
        sinceClear = 0f;
        host.StartCoroutine(SitAgain(seated));
    }

    IEnumerator SitAgain(bool seated)
    {
        if (seated) yield return PassageCrew.Stand();
        yield return PassageCrew.Sit();
        sitting = false;
    }

    void SaySoFar(float times)
    {
        nextSay += SaysEvery;
        var v = boat.Body.linearVelocity;
        float over = real - saidAt;
        CityPassage.Say(CityPassage.F("{0:0.0} real min, {1:0.0} world min: {2:0} m left, {3:0.00} m/s, {4:0.00} times (its top {5:0.00}, at most {6:0.00}), the land nearest {7:0} m, a boat under way {8:0} m, {9:00.00} h, {10:0.0} frames a second and {11:0.00} world seconds a real second over the last {12:0} s",
            real / 60f, WorldMinutes, left, new Vector2(v.x, v.z).magnitude, times, h.Top, h.hurry.Most, h.LandNear, h.BoatNear, SkyInScene.Handed.Here ? SkyInScene.Handed.Hour : -1f,
            (frames - saidAtFrames) / Mathf.Max(1e-3f, over), (GameClock.World - saidAtWorld) / Mathf.Max(1e-3f, over), over));
        saidAtFrames = frames;
        saidAt = real;
        saidAtWorld = GameClock.World;
    }

    static string Counted(Dictionary<Hurry.Why, int> by)
    {
        var parts = new List<string>();
        int all = 0;
        foreach (var kv in by) { parts.Add(kv.Key + " " + kv.Value); all += kv.Value; }
        return all + (parts.Count > 0 ? " (" + string.Join(", ", parts) + ")" : "");
    }

    void SayTheEnd() => CityPassage.Say(CityPassage.F("{0}: the {1} {2:0.0} real minutes and {3:0.0} world minutes ({4:0.00} game hours) from the start to {5:0} m from {6}, {7:0.00} km sailed; world minutes at eight times {8:0.0}, easing between {9:0.0}, at four {10:0.0}, rising or falling under four {11:0.0}, at once {12:0.0}; stops {13}; told {14}; reefed {18} times; tacked off the land {19} times, swung off it {20} looks; {15} frames, {16:0.0} a second, the slowest {17:0.0} ms",
        left < Arrived ? "ARRIVED" : boat.Afloat.Aground ? "AGROUND" : "NOT ARRIVED", boat.design.name, real / 60f, WorldMinutes, ((float)GameClock.World - worldFrom) / 3600f, left, quayKnown ? "off the quay's end" : "the city's middle", sailed / 1000f,
        tops.at8 / 60f, tops.easing / 60f, tops.at4 / 60f, tops.under / 60f, tops.stopped / 60f, Counted(stops), Counted(tolds), frames, frames / Mathf.Max(1e-3f, real), slowest, sailing.Reefs, sailing.LandTacks, sailing.LandSwings));
}
