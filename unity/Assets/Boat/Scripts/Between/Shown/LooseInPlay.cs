using System.Collections.Generic;
using UnityEngine;

// The loose things of the world and the one rule of hands, held together (-between-two): on the machine that keeps the world each thing that lies is told to the rule as the world has it (Reads), and what the rule has answered is done to it, held, in the air, laid, fallen (Shows); on the others the world is made as the rule was told. Whatever the world itself does with a thing in between (washed ashore, bought, eaten, a save opened) the rule hears before any hand is asked, so the two are never of two minds.
public sealed class LooseInPlay : ILooseRule
{
    public const float MouthTakes = 2f;

    readonly BetweenTwo all;
    readonly Dictionary<int, Loose> byId = new();
    readonly List<(Loose thing, int hand)> wants = new();
    readonly List<SharedThing> listed = new();

    int fetched = -1;

    public System.Action<SharedThing, Loose> Ended;

    public System.Func<Vector3, bool> Wet;

    public System.Action<Loose> Gone;

    public LooseInPlay(BetweenTwo all)
    {
        this.all = all;
        all.Kinds = LooseWays.Of;
    }

    public Loose LooseOf(SharedThing x) => x != null && LooseWays.Is(x) && byId.TryGetValue(x.id, out var loose) && loose != null ? loose : null;

    public void Take(Loose x, int hand) => wants.Add((x, hand));

    public void Takes()
    {
        foreach (var (x, hand) in wants)
            if (x != null) Takes(x, hand);
        wants.Clear();
    }

    void Takes(Loose x, int hand)
    {
        if (all.Find(LooseWays.Id(x.Id)) is not { } t) return;
        int end = x.IsTimber && Crews.Here is { } s ? NearEnd(t, s.transform.position) : 0;
        all.Take(t, end, hand < 0 ? ThingGrip.Both : hand, t.End(end), GameClock.Now);
    }

    static int NearEnd(SharedThing t, Vector3 from) => (t.b - from).sqrMagnitude < (t.a - from).sqrMagnitude ? 1 : 0;

    void Lists(LooseThings things)
    {
        byId.Clear();
        foreach (var x in things.All)
            if (x != null) byId[LooseWays.Id(x.Id)] = x;
    }

    static Vector3 Half(Loose x) => x.IsTimber ? x.transform.forward * (Haul.TimberLength * 0.5f) : Vector3.zero;

    public bool InTheMouth(LooseThings things, out HandsOfOne dog)
    {
        dog = default;
        if (things == null || things.InAMouth is not { thing: var id, at: var at })
        {
            fetched = -1;
            return false;
        }
        dog = new HandsOfOne { who = LooseWays.Dog, chest = at, left = at, right = at };
        if (!all.Keeps || fetched == id || all.Find(LooseWays.Id(id)) is not { OfTheWorld: true } t) return true;
        fetched = id;
        if ((t.a - at).magnitude < MouthTakes) all.Gives(t, LooseWays.Dog, ThingGrip.Right, GameClock.Now);
        return true;
    }

    static void Lies(SharedThing t, Loose x, LooseThings things)
    {
        var (at, half) = (LooseThings.RestsAt(x).at, Half(x));
        (t.a, t.b, t.slot) = (at - half, at + half, x.Slot);
        t.place = x.State is LooseState.Free or LooseState.Thrown or LooseState.Held ? ThingPlace.None : (ThingPlace)(int)x.State;
        (t.on, t.local, t.turn) = things.OnBoat(x);
        if (x.State == LooseState.Stood && WallRests.Laid(x.Slot)) t.turn = LooseThings.RestsAt(x).turn;
    }

    public void Reads(LooseThings things, double now)
    {
        things.Rule = this;
        Lists(things);
        if (!all.Keeps)
        {
            foreach (var t in all.things)
                if (t.on > 0 && LooseOf(t) is { } rides) (t.a, t.b) = (rides.transform.position - Half(rides), rides.transform.position + Half(rides));
            return;
        }
        listed.Clear();
        foreach (var t in all.things)
            if (LooseWays.Is(t) && LooseOf(t) == null) listed.Add(t);
        foreach (var t in listed) all.Goes(t);
        foreach (var (id, x) in byId)
        {
            var t = all.Find(id);
            if (t == null)
            {
                if (LooseWays.Of((int)x.Kind) is not { } kind) continue;
                t = all.Comes(id, kind, x.transform.position, x.transform.position);
            }
            Hears(t, x, things, now);
        }
    }

