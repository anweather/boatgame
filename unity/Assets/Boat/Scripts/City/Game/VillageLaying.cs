using System;
using System.Collections.Generic;
using UnityEngine;

// Laying something new into a village's day before it is lived (-village-weather; VillageRain, VillageFog): a person's stays cut at a second and taken up again from wherever that left them, by the village's own ways, over its own ground, to their own door. Whoever keeps a raft's hours (LiveVillage.KeepsTheClock) is aboard when it leaves, and nobody over the water walks home (OverTheWater).
public abstract class VillageLaying
{
    public const float Ambles = 1.15f, Worth = 15f, Steps = 0.35f, KnitsPath = 0.8f;

    protected readonly LiveVillage village;

    protected VillageLaying(LiveVillage village) => this.village = village;

    protected Vector2 StoodAt(LivePerson p, LiveStay now, float t) => now == null ? village.DoorOf(p.index) : now.Walks ? Flat(village.life.PlaceAt(p, t) ?? now.path[^1]) : Flat(now.post.Approach);

    protected static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    protected static float Metres(IReadOnlyList<Vector2> line)
    {
        float sum = 0f;
        for (int i = 1; i < line.Count; i++) sum += (line[i] - line[i - 1]).magnitude;
        return sum;
    }

    protected LiveStay Way(IReadOnlyList<Vector2> line, float from, float pace, string going)
    {
        var path = new List<Vector3>();
        for (int i = 0; i < line.Count; i++)
        {
            int parts = i == 0 ? 1 : Mathf.Max(1, Mathf.CeilToInt((line[i] - line[i - 1]).magnitude / KnitsPath));
            for (int k = i == 0 ? 1 : 1; k <= parts; k++)
            {
                var p = i == 0 ? line[0] : Vector2.Lerp(line[i - 1], line[i], (float)k / parts);
                path.Add(new Vector3(p.x, village.High(p), p.y));
            }
        }
        if (path.Count == 1) path.Add(path[0]);
        var along = new float[path.Count];
        for (int i = 1; i < along.Length; i++) along[i] = along[i - 1] + (Flat(path[i]) - Flat(path[i - 1])).magnitude;
        return new LiveStay { from = from, to = from + Mathf.Max(0.5f, along[^1] / pace), path = path.ToArray(), along = along, going = going };
    }

    protected static LiveStay Cut(LiveStay s, float t)
    {
        if (!s.Walks) return new LiveStay { from = s.from, to = t, post = s.post };
        float gone = (t - s.from) * s.Pace;
        int last = 1;
        while (last < s.along.Length - 1 && s.along[last] < gone) last++;
        var cut = new LiveStay { from = s.from, to = t, path = new Vector3[last + 1], along = new float[last + 1], going = s.going, backward = s.backward, rides = s.rides };
        Array.Copy(s.path, cut.path, last + 1);
        Array.Copy(s.along, cut.along, last + 1);
        float len = s.along[last] - s.along[last - 1];
        cut.path[last] = Vector3.Lerp(s.path[last - 1], s.path[last], len > 1e-5f ? Mathf.Clamp01((gone - s.along[last - 1]) / len) : 1f);
        cut.along[last] = Mathf.Max(gone, s.along[last - 1] + 1e-3f);
        return cut;
    }

    protected LivePost Stands(Vector2 at, Vector2 heading, string place, string circle, float steady, params string[] acts) => new()
    {
        at = new Vector3(at.x, village.High(at), at.y), heading = heading, posture = Posture.Stand, steady = steady, acts = acts, place = place, circle = circle, speaks = circle != null,
    };

    protected sealed class Running
    {
        public LivePerson who;
        public Vector2 at, door;
        public float t;
        public bool indoors;

        public LiveStay Last => who.stays.Count > 0 ? who.stays[^1] : null;
    }

