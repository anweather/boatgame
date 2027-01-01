using System.Collections.Generic;
using UnityEngine;

// A place's people alive (#149): given each one's stays through a day (LiveStay: a post with the acts that belong to it, or a way walked), what every one of them is doing at any second, the same on every machine with nothing sent, for it is worked out from the seed and the clock alone. Time goes in beats of a few seconds shared by a place; in each beat everybody there is given an act of their own by a matching, so no two do the same thing at once, and in each circle that talks one speaks and the rest look to them. Somebody at work keeps at it and now and then looks up. From graveFrom on nobody's face smiles at what their hands do.
public sealed class LivePost
{
    public Vector3 at;
    public Vector2 heading = Vector2.up;
    public float seat = PersonActing.SeatHigh, steady;
    public Posture posture = Posture.Stand;
    public string[] acts;
    public string place, circle;
    public bool speaks = true, teller, roofed, stool, looksUp, abed, covered;
    public int firstActWith = -1;
    public float ringRadius, ringFrom;
    public Vector3 ringAt;
    public bool chaser;
    public Vector3? gaze;
    public (Vector2 middle, float reach)? keepsWithin;

    public bool Holds(Vector2 place) => keepsWithin is not { } k || (place - k.middle).magnitude <= k.reach;

    internal PersonAct sleeps;

    public bool Rings => ringRadius > 0f;

    public LivePost At(Vector3 place)
    {
        var other = (LivePost)MemberwiseClone();
        other.at = place;
        return other;
    }

    public Vector3 Approach => at + new Vector3(heading.x, 0f, heading.y).normalized * (posture switch { Posture.Seat => 0.5f, Posture.Floor or Posture.KneesUp or Posture.Kneel => 0.25f, _ => 0f });
}

public sealed class LiveStay
{
    public float from, to;
    public LivePost post;
    public Vector3[] path;
    public float[] along;
    public string going = "walking";
    public bool backward, rides, climbs;

    public bool Walks => post == null;
    public float Metres => along == null ? 0f : along[along.Length - 1];
    public float Pace => to > from ? Metres / (to - from) : 0f;
}

public sealed class LivePerson
{
    public int index;
    public string name;
    public PersonRow row;
    public PersonFrame frame;
    public readonly List<LiveStay> stays = new();

    public LiveStay StayAt(float t)
    {
        foreach (var s in stays)
            if (t >= s.from && t < s.to) return s;
        return null;
    }
}

public struct LiveNow
{
    public bool seen, speaks, walks;
    public Vector3 at;
    public float turn, seat, actTime, wasTime, wasSeat, share, pace;
    public PersonAct act, was;
    public Vector3? looks;
    public FaceShape mood;
    public float feels;
    public bool wet;
    public LiveStay stay;
    public Quaternion tipped;
    public Vector2 bends;
    public Vector3 reaches;
    public float reached;

    public readonly bool KeepsHold => was != null && act != null && was.thing == act.thing && act.thing == PersonThing.FirePot;

    public readonly bool Abed => seen && !walks && stay != null && !stay.Walks && stay.post.abed;

    public readonly bool Tipped => tipped.x != 0f || tipped.y != 0f || tipped.z != 0f || tipped.w != 0f;

    public readonly Quaternion Turned => Tipped ? tipped : Quaternion.Euler(0f, turn, 0f);
}

public sealed class VillageLife
{
    public const float Beat = 6f, Settles = 1.4f, Changes = 0.55f, StrideMetres = 1.01f, EyeHigh = 0.93f, RunMetres = 1.45f, RunSteps = 1.72f, Joins = 9f, GlanceShare = 0.34f, SpeechShare = 0.72f;
    public const int Salt = 14901;

    static readonly string[] speech = { "talking", "shrugging", "telling them no", "pointing up", "pointing the way", "beckoning" };
    static readonly string[] others = { "nodding", "hands in the lap", "hands on the knees", "a hand to the ear", "listening", "hands on the hips", "arms round the knees", "leaning back", "chin in hand", "rubbing the hands", "clapping", "a cup in the hand", "drinking" };

