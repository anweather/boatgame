using System.Collections.Generic;
using UnityEngine;

// Where the castaway's skips put the boat (R47, from Castaway): the crossing to the forest island and its landing, the valley isle's shore and landing, the open sea past the home waters, the glass sea's place, the storm's sky and place, whether a log or the mast would be laid where the crew looks or stands, whether the crew is by the site or at home, and the shore round the site; plain sums of the seed and the pace.
public static class CastawayPlaces
{
    public const float CrossingOff = 60f, LogsLaidWithin = 3.6f, LogsLaidFromFarther = 5.6f, MastSteppedWithin = 1.8f, LooksWithin = 30f;

    public static bool Lays(bool log, Vector3 crew, Vector3 site, Vector3 at, Vector3 eye, Vector3 forward, float armsReach, bool fromFarther = false)
    {
        var flat = crew - (log || fromFarther ? site : at);
        flat.y = 0f;
        var to = at - eye;
        bool looked = to.magnitude < armsReach + 2.5f && Vector3.Angle(forward, to) < LooksWithin;
        return looked || flat.magnitude < (fromFarther ? LogsLaidFromFarther : log ? LogsLaidWithin : MastSteppedWithin);
    }

    public static bool Within(Vector3 crew, Vector3 site, float within)
    {
        var flat = crew - site;
        flat.y = 0f;
        return flat.magnitude < within;
    }

    public static bool AtHome(IslandPlan home, Vector3 at) => (new Vector2(at.x, at.z) - home.Anchor).magnitude < (home.dockFrom - home.Anchor).magnitude + home.dockLength + 8f;

    public static Vector3 Shore(IslandPlan plan, Quaternion siteTurn, float degrees, out Vector3 along)
    {
        var out_ = Quaternion.Euler(0f, degrees, 0f) * (siteTurn * Vector3.forward);
        var middle = new Vector3(plan.centre.x, 0f, plan.centre.y);
        float r = 2f;
        while (r < plan.radius * 2f && plan.Height(new Vector2(middle.x + out_.x * r, middle.z + out_.z * r)) > 0.6f) r += 0.5f;
        var at = middle + out_ * r;
        at.y = plan.Height(new Vector2(at.x, at.z));
        along = Vector3.Cross(Vector3.up, out_);
        return at;
    }

    public static readonly WeatherCells.Local StormSky = new()
    {
        humidity = 1f, storm = 1f, overcast = 1f, tops = 1f, high = 0.6f, mid = 0.8f, rainSheet = 1f, stratus = 0.6f, cirrus = 0.5f, size = 1f,
    };
    public static readonly Vector3 StormAt = new(2600f, 0.3f, -2600f);

    public static Vector3 CrossingFrom(int seed)
    {
        var home = IslandPlan.Home(seed);
        var way = new Vector3(home.villageWay.x, 0f, home.villageWay.y).normalized;
        return new Vector3(home.dockFrom.x, 0.2f, home.dockFrom.y) + way * (home.dockLength + CrossingOff);
    }

    public static Vector3 ForestOff(int seed)
    {
        var t = IslandPlan.Forest(seed).tall;
        var off = t.landingWater - (t.landing - t.landingWater).normalized * CrossingOff;
        return new Vector3(off.x, 0.2f, off.y);
    }

    public static List<Vector3> CrossingWay(int seed, bool outbound)
    {
        var t = IslandPlan.Forest(seed).tall;
        var home = CrossingFrom(seed);
        var marks = t.Approach(new Vector2(home.x, home.z));
        var way = new List<Vector3>(marks.Count + 1);
        foreach (var m in marks) way.Add(new Vector3(m.x, 0.2f, m.y));
        if (outbound) return way;
        way.Reverse();
        way.RemoveAt(0);
        way.Add(home);
        return way;
    }

    public static Vector3 ForestLanding(int seed)
    {
        var t = IslandPlan.Forest(seed).tall;
        return new Vector3(t.landingWater.x, 0.2f, t.landingWater.y);
    }

    public const float ValleyOff = IslandPlan.ValleyOff;

    public static bool ValleyHere(int seed) => IslandPlan.Valley(seed) != null;

    public static Vector3 ValleyShore(int seed)
    {
        var shore = IslandPlan.ValleyShore(IslandPlan.Valley(seed));
        return new Vector3(shore.x, 0f, shore.y);
    }

    public static Vector3 ValleyLanding(int seed)
    {
        var valley = IslandPlan.Valley(seed);
        var way = IslandPlan.Compass(IslandPlan.ValleyApproach(valley, IslandPlan.ValleyShore(valley)));
        var off = ValleyShore(seed) + new Vector3(way.x, 0f, way.y) * ValleyOff;
        return new Vector3(off.x, 0.2f, off.z);
    }

    public const float OpenSeaPastHomeWaters = 2000f;

    public static Vector2 OpenSeaAt(int seed, PaceSettings pace)
    {
        var home = World.HomeCentre;
        var first = new Vector2(StormAt.x, StormAt.z) - home;
        float from = Mathf.Max(first.magnitude, (pace[Storms.HomeKm] + pace[Storms.HomeFadeKm]) * 1000f + OpenSeaPastHomeWaters);
        float bearing = Mathf.Atan2(first.x, first.y);
        for (int ring = 0; ring < GlassRings; ring++)
            for (int k = 0; k < GlassBearings; k++)
            {
                float r = from + ring * GlassRingStep, a = bearing + k * 2f * Mathf.PI / GlassBearings;
                var at = home + new Vector2(Mathf.Round(r * Mathf.Sin(a)), Mathf.Round(r * Mathf.Cos(a)));
                IslandPlan.Near(seed, at, GlassFromLand, glassNear);
                if (glassNear.Count == 0) return at;
            }
        return home + first.normalized * from;
    }

    public static readonly float[] GlassHours = { 13f, 17.9f, 0f };
    public static readonly string[] GlassNames = { "day", "dusk", "night" };
    public const float GlassInto = 30f, GlassFromLand = 4000f, GlassRingStep = 2500f;
    public const int GlassBearings = 12, GlassRings = 4;
    public const double GlassLooks = 6 * 3600.0;

    static readonly List<IslandPlan> glassNear = new();

    public static bool GlassPlace(int seed, double world, PaceSettings pace, out Vector2 at)
    {
        var first = new Vector2(StormAt.x, StormAt.z);
        float from = first.magnitude, bearing = Mathf.Atan2(first.x, first.y);
        for (int ring = 0; ring < GlassRings; ring++)
            for (int k = 0; k < GlassBearings; k++)
            {
                float r = from + ring * GlassRingStep, a = bearing + k * 2f * Mathf.PI / GlassBearings;
                at = new Vector2(Mathf.Round(r * Mathf.Sin(a)), Mathf.Round(r * Mathf.Cos(a)));
                IslandPlan.Near(seed, at, GlassFromLand, glassNear);
                if (glassNear.Count > 0) continue;
                if (!double.IsNaN(WeatherKinds.Next(Calm.Weather, seed, at, world, -GlassInto, pace, GlassLooks))) return true;
            }
        at = first;
        return false;
    }
}
