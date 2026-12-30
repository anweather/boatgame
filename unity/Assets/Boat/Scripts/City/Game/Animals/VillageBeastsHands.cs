using System.Collections.Generic;
using UnityEngine;

// What a hand does with the home village's animals (#99, D7: no new button): lifts a hen, who minds; takes a goat's rope off its stake and leads her, and letting go of it lets her go, to whichever garden is nearest till dusk; and lays down a fish, for whichever of the dog, the cat and the pig is nearest to come to. Only the taking and the letting go are told; the rest follows from them and from where everybody has been. Whoever comes later was not told, so a goat still loose is told again of the moment she was let go (LooseNow, WasLetLoose), and one let loose in one's own world is at her stake again in a friend's.
public sealed partial class VillageBeasts
{
    public const float RopeHeld = 1.9f, DogSmells = 11f, CatSmells = 17f, PigHears = 13f, Eats = 15f;
    const int TrackLong = 96;
    const float StandingStill = 0.4f;

    sealed class Grip
    {
        public Beast beast;
        public int who, hands;
        public float since, gone;
    }

    readonly List<Grip> grips = new();
    readonly Dictionary<int, Vector2[]> tracks = new();
    long tracked = TrackLong;

    protected override bool Held(Beast b) => HeldNow(b) != null;

    Grip HeldNow(Beast b)
    {
        foreach (var g in grips)
            if (g.beast == b) return g;
        return null;
    }

    Vector3? Hand(int who)
    {
        foreach (var c in crew)
            if (c.who == who) return c.hand;
        return null;
    }

    void Trace()
    {
        tracked++;
        foreach (var c in crew)
        {
            var at = new Vector2(c.feet.x, c.feet.z);
            if (!tracks.TryGetValue(c.who, out var track))
            {
                tracks[c.who] = track = new Vector2[TrackLong];
                System.Array.Fill(track, at);
            }
            track[tracked % TrackLong] = at;
        }
        foreach (var (who, track) in tracks)
            if (Hand(who) == null) track[tracked % TrackLong] = track[(tracked - 1) % TrackLong];
    }

    protected override float Loud(int who)
    {
        if (!tracks.TryGetValue(who, out var track)) return 1f;
        float walked = 0f;
        for (int k = 0; k < 6; k++) walked += (track[(tracked - k + TrackLong) % TrackLong] - track[(tracked - k - 1 + TrackLong) % TrackLong]).magnitude;
        return Mathf.Lerp(StandingStill, 1.4f, BeastMoves.S(0.1f, 5f, walked));
    }

    bool Behind(int who, float metres, out Vector2 at, out Vector2 way)
    {
        at = way = default;
        if (!tracks.TryGetValue(who, out var track)) return false;
        var last = track[tracked % TrackLong];
        foreach (var c in crew)
            if (c.who == who) last = new Vector2(c.feet.x, c.feet.z);
        for (int k = 0; k < TrackLong - 1; k++)
        {
            var p = track[(tracked - k + TrackLong * 4L) % TrackLong];
            float d = (last - p).magnitude;
            if (d >= metres)
            {
                way = (last - p) / d;
                at = p + way * (d - metres);
                return true;
            }
            metres -= d;
            if (d > 0.01f) way = (last - p) / d;
            last = p;
        }
        if (way == Vector2.zero) way = Vector2.up;
        at = last - way * metres;
        return true;
    }

    public const float GoneFor = 2f;

    void LetGoOfTheGone(float t)
    {
        for (int k = grips.Count - 1; k >= 0; k--)
        {
            var g = grips[k];
            g.gone = Hand(g.who) == null ? g.gone + 1f / PerSecond : 0f;
            if (g.gone >= GoneFor) LetsGo(g, t);
        }
    }

    void LetsGo(Grip g, float t) => Told(all.IndexOf(g.beast), g.who, false, tracks.TryGetValue(g.who, out var track) ? track[tracked % TrackLong] : Flat(Pose(all.IndexOf(g.beast), t).at), t);

