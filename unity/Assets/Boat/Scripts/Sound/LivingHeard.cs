using System.Collections.Generic;
using UnityEngine;

// What an ear hears of a place's living (-ears), as plain sums on the clock and the seed, the same on every machine: each stroke of the nearest hands by itself, in the bouts and rests of work (LivingDeeds), the rest of the hands and all the talk too far off to follow as two beds as loud as those people together are and standing where they stand, what bodies do unasked (a laugh in a ring of talk, a cough, a yawn late), the place's things, and the beasts and insects by the hour, hushed before rain.
public struct LivedStroke
{
    public string clip, group;
    public Vector3 at;
    public double when;
    public float loud, pitch, near, far;
    public int who, take;
}

public struct LivedBed
{
    public string clip, key;
    public Vector3 at;
    public float loud, pitch;

    public readonly string Key => key ?? clip;
}

public sealed class LivingHeard
{
    public const float Reach = 90f, Quietest = 0.004f, TalkNear = 1.55f, TalkClear = 5.5f, TalkFar = 75f, TalkLoud = 0.65f, WorkLoud = 0.09f, WorkFar = 160f, HushHours = 0.4f, Hushed = 0.12f, Walls = 0.42f, BedMost = 0.75f, OwnLoud = 1.9f, EbbSeconds = 9f;
    public const int Hands = 4, Bodies = 70000, FirstBeast = 90000, Ground = 40000, TakesAtMost = 97;
    public const string Talk = "Living: talk", Work = "Living: work", BeastGroup = "Living: beasts", TalkBed = "bed-talk", WorkBed = "bed-work", Crickets = NightSingers.Clip, DawnBirds = "dawnbirds";

    readonly List<LivingSoul> souls = new();
    readonly NightSingers singers = new();
    readonly List<(float loud, int soul)> ranked = new();
    readonly HashSet<int> clear = new();
    ILivingPlace rowsOf;
    IReadOnlyList<LivingRow>[] rows = new IReadOnlyList<LivingRow>[0];
    float[] farthest = new float[0];

    public IReadOnlyList<LivingSoul> Souls => souls;

    static float U(int seed, int a, int b, int c) => Seeded.Unit(seed, a, b, 22500 + c);

    public static float Fall(float near, float far, float metres)
    {
        if (metres >= far) return 0f;
        float edge = Mathf.InverseLerp(far * 0.6f, far, metres);
        return (metres <= near ? 1f : near / metres) * (1f - edge * edge * (3f - 2f * edge));
    }

    public void Between(ILivingPlace place, Vector3 ear, double from, double to, List<LivedStroke> into)
    {
        into.Clear();
        float hour = place.Hour;
        place.Near(ear, Reach, souls);
        Rank(place, ear);
        foreach (var s in souls)
        {
            if (clear.Contains(s.id))
                foreach (var r in LivingDeeds.RowsOf(place.Town, s.does, false)) Strokes(place, r, s.id, s.at, ear, hour, s.indoors, s, from, to, into);
            Bodily(place, s, ear, hour, from, to, into);
        }
        if (rowsOf != place) RowsFor(place);
        for (int i = 0; i < rows.Length; i++)
        {
            var at = place.Things[i].at;
            float metres = (at - ear).sqrMagnitude;
            if (metres > farthest[i] * farthest[i]) continue;
            foreach (var r in rows[i])
                if (metres < r.far * r.far) Strokes(place, r, Ground + i, at, ear, hour, place.Things[i].what == "home" && !r.own, default, from, to, into);
        }
        ByTheHour(place, ear, hour, from, to, into);
    }

    void RowsFor(ILivingPlace place)
    {
        rowsOf = place;
        rows = new IReadOnlyList<LivingRow>[place.Things.Count];
        farthest = new float[rows.Length];
        for (int i = 0; i < rows.Length; i++)
        {
            rows[i] = LivingDeeds.RowsOf(place.Town, place.Things[i].what, true);
            foreach (var r in rows[i]) farthest[i] = Mathf.Max(farthest[i], r.far);
        }
    }

