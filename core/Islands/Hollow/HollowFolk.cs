using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The people of the hollow for its kept file, as any kept town has them by the hour (TownPerson): those its houses, quays and market give a place (HollowShapes.stands) at the work of it, by the hour of the hall's day (the morning by lamp, the Light with its crowd round the spot, the talking half of the day), and those who go along its ways.
public static class HollowFolk
{
    public const int Salt = 36011;
    public const float SeatAt = 0.3f;

    static (PlacePose pose, bool young)? Does(string what) => what switch
    {
        "sits" or "talks" or "eats" or "drinks" => (PlacePose.Sit, false),
        "mends" or "weaves" => (PlacePose.Mend, false),
        "learns" => (PlacePose.Sit, true),
        "plays" => (PlacePose.Play, true),
        "washes" or "gathers" => (PlacePose.Squat, false),
        "carries" => (PlacePose.Carry, false),
        "fishes" or "hauls" or "fills" or "pumps" or "stirs" => (PlacePose.Reach, false),
        "cooks" or "cuts" or "hammers" => (PlacePose.Work, false),
        "shouts" => (PlacePose.Wave, false),
        "stands" or "sells" or "teaches" => (PlacePose.Stand, false),
        _ => null,
    };

    static Color ClothOf(string what, int number) => what is "gathers" ? HollowDress.Green : HollowDress.Cloths[number * 7 % HollowDress.Cloths.Length];

    public static IReadOnlyList<TownPerson>[] Of(IReadOnlyList<(string what, Vector3 at, float faces, float high)> stands)
    {
        var hours = new List<TownPerson>[TownKept.Hours];
        for (int h = 0; h < hours.Length; h++)
        {
            hours[h] = new List<TownPerson>();
            for (int i = 0; i < stands.Count; i++)
                if (AtIt(stands[i].what, stands[i].at, h, i) && Placed(stands[i], i) is { } one) hours[h].Add(one);
            Goes(hours[h], h);
        }
        Crowd(hours[(int)PlaceHour.Noon]);
        return hours;
    }

    static bool AtIt(string what, Vector3 at, int hour, int i)
    {
        float share = (PlaceHour)hour switch { PlaceHour.Dawn => 0.75f, PlaceHour.Noon => 0.35f, _ => what is "learns" or "teaches" ? 0f : 0.9f };
        return Seeded.Unit(hour, i, Salt) < share;
    }

    static TownPerson Placed((string what, Vector3 at, float faces, float high) s, int i)
    {
        if (Does(s.what) is not { } does) return null;
        var pose = does.pose == PlacePose.Sit && s.high < SeatAt ? PlacePose.Floor : does.pose;
        bool old = s.what == "sits" && i % 2 == 0;
        var at = PlacePerson.Seated(pose) ? s.at + Vector3.up * s.high : s.at;
        return new TownPerson(new PlacePerson(at, s.faces * Mathf.Rad2Deg, pose, 100 + i, does.young ? 1.22f : 1.6f + 0.16f * Seeded.Unit(1, i, Salt + 1), old ? HollowDress.White : ClothOf(s.what, i), old, old ? PersonDress.Robe : null));
    }

    static readonly (string way, int many)[] Walked = { ("the first street", 6), ("white lane", 5), ("the school lane", 5), ("the back lane", 3), ("the gate quay", 4), ("the keepers' row", 2), ("the weavers' row", 2), ("the highest row", 2), ("the rope walk", 2), ("the year stair", 3), ("the long stair", 1), ("the quiet walk", 1), ("the lane nobody lights", 1) };

    static void Goes(List<TownPerson> into, int hour)
    {
        int number = 0;
        foreach (var (name, many) in Walked)
        {
            var way = HollowPlan.Way(name);
            int out_ = hour == (int)PlaceHour.Noon ? (many + 1) / 2 : many;
            for (int k = 0; k < out_; k++, number++)
            {
                var pose = number % 4 == 1 ? PlacePose.Carry : PlacePose.Walk;
                bool young = number % 9 == 4;
                into.Add(new TownPerson(new PlacePerson(way.at[0], 0f, young ? PlacePose.Walk : pose, 700 + number * 5, young ? 1.2f : 1.66f, HollowDress.Cloths[number * 3 % HollowDress.Cloths.Length]), Underfoot(way.at), 200f * Seeded.Unit(hour, number, Salt + 2)));
            }
        }
    }

    static Vector3[] Underfoot(Vector3[] line)
    {
        var path = new List<Vector3> { line[0] };
        for (int k = 1; k < line.Length; k++)
        {
            int n = Mathf.Max(1, Mathf.CeilToInt((line[k] - line[k - 1]).magnitude / 0.9f));
            for (int i = 1; i <= n; i++) path.Add(Vector3.Lerp(line[k - 1], line[k], (float)i / n));
        }
        for (int i = 0; i < path.Count; i++) path[i] = new Vector3(path[i].x, HollowTown.solid.Ground(path[i].x, path[i].z, path[i].y + 1.2f), path[i].z);
        return path.ToArray();
    }

    static void Crowd(List<TownPerson> into)
    {
        var spot = HollowSun.Spot(0f, HollowPlan.MarketHigh);
        for (int i = 0; i < HollowLaying.CrowdMost; i++)
        {
            float a = i * 2.39996f, r = 3.2f + 1.05f * Mathf.Sqrt(i) + 0.8f * Seeded.Unit(3, i, Salt), x = spot.x + Mathf.Cos(a) * r, z = spot.z + Mathf.Sin(a) * r;
            float y = HollowTown.solid.Ground(x, z, HollowPlan.MarketHigh + 2f);
            if (Mathf.Abs(y - HollowPlan.MarketHigh) > 0.6f || HollowSites.All.Any(s => s.OnRock && s.Off(x, z) < 0.5f) || into.Exists(p => (p.who.at - new Vector3(x, y, z)).sqrMagnitude < 0.5f)) continue;
            bool sits = i % 4 == 1, young = i % 7 == 3;
            float turn = Mathf.Atan2(spot.x - x, spot.z - z) * Mathf.Rad2Deg;
            into.Add(new TownPerson(new PlacePerson(new Vector3(x, y, z), turn, sits ? PlacePose.Floor : young ? PlacePose.Play : PlacePose.Stand, HollowLaying.CrowdFrom + i, young ? 1.2f : 1.68f, i == 0 ? HollowDress.Green : HollowDress.Cloths[i * 5 % HollowDress.Cloths.Length], i % 6 == 0)));
        }
    }
}
