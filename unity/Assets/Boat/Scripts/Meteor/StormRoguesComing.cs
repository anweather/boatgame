using System.Collections.Generic;
using UnityEngine;

// The watch for a great storm's rogue wave (B163) and its freak wave at a crewed boat (B292, FreakWaves, peaking where the boat will be): once a second of the world's clock, on the keeper (or alone), the rogues the seed puts within Reach of the view in the second just gone (StormRogues) are raised where the sea is a great storm's (its strength GreatFrom and up), their way the wind's there and their size the sea's, through Meteors.StormRogue, which sends each to every peer as a charm's rogue is sent, so every machine floats and draws the same wave.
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
        Freaks(sea, now);
        if (!Great(sea.weather.SeaStrength)) return;
        var eye = cam.transform.position;
        StormRogues.Near(theSky.Seed, eye.x, eye.z, Reach, from, now, due);
        if (due.Count == 0) return;
        float hs = sea.Waves.SignificantHeight;
        var meteors = Meteors.Here;
        foreach (var r in due)
        {
            var place = new Vector3((float)r.X, 0f, (float)r.Z);
            var wind = sea.WindAt(place);
            var way = new Vector2(wind.x, wind.z);
            if (way.sqrMagnitude < 1e-6f) way = Vector2.up;
            meteors.StormRogue(place, way.normalized, hs, StormRogues.RisesAt(r, meteors.TicksPerSecond));
        }
    }

    void Freaks(Sea sea, double now)
    {
        crewed.Clear();
        crewedNames.Clear();
        foreach (var b in FindObjectsByType<Boat>(FindObjectsSortMode.None))
            if (b.Crew.Count > 0 && !b.Stowed)
            {
                crewed.Add(b);
                crewedNames.Add(b.name);
                if (!track.TryGetValue(b, out var q)) track[b] = q = new Queue<(double, Vector3)>();
                q.Enqueue((now, b.transform.position));
                while (q.Count > 1 && now - q.Peek().t > DriftOver) q.Dequeue();
            }
        int seed = Islands.Instance != null ? Islands.Instance.seed : Islands.FirstSeed;
        var book = ChancesInPlay.Of(seed, now);
        var hit = ChancesInPlay.Freaks.Step(book, crewedNames, now, sea.weather.SeaStrength);
        if (hit == null) return;
        var boat = crewed[crewedNames.IndexOf(hit)];
        float hs = sea.Waves.SignificantHeight;
        var at = boat.transform.position + Drift(boat) * (float)StormRogues.SecondsToPeak(hs);
        var wind = sea.WindAt(at);
        var way = new Vector2(wind.x, wind.z);
        if (way.sqrMagnitude < 1e-6f) way = Vector2.up;
        var meteors = Meteors.Here;
        meteors.StormRogue(new Vector3(at.x, 0f, at.z), way.normalized, hs, meteors.TickNow, true);
        Debug.Log($"FREAK wave at {hit}: peaks at ({at.x:0}, {at.z:0}) in {StormRogues.SecondsToPeak(hs):0} s, the sea {hs:0.0} m");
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
