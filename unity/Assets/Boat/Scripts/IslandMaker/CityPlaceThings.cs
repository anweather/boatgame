using System.Collections.Generic;
using UnityEngine;

// What stands in each of a city's places (C97): the well and its trough, the stalls, the carters' yard, the shrine, the gate's yard.
public static class CityPlaceThings
{
    public const float FurnitureOut = 0.62f;
    public const float ShrineOut = 0.4f, ShrineBench = 3f;

    public static List<(string kind, Vector2 at, Vector2 facing)> FurnitureOf(CityPlan plan, CityArea place)
    {
        var things = new List<(string, Vector2, Vector2)>();
        var arms = new List<float>();
        foreach (var m in CityMeetings.Find(plan))
            if (m.place == place)
                foreach (var a in m.arms) arms.Add(a.bearing);
        if (arms.Count == 0)
        {
            var streets = plan.streets.FindAll(s => s.kind != CityStreetKind.Bridge && s.way.points.Count > 1);
            var round = new CityMeetings.Meeting { at = place.at, spread = place.radius };
            CityMeetings.ReadArms(round, streets, streets.ConvertAll(CityStreetCrossings.Line), place.radius + 1f);
            foreach (var a in round.arms) arms.Add(a.bearing);
        }
        arms.Sort();
        var gaps = new List<(float mid, float size)>();
        for (int k = 0; k < arms.Count; k++)
        {
            float a = arms[k], b = arms[(k + 1) % arms.Count];
            float gap = arms.Count == 1 ? 360f : Mathf.Repeat(b - a, 360f);
            gaps.Add((a + gap * 0.5f, gap));
        }
        if (gaps.Count == 0) gaps.Add((90f, 360f));
        gaps.Sort((x, y) => y.size.CompareTo(x.size));
        Vector2 Out(float bearing, float share) => place.at + new Vector2(Mathf.Cos(bearing * Mathf.Deg2Rad), Mathf.Sin(bearing * Mathf.Deg2Rad)) * place.radius * share;
        if (place.use == CityPlaces.Shrined)
        {
            var at = Out(gaps[0].mid, ShrineOut);
            var toward = (place.at - at).sqrMagnitude > 1e-4f ? (place.at - at).normalized : Vector2.up;
            things.Add(("censer", at, toward));
            var side = new Vector2(toward.y, -toward.x);
            things.Add(("bench", at + side * ShrineBench, -side));
            things.Add(("bench", at - side * ShrineBench, side));
        }
        else if (place.use == CityPlaces.Sarsen)
        {
            things.Add((CitySquares.Stone, place.at, Vector2.up));
            foreach (var (mid, size) in gaps)
            {
                if (size < CityMeetings.SquareLeast) continue;
                var at = Out(mid, FurnitureOut);
                things.Add(("bench", at, (place.at - at).normalized));
            }
        }
        else if (place.use == CityPlaces.Well || place.use == CityPlaces.Gate)
        {
            var at = Out(gaps[0].mid, FurnitureOut * 0.7f);
            var toward = (place.at - at).sqrMagnitude > 1e-4f ? (place.at - at).normalized : Vector2.up;
            things.Add(place.use == CityPlaces.Well ? ("well-head", at, Vector2.up) : ("bench", at, toward));
            things.Add(("trough", at + new Vector2(toward.y, -toward.x) * 2.4f, toward));
        }
        else
            foreach (var (mid, size) in gaps)
            {
                if (size < CityMeetings.SquareLeast) continue;
                var at = Out(mid, FurnitureOut);
                things.Add((place.use == CityPlaces.Stalls ? "stall" : "bench", at, (place.at - at).normalized));
            }
        return things;
    }
}
