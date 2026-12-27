using System;
using System.Collections.Generic;
using UnityEngine;

// The night of any village's people (home's by HomeNights, the near village's and the ordinary islands' by theirs): whoever goes in at dusk goes on through the door to a bed of their own, lies there till they get up, and comes out by the same way; and who of those by the fire stays up late on a fair evening, not the same every day, where nobody walks close past them. Who is away the whole day (out on the reef, with no place of theirs in the village) is in bed only from after dusk till before light.
public sealed class HomeBed
{
    public int who, hut;
    public Vector3 at;
    public Vector2 heading;
    public bool side, covered;
    public List<Vector3> toTheDoor;

    public LivePost Post => new() { at = at, heading = heading, posture = Posture.Lying, steady = 1f, acts = new[] { side ? "asleep on the side" : "asleep on the back" }, place = "abed " + who, speaks = false, roofed = true, abed = true, covered = covered };
}

public static class Nights
{
    public const float From = 18f, Indoors = 0.8f, BeforeDay = 60f, CoolShare = 0.55f, LateFrom = 19f, AwayFrom = 5.2f, AwayTo = 19.6f, FireTo = 21.6f, LateSpread = 1.1f, HomeBy = 23.4f, PastASeat = 0.55f;
    public const int Salt = 14939;

    public static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    public static bool Cool(int seed, int day) => Seeded.Unit(seed, day, Salt + 1) < CoolShare;

    public static List<List<int>> Together(IReadOnlyList<int> people, Predicate<int> child, Predicate<int> old)
    {
        var all = new List<List<int>>();
        var grown = new List<int>();
        var children = new List<int>();
        foreach (int p in people)
            if (child(p)) children.Add(p);
            else if (old(p)) all.Add(new List<int> { p });
            else grown.Add(p);
        if (grown.Count == 2) all.Insert(0, grown);
        else foreach (int p in grown) all.Insert(0, new List<int> { p });
        for (int k = 0; k < children.Count; k++)
            if (k % 2 == 0) all.Add(new List<int> { children[k] });
            else all[all.Count - 1].Add(children[k]);
        return all;
    }

    public static List<LiveStay> With(IReadOnlyList<LiveStay> day, HomeBed bed, bool coolBefore, bool cool, Func<Vector2, Vector2, IReadOnlyList<Vector3>> outside, float hour)
    {
        float end = 24f * hour + BeforeDay, dusk = WalkedTime.Clock(From) * hour;
        bed.covered = coolBefore;
        var slept = bed.Post;
        bed.covered = cool;
        var post = bed.Post;
        var stays = new List<LiveStay>(day);
        if (stays.Count == 0)
        {
            stays.Add(new LiveStay { from = -BeforeDay, to = WalkedTime.Clock(AwayFrom) * hour, post = slept });
            stays.Add(new LiveStay { from = WalkedTime.Clock(AwayTo) * hour, to = end, post = post });
            return stays;
        }
        var goes = Line(bed.toTheDoor, Starts(stays[0]), outside);
        float leaves = stays[0].from - Seconds(goes);
        if (leaves > VillageLife.Settles)
        {
            stays.Insert(0, Walk(goes, leaves, stays[0].from));
            stays.Insert(0, new LiveStay { from = -BeforeDay, to = leaves, post = slept });
        }
        var last = stays[^1];
        if (last.to >= end - BeforeDay) return stays;
        float from = Mathf.Max(last.to, dusk);
        var comes = Line(bed.toTheDoor, from > last.to + 1f ? Flat(bed.toTheDoor[^1]) : Ends(last), outside);
        var back = new List<Vector3>();
        for (int k = comes.Count - 1; k >= 0; k--) back.Add(comes[k]);
        stays.Add(Walk(back, from, from + Seconds(back)));
        stays.Add(new LiveStay { from = stays[^1].to, to = Mathf.Max(end, stays[^1].to + BeforeDay), post = post });
        return stays;
    }

    static Vector2 Starts(LiveStay s) => s.Walks ? Flat(s.path[0]) : HomeVillageAlive.Foot(s.post);

    static Vector2 Ends(LiveStay s) => s.Walks ? Flat(s.path[^1]) : HomeVillageAlive.Foot(s.post);

    static List<Vector3> Line(List<Vector3> inside, Vector2 to, Func<Vector2, Vector2, IReadOnlyList<Vector3>> outside)
    {
        var line = new List<Vector3>(inside);
        var door = Flat(line[^1]);
        if ((to - door).magnitude <= 0.05f) return line;
        var path = outside(door, to);
        for (int i = 1; i < path.Count; i++) line.Add(path[i]);
        return line;
    }

    static float Seconds(IReadOnlyList<Vector3> line)
    {
        float metres = 0f;
        for (int i = 1; i < line.Count; i++) metres += (Flat(line[i]) - Flat(line[i - 1])).magnitude;
        return Mathf.Max(0.5f, metres / Indoors);
    }

    static LiveStay Walk(List<Vector3> line, float from, float to)
    {
        var along = new float[line.Count];
        for (int i = 1; i < along.Length; i++) along[i] = along[i - 1] + Mathf.Max(1e-4f, (Flat(line[i]) - Flat(line[i - 1])).magnitude);
        return new LiveStay { from = from, to = to, path = line.ToArray(), along = along };
    }

    public static void StayUp(List<LivePerson> people, IReadOnlyList<int> may, int most, int seed, int day, float hour)
    {
        int first = may.Count > 0 ? (int)(Seeded.Unit(seed, day, Salt) * may.Count) % may.Count : 0, kept = 0;
        for (int k = 0; k < may.Count && kept < most; k++)
        {
            var one = people[may[(first + k) % may.Count]];
            if (one.stays.Count < 2) continue;
            LiveStay home = one.stays[^1], sits = one.stays[^2];
            if (!home.Walks || sits.Walks) continue;
            float until = Mathf.Min(WalkedTime.Clock(FireTo + LateSpread * Seeded.Unit(seed, one.index * 64 + 1, day, Salt)) * hour, WalkedTime.Clock(HomeBy) * hour - (home.to - home.from)), was = sits.to;
            if (until <= was + 1f) continue;
            if (InTheWay(Flat(sits.post.at), was, until, one, people)) continue;
            (sits.to, home.from, home.to) = (until, until, until + home.to - home.from);
            kept++;
        }
    }

    static bool InTheWay(Vector2 seat, float from, float to, LivePerson one, List<LivePerson> people)
    {
        foreach (var o in people)
            if (o != one && o.stays.Exists(s => s.Walks && s.to >= from && s.from <= to && Passes(s, seat))) return true;
        return false;
    }

    public static bool Passes(LiveStay walk, Vector2 seat)
    {
        for (int i = 1; i < walk.path.Length; i++)
            if (HomeWay.Segment(seat, Flat(walk.path[i - 1]), Flat(walk.path[i])) < PastASeat) return true;
        return false;
    }
}