    public void Becomes(int was, int now, float t, double world)
    {
        foreach (var g in new List<Grip>(grips))
            if (g.who == was) g.who = now;
            else LetsGo(g, t);
        if (now != 0) AtTheirStakes();
        tracks.Remove(now);
        if (tracks.Remove(was, out var mine)) tracks[now] = mine;
        if (evening == null) return;
        evening.PutsDown(world, who => who != was);
        evening.NowIs(was, now);
        if (now == 0) evening.RunOn(world);
    }

    public struct Touched
    {
        public int which;
        public Vector3 at;
    }

    public bool Within(Vector3 eye, Vector3 looks, float reach, float t, out Touched touched)
    {
        touched = new Touched { which = -1 };
        float off = 15f;
        for (int k = 0; k < all.Count; k++)
        {
            var b = all[k];
            bool hen = b.kind is AshoreKind.Hen or AshoreKind.Cock, goat = b.kind == AshoreKind.Goat;
            if (!hen && !goat && b != dog || Held(b) && b != dog || InSomebodysArms(b)) continue;
            var p = Pose(k, t);
            if (b == dog && p.go > 0.1f) continue;
            var at = b == dog ? Side(p) : p.at + Vector3.up * (goat ? 0.75f * b.size : 0.2f);
            var to = at - eye;
            float d = to.magnitude, turn = Vector3.Angle(looks, to);
            if (d > reach + (goat || b == dog ? 0.9f : 1.3f) || turn >= (b == dog ? off + 6f : off)) continue;
            off = turn;
            touched = new Touched { which = k, at = at };
        }
        return touched.which >= 0;
    }

    public static Vector3 Side(in AshorePose p) => p.at + p.Ahead * 0.05f + Vector3.up * Mathf.Lerp(0.42f, 0.17f, p.hind * 0.5f + p.fore * 0.5f);

    public bool Told(int which, int who, bool take, Vector2 at, float t, int hands = 1)
    {
        if (which < 0 || which >= all.Count) return false;
        var b = all[which];
        if (OutInTheDark(b) >= 0) return false;
        if (b == dog) return Petted(who, take, t, hands);
        var had = HeldNow(b);
        if (take)
        {
            if (had != null && (had.since < t || had.since == t && had.who <= who)) return false;
            if (had != null) grips.Remove(had);
            b.errand = null;
            grips.Add(new Grip { beast = b, who = who, since = t });
            return true;
        }
        if (had == null || had.who != who) return false;
        var was = Pose(which, t);
        grips.Remove(had);
        b.aside = b.asideWas = Vector2.zero;
        var ground = b.low ? small : big;
        var stands = ground.Nearest(Flat(was.at), 3f);
        if (b.kind == AshoreKind.Goat)
        {
            Loosens(new LetLoose(which, stands, was.facing, t));
            return true;
        }
        var d = new BeastDay(ground, ground.On(stands), was.facing, t);
        var shies = ground.Nearest(stands + (stands - at).normalized * 2f, 2f);
        d.Go(shies, 2.7f, true, "put down, and minding it");
        Home(b, d, 1.6f, true, 24f * hour);
        Send(b, d, t);
        return true;
    }

    public readonly struct LetLoose
    {
        public readonly int which;
        public readonly Vector2 at;
        public readonly float faces, t;

        public LetLoose(int which, Vector2 at, float faces, float t) => (this.which, this.at, this.faces, this.t) = (which, at, faces, t);
    }

    readonly List<LetLoose> loosened = new();

    public IEnumerable<LetLoose> LooseNow(float t)
    {
        foreach (var one in loosened)
            if (Loose(all[one.which], t)) yield return one;
    }

    public bool WasLetLoose(LetLoose one, float t)
    {
        if (one.which < 0 || one.which >= all.Count || all[one.which] is not { kind: AshoreKind.Goat } goat || Loose(goat, t)) return false;
        Loosens(one);
        return true;
    }

    void AtTheirStakes()
    {
        foreach (var one in loosened) all[one.which].errand = null;
        loosened.Clear();
        FetchesNoMore();
        fetches.Clear();
        if (oldMansDay != null) alive.life.Instead(Who(HomeCast.Neth), oldMansDay);
        oldMansDay = null;
    }

    List<LiveStay> oldMansDay;

