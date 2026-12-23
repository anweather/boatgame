using System.Collections.Generic;
using UnityEngine;

// The home village's people while the old song is sung at their fire (behind -song-in-pieces), as one machine shows them from nothing but which song it is and when it began (FireSong): whoever is at the fire puts down what they do, the lore keeper hushes them, the children stop running, and nobody gets up to go till it is over (each has their own time held, LivePause, and a little late afterwards goes on where they were going); breath is drawn, the lines they have are sung and every mouth moves with its own; where a line is lacking the eyes go down, one after another, and nobody sings or hums, and past the middle of it the oldest looks up at the crew. Then the next breath. When it is over everybody goes on with what they did. A guest sings the line they brought alone on its first night, and all look at them.
public sealed class FireSung
{
    public const float LetsGo = 1.4f, Apart = 2f, EyesDownWithin = 1.1f, FlamesUp = 0.45f, Before = 0.55f, HushAt = 0.7f, HushFor = 2.6f, GlanceEvery = 3.4f, GlanceShare = 0.3f, TurnsIn = 1.3f;
    const int Salt = 16281;

    public static readonly int[] Eldest = { HomeCast.Neth, HomeCast.Riramu, HomeCast.Zer, HomeCast.Ratasen };

    readonly VillageLife life;
    readonly int seed;
    readonly bool village;
    readonly Dictionary<int, LivePause> runs = new();
    readonly Vector3 flames;
    FireSong song;
    float from, cut = float.PositiveInfinity;

    public System.Func<int, Vector3?> SingsAlone = _ => null;

    public System.Func<int, int> BringerOf = _ => -1;

    public FireSung(HomeVillageAlive alive) : this(alive.life, FlamesOf(alive.plan), alive.plan.site.seed) => village = true;

    public FireSung(VillageLife life, Vector3 flames, int seed)
    {
        this.life = life;
        this.flames = flames;
        this.seed = seed;
    }

    public static Vector3 FlamesOf(HomeVillagePlan plan)
    {
        var at = plan.site.middle;
        return new Vector3(at.x, plan.Ground(at) + FlamesUp, at.y);
    }

    public Vector3 Flames => flames;

    public void Begins(FireSong sung, float at)
    {
        if (song != null && from == at) return;
        song = sung;
        from = at;
        cut = float.PositiveInfinity;
        runs.Clear();
        for (int i = 0; i < life.people.Count; i++)
        {
            if (life.people[i].StayAt(at) is not { Walks: false } s || s.post.place != "fire") continue;
            runs[i] = new LivePause();
            runs[i].Begin(at);
            runs[i].End(at + sung.Seconds + U(i, 1) * Apart);
        }
    }

    public float Own(int person, float t) => runs.TryGetValue(person, out var run) ? run.Own(t) : t;

    public void BreaksOff(float t)
    {
        if (song == null || t >= Ends) return;
        cut = t;
        foreach (int i in new List<int>(runs.Keys))
        {
            runs[i] = new LivePause();
            runs[i].Begin(from);
            runs[i].End(t + U(i, 1) * Apart);
        }
    }

    public float Since(float t) => t - from;

    public float Seconds => song?.Seconds ?? 0f;

    float Ends => Mathf.Min(from + (song?.Seconds ?? 0f), cut);

    public bool On(float t) => song != null && t >= from && t < Ends + LetsGo + Apart;

    float U(int person, int k) => Seeded.Unit(seed, person, k, Salt);

    float Given(int person, float t)
    {
        float came = StayOf(person, t) is { } s ? s.from + VillageLife.Settles : from, in_ = (t - Mathf.Max(from, came) - U(person, 0) * Apart) / LetsGo, out_ = (Ends + U(person, 1) * Apart + LetsGo - t) / LetsGo;
        return PersonTurns.Soft(Mathf.Clamp01(Mathf.Min(in_, out_)));
    }

    LiveStay StayOf(int person, float t) => life.people[person].StayAt(Own(person, t));

    public bool AtTheFire(int person, float t) => StayOf(person, t) is { Walks: false } s && s.post.place == "fire";

    public int TheOldest(float t)
    {
        foreach (int who in Eldest)
            if (village && AtTheFire(who, t)) return who;
        return -1;
    }

    static bool Busy(PersonAct a) => VillageLife.Does(a) is "holding a child" or "dozing";

    bool Sings(int person, float t) => StayOf(person, t).post is { speaks: true };

    static string Still(Posture p) => p switch { Posture.Seat => "hands on the knees", Posture.Floor => "hands in the lap", Posture.KneesUp => "arms round the knees", Posture.Squat => "hands on the knees", _ => "listening" };

    public float? Voice(int person, float t)
    {
        if (!On(t) || !AtTheFire(person, t)) return null;
        if (song.At(Since(t), out var l) != SongPart.Sung || t >= Ends || (l.alone ? BringerOf(l.line) != person : !Sings(person, t))) return 0f;
        return FireSong.Mouth(l.line, Since(t) - l.from - 0.12f * U(person, 2)) * (0.8f + 0.2f * U(person, 3));
    }

    public LiveNow Now(int person, LiveNow n, float t, Vector3? crew)
    {
        if (!On(t) || !n.seen || !AtTheFire(person, t)) return n;
        float given = Given(person, t);
        var post = StayOf(person, t).post;
        if (given <= 0f) return n;
        bool stands = post.Rings || n.act.posture == Posture.Stand || n.walks;
        if (!Busy(n.act)) Quiet(ref n, person, t, stands ? Posture.Stand : post.posture, given);
        if (stands) n.turn = Mathf.LerpAngle(n.turn, Mathf.Atan2(flames.x - n.at.x, flames.z - n.at.z) * Mathf.Rad2Deg, given);
        n.speaks = Voice(person, t) > 0f;
        n.looks = Looks(person, n, t, crew);
        return n;
    }

    void Quiet(ref LiveNow n, int person, float t, Posture posture, float given)
    {
        float since = Since(t);
        bool hushes = village && person == HomeCast.Riramu && since >= HushAt && since < HushAt + HushFor && posture == Posture.Seat;
        var act = VillageLife.ActFor(hushes ? "hushing" : Still(posture), posture);
        if (act == null) return;
        if (given < 1f || n.share >= 1f || n.was == null)
        {
            n.was = n.act;
            n.wasTime = n.actTime;
            n.wasSeat = n.seat;
        }
        n.act = act;
        n.actTime = hushes ? since - HushAt : since + 7f * person;
        n.share = given;
        n.walks = false;
    }

    Vector3 Down(LiveNow n)
    {
        var to = flames - n.at;
        to.y = 0f;
        return n.at + to.normalized * Before;
    }

    Vector3 Looks(int person, LiveNow n, float t, Vector3? crew)
    {
        float since = Since(t);
        var part = song.At(since, out var l);
        if (part == SongPart.Silence)
        {
            if (person == TheOldest(t) && song.LooksUp(since) && crew is { } eyes) return eyes;
            return since - l.from < U(person, 10 + l.line) * EyesDownWithin || since >= l.to ? flames : Down(n);
        }
        if (l.alone && part is SongPart.Breath or SongPart.Sung && SingsAlone(l.line) is { } who) return who;
        if (part == SongPart.Sung)
        {
            int beat = Mathf.FloorToInt(since / GlanceEvery + U(person, 4));
            int to = (int)(U(person, 40 + beat) / GlanceShare * life.people.Count);
            if (to < life.people.Count && to != person && AtTheFire(to, t) && !StayOf(to, t).post.Rings) return life.Middle(life.people[to], life.Now(life.people[to], Own(to, t)));
        }
        return flames;
    }
}
