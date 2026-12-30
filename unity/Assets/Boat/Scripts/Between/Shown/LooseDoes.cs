using System.Collections.Generic;
using UnityEngine;

// What the loose things do in play when they are thrown, caught, dropped and lie in the sea (-between-two), by WhatItDoes' sums: the machine of whoever threw it tells the old dog of what came to rest (CameToRest); the machine that keeps the world fills and spills buckets, puts out what a full one passes, breaks eggs, lays new ones each morning and lets the waves bring home what floats; each machine shows and sounds what ends before its own eyes, makes its own player's head swim and lets a fish slip from its own hands.
public sealed class LooseDoes
{
    public const float LightUnder = 6f, LooksEvery = 2f;
    public const double RestsAfter = 1.2;

    readonly BetweenTwo all;
    readonly LooseInPlay loose;
    readonly LooseSeen seen;
    readonly CoalByHand coal;
    readonly ThrowingPlace place;
    readonly System.Func<Vector2, float> bed;
    readonly ISea sea = SeaInScene.Handed;
    readonly Dictionary<int, Vector3> was = new();
    readonly Dictionary<int, float> level = new();
    readonly Dictionary<int, (float high, double when)> seaAt = new();
    double hit = double.NegativeInfinity;
    float hitBy, hourWas = float.NaN;
    readonly List<(Loose egg, double at)> breaks = new();
    Loose rolls;
    int threw;
    double restsAt;
    float nextLook;
    bool swims;

    public LooseDoes(BetweenTwo all, LooseInPlay loose, LooseSeen seen, CoalByHand coal, ThrowingPlace place, System.Func<Vector2, float> bed)
    {
        (this.all, this.loose, this.seen, this.coal, this.place, this.bed) = (all, loose, seen, coal, place, bed);
        (loose.Ended, loose.Wet, loose.Gone) = (Ended, Wet, Gone);
    }

    bool Wet(Vector3 at) => sea.Here && at.y < sea.HeightAt(at) + 0.12f;

    void Ended(SharedThing t, Loose x)
    {
        bool wet = Wet(t.a);
        if (t.bumped == all.Me) (hit, hitBy) = (GameClock.Now, x.Mass);
        if (t.bumped != ThingGrip.Nobody) Sounds.Once("Peg: knock", t.a, 0.8f, 0.8f, 2f, 40f);
        if (wet) Wake.Splash(t.a, 0.25f + 0.05f * Mathf.Min(x.Mass, 8f), 0.12f);
        if (WhatItDoes.Spills(x.Kind, x.Full, t.met))
        {
            if (!wet) seen.Splats(t.a, false);
            if (all.Keeps) x.Full = 0f;
        }
        if (!wet && t.by == all.Me && LooseWays.Fetched(x.Kind)) (rolls, threw, restsAt) = (x, t.by, GameClock.Now + RestsAfter);
        if (!WhatItDoes.Breaks(x.Kind, t.met, wet || t.bumped != ThingGrip.Nobody || InTheBasket(t.a)) || !all.Keeps) return;
        breaks.Add((x, GameClock.Now + (Shared.Together ? WhatItDoes.LateCatch : 0.0)));
    }

    void Breaks(LooseThings things, double now)
    {
        for (int i = breaks.Count - 1; i >= 0; i--)
        {
            var (egg, at) = breaks[i];
            if (now < at) continue;
            breaks.RemoveAt(i);
            if (egg == null || egg.State != LooseState.Free) continue;
            seen.Splats(egg.transform.position, true);
            things.Remove(egg);
        }
    }

    void Gone(Loose x)
    {
        if (x.Kind == LooseKind.Egg && (x.State is LooseState.Free or LooseState.Thrown)) seen.Splats(x.transform.position, true);
    }

    bool InTheBasket(Vector3 at)
    {
        foreach (var t in all.things)
            if (LooseWays.Is(t) && LooseWays.Kind(t) == LooseKind.Basket && !t.Held && (new Vector2(t.a.x - at.x, t.a.z - at.z)).magnitude < Pails.BasketWide * 0.5f && Mathf.Abs(t.a.y - at.y) < 0.4f) return true;
        return false;
    }