    public readonly int seed;
    public readonly List<LivePerson> people;
    public float graveFrom = float.PositiveInfinity;
    const int BeatsKept = 2000;
    Dictionary<(string place, int beat), Given> given = new(), before = new();
    readonly Dictionary<string, List<(LivePerson who, LiveStay stay)>> places = new();

    sealed class Given
    {
        static readonly Dictionary<string, int> nobody = new();
        int[] who;
        PersonAct[] does;

        public Dictionary<string, int> speakers { get; private set; } = nobody;

        public void Speaks(string circle, int person)
        {
            if (speakers == nobody) speakers = new Dictionary<string, int>();
            speakers[circle] = person;
        }

        public void For(int people) => (who, does) = (new int[people], new PersonAct[people]);

        public void Does(int k, int person, PersonAct act) => (who[k], does[k]) = (person, act);

        public PersonAct Of(int person) => Try(person, out var act) ? act : throw new KeyNotFoundException("nobody of that number is here");

        public bool Try(int person, out PersonAct act)
        {
            for (int k = 0; k < who.Length; k++)
                if (who[k] == person)
                {
                    act = does[k];
                    return true;
                }
            act = null;
            return false;
        }
    }

    readonly List<(LivePerson who, LiveStay stay)> here = new();
    readonly List<List<PersonAct>> options = new(), spare = new();
    readonly List<(float score, PersonAct act)> scored = new();
    readonly Dictionary<string, int> takenBy = new();
    readonly HashSet<string> tried = new();

    public VillageLife(int seed, List<LivePerson> people)
    {
        this.seed = seed;
        this.people = people;
        Places();
    }

    void Places()
    {
        foreach (var p in people)
            foreach (var s in p.stays)
            {
                if (s.Walks) continue;
                if (!places.TryGetValue(s.post.place, out var l)) places[s.post.place] = l = new List<(LivePerson, LiveStay)>();
                l.Add((p, s));
            }
    }

    public void Instead(LivePerson who, IReadOnlyList<LiveStay> stays)
    {
        who.stays.Clear();
        who.stays.AddRange(stays);
        Again();
    }

    public IReadOnlyDictionary<string, PersonFrame> Frames
    {
        get
        {
            var all = new Dictionary<string, PersonFrame>();
            foreach (var p in people) all[p.row.model] = p.frame;
            return all;
        }
    }

    static int Key(string s)
    {
        int h = 17;
        foreach (char c in s) h = unchecked(h * 31 + c);
        return h & 0xFFFFFF;
    }

    float U(int a, int b, int c) => Seeded.Unit(seed, a, b, Salt + c);

    float Offset(string place) => Beat * Seeded.Unit(seed, Key(place), Salt);

    public int BeatOf(string place, float t) => Mathf.FloorToInt((t + Offset(place)) / Beat);

    float Starts(string place, int beat) => beat * Beat - Offset(place);

    public float IntoBeat(string place, float t) => t - Starts(place, BeatOf(place, t));

    public static string Does(PersonAct a) => a.Does;

    static readonly System.Collections.Concurrent.ConcurrentDictionary<(string name, Posture posture), PersonAct> actsFor = new();

    public static PersonAct ActFor(string name, Posture posture)
    {
        if (PersonActs.Has(name)) return PersonActs.Of(name);
        if (actsFor.TryGetValue((name, posture), out var known)) return known;
        string with = name + ", " + PersonActs.Word(posture);
        return actsFor[(name, posture)] = PersonActs.Has(with) ? PersonActs.Of(with) : null;
    }

    Given At(string place, int beat)
    {
        if (given.TryGetValue((place, beat), out var g)) return g;
        if (given.Count > BeatsKept)
        {
            (given, before) = (before, given);
            given.Clear();
        }
        if (before.TryGetValue((place, beat), out g)) return given[(place, beat)] = g;
        return given[(place, beat)] = Made(place, beat);
    }

