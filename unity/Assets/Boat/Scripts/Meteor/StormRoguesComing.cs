using System.Collections.Generic;
using UnityEngine;

// The watch for a great storm's rogue wave (B163) and its freak wave at a crewed boat (B292, FreakWaves, peaking where the boat will be; raised when its moment begins, its crest's fate foretold and carried with it, B490): once a second of the world's clock, on the keeper (or alone), the rogues the seed puts within Reach of the view in the second just gone (StormRogues) are raised where the sea is a great storm's (its strength GreatFrom and up), their way the wind's there and their size the sea's, through Meteors.StormRogue, which sends each to every peer as a charm's rogue is sent, so every machine floats and draws the same wave.
public class StormRoguesComing : MonoBehaviour
{
    [System.NonSerialized] public ISea theSea = SeaInScene.Handed;
    [System.NonSerialized] public ISky theSky = SkyInScene.Handed;

    public const float Reach = 1500f;

    double watchedTo = double.NaN;
    readonly List<StormRogues.Rogue> due = new();
    readonly List<Boat> crewed = new();
    readonly List<string> crewedNames = new();
    readonly Dictionary<Boat, Queue<(double t, Vector3 at)>> track = new();
    readonly List<float> strengths = new();
    readonly List<double> toPeaks = new();
    readonly List<StormRogues.Rogue> found = new();
    readonly List<Vector3> eyes = new();
    readonly HashSet<(long, long, long)> raised = new();
    readonly WeatherCells.Systems systems = new();
    readonly SeaWaves farWaves = new();
    readonly float[] energy = new float[SeaWaves.BankSize], scratch = new float[SeaWaves.BankSize];

    public const double DriftOver = 10.0;

    public static bool Great(float seaStrength) => seaStrength >= StormRogues.GreatFrom;

    void Update()
    {
        using var cost = Cost.Of("StormRoguesComing.Update");
        if (Shared.Together && !Shared.Keeper) return;
        var sea = theSea.InScene;
        var cam = Camera.main;
        if (sea == null || cam == null || !theSky.Here) return;
        double now = GameClock.World;
        if (double.IsNaN(watchedTo) || now < watchedTo || now - watchedTo > 60.0)
        {
            watchedTo = now;
            return;
        }
        if (now - watchedTo < 1.0) return;
        double from = watchedTo;
        watchedTo = now;
        var eye = cam.transform.position;
        Freaks(sea, eye, now);
        eyes.Clear();
        eyes.Add(eye);
        foreach (var c in Crews.Shared)
            if (Crews.Alive(c) && c.IsSpawned && !c.IsOwner) eyes.Add(c.Eyes);
        due.Clear();
        raised.Clear();
        var meteors = Meteors.Here;
        foreach (var at in eyes)
        {
            var (strength, hs) = SeaAt(sea, eye, at, now);
            if (!Great(strength)) continue;
            StormRogues.Near(theSky.Seed, at.x, at.z, Reach, from, now, found);
            foreach (var r in found)
            {
                if (!raised.Add((r.I, r.J, r.N))) continue;
                var place = new Vector3((float)r.X, 0f, (float)r.Z);
                var wind = sea.WindAt(place);
                var way = new Vector2(wind.x, wind.z);
                if (way.sqrMagnitude < 1e-6f) way = Vector2.up;
                due.Add(r);
                meteors.StormRogue(place, way.normalized, hs, StormRogues.RisesAt(r, meteors.TicksPerSecond));
            }
        }
    }

    public (float strength, float hs) SeaAt(Sea sea, Vector3 eye, Vector3 at, double now)
    {
        if (new Vector2(at.x - eye.x, at.z - eye.z).magnitude <= Reach) return (sea.weather.SeaStrength, sea.Waves.SignificantHeight);
        var sky = theSky.InScene;
        if (sky == null) return (0f, 0f);
        var xz = new Vector2(at.x, at.z);
        float strength = WeatherAhead.At(sky.seed, xz, now, Pace.Settings, sky.HourShift, Warmth.Latitude(at.z), systems).seaStrength;
        float hs = Great(strength) ? SeaOfWeatherAhead.Sea(sky.seed, xz, now, Pace.Settings, farWaves, energy, scratch, systems) : 0f;
        return (strength, hs);
    }

    void Freaks(Sea sea, Vector3 eye, double now)
    {
        crewed.Clear();
        crewedNames.Clear();
        strengths.Clear();
        toPeaks.Clear();
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None))
            if (b.Crew.Count > 0 && !b.Stowed)
            {
                crewed.Add(b);
                crewedNames.Add(b.name);
                var (strength, seaThere) = SeaAt(sea, eye, b.transform.position, now);
                strengths.Add(strength);
                toPeaks.Add(StormRogues.SecondsToPeak(seaThere));
                if (!track.TryGetValue(b, out var q)) track[b] = q = new Queue<(double, Vector3)>();
                q.Enqueue((now, b.transform.position));
                while (q.Count > 1 && now - q.Peek().t > DriftOver) q.Dequeue();
            }
        int seed = Islands.Instance != null ? Islands.Instance.seed : Islands.FirstSeed;
        var book = ChancesInPlay.Of(seed, now);
        var hit = ChancesInPlay.Freaks.Step(book, crewedNames, strengths, toPeaks, now, out var fate);
        if (hit == null) return;
        var boat = crewed[crewedNames.IndexOf(hit)];
        float hs = SeaAt(sea, eye, boat.transform.position, now).hs;
        var at = boat.transform.position + Drift(boat) * (float)StormRogues.SecondsToPeak(hs);
        var wind = sea.WindAt(at);
        var way = new Vector2(wind.x, wind.z);
        if (way.sqrMagnitude < 1e-6f) way = Vector2.up;
        var meteors = Meteors.Here;
        long rises = meteors.TickNow;
        var raised = new FreakFate(fate.breaks, rises / (double)meteors.TicksPerSecond, fate.settles, fate.odds);
        meteors.StormRogue(new Vector3(at.x, 0f, at.z), way.normalized, hs, rises, raised);
        Debug.Log($"FREAK wave at {hit}: peaks at ({at.x:0}, {at.z:0}) in {StormRogues.SecondsToPeak(hs):0} s, the sea {hs:0.0} m; its crest {(fate.breaks ? "breaks" : "rolls under")} (odds {fate.odds:0.00}), settled {fate.settles - now:0} s from now");
    }

    public Vector3 Drift(Boat boat)
    {
        if (!track.TryGetValue(boat, out var q) || q.Count < 2) return Vector3.zero;
        var (t0, p0) = q.Peek();
        double dt = GameClock.World - t0;
        if (dt < 1.0) return Vector3.zero;
        var d = (boat.transform.position - p0) / (float)dt;
        return new Vector3(d.x, 0f, d.z);
    }
}