    void Loosens(LetLoose one)
    {
        var goat = all[one.which];
        loosened.RemoveAll(before => before.which == one.which);
        loosened.Add(one);
        var d = new BeastDay(big, big.On(one.at), one.faces, one.t);
        Freed(goat, d, one.t);
        Send(goat, d, one.t);
    }

    bool Petted(int who, bool take, float t, int hands)
    {
        var had = grips.Find(g => g.beast == dog && g.who == who);
        if (!take) return had != null && grips.Remove(had);
        if (had == null) grips.Add(had = new Grip { beast = dog, who = who, since = t });
        had.hands = Mathf.Clamp(hands, 1, 2);
        return true;
    }

    public int HandsOnHim
    {
        get
        {
            int n = 0;
            foreach (var g in grips)
                if (g.beast == dog) n += g.hands;
            return n;
        }
    }

    public const float BellyAfter = 1.5f, AsksFor = 5f;
    float belly, bellyWas, fond, fondWas, kick, kickWas, under, asks;

    public float Belly => belly;

    void Under(float t, bool first)
    {
        float step = 1f / PerSecond;
        (bellyWas, fondWas, kickWas) = (belly, fond, kick);
        int hands = 0;
        foreach (var g in grips)
            if (g.beast == dog && Hand(g.who) is { } h && (h - Pose(all.IndexOf(dog), t).at).magnitude < 3.5f) hands += g.hands;
        under = hands >= 2 ? under + step : 0f;
        asks = hands > 0 ? AsksFor : Mathf.Max(0f, asks - step);
        bool rolls = hands >= 2 && (under >= BellyAfter || belly > 0.5f) || belly > 0.5f && asks > 0f;
        belly = first ? rolls ? 1f : 0f : Mathf.MoveTowards(belly, rolls ? 1f : 0f, step / 1.4f);
        fond = first ? hands > 0 ? 1f : 0f : Mathf.MoveTowards(fond, hands > 0 ? 1f : asks > 0f ? 0.6f : 0f, step / 0.8f);
        kick = Mathf.MoveTowards(kick, hands >= 2 && belly > 0.9f ? 1f : 0f, step * 2.5f);
    }

    void Pleased(ref AshorePose p, float t)
    {
        float much = Mathf.Lerp(fondWas, fond, Part), over = Mathf.Lerp(bellyWas, belly, Part), kicks = Mathf.Lerp(kickWas, kick, Part);
        if (much <= 0.001f || p.go > 0.2f) return;
        bool lies = p.fore > 0.95f && p.hind > 0.95f, touched = HandsOnHim > 0;
        float beats = 0.5f + 0.5f * Mathf.Sin(t * 0.9f);
        p.own = Mathf.Max(p.own, much * (touched ? 0.55f + 0.45f * beats : 0.35f));
        p.heard = 0f;
        p.paw = lies ? kicks * (0.55f + 0.45f * Mathf.Sin(t * 1.7f)) : p.paw * (1f - much);
        if (!lies)
        {
            p.bow = Mathf.Lerp(p.bow, -0.5f, much);
            p.roll = 0f;
            return;
        }
        if (over <= 0f)
        {
            p.bow = Mathf.Lerp(p.bow, touched ? 0.12f : -0.2f, much * 0.85f);
            p.look = Mathf.Lerp(p.look, Toward(p), much * 0.8f);
            return;
        }
        if (over < 0.5f) p.roll *= 1f - 2f * over;
        else
        {
            p.lies = AshoreShapes.OnTheBack;
            p.roll = BeastMoves.S(0.5f, 1f, over);
        }
        p.look *= 1f - over;
        p.bow = Mathf.Lerp(0.2f, 1f, over);
    }

    float Toward(in AshorePose p)
    {
        foreach (var c in crew)
        {
            var to = c.feet - p.at;
            if (to.magnitude > 3.5f) continue;
            return Mathf.Clamp(Mathf.DeltaAngle(p.facing * Mathf.Rad2Deg, Mathf.Atan2(to.x, to.z) * Mathf.Rad2Deg) * Mathf.Deg2Rad, -1.3f, 1.3f);
        }
        return 0f;
    }

