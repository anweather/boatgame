using System.Collections.Generic;
using System.Threading.Tasks;
using UnityEngine;

// The rain over one town as its people live through it (#595): looked at once a second where the town lies, and when it begins, when it ends and when one first comes to the town, the weather itself is asked on a worker since when it falls (RainBegan), so that every player's people run, wait and come back at the same seconds. Where the weather is held by hand, for a picture or a test, there is nothing to ask and what is seen counts (RainSpell).
public sealed class RainWatch
{
    const float LooksEvery = 1f, Wide = 128f;

    static readonly ISky theSky = SkyInScene.Handed;
    static readonly Dictionary<Vector2Int, RainWatch> all = new();

    readonly WeatherOnFolk weather;
    readonly RainSpell seen = new();
    RainOver now = RainOver.None;
    Task<RainOver> asking;
    float next = float.NegativeInfinity;
    double last = double.NaN;
    bool looked, rained;

    public RainWatch(WeatherOnFolk weather) => this.weather = weather;

    [RuntimeInitializeOnLoadMethod(RuntimeInitializeLoadType.SubsystemRegistration)]
    static void Forget() => all.Clear();

    public static RainOver Over(Vector3 place)
    {
        var key = new Vector2Int(Mathf.RoundToInt(place.x / Wide), Mathf.RoundToInt(place.z / Wide));
        if (!all.TryGetValue(key, out var watch)) all[key] = watch = new RainWatch(new WeatherOnFolk());
        return watch.At(new Vector2(key.x, key.y) * Wide, GameClock.World);
    }

    static bool ByHand => theSky.InScene is { } sky && (sky.force != null || sky.held != null);

    public RainOver At(Vector2 place, double world)
    {
        if (asking is { IsCompleted: true } done)
        {
            if (done.Exception != null) Debug.LogException(done.Exception);
            else now = done.Result;
            asking = null;
        }
        if (!theSky.Here || GameClock.Time - next < LooksEvery) return now;
        next = GameClock.Time;
        bool back = world < last - 1.0;
        last = world;
        if (back) (looked, seen.from) = (false, double.NaN);
        bool begins = seen.Look(world, weather.At(place).rain, !looked), turned = !looked || seen.Rains != rained;
        (looked, rained) = (true, seen.Rains);
        if (ByHand)
        {
            now = new RainOver(seen.from, seen.until);
            return now;
        }
        if (!turned && !begins || asking != null) return now;
        var (seed, at, pace, shift) = (theSky.Seed, World.Of(place), Pace.Settings, theSky.HourShift);
        asking = LowWork.Run(() => RainBegan.Of(RainBegan.At(seed, at, pace, shift), world));
        return now;
    }
}