    void Rank(ILivingPlace place, Vector3 ear)
    {
        ranked.Clear();
        clear.Clear();
        for (int i = 0; i < souls.Count; i++)
        {
            float best = 0f;
            foreach (var r in LivingDeeds.RowsOf(place.Town, souls[i].does, false)) best = Mathf.Max(best, r.loud * Fall(r.near, r.far, (souls[i].at - ear).magnitude) * (r.own ? 1.6f : 1f));
            if (best > Quietest) ranked.Add((best, i));
        }
        ranked.Sort((a, b) => a.loud != b.loud ? b.loud.CompareTo(a.loud) : souls[a.soul].id.CompareTo(souls[b.soul].id));
        for (int k = 0; k < ranked.Count && k < Hands; k++) clear.Add(souls[ranked[k].soul].id);
    }

    static void Strokes(ILivingPlace place, LivingRow r, int who, Vector3 at, Vector3 ear, float hour, bool indoors, LivingSoul soul, double from, double to, List<LivedStroke> into)
    {
        float share = r.Share(hour), level = r.loud * (r.own ? OwnLoud : 1f), loud = level * share * Fall(r.near, r.far, (at - ear).magnitude) * (indoors ? Walls : 1f);
        if (loud < Quietest) return;
        int own = who * 31 + Key(r.clip), seed = place.Seed;
        if (r.phase >= 0f && soul.cycle > 0.2f)
        {
            double began = to - soul.into + r.phase * soul.cycle;
            for (long k = (long)System.Math.Ceiling((from - began) / soul.cycle + 1e-9); began + k * soul.cycle <= to; k++) Add(began + k * soul.cycle, k, 1f);
            return;
        }
        if (r.works <= 0f)
        {
            for (long k = (long)System.Math.Floor(from / r.every) - 1; k * r.every <= to; k++) Add((k + 0.5 + U(seed, own, 0, 1) + r.loose * (U(seed, own, (int)(k % 1000003), 2) - 0.5f)) * r.every, k, 1f);
            return;
        }
        double round = r.works + r.rests, shifted = round * U(seed, own, 0, 3);
        for (long b = (long)System.Math.Floor((from - shifted) / round); shifted + b * round <= to; b++)
        {
            int bout = (int)(b % 1000003);
            double begins = shifted + b * round + 0.5 * r.rests * U(seed, own, bout, 4);
            float lasts = r.works * (0.55f + 0.45f * U(seed, own, bout, 5)), pace = r.every * (0.92f + 0.16f * U(seed, own, bout, 6));
            for (int k = 0; k * pace < lasts; k++) Add(begins + (k + r.loose * (U(seed, own, bout * 64 + k, 7) - 0.5f)) * pace, b * 64 + k, Mathf.Min(1f, 0.6f + 0.2f * k));
        }

        void Add(double when, long k, float eases)
        {
            if (when <= from || when > to) return;
            int n = (int)(k % 1000003);
            into.Add(new LivedStroke
            {
                clip = r.clip, group = Work, at = at, when = when, who = who, near = r.near, far = r.far,
                loud = level * share * eases * (indoors ? Walls : 1f) * (0.68f + 0.32f * U(seed, own, n, 8)),
                pitch = r.high * (1f + 1.6f * r.spread * (U(seed, own, 0, 9) - 0.5f) + r.spread * (U(seed, own, n, 10) - 0.5f)),
                take = (int)(U(seed, own, n, 11) * TakesAtMost),
            });
        }
    }

    static int Key(string s)
    {
        int h = 17;
        foreach (char c in s) h = unchecked(h * 31 + c);
        return h & 0xFFFF;
    }

    static readonly LivingRow calls = Body(31f, 0.62f, 95f), laughs = Body(105f, 0.4f, 34f), coughs = Body(170f, 0.36f, 30f), throats = Body(140f, 0.26f, 14f), yawns = Body(95f, 0.24f, 14f), hums = Body(52f, 0.2f, 12f), giggles = Body(44f, 0.36f, 40f), whispers = Body(24f, 0.16f, 7f);