    void Freed(Beast b, BeastDay d, float t)
    {
        var bed = (d.Flat - taro).magnitude < (d.Flat - flowers).magnitude ? taro : flowers;
        var eats = big.Nearest(bed + (d.Flat - bed).normalized * 0.8f, 3f);
        float dusk = Clock(18.4f);
        bool eating = t < dusk && d.Go(eats, 1.2f, why: "off her rope");
        if (eating && Fetched(b, d, dusk)) return;
        if (eating) d.Until(dusk, BeastDoes.Feed, Toward(d.Flat, bed), "in somebody's garden");
        Home(b, d, 1.1f, false, 24f * hour);
    }

    public const string LedHome = "led home by the old man";
    public const float EatsFirst = 45f, FetchPace = 0.95f, Behind_ = 1.7f;
    public readonly List<(float from, float to)> fetches = new();

    bool Fetched(Beast b, BeastDay d, float dusk)
    {
        var old = Who(HomeCast.Neth);
        foreach (var s in old.stays)
        {
            float leaves = Mathf.Max(d.Clock + EatsFirst, s.from + 5f);
            if (!s.Walks && s.to - leaves > 60f && leaves < dusk && Fetched(b, d, old, s, leaves)) return true;
        }
        return false;
    }

    bool Fetched(Beast b, BeastDay d, LivePerson old, LiveStay from, float leaves)
    {
        var sits = Flat(from.post.Approach);
        var ends = big.Nearest(Flat(b.stake) + (Flat(b.stake) - d.Flat).normalized * -0.9f, 1.5f);
        var there = big.Way(big.Nearest(sits), big.Nearest(d.Flat + (Flat(b.stake) - d.Flat).normalized * 1.2f, 1.5f));
        var leads = there == null ? null : big.Way(there[there.Count - 1], ends);
        var home = leads == null ? null : big.Way(ends, big.Nearest(sits));
        if (home == null) return false;
        there.Insert(0, sits);
        home.Add(sits);
        LiveStay goes = OnFoot(there, leaves, 1.25f, "walking");
        LivePost With(Vector2 at, Vector2 to, string place, params string[] acts) => new() { at = Ground(at), heading = (to - at).normalized, posture = Posture.Stand, place = place, acts = acts, steady = 1f };
        var scolds = new LiveStay { from = goes.to, to = goes.to + 7f, post = With(there[there.Count - 1], d.Flat, "scolding the goat", "hands on the hips", "pointing the way") };
        var pulls = OnFoot(leads, scolds.to, FetchPace, "walking");
        var ties = new LiveStay { from = pulls.to, to = pulls.to + 5f, post = With(ends, Flat(b.stake), "tying the goat", "twisting cord", "hands on the hips") };
        var back = OnFoot(home, ties.to, 1.2f, "walking");
        if (back.to > from.to - 4f) return false;
        d.Until(scolds.to + Behind_ / FetchPace, BeastDoes.Feed, null, "in somebody's garden");
        var follows = new List<Vector2> { d.Flat };
        follows.AddRange(leads);
        var last = follows[follows.Count - 1] - follows[follows.Count - 2];
        follows[follows.Count - 1] -= last.normalized * Mathf.Min(0.9f, last.magnitude * 0.9f);
        d.Along(BeastDay.Laid(big, follows), FetchPace, why: LedHome);
        Home(b, d, 0.7f, false, 24f * hour);
        var days = new List<LiveStay>();
        foreach (var s in old.stays)
        {
            if (s != from)
            {
                days.Add(s);
                continue;
            }
            days.Add(new LiveStay { from = from.from, to = leaves, post = from.post });
            days.AddRange(new[] { goes, scolds, pulls, ties, back });
            days.Add(new LiveStay { from = back.to, to = from.to, post = from.post });
        }
        oldMansDay ??= new List<LiveStay>(old.stays);
        alive.life.Instead(old, days);
        fetches.Add((goes.from, back.to));
        return true;
    }

    (Beast beast, Vector2 at) ate;

    public Vector2? Eaten(float t)
    {
        if (ate.beast is not { } b || !b.Away(t)) return null;
        var n = b.errand.At(t);
        return n.stay.does == BeastDoes.Eat && n.into > Eats * 0.7f ? ate.at : null;
    }

