using System.Collections.Generic;
using UnityEngine;

// The castle town's people alive for one day (#1824): each out of their own door by their hour (CastleCast), along their kept way (CastleKept) to the place the town's plan gives them, at it with whoever is near, a turn home at noon for some, and home by evening; those who go to and fro walk their round and stop at its ends. When it rains nearly all go in and come out again after. A bridge drawn up stops whoever comes to it: they wait on their side until it is down, and go on from there (Bridges). All of it from the seed and the clock, so every machine has the same people in the same places; the bridges' times are the one thing told (CastleBridges).
public sealed class CastleAlive : LiveVillage
{
    public const float NearHome = 0.4f, Ambles = 1.2f, Old = 0.85f, Lifted = 0.02f, Settled = 6f, Rests = 9f, InRain = 0.12f, GoesInBy = 70f, ComesOutBy = 150f, Together = 2.75f, Waits = 1.1f;

    public readonly struct Span
    {
        public readonly Vector2 at, outward;
        public readonly float from, to;

        public Span(Vector2 at, Vector2 outward, float from, float to) => (this.at, this.outward, this.from, this.to) = (at, outward, from, to);

        public bool Holds(Vector2 p, float grown = 0f)
        {
            Vector2 by = p - at;
            float along = Vector2.Dot(by, outward), across = Mathf.Abs(by.x * outward.y - by.y * outward.x);
            return along > from - grown && along < to + grown && across < 2.6f + grown;
        }
    }

    public readonly struct Shut
    {
        public readonly int gate;
        public readonly float from, to;

        public Shut(int gate, float from, float to) => (this.gate, this.from, this.to) = (gate, from, to);
    }

    public readonly IReadOnlyList<CastlePerson> cast;
    public readonly Vector2 at;
    readonly IReadOnlyList<Span> spans;
    readonly IReadOnlyList<Shut> shut;
    readonly VillageSky sky;
    readonly LivePost[] posts;
    readonly LiveStay[] goes;

    public override float TalksWithin => 60f;

    public CastleAlive(int seed, IReadOnlyList<CastlePerson> cast, Vector2 at, PeopleRows rows, IReadOnlyDictionary<string, PersonFrame> frames, float secondsAnHour, int day, VillageSky sky = null, IReadOnlyList<Span> spans = null, IReadOnlyList<Shut> shut = null)
    {
        (this.cast, this.at, this.sky, this.day, this.secondsAnHour) = (cast, at, sky, day, secondsAnHour);
        this.spans = spans ?? new Span[0];
        this.shut = shut ?? new Shut[0];
        middle = at;
        var wear = new List<bool>();
        var people = new List<LivePerson>();
        var circles = Circles();
        posts = new LivePost[cast.Count];
        goes = new LiveStay[cast.Count];
        for (int i = 0; i < cast.Count; i++)
        {
            var (row, hat) = CastleCast.Row(rows, cast[i], i);
            wear.Add(hat);
            var one = new LivePerson { index = i, name = rows.All[row].name, row = rows.All[row], frame = frames[rows.All[row].model] };
            posts[i] = Post(i, circles[i]);
            goes[i] = cast[i].way == null ? null : Along(cast[i].way, 0f, Pace(i), Going(i));
            one.stays.AddRange(Day(i, seed));
            people.Add(one);
        }
        hats = wear;
        life = new VillageLife(seed, people);
    }

    float Pace(int i) => cast[i].role == CastleRole.Old ? Old : Ambles * (0.92f + 0.16f * Seeded.Unit(i, 18241));

    string Going(int i) => cast[i].act is "carrying a basket" or "a jar on the head, going" ? cast[i].act : "walking";

    Vector3 Put(Vector3 p) => new(p.x + at.x, p.y + Lifted, p.z + at.y);

    int[] Circles()
    {
        var of = new int[cast.Count];
        for (int i = 0; i < of.Length; i++) of[i] = i;
        int Root(int i) => of[i] == i ? i : of[i] = Root(of[i]);
        for (int a = 0; a < of.Length; a++)
        {
            if (Alone(cast[a])) continue;
            for (int b = a + 1; b < of.Length; b++)
                if (!Alone(cast[b]) && (cast[a].at - cast[b].at).sqrMagnitude < Together * Together && Mathf.Abs(cast[a].high - cast[b].high) < 1f) of[Root(a)] = Root(b);
        }
        for (int i = 0; i < of.Length; i++) of[i] = Root(i);
        return of;
    }

    static bool Alone(CastlePerson p) => p.walks != null || p.act is CastleFolk.Guarding or CastleFolk.Loosing;

