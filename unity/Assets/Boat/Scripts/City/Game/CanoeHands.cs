using System.Collections.Generic;
using UnityEngine;

// Somebody of a village called from what they do to pull a canoe back up the beach (BoatsLeftAshore): they walk there, go backward before its bow with the rope in their hands as fast as it comes, and walk on to wherever their own day has them next; whoever is asleep, or on the way to bed, is let be.
public static class CanoeHands
{
    public const float Ambles = 1.15f, Worth = 8f, StepLong = 0.8f;

    static Vector2 Flat(Vector3 v) => new(v.x, v.z);

    public static LiveStay Walk(LiveVillage village, IReadOnlyList<Vector2> line, float from, float pace)
    {
        var path = new List<Vector3> { On(village, line[0]) };
        for (int i = 1; i < line.Count; i++)
        {
            int parts = Mathf.Max(1, Mathf.CeilToInt((line[i] - line[i - 1]).magnitude / StepLong));
            for (int k = 1; k <= parts; k++) path.Add(On(village, Vector2.Lerp(line[i - 1], line[i], (float)k / parts)));
        }
        if (path.Count == 1) path.Add(path[0]);
        var along = new float[path.Count];
        for (int i = 1; i < along.Length; i++) along[i] = along[i - 1] + Mathf.Max(1e-4f, (Flat(path[i]) - Flat(path[i - 1])).magnitude);
        return new LiveStay { from = from, to = from + Mathf.Max(0.5f, along[^1] / pace), path = path.ToArray(), along = along };
    }

    static Vector3 On(LiveVillage village, Vector2 p) => new(p.x, Mathf.Max(village.High(p), -0.5f), p.y);

    static int StayAt(List<LiveStay> stays, float t)
    {
        for (int k = 0; k < stays.Count; k++)
            if (t >= stays[k].from && t < stays[k].to) return k;
        return -1;
    }

    public static bool Pulls(LiveVillage village, LivePerson one, float t, BoatPull pull)
    {
        int at = StayAt(one.stays, t);
        if (at < 0 || one.stays[at].post is { abed: true } || one.stays[at].rides || at + 1 < one.stays.Count && one.stays[at].Walks && one.stays[at + 1].post is { abed: true }) return false;
        var stay = one.stays[at];
        var here = stay.Walks ? Flat(village.life.Where(one, t).at) : HomeVillageAlive.Foot(stay.post);
        var there = pull.HandsAt(0f);
        var goes = Walk(village, village.Line(here, there), t, Ambles);
        pull.begins = goes.to;
        var tows = Walk(village, new[] { there, pull.HandsAt(pull.Metres) }, goes.to, BoatPull.Pace);
        tows.backward = true;
        pull.ends = tows.to;
        var stays = one.stays.GetRange(0, at);
        if (t > stay.from + 0.01f) stays.Add(Cut(stay, t));
        stays.Add(goes);
        stays.Add(tows);
        if (!Goes(village, one.stays, at, Flat(tows.path[^1]), tows.to, stays)) return false;
        village.life.Instead(one, stays);
        return true;
    }

    static bool Goes(LiveVillage village, List<LiveStay> day, int at, Vector2 from, float t, List<LiveStay> into)
    {
        for (int k = at; k < day.Count; k++)
        {
            var s = day[k];
            bool toBed = s.Walks && k + 1 < day.Count && day[k + 1].post is { abed: true };
            if (s.Walks && !toBed || s.post is { abed: true }) continue;
            var back = Walk(village, village.Line(from, toBed ? Flat(s.path[0]) : HomeVillageAlive.Foot(s.post)), t, Ambles);
            if (!toBed && back.to > s.to - Worth) continue;
            into.Add(back);
            if (!toBed)
            {
                if (back.to < s.from) back.from += s.from - back.to;
                if (back.from > t + 0.01f) into.Insert(into.Count - 1, new LiveStay { from = t, to = back.from, post = Rests(village, from) });
                back.to = Mathf.Max(back.to, s.from);
                into.Add(new LiveStay { from = back.to, to = s.to, post = s.post });
                into.AddRange(day.GetRange(k + 1, day.Count - k - 1));
                return true;
            }
            float takes = s.to - s.from, leaves = Mathf.Max(back.to, s.from);
            if (leaves > back.to) into.Add(new LiveStay { from = back.to, to = leaves, post = Rests(village, Flat(s.path[0])) });
            into.Add(new LiveStay { from = leaves, to = leaves + takes, path = s.path, along = s.along, going = s.going });
            into.Add(new LiveStay { from = leaves + takes, to = Mathf.Max(day[k + 1].to, leaves + takes + Worth), post = day[k + 1].post });
            return true;
        }
        var last = day[^1];
        if (!last.Walks) return true;
        into.Add(Walk(village, village.Line(from, Flat(last.path[^1])), t, Ambles));
        return true;
    }

    static LivePost Rests(LiveVillage village, Vector2 at) => new() { at = On(village, at), heading = (village.middle - at).normalized, acts = new[] { "rubbing the hands", "hands on the hips", "shading the eyes" }, place = "resting " + Mathf.RoundToInt(at.x * 10f) + " " + Mathf.RoundToInt(at.y * 10f) };

    static LiveStay Cut(LiveStay s, float t)
    {
        if (!s.Walks) return new LiveStay { from = s.from, to = t, post = s.post };
        float gone = (t - s.from) * s.Pace;
        var path = new List<Vector3> { s.path[0] };
        var along = new List<float> { 0f };
        for (int i = 1; i < s.along.Length; i++)
        {
            bool whole = s.along[i] < gone;
            path.Add(whole ? s.path[i] : Vector3.Lerp(s.path[i - 1], s.path[i], (gone - s.along[i - 1]) / Mathf.Max(1e-4f, s.along[i] - s.along[i - 1])));
            along.Add(whole ? s.along[i] : Mathf.Max(gone, along[^1] + 1e-3f));
            if (!whole) break;
        }
        return new LiveStay { from = s.from, to = t, path = path.ToArray(), along = along.ToArray(), going = s.going, backward = s.backward };
    }
}
