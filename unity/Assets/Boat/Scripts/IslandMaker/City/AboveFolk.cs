using System.Collections.Generic;
using UnityEngine;

// Who is on a city's second level at a moment (#1794, CityAbove): those who cross, each from a door under one cap round its deck, over a bridge and round the next deck to another door and back, keeping outside the stair's well and to their own hand of the boards; and those who stand by their door and look down. Told from the plan, the hour and the clock alone, so every player sees the same; most at dusk, when the bridges are the way home, few by night. No path of theirs leaves the boards.
public readonly struct AbovePerson
{
    public readonly int who;
    public readonly Vector3 at;
    public readonly Vector2 heading;
    public readonly float pace;
    public readonly bool carries;

    public AbovePerson(int who, Vector3 at, Vector2 heading, float pace, bool carries) => (this.who, this.at, this.heading, this.pace, this.carries) = (who, at, heading, pace, carries);
}

public sealed class AboveFolk
{
    public const float Pace = 1.15f, Rests = 9f, FromTheRim = 0.72f, Beside = 0.3f, ArcStep = 0.5f, AtTheDoor = 0.95f;
    public const int WalkersABridge = 2;

    sealed class Walk
    {
        public int who;
        public float starts, bold;
        public readonly List<Vector3> line = new();
        public readonly List<float> along = new() { 0f };

        public void Add(Vector3 p)
        {
            if (line.Count > 0) along.Add(along[along.Count - 1] + (p - line[line.Count - 1]).magnitude);
            line.Add(p);
        }

        public float Length => along[along.Count - 1];
    }

    readonly CityAbove above;
    readonly List<Walk> walks = new();
    readonly List<(int who, Vector3 at, Vector2 heading, float bold)> standing = new();

    static float U(int k, int salt) => Seeded.Unit(1861, k, salt);

    public AboveFolk(CityAbove above)
    {
        this.above = above;
        int who = 0;
        foreach (var s in above.spans)
            for (int k = 0; k < WalkersABridge; k++, who++)
            {
                var w = new Walk { who = who, starts = U(who, 1), bold = U(who, 2) };
                Way(w, s, who);
                walks.Add(w);
            }
        foreach (var r in above.rooms)
        {
            var (at, round) = above.Deck(r.cap);
            float turn = r.angle + (U(who, 3) < 0.5f ? 1f : -1f) * AtTheDoor / (round + above.wide);
            standing.Add((who, On(at, round, turn), new Vector2(Mathf.Cos(turn), Mathf.Sin(turn)), U(who, 2)));
            who++;
        }
    }

    Vector3 On(Vector3 at, float round, float turn) => at + new Vector3(Mathf.Cos(turn), 0f, Mathf.Sin(turn)) * (round + above.wide - FromTheRim);

    void Way(Walk w, AboveSpan s, int who)
    {
        Arc(w, s.from, DoorBy(s.from, who), s.b - s.a, true);
        int parts = Mathf.Max(4, Mathf.RoundToInt(s.Flat / 1.4f));
        for (int k = 0; k <= parts; k++) w.Add(s.At(k / (float)parts));
        Arc(w, s.to, DoorBy(s.to, who + 7), s.a - s.b, false);
    }

    float DoorBy(int cap, int who)
    {
        var doors = new List<float>();
        foreach (var r in above.RoomsOf(cap)) doors.Add(r.angle);
        return doors.Count > 0 ? doors[(int)(U(who, 4) * doors.Count) % doors.Count] : U(who, 5) * Mathf.PI * 2f;
    }

    void Arc(Walk w, int cap, float door, Vector3 toBridge, bool first)
    {
        var (at, round) = above.Deck(cap);
        float bridge = Mathf.Atan2(toBridge.z, toBridge.x), far = Mathf.DeltaAngle(door * Mathf.Rad2Deg, bridge * Mathf.Rad2Deg) * Mathf.Deg2Rad;
        int parts = Mathf.Max(1, Mathf.CeilToInt(Mathf.Abs(far) * (round + above.wide) / ArcStep));
        for (int k = 0; k <= parts; k++) w.Add(On(at, round, door + far * (first ? k : parts - k) / parts));
    }

    public static float Share(float hour) => hour < 5f || hour >= 23.5f ? 0.08f : hour < 7f ? 0.4f : hour < 17f ? 0.55f : hour < 21f ? 0.95f : 0.4f;

    public List<AbovePerson> At(float hour, double seconds)
    {
        var all = new List<AbovePerson>();
        At(hour, seconds, all);
        return all;
    }

    public void At(float hour, double seconds, List<AbovePerson> into)
    {
        float share = Share(hour);
        foreach (var w in walks)
            if (w.bold < share) into.Add(Walking(w, seconds));
        foreach (var (who, at, heading, bold) in standing)
            if (bold < share * 0.6f) into.Add(new AbovePerson(who, at, heading, 0f, false));
    }

    static AbovePerson Walking(Walk w, double seconds)
    {
        float leg = w.Length / Pace + Rests;
        float t = (float)((seconds + w.starts * leg * 2.0) % (leg * 2.0));
        bool back = t >= leg;
        float gone = Mathf.Min(w.Length, (back ? t - leg : t) * Pace), along = back ? w.Length - gone : gone;
        int k = 1;
        while (k < w.line.Count - 1 && w.along[k] < along) k++;
        Vector3 a = w.line[k - 1], b = w.line[k];
        var p = Vector3.Lerp(a, b, Mathf.InverseLerp(w.along[k - 1], w.along[k], along));
        var way = new Vector2(b.x - a.x, b.z - a.z).normalized * (back ? -1f : 1f);
        bool rests = gone >= w.Length;
        return new AbovePerson(w.who, p + new Vector3(way.y, 0f, -way.x) * Beside, way, rests ? 0f : Pace, w.who % 3 == 0);
    }
}