    static LivingRow Body(float every, float loud, float far) => new() { every = every, loud = loud, far = far, near = TalkNear, loose = 0.9f, spread = 0.07f };

    static void Bodily(ILivingPlace place, LivingSoul s, Vector3 ear, float hour, double from, double to, List<LivedStroke> into)
    {
        int at = into.Count;
        void Does(LivingRow r, string clip)
        {
            int first = into.Count;
            Strokes(place, new LivingRow { clip = clip, every = r.every, loud = r.loud, far = r.far, near = r.near, loose = r.loose, spread = r.spread }, Bodies + s.id, s.at, ear, hour, s.indoors, default, from, to, into);
            for (int i = first; i < into.Count; i++)
            {
                var one = into[i];
                one.group = Talk;
                into[i] = one;
            }
        }
        if (s.does == "asleep") return;
        bool evening = hour >= 17.2f, late = hour >= 19.6f || hour < 6.2f;
        if (s.age == LivingAge.Child)
        {
            if (!late && !s.walks) Does(giggles, "laughc");
            return;
        }
        if (s.talks && (evening || U(place.Seed, s.id, 0, 12) < 0.4f)) Does(laughs, s.woman ? "laughw" : "laughm");
        if (s.sells && hour > 6.5f && hour < 19f) Does(calls, s.woman ? "callw" : "callm");
        if (late && s.talks) Does(whispers, "whisper");
        if (late) Does(yawns, "yawn");
        if (s.age == LivingAge.Old) Does(coughs, "cough");
        else if (!s.woman && s.talks) Does(throats, "throat");
        if (s.crafts && !s.talks && U(place.Seed, s.id, 1, 12) < 0.4f) Does(hums, s.woman ? "humw" : "humm");
    }

    static float Within(float hour, float from, float to, float eases)
    {
        float h = hour < from - eases ? hour + 24f : hour, t = to < from ? to + 24f : to;
        return Mathf.Clamp01((h - from) / eases) * Mathf.Clamp01((t - h) / eases);
    }

    public static float Hush(float rainWithin) => rainWithin >= HushHours ? 1f : Mathf.Lerp(Hushed, 1f, Mathf.Clamp01(rainWithin / HushHours));

    public static float CricketsAt(float hour) => Mathf.Max(Within(hour, 18.3f, 4.6f, 1.6f), 0f);

    public static float BirdsAt(float hour) => Mathf.Max(Within(hour, 4.5f, 8.4f, 0.8f), 0.5f * Within(hour, 8f, 18.2f, 0.8f));

    static readonly LivingRow cocks = new() { clip = "cock", every = 27f, loose = 0.7f, loud = 0.62f, near = 5f, far = 420f, spread = 0.06f, hours = new[] { 3.8f, 6.6f } };
    static readonly LivingRow dogs = new() { clip = "dog", every = 88f, loose = 0.8f, loud = 0.55f, near = 5f, far = 520f, spread = 0.08f, hours = new[] { 19.4f, 23.5f, 2f, 4f } };
    static readonly LivingRow geckos = new() { clip = "gecko", every = 47f, loose = 0.9f, loud = 0.34f, near = 2f, far = 45f, spread = 0.05f, hours = new[] { 19.3f, 4.5f } };
    static readonly LivingRow hens = new() { clip = "hens", every = 24f, loose = 0.9f, loud = 0.24f, near = 2f, far = 34f, spread = 0.06f, hours = new[] { 6.2f, 17.6f } };