    Given Made(string place, int beat)
    {
        var g = new Given();
        float from = Starts(place, beat), to = from + Beat;
        here.Clear();
        foreach (var m in places[place])
            if (m.stay.from < to && m.stay.to > from && !Has(here, m.who)) here.Add(m);
        foreach (var m in here)
            if (m.stay.post.circle != null)
            {
                Speakers(g, beat);
                break;
            }
        spare.AddRange(options);
        options.Clear();
        foreach (var (who, stay) in here) options.Add(Options(who, stay.post, beat, stay.post.firstActWith >= 0 && !StaysThrough(here, stay.post.firstActWith, from, to), stay.post.circle != null && g.speakers.TryGetValue(stay.post.circle, out int s) && s == who.index));
        takenBy.Clear();
        for (int i = 0; i < here.Count; i++)
        {
            tried.Clear();
            Match(i, options, takenBy, tried);
        }
        g.For(here.Count);
        for (int i = 0; i < here.Count; i++) g.Does(i, here[i].who.index, Got(i) ?? options[i][0]);
        return g;
    }

    PersonAct Got(int i)
    {
        foreach (var a in options[i])
            if (takenBy.TryGetValue(a.Does, out int by) && by == i) return a;
        return null;
    }

    sealed class Circle
    {
        public string name;
        public readonly List<(LivePerson who, LiveStay stay)> of = new();
    }

    readonly List<Circle> circles = new(), spareCircles = new();

    Circle CircleOf(string name)
    {
        foreach (var c in circles)
            if (c.name == name) return c;
        var made = spareCircles.Count > 0 ? spareCircles[spareCircles.Count - 1] : new Circle();
        if (spareCircles.Count > 0) spareCircles.RemoveAt(spareCircles.Count - 1);
        made.name = name;
        circles.Add(made);
        return made;
    }

    void Circled()
    {
        foreach (var c in circles)
        {
            c.of.Clear();
            spareCircles.Add(c);
        }
        circles.Clear();
        foreach (var m in here)
            if (m.stay.post.circle != null) CircleOf(m.stay.post.circle).of.Add(m);
        circles.Sort(static (a, b) => string.CompareOrdinal(a.name, b.name));
    }

    void Speakers(Given g, int beat)
    {
        Circled();
        foreach (var c in circles)
        {
            if (c.of.Count < 2) continue;
            float sum = 0f;
            foreach (var m in c.of) sum += Voice(m.stay.post);
            if (sum <= 0f) continue;
            float pick = U(Key(c.name), beat, 1) * sum;
            foreach (var m in c.of)
                if (Voice(m.stay.post) > 0f && (pick -= Voice(m.stay.post)) <= 0f)
                {
                    g.Speaks(c.name, m.who.index);
                    break;
                }
        }
    }

    static float Voice(LivePost p) => !p.speaks ? 0f : p.teller ? 5f : 1f;

    static bool Match(int i, List<List<PersonAct>> options, Dictionary<string, int> takenBy, HashSet<string> tried)
    {
        foreach (var a in options[i])
        {
            string does = Does(a);
            if (!tried.Add(does)) continue;
            if (takenBy.TryGetValue(does, out int other) && !Match(other, options, takenBy, tried)) continue;
            takenBy[does] = i;
            return true;
        }
        return false;
    }

    static bool StaysThrough(List<(LivePerson who, LiveStay stay)> here, int index, float from, float to)
    {
        foreach (var o in here)
            if (o.who.index == index && o.stay.from <= from && o.stay.to >= to) return true;
        return false;
    }

    static bool Has(List<(float score, PersonAct act)> scored, PersonAct a)
    {
        foreach (var s in scored)
            if (s.act.Does == a.Does) return true;
        return false;
    }

    static bool Has(List<(LivePerson who, LiveStay stay)> here, LivePerson who)
    {
        foreach (var o in here)
            if (o.who == who) return true;
        return false;
    }