    public Beast Fish(Vector2 at, float t)
    {
        Beast nearest = null;
        float least = float.MaxValue;
        foreach (var (b, reach) in new[] { (dog, DogSmells), (cat, CatSmells), (pig, PigHears) })
        {
            if (b == null || b.Away(t) || b == dog && DogLiesThere(t) && dogOut > 0.2f) continue;
            var n = b.day.At(t);
            if (n.stay.Goes || !BeastMoves.Down(n.stay.does) || n.left < BeastMoves.Rises(b.kind) + 45f || n.into < BeastMoves.LiesDown(b.kind) + 1.6f && n.was != null) continue;
            float d = (Flat(n.at) - at).magnitude;
            if (d > reach || d >= least) continue;
            least = d;
            nearest = b;
        }
        if (nearest == null) return null;
        var from = nearest.day.At(t);
        var ground = nearest.low ? small : big;
        var day = new BeastDay(ground, from.at, from.stay.faces, t) { sleeps = nearest.day.sleeps };
        day.For(BeastMoves.Rises(nearest.kind) + 0.8f, BeastDoes.Sleep, lies: from.stay.lies);
        var perch = nearest == cat ? PerchAt(t) : null;
        if (perch != null) DownFrom(day, perch);
        var to = ground.Nearest(at + (day.Flat - at).normalized * (nearest == cat ? 0.24f : 0.5f), 2f);
        if (!day.Go(to, nearest == dog ? 1f : nearest == cat ? 1.1f : 1.4f, why: "a fish laid down")) return null;
        day.For(Eats, BeastDoes.Eat, Toward(day.Flat, at), "a fish laid down");
        if (perch != null)
        {
            day.Go(Flat(perch.foot), 0.8f);
            UpTo(day, perch);
        }
        else day.Go(Flat(from.at), nearest == dog ? 1f : 0.8f);
        day.For(BeastMoves.LiesDown(nearest.kind) + 2f, from.stay.does, from.stay.faces, lies: from.stay.lies);
        if (day.Clock > from.stay.to - BeastMoves.Rises(nearest.kind)) return null;
        Send(nearest, day, t);
        ate = (nearest, at);
        return nearest;
    }

    Perch PerchAt(float t)
    {
        foreach (var (from, to, at) in catsRoofs)
            if (t >= from && t < to) return at;
        return null;
    }

    void InHand(int k, Beast b, ref AshorePose p, float t)
    {
        if (b == cat && !b.Away(t) && PerchAt(t) is { } roof && (p.at - roof.at).sqrMagnitude < 0.01f) p.up = roof.up;
        var g = HeldNow(b);
        if (g == null || b == dog) return;
        if (b.kind == AshoreKind.Goat)
        {
            if (!Behind(g.who, RopeHeld, out var at, out var way)) return;
            float moved = 0f;
            if (tracks.TryGetValue(g.who, out var track)) moved = (track[tracked % TrackLong] - track[(tracked - 1 + TrackLong) % TrackLong]).magnitude * PerSecond;
            var on = big.Nearest(at, 1.5f);
            p.at = big.On(on);
            p.up = Vector3.up;
            p.rest = 0f;
            p.facing = Mathf.Atan2(way.x, way.y);
            p.go = Mathf.Clamp01(moved / 0.6f) + BeastMoves.S(1.8f, 3.6f, moved);
            p.stride = Vector2.Dot(on, way) / AshoreShapes.StrideOf(b.kind, moved > 2.6f);
            p.bow = moved < 0.1f ? 0.6f * BeastMoves.S(0f, 0.6f, Mathf.Sin(t * 0.6f)) : -0.15f;
            return;
        }
        if (Hand(g.who) is not { } hand) return;
        float since = t - g.since;
        InTheArms(ref p, g.who, hand, Mathf.Max(1f - BeastMoves.S(1.5f, 4f, since), Mathf.Sin(t * 0.9f) > 0.55f ? 0.8f : 0f), t);
    }

