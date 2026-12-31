using System.Collections;
using System.Globalization;
using UnityEngine;

// What is thrown away where a scripted player stands (PlaySaid's deeds litter <name> <seconds>, and city <seconds>, which flies into the great city nearest home first): one line of the litter a second, the sweeps a minute and the longest frame, read by tools/measure/litter.mjs
public static class LitterTold
{
    const float LaidWithin = 240f, Over = 70f, Off = 600f, Noon = 12f, Settles = 12f;
    const string Stand = "market1";

    public static IEnumerator Deed(string[] w, System.Action<string> say) => w[0] switch
    {
        "litter" => Counted(w[1], float.Parse(w[2], CultureInfo.InvariantCulture), say),
        "city" => City(float.Parse(w[1], CultureInfo.InvariantCulture), say),
        _ => null,
    };

    static IEnumerator Counted(string name, float seconds, System.Action<string> say)
    {
        long grew = 0L, was = System.GC.GetTotalMemory(false);
        int swept = System.GC.CollectionCount(0), sweptWas = swept, frames = 0, unswept = 0;
        float began = GameClock.RealSeconds, longest = 0f;
        while (GameClock.RealSeconds - began < seconds)
        {
            yield return null;
            longest = Mathf.Max(longest, GameClock.FrameTookSeconds);
            long heap = System.GC.GetTotalMemory(false);
            int sweeps = System.GC.CollectionCount(0);
            frames++;
            if (sweeps == sweptWas)
            {
                grew += System.Math.Max(0L, heap - was);
                unswept++;
            }
            (was, sweptWas) = (heap, sweeps);
        }
        float took = GameClock.RealSeconds - began;
        say(string.Format(CultureInfo.InvariantCulture, "LITTER {0}: {1:0.0} KB a second, {2:0.0} sweeps a minute, the longest frame {3:0.0} ms, {4:0} frames a second", name,
            grew / 1024.0 * frames / Mathf.Max(1, unswept) / took, (sweptWas - swept) * 60f / took, longest * 1000f, frames / took));
    }

    static bool Laid => CitiesInWorld.Instance != null && CitiesInWorld.Instance.LaidHere;

    static IEnumerator City(float seconds, System.Action<string> say)
    {
        var middle = BenchViews.NearestCityTo(GroundHere.Seed);
        var off = middle + (World.HomeCentre - middle).normalized * Off;
        CityStandMeasured.FlyTo(new Vector3(off.x, Over, off.y), new Vector3(middle.x, 0f, middle.y));
        float until = GameClock.RealSeconds + LaidWithin;
        while (!Laid && GameClock.RealSeconds < until) yield return null;
        if (!Laid)
        {
            say("NOT laid: the great city nearest home");
            yield break;
        }
        var eyes = CityLooks.Eyes(CitiesInWorld.Instance.Laid);
        var (_, eye, at) = eyes.Find(e => e.name == Stand) is { name: not null } market ? market : eyes[0];
        CityStandMeasured.FlyTo(eye, at);
        SkyInScene.Handed.ShiftHour(Mathf.Repeat(Noon - SkyInScene.Handed.Hour, 24f));
        while (!GroundHere.Now.Ready && GameClock.RealSeconds < until) yield return null;
        yield return GameClock.WaitReal(Settles);
        yield return Counted("city", seconds, say);
    }
}
