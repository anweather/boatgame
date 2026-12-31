using System;
using System.Collections.Generic;
using UnityEngine;

// A village's people through a shower (-village-weather), person by person and laid into their day before it is lived (LiveStay), so it is the same on every machine: at the first drops each stops and looks up in their own time; those whose work it is lay the lid on the fire and take the mats and the washing in; the rest go under whatever is nearest, a roof on posts, the great tree or their own door, and talk there; one child never goes in; and when it is over they look out, put back what they took in, and go on with their day. What is taken in, and when, is Put, for whoever draws it; what is said aloud is Said.
public sealed class VillageTask
{
    public int who;
    public string id, does, carries = "walking", says;
    public Vector2 at, heading = Vector2.up;
    public Posture posture = Posture.Stand;
    public float seconds = 9f, backSeconds = 9f, backAfter = 40f;
}

public sealed class VillageRain : VillageLaying
{
    public const float Fastest = 3.4f, Hurries = 1.95f, ChildRuns = 2.6f, Slow = 1.35f, LooksFor = 2.6f, SpotsApart = 0.75f, SpotClear = 0.26f, LowestRoof = 1.75f, HighestRoof = 12f, UnderShare = 0.86f, Within = 55f, Lingers = 16f, Doubles = 0.62f;
    public const int Salt = 14931;

    public readonly struct Roof
    {
        public readonly Vector3 at;
        public readonly float reach;

        public Roof(Vector3 at, float reach)
        {
            this.at = at;
            this.reach = reach;
        }

        public bool Over(Vector3 p) => at.y - p.y is > 1.2f and < HighestRoof && new Vector2(p.x - at.x, p.z - at.z).sqrMagnitude < reach * reach;
    }

    sealed class Taken
    {
        public string id;
        public float from, to, backFrom = float.PositiveInfinity, backTo = float.PositiveInfinity;
    }

    sealed class Spot
    {
        public Vector2 at, out_;
        public int roof;
        public readonly List<(float from, float to)> held = new();
    }

    readonly WayGround ground;
    readonly int seed;
    readonly List<Taken> taken = new();
    readonly List<Spot> spots = new();
    public readonly List<Roof> roofs = new();
    public readonly List<(float at, int who, string words)> said = new();
    public readonly List<(int who, VillageSky.Spell spell)> neverIn = new();

    VillageRain(LiveVillage village, WayGround ground) : base(village)
    {
        this.ground = ground;
        seed = village.life.seed;
        roofs.AddRange(village.Roofs());
        Spots();
    }

    public static VillageRain Lay(LiveVillage village, VillageSky sky, WayGround ground, Func<VillageSky.Spell, bool> leaves = null)
    {
        var rain = new VillageRain(village, ground);
        for (int k = 0; k < sky.rain.Count; k++)
        {
            var s = sky.rain[k];
            if (leaves != null && leaves(s)) continue;
            rain.Spell(s, k);
        }
        return rain;
    }

    public bool Under(Vector3 p)
    {
        foreach (var r in roofs)
            if (r.Over(p)) return true;
        return false;
    }

    public float Put(string id, float t)
    {
        foreach (var d in taken)
        {
            if (d.id != id || t < d.from || t >= d.backTo) continue;
            return t < d.to ? (t - d.from) / Mathf.Max(0.01f, d.to - d.from) : t < d.backFrom ? 1f : 1f - (t - d.backFrom) / Mathf.Max(0.01f, d.backTo - d.backFrom);
        }
        return 0f;
    }

    float U(int who, int spell, int k) => Seeded.Unit(seed, who * 64 + spell, k, Salt);

    void Spots()
    {
        if (ground == null) return;
        for (int r = 0; r < roofs.Count; r++)
        {
            var roof = roofs[r];
            float reach = roof.reach * UnderShare;
            int n = Mathf.CeilToInt(reach / SpotsApart);
            for (int i = -n; i <= n; i++)
                for (int j = -n; j <= n; j++)
                {
                    var off = new Vector2(i, j) * SpotsApart;
                    if (off.magnitude > reach) continue;
                    var p = new Vector2(roof.at.x, roof.at.z) + off;
                    if (ground.Clear(p) < SpotClear || village.Walled(p)) continue;
                    float rise = roof.at.y - village.High(p);
                    if (rise is < LowestRoof or > HighestRoof || spots.Exists(s => (s.at - p).sqrMagnitude < SpotsApart * SpotsApart * 0.9f)) continue;
                    spots.Add(new Spot { at = p, out_ = off.sqrMagnitude < 0.04f ? Vector2.up : off.normalized, roof = r });
                }
        }
    }

    float PaceOf(LivePerson p, string going) => LiveWay.Child(p) ? ChildRuns : village.Old(p.index) ? Slow : going == "walking" ? Hurries : Hurries * 0.88f;

    int Odd(VillageSky.Spell s)
    {
        float t = s.drops + 6f;
        foreach (int who in village.LovesRain)
            if (village.life.people[who].StayAt(t) != null) return who;
        foreach (var p in village.life.people)
            if (LiveWay.Child(p) && p.StayAt(t) is { } now && !now.rides) return p.index;
        return -1;
    }