    List<PersonAct> Options(LivePerson who, LivePost post, int beat, bool left, bool speaking)
    {
        scored.Clear();
        void Take(string name, float score, int salt)
        {
            if (ActFor(name, post.posture) is { } a && !Has(scored, a)) scored.Add((score + U(who.index, beat, 100 + salt), a));
        }
        if (speaking)
            for (int i = 0; i < speech.Length; i++) Take(speech[i], i == 0 ? U(who.index, beat, 2) < SpeechShare ? -10f : -8.6f : -9f, i);
        for (int i = left ? 1 : 0; i < post.acts.Length; i++) Take(post.acts[i], i == 0 && post.steady > 0f ? U(who.index, beat, 3) < post.steady ? -5f : 0.9f : 0f, 20 + i);
        for (int i = 0; i < others.Length; i++) Take(others[i], 3f, 60 + i);
        scored.Sort((a, b) => a.score.CompareTo(b.score));
        var acts = spare.Count > 0 ? spare[^1] : new List<PersonAct>();
        if (spare.Count > 0) spare.RemoveAt(spare.Count - 1);
        acts.Clear();
        foreach (var s in scored) acts.Add(s.act);
        return acts;
    }

    float RingTurn(LivePost p, float t)
    {
        const float ease = 0.12f, beatShare = 1f - ease * 0.5f;
        int beat = BeatOf(p.place, t), whole = beat / 3, left = beat % 3;
        float into = (t - Starts(p.place, beat)) / Beat;
        float now = left switch
        {
            0 => into < ease ? into * into / (2f * ease) : into - ease * 0.5f,
            1 => beatShare + (into > 1f - ease ? beatShare - (1f - into) * (1f - into) / (2f * ease) : into),
            _ => beatShare * 2f,
        };
        return p.ringFrom + RunMetres * RunSteps * Beat / p.ringRadius * (whole * 2f * beatShare + now);
    }

    static Vector3 Level(Vector2 v) => new(v.x, 0f, v.y);

    static float Faces(LiveStay s, Vector2 way) => Degrees(s.backward ? -way : way);

    static float Degrees(Vector2 v) => Mathf.Atan2(v.x, v.y) * Mathf.Rad2Deg;

    public const float AbedHigh = 0.16f;

    public Vector3 Middle(LivePerson p, LiveNow n) => n.Abed ? n.at + Vector3.up * AbedHigh : n.at + Vector3.up * (n.walks || n.act.posture is Posture.Stand or Posture.Own or Posture.Go && n.act.movesSeat < 0f ? p.frame.height * EyeHigh : p.frame.height * (n.act.Seated ? 0.44f : 0.4f) + (n.act.Seated ? n.seat : 0f));

    public LiveNow Where(LivePerson p, float t) => Body(p, t);

    public void Again()
    {
        places.Clear();
        given.Clear();
        before.Clear();
        Places();
    }