    public void Slips(in HandsOfOne me, Vector3 ahead, double now)
    {
        for (int h = 0; h < 2; h++)
            if (all.In(all.Me, h) is { } x) WhatItDoes.Slips(all, x, me, ahead, now);
    }

    public void Step(LooseThings things, double now, float dt)
    {
        if (all.Keeps) Lays(things);
        Breaks(things, now);
        foreach (var t in all.things)
        {
            if (!LooseWays.Is(t)) continue;
            if (t.flies) Passes(t, now);
            else was.Remove(t.id);
            if (all.Keeps && loose.LooseOf(t) is { } x) Kept(t, x, dt);
        }
        Swims(now);
    }

    public void Rests(LooseThings things, IReadOnlyList<HandsOfOne> crew, double now)
    {
        if (rolls == null || now < restsAt) return;
        foreach (var c in crew)
            if (c.who == threw && rolls.State == LooseState.Free) things.CameToRest = (rolls, c.chest);
        rolls = null;
    }

    void Passes(SharedThing t, double now)
    {
        var at = t.EndAt(0, now);
        var from = was.TryGetValue(t.id, out var before) ? before : t.fromA;
        was[t.id] = at;
        if (place != null && place.Through(from, at)) seen.Rings(now);
        if (!all.Keeps || loose.LooseOf(t) is not { Full: > 0f }) return;
        foreach (var torch in Torch.All)
            if (torch.Flame > 0f && !(torch.Thing != null && torch.Thing.State == LooseState.Stood && Torches.OnAPost(torch.Thing.Slot)) && WhatItDoes.Passed(from, at, torch.Head, WhatItDoes.DousesWithin)) Doused(() => torch.Flame = 0f, torch.Head);
        foreach (var lamp in LidLamp.All)
            if (lamp.Flame > 0f && WhatItDoes.Passed(from, at, lamp.FlameAt, WhatItDoes.DousesWithin)) Doused(() => lamp.Flame = 0f, lamp.FlameAt);
        if (coal != null && !coal.InTheFire && !coal.Lit && WhatItDoes.Passed(from, at, coal.coal.a, WhatItDoes.DousesWithin)) all.Home(coal.coal);
    }

    static void Doused(System.Action out_, Vector3 at)
    {
        out_();
        Sounds.Once("Fire: hiss", at, 0.7f, 1.2f, 2f, 40f);
    }

    void Kept(SharedThing t, Loose x, float dt)
    {
        if (!sea.Here) return;
        bool floats = x.State == LooseState.Free && !x.Body.isKinematic && x.OneHanded && x.Mass <= LightUnder && bed != null, rests = x.State == LooseState.Free && (x.Body.isKinematic || x.Body.IsSleeping());
        var last = seaAt.TryGetValue(t.id, out var was) ? was : (high: 0f, when: double.NegativeInfinity);
        if (!WhatItDoes.AsksTheSea(WhatItDoes.MayFill(x.Kind, x.Full), floats, rests, t.a.y, last.high, GameClock.Now - last.when))
        {
            level.Remove(t.id);
            return;
        }
        float high = sea.HeightAt(t.a);
        seaAt[t.id] = (high, GameClock.Now);
        if (WhatItDoes.Fills(x.Kind, x.Full, t.a, high)) x.Full = 1f;
        if (!floats || t.a.y > high + 0.5f)
        {
            level.Remove(t.id);
            return;
        }
        float rising = level.TryGetValue(t.id, out float before) && dt > 0f ? (high - before) / dt : 0f;
        level[t.id] = high;
        var going = x.Body.linearVelocity;
        x.Body.linearVelocity = going + WhatItDoes.HomeWithTheWaves(bed, t.a, high, rising, going) * dt;
    }

    void Lays(LooseThings things)
    {
        if (place == null) return;
        float hour = things.Hour;
        bool morning = Pails.NewEggs(hourWas, hour);
        hourWas = hour;
        if (!morning && !GameClock.Reached(nextLook)) return;
        nextLook = GameClock.Next(LooksEvery);
        things.MakePails(place.stand, place.way, bed, morning);
    }

    void Swims(double now)
    {
        var by = WhatItDoes.Wobbles((float)System.Math.Min(100.0, now - hit), hitBy);
        if (by == Vector3.zero && !swims) return;
        swims = by != Vector3.zero;
        CarriedElse.Now.eyes = by;
    }
}
