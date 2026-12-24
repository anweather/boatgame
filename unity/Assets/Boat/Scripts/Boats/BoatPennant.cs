using UnityEngine;

// The pennant at a boat's masthead (out of BoatRig): the wind it feels, the sea's where the player is and the weather's own far from there, less the boat's own way, and how it hangs limp in a calm and streams as the wind rises; and the ribbon low on the raft's mast that tells the first squall (SquallSigns, -first-squall-warns).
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
        ShowRibbon(w);
        if (w.magnitude > TurnsFrom) Way = w.normalized;
        float droop = Hangs * Mathf.Deg2Rad * (1f - Mathf.SmoothStep(0f, 1f, Mathf.InverseLerp(LimpBelow, StreamsFrom, w.magnitude)));
        pennant.localRotation = Quaternion.LookRotation(Way * Mathf.Cos(droop) + Vector3.down * Mathf.Sin(droop), Vector3.up);
    }

    public const float RibbonHigh = 1.3f, RibbonLong = 0.8f;
    Transform ribbon;

    public void HangRibbon(Transform rig, float footBelow)
    {
        ribbon = null;
        if (!Sky.SquallWarns || !boat.design.awash || boat.design.carved) return;
        ribbon = new GameObject("Ribbon").transform;
        ribbon.SetParent(rig, false);
        ribbon.localPosition = new Vector3(0.05f, RibbonHigh + footBelow, 0f);
        BoatLook.Part(ribbon, "Cloth", boat.sailMaterial, new Vector3(0f, 0f, RibbonLong * 0.5f), new Vector3(0.012f, 0.12f, RibbonLong));
    }

    void ShowRibbon(Vector3 wind)
    {
        if (ribbon == null) return;
        var told = boat.theSky.Here ? boat.theSky.FirstBreezeNow.Told : SquallSigns.Told.None;
        double now = GameClock.World;
        float pulled = SquallSigns.RibbonPulled(now, told, wind.magnitude), back = SquallSigns.RibbonBack(now, told), beat = (float)(GameClock.Now % 1000.0);
        var way = Quaternion.Euler(0f, 180f * back + (4f + 14f * pulled) * Mathf.Sin(beat * (3f + 15f * pulled)), 0f) * Way;
        float droop = Hangs * Mathf.Deg2Rad * (1f - pulled);
        ribbon.localRotation = Quaternion.LookRotation(way * Mathf.Cos(droop) + Vector3.down * Mathf.Sin(droop), Vector3.up);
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