    public Vector3? PlaceAt(LivePerson p, float t)
    {
        var stay = p.StayAt(t);
        if (stay == null) return null;
        if (stay.Walks) return Along(stay, (t - stay.from) * stay.Pace, out _);
        var post = stay.post;
        if (post.Rings)
        {
            float a = RingAt(stay, t);
            return post.ringAt + new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a)) * post.ringRadius;
        }
        float into = (t - stay.from) / Settles, out_ = (stay.to - t) / Settles, u = Mathf.Min(into, out_);
        return u >= 1f || !Beside(p, stay, into < out_) ? post.at : Vector3.Lerp(post.Approach, post.at, PersonTurns.Soft(u));
    }

    public LiveNow Now(LivePerson p, float t)
    {
        var n = Body(p, t);
        if (n.seen && t >= graveFrom) (n.act, n.was) = (PersonActs.Gravely(n.act), PersonActs.Gravely(n.was));
        if (!n.seen || n.walks || n.stay.Walks) return n;
        n.looks = n.stay.post.gaze ?? Looks(p, n, t);
        return n;
    }

    LiveNow Body(LivePerson p, float t)
    {
        var stay = p.StayAt(t);
        if (stay == null) return default;
        var n = new LiveNow { seen = true, stay = stay, share = 1f, seat = PersonActing.SeatHigh };
        if (stay.Walks)
        {
            n.walks = !stay.rides;
            n.pace = stay.rides ? 0f : stay.Pace;
            n.act = PersonActs.Of(stay.going);
            float gone = (t - stay.from) * stay.Pace;
            n.at = Along(stay, gone, out var way);
            n.turn = Faces(stay, way);
            n.actTime = stay.rides ? t : (stay.backward ? stay.Metres - gone : gone) / (StrideMetres * p.frame.share) * n.act.seconds;
            return n;
        }
        var post = stay.post;
        if (post.Rings) return Ringing(p, n, post, t);
        if (post.abed) return Settling(p, Sleeping(p, n, post, t), t);
        int beat = BeatOf(post.place, t);
        var act = At(post.place, beat).Of(p.index);
        float starts = Began(p, post.place, beat, act);
        n.act = act;
        n.actTime = act.once ? t - starts : t - starts + 7f * p.index;
        n.seat = post.seat;
        n.at = post.at;
        n.turn = Degrees(post.heading);
        n.speaks = post.circle != null && At(post.place, beat).speakers.TryGetValue(post.circle, out int who) && who == p.index && act.speaks;
        float since = t - starts;
        if (since < Changes && starts > stay.from + Settles && At(post.place, beat - 1).Try(p.index, out var was))
        {
            n.was = was;
            n.wasTime = was.once ? t - Began(p, post.place, beat - 1, was) : t - Began(p, post.place, beat - 1, was) + 7f * p.index;
            n.wasSeat = post.seat;
            n.share = since / Changes;
        }
        return Settling(p, n, t);
    }

    static LiveNow Sleeping(LivePerson p, LiveNow n, LivePost post, float t)
    {
        n.act = post.sleeps ??= ActFor(post.acts[0], post.posture);
        n.actTime = t + 7f * p.index;
        n.seat = post.seat;
        n.at = post.at;
        n.turn = Degrees(post.heading);
        return n;
    }

    LiveNow Settling(LivePerson p, LiveNow n, float t)
    {
        var stay = n.stay;
        var post = stay.post;
        float into = (t - stay.from) / Settles, out_ = (stay.to - t) / Settles, u = Mathf.Min(into, out_);
        if (u >= 1f || !Beside(p, stay, into < out_)) return n;
        var upright = PersonActs.Of("listening, standing");
        n.was = upright;
        n.wasTime = 0f;
        n.wasSeat = post.seat;
        n.share = u;
        float soft = PersonTurns.Soft(u);
        n.at = Vector3.Lerp(post.Approach, post.at, soft);
        var walked = into < out_ ? Before(p, stay) : After(p, stay);
        if (walked != null)
        {
            Along(walked, into < out_ ? walked.Metres : 0f, out var way);
            n.turn = Mathf.LerpAngle(Faces(walked, way), n.turn, PersonTurns.Soft(u * 1.6f));
        }
        n.speaks = false;
        return n;
    }

    LiveStay Before(LivePerson p, LiveStay s)
    {
        int i = p.stays.IndexOf(s);
        return i > 0 && p.stays[i - 1].Walks ? p.stays[i - 1] : null;
    }

    LiveStay After(LivePerson p, LiveStay s)
    {
        int i = p.stays.IndexOf(s);
        return i + 1 < p.stays.Count && p.stays[i + 1].Walks ? p.stays[i + 1] : null;
    }

    bool Beside(LivePerson p, LiveStay s, bool before) => (before ? Before(p, s) : After(p, s)) != null;

    float Began(LivePerson p, string place, int beat, PersonAct act)
    {
        int k = beat;
        while (!act.once && k > beat - 6 && At(place, k - 1).Try(p.index, out var was) && was == act) k--;
        return Starts(place, k);
    }

    float RingAt(LiveStay stay, float t)
    {
        var post = stay.post;
        float stood = Mathf.Atan2(post.heading.x, post.heading.y);
        float Off(float when) => Mathf.DeltaAngle(RingTurn(post, when) * Mathf.Rad2Deg, stood * Mathf.Rad2Deg) * Mathf.Deg2Rad;
        return RingTurn(post, t) + Off(stay.from) * (1f - PersonTurns.Soft((t - stay.from) / Joins)) + Off(stay.to) * PersonTurns.Soft((t - stay.to + Joins) / Joins);
    }

    LiveNow Ringing(LivePerson p, LiveNow n, LivePost post, float t)
    {
        float a = RingAt(n.stay, t), speed = (RingAt(n.stay, t + 0.05f) - a) / 0.05f * post.ringRadius;
        var out_ = new Vector2(Mathf.Sin(a), Mathf.Cos(a));
        n.at = post.ringAt + Level(out_) * post.ringRadius;
        n.turn = Degrees(new Vector2(out_.y, -out_.x) * (speed < -0.35f ? -1f : 1f));
        bool runs = Mathf.Abs(speed) > 0.35f;
        n.act = PersonActs.Of(runs ? post.chaser ? "chasing" : "running away" : post.chaser ? "getting the breath back" : "hopping");
        n.actTime = runs ? Mathf.Abs(a) * post.ringRadius / (RunMetres * p.frame.share) * n.act.seconds : Mathf.Max(0f, t - Starts(post.place, BeatOf(post.place, t)) - (post.chaser ? 0f : 0.8f));
        n.pace = Mathf.Abs(speed);
        n.walks = runs;
        return n;
    }

    static Vector3 Along(LiveStay s, float metres, out Vector2 way)
    {
        var (lo, u) = WalkedLine.At(s.along, Mathf.Clamp(metres, 0f, s.Metres));
        Vector2 Heads(int i)
        {
            i = Mathf.Clamp(i, 0, s.path.Length - 2);
            var d = s.path[i + 1] - s.path[i];
            return new Vector2(d.x, d.z).normalized;
        }
        way = u < 0.5f ? Vector2.Lerp(Heads(lo - 1), Heads(lo), 0.5f + u) : Vector2.Lerp(Heads(lo), Heads(lo + 1), u - 0.5f);
        if (way.sqrMagnitude < 1e-6f) way = Heads(lo);
        return Vector3.Lerp(s.path[lo], s.path[Mathf.Min(lo + 1, s.path.Length - 1)], u);
    }

    readonly List<int> round = new();

    LivePerson Of(int index)
    {
        if (index < people.Count && people[index].index == index) return people[index];
        foreach (var o in people)
            if (o.index == index) return o;
        return null;
    }

    Vector3? Looks(LivePerson p, LiveNow n, float t)
    {
        var post = n.stay.post;
        if (post.looksUp) return n.at + Quaternion.Euler(0f, n.turn, 0f) * new Vector3(0.3f, 9f, 5f);
        if (post.circle == null) return null;
        int beat = BeatOf(post.place, t);
        float into = t - Starts(post.place, beat);
        var g = At(post.place, beat);
        if (!g.speakers.TryGetValue(post.circle, out int speaker)) return null;
        if (n.act.atWork && !(U(p.index, beat, 4) < GlanceShare && into > 1.6f && into < 3.6f)) return null;
        int to = speaker;
        if (speaker == p.index)
        {
            round.Clear();
            foreach (var m in places[post.place])
                if (m.stay.post.circle == post.circle && m.who.index != p.index && m.stay.from <= t && m.stay.to > t && !round.Contains(m.who.index)) round.Add(m.who.index);
            if (round.Count == 0) return null;
            to = round[Mathf.Min(round.Count - 1, (int)(U(p.index, beat * 2 + (into > Beat * 0.5f ? 1 : 0), 5) * round.Count))];
        }
        var other = Of(to);
        var b = Body(other, t);
        return b.seen ? Middle(other, b) : null;
    }
}