    void Spell(VillageSky.Spell s, int spell)
    {
        int odd = Odd(s);
        if (odd >= 0) neverIn.Add((odd, s));
        var order = new List<LivePerson>(village.life.people);
        order.Sort((a, b) => U(a.index, spell, 1) != U(b.index, spell, 1) ? U(a.index, spell, 1).CompareTo(U(b.index, spell, 1)) : a.index.CompareTo(b.index));
        foreach (var p in order) Lived(p, s, spell, p.index == odd);
        village.life.Again();
    }

    void Lived(LivePerson p, VillageSky.Spell s, int spell, bool odd)
    {
        float early = Mathf.Max(3f, s.from - s.drops), sees = s.drops + early * (0.12f + 0.5f * U(p.index, spell, 1));
        var day = new List<LiveStay>(p.stays);
        var task = village.RainTasks.Find(x => x.who == p.index);
        var now = p.StayAt(sees);
        if (day.Exists(x => x.rides && x.to > s.drops - 5f && x.from < s.to + 20f)) return;
        if (village.KeepsTheClock(p.index) && (OverTheWater(day, sees) || day.Exists(x => x.rides && x.from > sees && x.from < s.to + 2f + Lingers + LooksFor + NeedsToTheRaft(village.DoorOf(p.index), x)))) return;
        if (now == null && !day.Exists(x => x.from > sees && x.from < s.to + 2f) && (task == null || !village.Awake(p.index, sees))) return;
        bool dry = now is { Walks: false } && (now.post.roofed || Under(now.post.at));
        if (dry && task == null && now.to > s.to + 4f) return;
        if (now is { Walks: true } && Metres(village.Line(StoodAt(p, now, sees), village.DoorOf(p.index))) / PaceOf(p, "walking") > s.from + Within - sees - 6f)
        {
            now = NeverSetOut(day, now, sees);
            p.stays.Clear();
            p.stays.AddRange(day);
        }
        var stood = StoodAt(p, now, sees);
        p.stays.Clear();
        foreach (var x in day)
        {
            if (x.from >= sees) break;
            p.stays.Add(x.to <= sees ? x : Cut(x, sees));
        }
        var r = new Running { who = p, door = village.DoorOf(p.index), t = sees, indoors = now == null };
        r.at = stood;
        float home = now == null ? 0f : Metres(village.Line(r.at, r.door)), runs = home / PaceOf(p, "walking");
        bool far = sees + LooksFor + 8f + runs > s.from + Within && !(Nearest(r.at, sees, s.to, p.index) is { } near && (near.at - r.at).magnitude < 60f);
        float over = s.to + 2f + Lingers * U(p.index, spell, 4);
        if (now != null && !dry && !far) Looks(r, now, spell, odd);
        if (odd) Splashes(r, now, s, spell);
        else
        {
            var does = task != null ? Does(r, task, s) : null;
            if (does == null && now is { Walks: false } && !dry && !far && U(p.index, spell, 2) > 0.45f && s.from + 5f * U(p.index, spell, 3) is var till && till > r.t + 2f) Wait(r, now.post, till);
            if (does == null && dry && now.to > r.t + 2f)
            {
                Wait(r, now.post, over);
                r.indoors = false;
            }
            if (far && does == null) Go(r, r.door, Mathf.Clamp(home / Mathf.Max(5f, s.from + Within - r.t), PaceOf(p, "walking"), Fastest), "walking");
            if (far && does == null) r.indoors = true;
            if (!r.indoors && r.t < over && !Under(new Vector3(r.at.x, village.High(r.at), r.at.y))) Shelters(r, over, does != null ? task.carries : "walking");
            else if (r.t < over && !r.indoors) Wait(r, Talks(r.at, Away(r), spell, RoofOver(r.at)), over);
            if (r.indoors) r.t = Mathf.Max(r.t, over);
            if (does != null) Back(r, task, does, s);
        }
        Resume(r, day);
    }

    static LiveStay NeverSetOut(List<LiveStay> day, LiveStay walk, float sees)
    {
        int k = day.IndexOf(walk);
        day.RemoveAt(k);
        while (k > 0 && day[k - 1].Walks) day.RemoveAt(--k);
        if (k == 0) return null;
        var stays = new LiveStay { from = day[k - 1].from, to = sees + 0.1f, post = day[k - 1].post };
        day[k - 1] = stays;
        return stays;
    }

    int RoofOver(Vector2 at) => roofs.FindIndex(x => x.Over(new Vector3(at.x, village.High(at), at.y)));