    void Hears(SharedThing t, Loose x, LooseThings things, double now)
    {
        if (OneMind.TakenBack(t, x.State)) all.OutOfHand(t);
        bool given = OneMind.Given(t, x.State) && all.Gives(t, x.Who, x.Hand < 0 ? ThingGrip.Both : x.Hand, now);
        if (OneMind.LeftInTheAir(t, x.State)) things.DropAt(x, x.transform.position, x.transform.rotation, Vector3.zero);
        if (given) x.Taken = GameClock.Time;
        if (t.OfTheWorld) Lies(t, x, things);
        if (x.IsFish) return;
        t.mark = LooseThings.MarkOf(x);
    }

    void Held(SharedThing t, Loose x, LooseThings things)
    {
        int end = t.grips[0].Held && (!t.grips[1].Held || t.grips[0].since <= t.grips[1].since) ? 0 : 1;
        var g = t.grips[end];
        things.HeldBy(x, g.who, x.IsTimber ? end : g.hand == ThingGrip.Both ? -1 : g.hand, t.ByTwo ? t.grips[1 - end].who : -1);
        if (x.IsTimber) x.transform.SetPositionAndRotation(t.Middle, Quaternion.LookRotation(t.b - t.a, Vector3.up));
        else if (g.who == LooseWays.Dog) x.transform.position = t.a;
        t.turn = x.transform.rotation;
    }

    public void Shows(LooseThings things, double now)
    {
        foreach (var (t, ask) in all.laid)
            if (LooseOf(t) is { } x)
            {
                things.Does(x, new LoosePut { goes = ask.where, slot = ask.slot, boat = ask.on, at = ask.from, local = ask.local, turn = ask.turn });
                if (x != null && things.All.Contains(x)) Lies(t, x, things);
            }
        all.laid.Clear();
        foreach (var t in all.ended)
            if (LooseWays.Is(t) && LooseOf(t) is { } x) Falls(t, x, things);
        if (!all.Keeps) Made(things);
        InMyHands(things);
        foreach (var t in all.things)
        {
            if (LooseOf(t) is not { } x) continue;
            if (t.Held) Held(t, x, things);
            else if (t.flies) Flies(t, x, things, now);
            else if (!all.Keeps) Told(t, x, things);
        }
    }

    void Falls(SharedThing t, Loose x, LooseThings things)
    {
        Ended?.Invoke(t, x);
        if (!all.Keeps)
        {
            x.transform.SetPositionAndRotation(t.Middle, t.turn);
            return;
        }
        if (x == null || !things.All.Contains(x)) return;
        things.DropAt(x, t.Middle, t.turn, WhatItDoes.GoesOn(x.Kind, t.met, t.bumped != ThingGrip.Nobody, Wet?.Invoke(t.a) ?? false));
        Lies(t, x, things);
    }

    static void Flies(SharedThing t, Loose x, LooseThings things, double now)
    {
        things.InTheAir(x);
        x.transform.SetPositionAndRotation((t.EndAt(0, now) + t.EndAt(1, now)) * 0.5f, t.TurnAt(now));
    }

    static void Told(SharedThing t, Loose x, LooseThings things)
    {
        LooseThings.Marks(x, t.mark);
        things.Rested(x, new LooseShared
        {
            id = x.Id, kind = (int)x.Kind, state = (int)t.place, who = t.by, hand = -1, slot = t.slot, on = t.on > 0 ? (ulong)t.on : 0,
            at = t.on > 0 ? t.local : t.Middle, turn = t.turn, flame = t.mark,
        });
    }

    void Made(LooseThings things)
    {
        foreach (var t in all.things)
            if (LooseWays.Is(t) && (LooseOf(t) is not { } x || (int)x.Kind != t.kind.number) && things.MadeAsTold(t.kind.number, LooseWays.Loose(t.id), t.a, t.turn) is { } made) byId[t.id] = made;
        if (!all.Whole) return;
        for (int i = things.All.Count - 1; i >= 0; i--)
            if (things.All[i] is { Part: false } x && all.Find(LooseWays.Id(x.Id)) == null)
            {
                byId.Remove(LooseWays.Id(x.Id));
                Gone?.Invoke(x);
                things.Remove(x);
            }
    }

    void InMyHands(LooseThings things)
    {
        var (left, right) = (LooseOf(all.In(all.Me, ThingGrip.Left)), LooseOf(all.In(all.Me, ThingGrip.Right)));
        if (left != null && left.IsTimber) things.InMyHands(null, null, left);
        else things.InMyHands(left, right, null);
    }

    public HandAsk? Goes(LooseThings things, SharedThing t, int hand)
    {
        if (!LooseWays.Is(t) || things.PutOf(hand == ThingGrip.Both ? 0 : hand) is not { } put) return null;
        return new HandAsk { where = put.goes, slot = put.slot, on = put.boat, from = put.at, local = put.local, turn = put.turn, place = (ThingPlace)(int)put.becomes };
    }
}
