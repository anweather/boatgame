// The mate in the bell when one stays on deck alone, and the diver the trials play a round with: goes down thing by thing, by the same words as the mate on deck, asks for air when the lamp burns low, catches the barrel, goes out for one breath and is back before it ends, and asks to be heaved up when it is enough.
using UnityEngine;

public sealed class MateBelow
{
    public const float LowFlame = 0.36f, SadFlame = 0.12f, Nearly = 0.06f, Deepest = 33.8f, Spare = 0.15f, PullEvery = 0.55f, Patience = 8f, Answers = 5.5f;

    public readonly BellMan me;
    public int thing, asks, trips, gaveUp;
    public float next, since, moved, called = 99f;
    public bool going, coming, wantsUp, stopped = true;
    readonly int[] tried = new int[3];

    public MateBelow(BellRound round, int id)
    {
        me = round.Man(id);
        me.place = BellPlace.Bell;
    }

    void Say(int pulls)
    {
        if (asks > 0) return;
        asks = pulls;
        next = 0f;
        called = 0f;
    }

    public void Step(BellRound r, float dt)
    {
        since += dt;
        called += dt;
        next -= dt;
        if (asks > 0 && next <= 0f && me.place == BellPlace.Bell)
        {
            r.Pulls(me.id);
            asks--;
            next = PullEvery;
        }
        if (me.place == BellPlace.Deck)
        {
            if (r.rim > -1.1f || wantsUp && thing >= 3) return;
            me.place = BellPlace.Bell;
            wantsUp = false;
            going = coming = false;
            called = 99f;
        }
        while (thing < 3 && r.things[thing].state != ThingIs.Lying && r.things[thing].state != ThingIs.Carried) thing++;
        if (me.place == BellPlace.Bell) Rides(r);
        else Swims(r, dt);
    }

    void Rides(BellRound r)
    {
        me.at = r.Bell + new Vector3(0.25f, BellAir.High - 0.3f, 0f);
        me.up = r.barrel.by == me.id;
        if (r.barrel.by != me.id && r.barrel.air > 0.3f && r.barrel.depth > r.rim - 0.3f) r.Catches(me.id);
        if (r.barrel.by == me.id && r.barrel.air < 0.02f) r.Frees(me.id);
        bool free = asks == 0 && called > Answers, still = Mathf.Abs(r.rope.going) < 0.03f;
        if (!free) return;
        if (thing >= 3 || r.air.Flame < SadFlame || r.now > 560f || wantsUp && (r.rim > -1.1f || r.now > 500f))
        {
            wantsUp = true;
            if (r.rope.going > -0.03f && r.rope.paid > 0.3f && called > 15f) Say(3);
            return;
        }
        if (wantsUp && r.rim < -1.1f && thing < 3 && r.now < 500f) wantsUp = false;
        float left = Mathf.Min(Deepest, -r.things[thing].at.y - 0.4f) - r.rim;
        if (r.tip > 0.12f) Say(3);
        else if (!still && r.rope.going > 0f && (left < 0.8f || me.body.Hurts > 0.35f)) Say(1);
        else if (!still && r.rope.going < 0f && left > 0f) Say(1);
        else if (!still || called < 10f) return;
        else if (r.air.Flame < LowFlame && r.barrel.state == BarrelIs.Hanging)
        {
            if (called > Patience) Say(4);
        }
        else if (left > 1.6f && me.body.Hurts <= 0f) Say(2);
        else if (left < -1.5f) Say(3);
        else if (me.body.breath > Mathf.Min(1f, 1.15f - r.air.Foul) - Nearly && left <= 1.6f)
        {
            me.place = BellPlace.Water;
            me.at = r.Bell + new Vector3(0f, -0.4f, 0f);
            coming = false;
            trips++;
            tried[thing]++;
            if (tried[thing] > 7)
            {
                thing++;
                gaveUp++;
            }
        }
    }

    void Swims(BellRound r, float dt)
    {
        int has = r.ThingBy(me.id);
        var home = r.Bell + new Vector3(0f, -0.2f, 0f);
        if (thing >= 3 && has < 0) coming = true;
        var goal = coming || has >= 0 ? home : r.things[thing].at;
        float off = (me.at - home).magnitude, laden = 0.05f + off / (BellDiver.Pace(r.Load(me.id)) * BellDiver.Breath) * (1f + BellDiver.LoadCosts * Mathf.Clamp01(r.Load(me.id) * 4f));
        float needs = Spare + (me.at - home).magnitude / (BellDiver.Swims * BellDiver.Breath);
        if (has >= 0 && (me.at - home).magnitude > 0.6f && me.body.breath < laden)
        {
            r.Leaves(me.id);
            coming = true;
        }
        if (me.body.breath < needs && has < 0) coming = true;
        var way = goal - me.at;
        float far = way.magnitude, step = BellDiver.Pace(r.Load(me.id)) * dt;
        me.at = far <= step ? goal : me.at + way * (step / far);
        if (goal != home && far < 0.7f && r.Takes(me.id, thing)) return;
        if (far < 0.25f && (coming || has >= 0))
        {
            r.Leaves(me.id);
            me.place = BellPlace.Bell;
        }
    }
}
