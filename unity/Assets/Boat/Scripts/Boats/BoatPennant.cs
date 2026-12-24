using UnityEngine;

// The pennant at a boat's masthead (out of BoatRig): the wind it feels, the sea's where the player is and the weather's own far from there, less the boat's own way, and how it hangs limp in a calm and streams as the wind rises.
public sealed class BoatPennant
{
    readonly Boat boat;

    public BoatPennant(Boat boat) { this.boat = boat; }

    Transform Here => boat.transform;

    Vector3 wasAt, going;
    bool known;

    public Vector3 Way { get; private set; } = Vector3.back;

    public const float Jumps = 25f, Smooth = 0.6f, TurnsFrom = 0.5f, OwnWindPast = 250f, WindEvery = 1f;

    public const float Hangs = 80f, LimpBelow = 0.2f, StreamsFrom = 2f;

    Vector3 windHere;
    double windHereAt = double.NegativeInfinity;
    readonly WeatherCells.Systems windSystems = new();

    public void Show(Transform pennant)
    {
        var w = WindOnBoard();
        if (w.magnitude > TurnsFrom) Way = w.normalized;
        float droop = Hangs * Mathf.Deg2Rad * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(LimpBelow, StreamsFrom, w.magnitude)));
        pennant.localRotation = Quaternion.LookRotation(Way * Mathf.Cos(droop) + Vector3.down * Mathf.Sin(droop), Vector3.up);
    }

    Vector3 WindOnBoard()
    {
        var at = Here.position;
        float dt = GameClock.Step;
        if (known && dt > 1e-4f)
        {
            var moved = (at - wasAt) / dt;
            moved.y = 0f;
            going = moved.magnitude < Jumps ? Vector3.Lerp(going, moved, 1f - Mathf.Exp(-dt / Smooth)) : Vector3.zero;
        }
        wasAt = at;
        known = true;
        var wind = WindAt(at);
        var local = Here.InverseTransformDirection(wind - going);
        local.y = 0f;
        return local;
    }

    Vector3 WindAt(Vector3 at)
    {
        var sea = boat.theSea;
        var sky = boat.theSky;
        if (!sea.Here) return Vector3.zero;
        var xz = new Vector2(at.x, at.z);
        if (!sky.Here || !sky.DrivesSea || !Application.isPlaying || (xz - sky.PlaceHere).sqrMagnitude < OwnWindPast * OwnWindPast) return sea.WindAt(at);
        double now = GameClock.World;
        if (now - windHereAt >= WindEvery || now < windHereAt)
        {
            windHereAt = now;
            var inWorld = World.Of(xz);
            var m = WeatherAhead.At(sky.Seed, inWorld, now, Pace.Settings, sky.HourShift, Warmth.Latitude(inWorld.y), windSystems);
            windHere = WeatherHere.Breeze(WeatherHere.Felt(sea.Weather, m.wind, m.local, m.still, sky.Seed, m.weather, Pace.Settings), now, sky.FirstBreezeNow).Wind;
        }
        return windHere * sea.Gust(at);
    }
}