    static readonly string[] stands = { "listening", "hands on the hips", "pointing the way", "shading the eyes", "nodding" }, sits = { "drinking", "eating", "elbows on the knees", "hands on the knees", "chin in hand" }, plays = { "hopping", "clapping", "cheering" };

    static string[] Acts(CastlePerson p, Posture posture)
    {
        var own = new List<string> { VillageLife.Does(PersonActs.Of(p.act)) };
        if (PersonActs.Of(p.act).posture == Posture.Own) own[0] = p.act;
        foreach (string a in p.role == CastleRole.Child && posture == Posture.Stand ? plays : posture == Posture.Seat ? sits : stands)
            if (own.Count < 4 && !own.Contains(a)) own.Add(a);
        return own.ToArray();
    }

    LivePost Post(int i, int circle)
    {
        var p = cast[i];
        var act = PersonActs.Of(p.act);
        var posture = act.posture == Posture.Go ? Posture.Stand : act.movesSeat >= 0f ? Posture.Seat : act.posture == Posture.Own ? Posture.Stand : act.posture;
        float a = p.turn * Mathf.Deg2Rad;
        bool works = act.atWork || p.act == CastleFolk.Guarding;
        string place = "castle " + circle;
        return new LivePost
        {
            at = Put(new Vector3(p.at.x, p.high, p.at.y)), heading = new Vector2(Mathf.Sin(a), Mathf.Cos(a)), posture = posture, steady = p.act is CastleFolk.Guarding or CastleFolk.Loosing ? 1.1f : works ? 0.85f : 0.3f,
            acts = act.posture == Posture.Go ? new[] { "listening", "hands on the hips", "shading the eyes" } : Acts(p, posture), place = place, circle = Alone(p) ? null : place, speaks = !works, roofed = p.indoors,
        };
    }

    LiveStay Along(List<Vector3> line, float begins, float pace, string going, bool back = false)
    {
        var path = new Vector3[line.Count];
        for (int k = 0; k < path.Length; k++) path[k] = Put(line[back ? path.Length - 1 - k : k]);
        return Along(path, begins, pace, going);
    }

    static LiveStay Along(Vector3[] path, float begins, float pace, string going)
    {
        var along = new float[path.Length];
        for (int k = 1; k < along.Length; k++) along[k] = along[k - 1] + Mathf.Max(0.01f, new Vector2(path[k].x - path[k - 1].x, path[k].z - path[k - 1].z).magnitude);
        return new LiveStay { from = begins, to = begins + Mathf.Max(0.5f, along[^1] / pace), path = path, along = along, going = going };
    }

    List<(float from, float to)> Out(int i, int seed)
    {
        var (a, b) = CastleCast.Hours(cast[i], i);
        float U(int k) => Seeded.Unit(seed, i, day, 18250 + k);
        bool night = CastleCast.AtNight(cast[i], i) || cast[i].role == CastleRole.Guard && cast[i].way == null;
        float late = night ? 0f : 0.35f * (U(0) - 0.5f);
        var all = new List<(float, float)> { (night ? 0f : SecondsAt(Mathf.Clamp(a + late, 0f, 23f)), night ? 24f * secondsAnHour + 1f : SecondsAt(Mathf.Clamp(b + late, 1f, 23.95f))) };
        if (!cast[i].indoors && !night && a < 10f && (goes[i]?.to ?? 0f) < NearHome * secondsAnHour && U(1) < 0.4f) Without(all, SecondsAt(11.7f + 1f * U(2)), SecondsAt(12.9f + 0.9f * U(3)));
        if (sky == null || cast[i].indoors || night || U(4) < InRain) return all;
        foreach (var s in sky.rain) Without(all, s.from + GoesInBy * U(5), s.to + ComesOutBy * U(6));
        return all;
    }

    static void Without(List<(float from, float to)> all, float from, float to)
    {
        for (int k = all.Count - 1; k >= 0; k--)
        {
            var (a, b) = all[k];
            if (b <= from || a >= to) continue;
            all.RemoveAt(k);
            if (b > to) all.Insert(k, (to, b));
            if (a < from) all.Insert(k, (a, from));
        }
    }