    protected void Go(Running r, Vector2 to, float pace, string going)
    {
        if ((to - r.at).magnitude < Steps && !r.indoors) return;
        if (r.indoors) r.at = r.door;
        r.indoors = false;
        var way = Way(village.Line(r.at, to), r.t, pace, LiveWay.Child(r.who) && going == "walking" && pace > 1.9f ? "running away" : going);
        r.who.stays.Add(way);
        r.t = way.to;
        r.at = to;
    }

    protected void Wait(Running r, LivePost post, float to)
    {
        if (to <= r.t + 0.05f) return;
        r.who.stays.Add(new LiveStay { from = r.t, to = to, post = post });
        r.t = to;
        r.at = Flat(post.Approach);
    }

    protected void Home(Running r, float pace, string going = "walking")
    {
        Go(r, r.door, pace, going);
        r.indoors = true;
    }

    protected Vector2 Away(Running r) => r.Last is { Walks: true } w && w.path.Length > 1 && (Flat(w.path[^1]) - Flat(w.path[^2])).sqrMagnitude > 1e-6f ? -(Flat(w.path[^1]) - Flat(w.path[^2])).normalized : Vector2.up;

    public const float Landed = 3f;

    protected static bool OverTheWater(List<LiveStay> day, float t)
    {
        var first = day.Find(s => s.rides);
        var last = day.FindLast(s => s.rides && s.from < t);
        return last != null && (last.to > t || (last.path[^1] - first.path[0]).magnitude > Landed);
    }

    protected float NeedsToTheRaft(Vector2 from, LiveStay ride) => Metres(village.Line(from, Flat(ride.path[0]))) / Ambles;

    static LiveStay From(LiveStay s, float t) => new() { from = t, to = s.to, path = s.path, along = s.along, going = s.going, rides = true };

    bool ByTheRaft(Running r, List<LiveStay> day, int k)
    {
        var s = day[k];
        bool waits = s.along[^1] < 0.1f;
        float needs = NeedsToTheRaft(r.indoors ? r.door : r.at, s), sets = Mathf.Max(r.t, s.from - needs);
        if (sets + needs > (waits ? s.to : s.from + 0.05f)) return false;
        Idle(r, sets);
        Go(r, Flat(s.path[0]), Ambles, "walking");
        if (r.t < s.from) Wait(r, Stands(r.at, Away(r), $"by the raft {r.who.index} {sets:0}", null, 0f, "hands on the hips", "shading the eyes"), s.from);
        r.who.stays.Add(waits && r.t > s.from ? From(s, r.t) : s);
        for (int i = k + 1; i < day.Count; i++) r.who.stays.Add(day[i]);
        return true;
    }

    void Idle(Running r, float till)
    {
        if (till > r.t + 0.05f && !r.indoors)
        {
            if (r.Last is { Walks: false } wait) wait.to = till;
            else Wait(r, Stands(r.at, Away(r), $"after {r.who.index} {till:0}", null, 0f, "hands on the hips", "shading the eyes"), till);
        }
        r.t = till;
    }

    protected void Resume(Running r, List<LiveStay> day)
    {
        bool clock = village.KeepsTheClock(r.who.index);
        for (int k = 0; k < day.Count; k++)
        {
            var s = day[k];
            if (clock && s.rides && !OverTheWater(day, s.from) && ByTheRaft(r, day, k)) return;
            if (s.Walks || s.to < r.t + Worth || clock && OverTheWater(day, s.from)) continue;
            var to = Flat(s.post.Approach);
            var from = r.indoors ? r.door : r.at;
            float needs = Metres(village.Line(from, to)) / Ambles, sets = Mathf.Max(r.t, s.from - needs);
            if (sets + needs > s.to - Worth) continue;
            Idle(r, sets);
            Go(r, to, Ambles, "walking");
            r.who.stays.Add(new LiveStay { from = r.t, to = s.to, post = s.post });
            for (int i = k + 1; i < day.Count; i++) r.who.stays.Add(day[i]);
            return;
        }
        if (!r.indoors) Home(r, Ambles);
    }
}
