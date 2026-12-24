using System.Collections.Generic;
using UnityEngine;

// What a hand does with the home village's animals (#99, D7: no new button): lifts a hen, who minds; takes a goat's rope off its stake and leads her, and letting go of it lets her go, to whichever garden is nearest till dusk; and lays down a fish, for whichever of the dog, the cat and the pig is nearest to come to. Only the taking and the letting go are told; the rest follows from them and from where everybody has been.
public sealed partial class VillageBeasts
{
    public const float LiftWithin = 0.7f, LeadWithin = 1.2f, RopeHeld = 1.9f, DogSmells = 11f, CatSmells = 17f, PigHears = 13f, Eats = 15f;
    const int TrackLong = 96;
    const float StandingStill = 0.4f;

    sealed class Grip
    {
        public Beast beast;
        public int who;
        public float since;
    }

    readonly List<Grip> grips = new();
    readonly Dictionary<int, Vector2[]> tracks = new();
    long tracked = TrackLong;

    protected override bool Held(Beast b) => grips.Exists(g => g.beast == b);

    Grip HeldNow(Beast b) => grips.Find(g => g.beast == b);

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
        Vector2 last = default;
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
            if (!hen && !goat || Held(b)) continue;
            var p = Pose(k, t);
            var at = p.at + Vector3.up * (goat ? 0.75f * b.size : 0.2f);
            var to = at - eye;
            float d = to.magnitude, turn = Vector3.Angle(looks, to);
            if (d > reach + (goat ? 0.5f : 1.3f) || turn >= off) continue;
            off = turn;
            touched = new Touched { which = k, at = at };
        }
        return touched.which >= 0;
    }

    public bool Told(int which, int who, bool take, Vector2 at, float t)
    {
        if (which < 0 || which >= all.Count) return false;
        var b = all[which];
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
        var d = new BeastDay(ground, ground.On(stands), was.facing, t);
        if (b.kind == AshoreKind.Goat) Freed(b, d, t);
        else
        {
            var shies = ground.Nearest(stands + (stands - at).normalized * 2f, 2f);
            d.Go(shies, 2.7f, true, "put down, and minding it");
            Home(b, d, 1.6f, true, 24f * hour);
        }
        Send(b, d, t);
        return true;
    }

    void Freed(Beast b, BeastDay d, float t)
    {
        var bed = (d.Flat - taro).magnitude < (d.Flat - flowers).magnitude ? taro : flowers;
        var eats = big.Nearest(bed + (d.Flat - bed).normalized * 0.8f, 3f);
        float dusk = Clock(18.4f);
        if (t < dusk && d.Go(eats, 1.2f, why: "off her rope")) d.Until(dusk, BeastDoes.Feed, Toward(d.Flat, bed), "in somebody's garden");
        Home(b, d, 1.1f, false, 24f * hour);
    }

    public Beast Fish(Vector2 at, float t)
    {
        Beast nearest = null;
        float least = float.MaxValue;
        foreach (var (b, reach) in new[] { (dog, DogSmells), (cat, CatSmells), (pig, PigHears) })
        {
            if (b.Away(t) || b == dog && DogLiesThere(t) && dogOut > 0.2f) continue;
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
        var day = new BeastDay(ground, from.at, from.stay.faces, t);
        day.For(BeastMoves.Rises(nearest.kind) + 0.8f, BeastDoes.Sleep);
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
        day.For(BeastMoves.LiesDown(nearest.kind) + 2f, from.stay.does, from.stay.faces);
        if (day.Clock > from.stay.to - BeastMoves.Rises(nearest.kind)) return null;
        Send(nearest, day, t);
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
        if (g == null) return;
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
        float since = t - g.since, minds = Mathf.Max(1f - BeastMoves.S(1.5f, 4f, since), Mathf.Sin(t * 0.9f) > 0.55f ? 0.8f : 0f);
        Behind(g.who, 0.4f, out _, out var ahead);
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
            if (In(c + 0.35f)) heard(BeastSounds.Crow, Pose(all.IndexOf(cock), now).at, 1f);
        foreach (var (from, _, _, hen) in chases)
            if (In(from + 1.6f)) heard(BeastSounds.Squawk, Pose(all.IndexOf(hen), now).at, 1f);
        foreach (var g in grips)
            if (g.beast.low && In(g.since + 0.15f)) heard(BeastSounds.Squawk, Pose(all.IndexOf(g.beast), now).at, 1f);
        int talk = Mathf.FloorToInt(now / 4.5f);
        if (talk != Mathf.FloorToInt(was / 4.5f))
        {
            var hen = hens[(int)(U(talk, 61) * hens.Count * 0.999f)];
            if (U(talk, 62) < 0.55f && At(hen, now).stay.does == BeastDoes.Feed) heard(BeastSounds.HenTalk, Pose(all.IndexOf(hen), now).at, 0.6f + 0.4f * U(talk, 63));
        }
        Claws(was, now, heard);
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
    public const string Crow = "Cock: crow", HenTalk = "Hen: talk", Squawk = "Hen: squawk", Bark = "Dog: bark", Claws = "Dog: claws";
}