    List<LiveStay> Day(int i, int seed)
    {
        var stays = new List<LiveStay>();
        float walk = goes[i]?.to ?? 0f, last = 24f * secondsAnHour;
        foreach (var (asked, to) in Out(i, seed))
        {
            float from = stays.Count > 0 ? Mathf.Max(asked, stays[^1].to + 1f) : asked;
            bool dawns = from <= 0f, night = to >= last;
            float there = dawns ? 0f : from + walk, leaves = night ? to : Mathf.Min(to, last - walk - 1f);
            if (leaves - there < Settled) continue;
            if (!dawns && goes[i] != null) stays.Add(Along(cast[i].way, from, goes[i].Pace, goes[i].going));
            if (cast[i].walks != null) leaves = Rounds(i, stays, there, leaves);
            else stays.Add(new LiveStay { from = there, to = leaves, post = posts[i] });
            if (!night && goes[i] != null) stays.Add(Along(cast[i].way, leaves, goes[i].Pace, goes[i].going == "walking" ? "walking" : goes[i].going, true));
        }
        return shut.Count == 0 ? stays : Held(stays);
    }

    float Rounds(int i, List<LiveStay> stays, float now, float until)
    {
        var line = cast[i].walks;
        var ends = new[] { posts[i].At(Put(line[^1])), posts[i].At(Put(line[0])) };
        float a = line.Count > 1 ? 1f : 0f;
        ends[0].heading = Way(line[^2], line[^1]);
        ends[1].heading = Way(line[1], line[0]) * a;
        ends[0].place = ends[0].place + " far";
        for (int k = 0; now < until || k % 2 == 1; k++)
        {
            var leg = Along(line, now, cast[i].pace > 0f ? cast[i].pace : Ambles, Going(i), k % 2 == 1);
            stays.Add(leg);
            stays.Add(new LiveStay { from = leg.to, to = leg.to + Rests, post = ends[k % 2] });
            now = leg.to + Rests;
        }
        return now;
    }

    static Vector2 Way(Vector3 a, Vector3 b)
    {
        var way = new Vector2(b.x - a.x, b.z - a.z);
        return way.sqrMagnitude < 1e-6f ? Vector2.up : way.normalized;
    }

    List<LiveStay> Held(List<LiveStay> stays)
    {
        float late = 0f;
        var all = new List<LiveStay>();
        foreach (var s in stays)
        {
            if (!s.Walks)
            {
                all.Add(new LiveStay { from = s.from + late, to = Mathf.Max(s.to, s.from + late + Settled), post = s.post });
                late = all[^1].to - s.to;
                continue;
            }
            Crossed(s, ref late, all);
        }
        return all;
    }

    void Crossed(LiveStay s, ref float late, List<LiveStay> all)
    {
        float pace = s.Pace, begins = s.from + late;
        int first = 0;
        for (int k = 1; k < s.path.Length; k++)
        {
            if (Over(s.path[k]) is not { } gate || Over(s.path[k - 1]) == gate) continue;
            float comes = begins + (s.along[k - 1] - s.along[first]) / pace;
            if (Opens(gate, comes, comes + 14f / pace) is not { } opens) continue;
            int stop = Mathf.Max(first, k - 1);
            if (stop > first) all.Add(Piece(s, first, stop, begins, pace));
            float held = stop > first ? all[^1].to : begins;
            var way = Way(s.path[stop], s.path[Mathf.Min(k + 1, s.path.Length - 1)]);
            all.Add(new LiveStay { from = held, to = opens + Waits, post = new LivePost { at = s.path[stop], heading = way, posture = Posture.Stand, acts = new[] { "hands on the hips", "listening", "shading the eyes" }, place = "castle bridge " + gate + (Vector2.Dot(way, spans[gate].outward) > 0f ? " in" : " out"), speaks = false } });
            (first, begins) = (stop, opens + Waits);
        }
        all.Add(first == 0 ? Along(s.path, begins, pace, s.going) : Piece(s, first, s.path.Length - 1, begins, pace));
        late = all[^1].to - s.to;
    }

    static LiveStay Piece(LiveStay s, int from, int to, float begins, float pace) => Along(s.path[from..(to + 1)], begins, pace, s.going);

    int? Over(Vector3 p)
    {
        for (int g = 0; g < spans.Count; g++)
            if (spans[g].Holds(new Vector2(p.x - at.x, p.z - at.y), 0.4f)) return g;
        return null;
    }

    float? Opens(int gate, float from, float to)
    {
        float? opens = null;
        foreach (var s in shut)
            if (s.gate == gate && s.from < Mathf.Max(to, opens ?? to) && s.to > from) opens = Mathf.Max(opens ?? 0f, s.to);
        return opens;
    }

    public bool On(int gate, float t)
    {
        foreach (var p in life.people)
        {
            if (goes[p.index] == null && cast[p.index].walks == null) continue;
            if (life.PlaceAt(p, t) is { } here && spans[gate].Holds(new Vector2(here.x - at.x, here.z - at.y))) return true;
        }
        return false;
    }
}