    void InTheArms(ref AshorePose p, int who, Vector3 hand, float minds, float t)
    {
        Behind(who, 0.4f, out _, out var ahead);
        p.at = hand + Vector3.down * 0.12f;
        p.up = Vector3.up;
        p.facing = Mathf.Atan2(ahead.x, ahead.y) + 0.5f;
        p.rest = 0f;
        p.wings = minds > 0.3f ? 0.7f : 0f;
        p.go = minds;
        p.beat = t * 34f % 6283.18f;
        p.own = minds;
        p.bow = -0.6f;
        p.look = 0.7f * Mathf.Sin(t * 3.1f);
    }

    public void Crossed(float was, float now, System.Action<string, Vector3, float> heard)
    {
        if (now <= was || now - was > 5f) return;
        bool In(float at) => at > was && at <= now;
        foreach (float c in crows)
            if (cock != null && In(c + 0.35f)) heard(BeastSounds.Crow, Pose(all.IndexOf(cock), now).at, 1f);
        foreach (var (from, _, _, hen) in chases)
            if (In(from + 1.6f)) heard(BeastSounds.Squawk, Pose(all.IndexOf(hen), now).at, 1f);
        foreach (var g in grips)
            if (g.beast.low && In(g.since + 0.15f)) heard(BeastSounds.Squawk, Pose(all.IndexOf(g.beast), now).at, 1f);
        int talk = Mathf.FloorToInt(now / 4.5f);
        if (hens.Count > 0 && talk != Mathf.FloorToInt(was / 4.5f))
        {
            var hen = hens[(int)(U(talk, 61) * hens.Count * 0.999f)];
            if (U(talk, 62) < 0.55f && At(hen, now).stay.does == BeastDoes.Feed) heard(BeastSounds.HenTalk, Pose(all.IndexOf(hen), now).at, 0.6f + 0.4f * U(talk, 63));
        }
        if (dog != null)
        {
            Claws(was, now, heard);
            Dogs(was, now, In, heard);
        }
        if (pig != null) Pigs(was, now, heard);
        if (cat != null) Cats(now, In, heard);
        for (int g = 0; g < goats.Count; g++) Bleats(goats[g], g, was, now, heard);
    }

    static bool Reached(float was, float now, float every, float off) => Mathf.FloorToInt((now + off) / every) != Mathf.FloorToInt((was + off) / every);

    void Dogs(float was, float now, System.Func<float, bool> In, System.Action<string, Vector3, float> heard)
    {
        var n = At(dog, now);
        var at = n.at;
        bool down = BeastMoves.Down(n.stay.does) && n.was != null && dogOut < 0.1f;
        float from = now - n.into;
        if (down && In(from + 3.4f)) heard(BeastSounds.Sigh, at, 0.75f);
        if (BeastMoves.Down(n.stay.does) && n.next != null && In(now + n.left - 0.55f)) heard(BeastSounds.Shake, at, 0.8f);
        if (n.stay.does == BeastDoes.Scratch && n.into > 1f && n.left > 1f && Reached(was, now, 0.9f, 0f)) heard(BeastSounds.Scratch, at, 0.6f + 0.35f * U(Mathf.FloorToInt(now / 0.9f), 67));
        if (down && n.into > 25f && Mathf.Abs(n.stay.lies) == AshoreShapes.FlatOut && fond <= 0f && U(Mathf.FloorToInt(now / 30f), 64) < 0.5f && Reached(was, now, 4.2f, 0f)) heard(BeastSounds.DogAsleep, at, 0.55f + 0.3f * U(Mathf.FloorToInt(now / 4.2f), 68));
        if (In(liftedAt + 0.3f) || fond > 0.7f && HandsOnHim > 0 && belly < 0.3f && Reached(was, now, 0.38f, 0f) && Mathf.Sin(now * 0.9f) > -0.3f) heard(BeastSounds.Tail, at, 0.6f + 0.35f * U(Mathf.FloorToInt(now / 0.38f), 69));
        if (belly > 0.6f && bellyWas <= 0.6f && Reached(was, now, 1f / PerSecond, 0f)) heard(BeastSounds.Sigh, at, 0.9f);
    }