    void Looks(Running r, LiveStay now, int spell, bool odd)
    {
        float lasts = odd ? LooksFor * 2f : LooksFor * (0.7f + 0.6f * U(r.who.index, spell, 5));
        var way = now.Walks ? -Away(r) : now.post.heading;
        if (!now.Walks && now.post.posture is Posture.Seat or Posture.Floor or Posture.Own)
        {
            var sits = now.post.At(now.post.at);
            sits.looksUp = true;
            sits.circle = null;
            sits.steady = 1f;
            sits.place = $"drops {spell} {r.who.index}";
            sits.acts = sits.posture == Posture.Own ? sits.acts : new[] { "pointing up", "hands on the knees" };
            Wait(r, sits, r.t + lasts);
            return;
        }
        var stands = Stands(r.at, way, $"drops {spell} {r.who.index}", null, 1f, U(r.who.index, spell, 6) < 0.35f ? "pointing up" : "listening", "shading the eyes");
        stands.looksUp = true;
        Wait(r, stands, r.t + lasts);
    }

    void Splashes(Running r, LiveStay now, VillageSky.Spell s, int spell)
    {
        var at = r.at;
        for (int k = 0; k < 24 && (Under(new Vector3(at.x, village.High(at), at.y)) || ground != null && ground.Clear(at) < 0.45f); k++) at = r.at + new Vector2(Mathf.Sin(k * 2.4f), Mathf.Cos(k * 2.4f)) * (1.2f + 0.35f * k);
        Go(r, at, Ambles, "walking");
        var post = Stands(at, new Vector2(Mathf.Sin(spell + 1f), Mathf.Cos(spell + 1f)), $"in the rain {spell}", null, 0f, "hopping", "cheering", "clapping");
        post.looksUp = true;
        Wait(r, post, s.to + 3f);
    }

    Taken Does(Running r, VillageTask task, VillageSky.Spell s)
    {
        var line = village.Line(r.at, task.at);
        float pace = PaceOf(r.who, "walking"), comes = r.t + Metres(line) / pace, ends = comes + task.seconds;
        var under = Nearest(task.at, ends, s.to, r.who.index);
        float home = Metres(village.Line(task.at, r.door)), away = under == null ? home : Mathf.Min(home, Metres(village.Line(task.at, under.at)));
        if (ends + away / PaceOf(r.who, task.carries) > s.from + Within) return null;
        Go(r, task.at, pace, "walking");
        var post = Stands(task.at, task.heading, "taking in " + task.id, null, 1f, task.does);
        post.posture = task.posture;
        var did = new Taken { id = task.id, from = r.t, to = r.t + task.seconds };
        Wait(r, post, did.to);
        taken.Add(did);
        if (task.says != null) said.Add((did.to - 2f, r.who.index, task.says));
        return did;
    }

    Spot Nearest(Vector2 from, float comes, float to, int who)
    {
        Spot best = null;
        float least = float.MaxValue;
        foreach (var s in spots)
        {
            float d = (s.at - from).magnitude;
            if (d >= least || s.held.Exists(h => comes - 4f < h.to && to + Lingers + 6f > h.from)) continue;
            (best, least) = (s, d);
        }
        return best;
    }

    static readonly string[][] ways =
    {
        new[] { "hands on the hips", "listening", "shading the eyes", "nodding" }, new[] { "listening", "pointing up", "shrugging", "hands on the hips" }, new[] { "shading the eyes", "listening", "hands on the hips", "a hand to the ear" },
    };

    LivePost Talks(Vector2 at, Vector2 out_, int spell, int roof)
    {
        var post = Stands(at, out_, $"under roof {roof} {spell}", $"under roof {roof} {spell}", 0f, ways[Mathf.Abs(Mathf.RoundToInt(at.x * 7f + at.y * 13f)) % ways.Length]);
        if (roof >= 0) post.keepsWithin = (new Vector2(roofs[roof].at.x, roofs[roof].at.z), roofs[roof].reach * 0.98f);
        return post;
    }

    void Shelters(Running r, float over, string carries)
    {
        float pace = PaceOf(r.who, carries);
        var door = village.Line(r.at, r.door);
        float home = Metres(door);
        var spot = Nearest(r.at, r.t, over, r.who.index);
        if (spot == null || home < Doubles * (spot.at - r.at).magnitude || carries != "walking" && home < 34f)
        {
            Home(r, pace, carries);
            return;
        }
        float walks = Metres(village.Line(r.at, spot.at));
        if (walks > home * 1.15f)
        {
            Home(r, pace, carries);
            return;
        }
        spot.held.Add((r.t, over));
        Go(r, spot.at, pace, carries);
        Wait(r, Talks(spot.at, spot.out_, 0, spot.roof), over);
    }

    void Back(Running r, VillageTask task, Taken did, VillageSky.Spell s)
    {
        float from = Mathf.Max(r.t, s.to + task.backAfter);
        if (from > r.t && !r.indoors && r.Last is { Walks: false } wait) (wait.to, r.t) = (from, from);
        else r.t = from;
        Go(r, task.at, Ambles, r.indoors && task.carries != "walking" ? task.carries : "walking");
        did.backFrom = r.t;
        did.backTo = r.t + task.backSeconds;
        var post = Stands(task.at, task.heading, "putting back " + task.id, null, 1f, task.does);
        post.posture = task.posture;
        Wait(r, post, did.backTo);
    }
}