    static void ByTheHour(ILivingPlace place, Vector3 ear, float hour, double from, double to, List<LivedStroke> into)
    {
        int first = into.Count;
        Vector3 Off(int k, float metres)
        {
            float a = Mathf.PI * 2f * U(place.Seed, k, 0, 20);
            return place.Middle + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * metres;
        }
        void One(LivingRow r, int k, Vector3 at) => Strokes(place, r, FirstBeast + k, at, ear, hour, false, default, from, to, into);
        One(geckos, 2, Off(2, place.Reach * 0.4f));
        if (!place.OwnBeasts)
        {
            One(cocks, 0, Off(0, place.Reach * 0.7f));
            One(hens, 3, Off(3, place.Reach * 0.55f));
            One(dogs, 4, Off(4, place.Reach * 0.9f));
            Answers(cocks, 0, 6, Off(6, place.Reach * 1.9f), 2.3);
            Answers(dogs, 4, 7, Off(4, place.Reach * 0.9f + 230f), 2.9);
        }
        for (int i = first; i < into.Count; i++)
        {
            var one = into[i];
            one.group = BeastGroup;
            one.loud *= Hush(place.RainWithin);
            into[i] = one;
        }

        void Answers(LivingRow r, int asks, int k, Vector3 at, double after)
        {
            int was = into.Count;
            Strokes(place, new LivingRow { clip = r.clip, every = r.every, loose = r.loose, loud = r.loud, near = r.near, far = 9000f, spread = r.spread, hours = r.hours }, FirstBeast + asks, at, ear, hour, false, default, from - after, to - after, into);
            for (int i = was; i < into.Count; i++)
            {
                var one = into[i];
                one.when += after + 1.4 * U(place.Seed, k, (int)(one.when % 100003), 21);
                one.at = at;
                one.far = r.far;
                one.who = FirstBeast + k;
                one.take += 1;
                one.pitch *= 0.88f;
                into[i] = one;
            }
        }
    }

    public static float Ebb(int seed, double clock, float hour)
    {
        double beat = clock / EbbSeconds;
        int k = (int)(System.Math.Floor(beat) % 1000003);
        float u = (float)(beat - System.Math.Floor(beat)), a = U(seed, k, 0, 30), b = U(seed, k + 1, 0, 30), late = hour >= 19f || hour < 5f ? Mathf.Lerp(1f, 0.5f, Mathf.Clamp01((hour < 5f ? 5f : hour - 19f) / 2.5f)) : 1f;
        return (0.55f + 0.45f * Mathf.Lerp(a, b, u * u * (3f - 2f * u))) * late;
    }

    public void Beds(ILivingPlace place, Vector3 ear, double clock, List<LivedBed> into)
    {
        into.Clear();
        float hour = place.Hour, quiet = Hush(place.RainWithin), ebb = Ebb(place.Seed, clock, hour);
        Add(TalkBed, TalkLoud * ebb, s => s.voice > 0f && (s.at - ear).magnitude > TalkClear ? Mathf.Sqrt(s.voice) * Fall(TalkNear, TalkFar, (s.at - ear).magnitude) * (s.indoors ? Walls : 1f) * (s.age == LivingAge.Child ? 1.2f : 1f) : 0f);
        Add(WorkBed, WorkLoud, s => s.crafts && !clear.Contains(s.id) && LivingDeeds.RowsOf(place.Town, s.does, false).Count > 0 ? Fall(4f, WorkFar, (s.at - ear).magnitude) * (s.indoors ? Walls : 1f) : 0f);
        singers.Hear(place.Seed, ear, clock, hour, CricketsAt(hour) * quiet, into);
        into.Add(new LivedBed { clip = DawnBirds, at = ear + Vector3.up * 6f, loud = 0.2f * BirdsAt(hour) * quiet });

        void Add(string clip, float loud, System.Func<LivingSoul, float> of)
        {
            float power = 0f, whole = 0f;
            var middle = Vector3.zero;
            foreach (var s in souls)
            {
                float one = of(s);
                if (one <= 0f) continue;
                power += one * one;
                whole += one;
                middle += s.at * one;
            }
            into.Add(new LivedBed { clip = clip, at = whole > 0f ? middle / whole : ear, loud = Mathf.Min(BedMost, loud * Mathf.Sqrt(power)) });
        }
    }
}