    void Pigs(float was, float now, System.Action<string, Vector3, float> heard)
    {
        var p = At(pig, now);
        if (p.stay.does is BeastDoes.Beg or BeastDoes.Eat && Reached(was, now, BeastSounds.GruntsEvery, 0f) && U(Mathf.FloorToInt(now / BeastSounds.GruntsEvery), 70) < 0.55f) heard(BeastSounds.Grunt, p.at, 0.55f + 0.4f * U(Mathf.FloorToInt(now / BeastSounds.GruntsEvery), 71));
        if (BeastMoves.Down(p.stay.does) && p.into > 12f && U(Mathf.FloorToInt(now / 30f), 72) < 0.5f && Reached(was, now, 5.1f, 0f)) heard(BeastSounds.PigAsleep, p.at, 0.55f + 0.3f * U(Mathf.FloorToInt(now / 5.1f), 73));
    }

    void Cats(float now, System.Func<float, bool> In, System.Action<string, Vector3, float> heard)
    {
        var c = At(cat, now);
        if (c.stay.does == BeastDoes.Eat && In(now - c.into + 0.4f)) heard(BeastSounds.Mew, c.at, 0.7f + 0.3f * U(Mathf.FloorToInt(now), 74));
    }

    void Bleats(Beast g, int k, float was, float now, System.Action<string, Vector3, float> heard)
    {
        if (!Reached(was, now, 9f, k * 4.3f)) return;
        var does = At(g, now).stay;
        bool calls = Loose(g, now) || WindSoon(now) || does.perched;
        if (does.does == BeastDoes.Lie && !WindSoon(now) || U(Mathf.FloorToInt(now / 9f) * 2 + k, 65) > (calls ? 0.5f : 0.07f)) return;
        heard(BeastSounds.Bleat, Pose(all.IndexOf(g), now).at, 0.7f + 0.3f * U(Mathf.FloorToInt(now), 66));
    }

    void Claws(float was, float now, System.Action<string, Vector3, float> heard)
    {
        AshorePose a = Pose(all.IndexOf(dog), was), b = Pose(all.IndexOf(dog), now);
        if (b.go < 0.3f || plan.Ground(Flat(b.at)) > b.at.y - 0.15f) return;
        if (Mathf.FloorToInt(a.stride * 4f) != Mathf.FloorToInt(b.stride * 4f)) heard(BeastSounds.Claws, b.at, 0.7f + 0.3f * Mathf.Repeat(b.stride * 4f, 2f));
    }
}

public static class BeastSounds
{
    public const string Crow = "Cock: crow", HenTalk = "Hen: talk", Squawk = "Hen: squawk", Bark = "Dog: bark", Claws = "Dog: claws", Tail = "Dog: tail", Sigh = "Dog: sigh", Shake = "Dog: shake", Scratch = "Dog: scratch", DogAsleep = "Dog: asleep", Bleat = "Goat: bleat", Grunt = "Pig: grunt", PigAsleep = "Pig: asleep", Mew = "Cat: mew";
    public const float GruntsEvery = 1.7f;

    public static readonly string[] All = { Crow, HenTalk, Squawk, Bark, Claws, Tail, Sigh, Shake, Scratch, DogAsleep, Bleat, Grunt, PigAsleep, Mew };

    public static (float loud, float near, float far) Heard(string name) => name switch
    {
        Bark => (0.8f, 3f, 160f),
        Sigh => (0.3f, 1f, 10f),
        Shake => (0.4f, 1.2f, 22f),
        Scratch => (0.28f, 1.2f, 14f),
        Claws => (0.2f, 1.2f, 16f),
        Tail => (0.42f, 1.2f, 20f),
        DogAsleep => (0.16f, 0.8f, 7f),
        Grunt => (0.4f, 1.5f, 30f),
        PigAsleep => (0.2f, 0.9f, 9f),
        Mew => (0.35f, 1.5f, 26f),
        HenTalk => (0.35f, 1.5f, 28f),
        Squawk => (0.7f, 2f, 70f),
        Crow => (0.75f, 6f, 260f),
        Bleat => (0.55f, 2.5f, 90f),
        _ => (0.4f, 1.5f, 20f),
    };
}
