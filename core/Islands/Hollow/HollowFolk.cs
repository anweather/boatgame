using System.Collections.Generic;
using System.Linq;
using UnityEngine;

// The people of the hollow for its kept file, as any kept town has them by the hour (TownPerson): those its houses, quays and market give a place (HollowShapes.stands) at the work of it, by the hour of the hall's day (the morning by lamp, the Light with its crowd round the spot, the talking half of the day), and those who go along its ways.
public static class HollowFolk
{
    public const int Salt = 36011;
    public const float SeatAt = 0.3f;

    static (PlacePose pose, bool young, string[] acts)? Does(string what) => what switch
    {
        "sits" => (PlacePose.Sit, false, new[] { "hands in the lap, on a seat", "hands on the knees, on a seat", "chin in hand, on a seat" }),
        "talks" => (PlacePose.Sit, false, new[] { "talking, on a seat", "hands on the knees, on a seat", "a cup in the hand, on a seat" }),
        "eats" => (PlacePose.Sit, false, new[] { "eating, on a seat" }),
        "drinks" => (PlacePose.Sit, false, new[] { "a cup in the hand, on a seat" }),
        "mends" => (PlacePose.Sit, false, new[] { "mending a net", "twisting cord, on a seat", "whittling, on a seat" }),
        "weaves" => (PlacePose.Sit, false, new[] { "weaving" }),
        "learns" => (PlacePose.Sit, true, new[] { "hands in the lap, on a seat", "chin in hand, on a seat" }),
        "plays" => (PlacePose.Stand, true, new[] { "playing with a canoe, on the ground", "listening, standing", "talking, standing" }),
        "washes" or "fills" => (PlacePose.Squat, false, new[] { "filling a gourd, on the heels" }),
        "gathers" => (PlacePose.Squat, false, new[] { "digging, on the heels" }),
        "carries" => (PlacePose.Stand, false, new[] { "packing a basket, standing" }),
        "fishes" => (PlacePose.Stand, false, new[] { "paying out a rope, standing" }),
        "hauls" or "pumps" => (PlacePose.Stand, false, new[] { "hauling" }),
        "stirs" or "cooks" => (PlacePose.Work, false, new[] { "stirring a pot" }),
        "hammers" => (PlacePose.Work, false, new[] { "hammering" }),
        "cuts" => (PlacePose.Work, false, new[] { "packing a basket, standing" }),
        "stands" => (PlacePose.Stand, false, new[] { "listening, standing", "talking, standing", "a cup in the hand, standing", "hands on the hips, standing" }),
        "shouts" or "sells" or "teaches" => (PlacePose.Stand, false, new[] { "talking, standing" }),
        _ => null,
    };

    static readonly string[] OnTheFloor = { "hands in the lap, on the ground", "talking, on the ground", "arms round the knees, knees up" };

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
        var acts = pose == PlacePose.Floor ? OnTheFloor : does.acts;
        int trade = HollowWardrobe.Of(s.what), who = trade >= 0 ? trade : HollowWardrobe.OfAge(i, does.young, old);
        return new TownPerson(new PlacePerson(at, s.faces * Mathf.Rad2Deg, pose, HollowWardrobe.Number(who, acts[i % acts.Length], i), does.young ? 1.22f : 1.6f + 0.16f * Seeded.Unit(1, i, Salt + 1), null, old));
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
                into.Add(new TownPerson(new PlacePerson(way.at[0], 0f, young ? PlacePose.Walk : pose, HollowWardrobe.OfAge(number, young, number % 7 == 5) + 12 * number, young ? 1.2f : 1.66f, null, !young && number % 7 == 5), Underfoot(way.at), 200f * Seeded.Unit(hour, number, Salt + 2)));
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
            into.Add(new TownPerson(new PlacePerson(new Vector3(x, y, z), turn, sits ? PlacePose.Floor : PlacePose.Stand, HollowWardrobe.Number(i == 0 ? 0 : HollowWardrobe.OfAge(i, young, !young && i % 6 == 0), sits ? OnTheFloor[i % 3] : young ? "listening, standing" : i % 9 == 2 ? "shading the eyes, standing" : i % 2 == 0 ? "listening, standing" : "talking, standing", HollowLaying.CrowdFrom + i), young ? 1.2f : 1.68f, null, !young && i % 6 == 0)));
        }
    }
}
