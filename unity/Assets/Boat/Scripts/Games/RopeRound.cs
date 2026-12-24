// Hold the rope, the one thing to do in the city above the clouds: somebody ties a rope round the body, gives its end into a hand and goes out along a beam to hang a slipped gutter back on its hook, and whoever has the end gives slack, holds, braces and takes in again. She pulls once for "wait" and twice for "more", and says nothing. Two gusts come and can be seen coming; she slips once, after the beam creaks. Held, she climbs back and hangs the gutter, and the street has its water. Let go, a second line catches her, and she coils the rope and looks at you. A friend may take a place on the rope, or go out in her stead. One machine steps it; the others are told.
using System.Collections.Generic;
using UnityEngine;

public enum RopeStage { Ties, Offers, Looks, Goes, Leans, Slips, Hangs, Climbs, Rests, Hooked, Returns, Thread, Done, Caught, Alone, Coils, Stares, Sits, Tomorrow }

public sealed class RopeRound
{
    public const float Her = 60f, BeamEnd = 4.25f, Boards = -0.9f, Second = 4.7f, Tick = 1f / 120f, LeanLoad = 190f, LeanMost = 0.75f, LiftTakes = 5.5f, CreaksFor = 1.5f, WaterRuns = 2.1f, Little = 0.25f, Much = 2.1f, Offered = 2.6f, StepsOn = 0.4f, WaitsForFriend = 13f, TugEvery = 0.38f, Shaken = 2.6f, TiedOn = 4f, AtTheEnd = 0.35f, Home = 0.15f, GivesUp = 45f;
    public const int Forgiven = 2;

    public readonly List<RopeHolder> holders = new List<RopeHolder>();
    public readonly RidgeGust gust = new RidgeGust();
    public RopeStage stage;
    public float shaken, since, now, outBy = Boards, drop, falling, lean, paid = Offered, load, inHands, runs, wound, lift, hung, water, low, blown, hauling, still;
    public int lifts, slips, tugs, word, creaks, friends, outer = -1, dropped;
    public bool lies, held, burst;
    public float go;
    public bool crouches, handsOn;
    int pulling, tested, tries;
    float nextPull, asks, alone, pathWas = -1f, backWas, asideWas;

    float Reached => BeamEnd - StepsOn * Mathf.Max(0, 2 - lifts);

    public bool Out => stage >= RopeStage.Goes && stage <= RopeStage.Returns;

    public bool Falls => stage == RopeStage.Slips && drop > 0f || stage == RopeStage.Hangs;

    public bool Lost => stage >= RopeStage.Caught;

    public RopeHolder First
    {
        get
        {
            foreach (var h in holders) if (h.Closed > 0) return h;
            return holders.Count > 0 ? holders[0] : null;
        }
    }

    public RopeHolder Holder(int id)
    {
        foreach (var h in holders) if (h.id == id) return h;
        return null;
    }

    public RopeHolder Takes(int id)
    {
        var h = Holder(id);
        if (h != null || id == outer) return h;
        if (stage == RopeStage.Ties || Lost && stage != RopeStage.Caught) return null;
        h = new RopeHolder { id = id };
        holders.Add(h);
        return h;
    }

    public void Leaves(int id)
    {
        for (int i = holders.Count - 1; i >= 0; i--) if (holders[i].id == id) holders.RemoveAt(i);
        if (outer != id) return;
        outer = -1;
        go = 0f;
        crouches = handsOn = false;
        if (stage >= RopeStage.Goes && stage <= RopeStage.Alone && stage != RopeStage.Thread && stage != RopeStage.Done) HersAgain();
    }

    void HersAgain()
    {
        bool lost = Lost, water = stage is RopeStage.Hooked or RopeStage.Returns;
        outBy = Boards;
        drop = falling = lean = lift = low = blown = hauling = 0f;
        paid = Offered;
        pathWas = -1f;
        lies = false;
        Turns(lost ? RopeStage.Coils : water ? RopeStage.Thread : holders.Count > 0 ? RopeStage.Looks : RopeStage.Offers);
    }

    public bool GoesOut(int id)
    {
        if (outer >= 0 || !(stage == RopeStage.Looks || StillOnTheBoards) || holders.Count == 0 || Holder(id) != null && holders.Count < 2) return false;
        Leaves(id);
        outer = id;
        outBy = Boards;
        Turns(RopeStage.Goes);
        return true;
    }

    public bool StillOnTheBoards => stage == RopeStage.Goes && outBy < 0f && shaken <= 0f && dropped == 0;

    public bool Asks()
    {
        if (stage != RopeStage.Sits) return false;
        Turns(RopeStage.Tomorrow);
        return true;
    }

    public void Pulls(int many)
    {
        if (pulling > 0) return;
        pulling = many;
        word = many;
        nextPull = 0f;
    }

    void Turns(RopeStage to)
    {
        stage = to;
        since = 0f;
        asks = 0f;
    }

    public float Path
    {
        get
        {
            var h = First;
            return h == null ? 0f : HeldRope.Path(h.back, h.aside, outBy + lean, drop, wound);
        }
    }

    public float Slack => holders.Count == 0 || lies ? HeldRope.Whole : paid - Path;

    float Grip()
    {
        float all = 0f;
        if (!lies) foreach (var h in holders) all += h.Grip;
        return all;
    }

    int Closed()
    {
        int most = 0;
        foreach (var h in holders) most = Mathf.Max(most, h.Closed);
        return most;
    }

    public void Step(float dt)
    {
        foreach (var h in holders)
        {
            h.Counts(dt);
            if (h.overHand && !lies && outer >= 0 && Slack < 0.4f && drop <= 0f) tugs++;
            if (h.overHand && !lies && inHands < HeldRope.TwoHold * 0.6f) hauling = Mathf.Min(hauling + HeldRope.Arm, 1f);
        }
        int parts = Mathf.Clamp(Mathf.RoundToInt(dt / Tick), 1, 24);
        for (int i = 0; i < parts; i++) Part(dt / parts);
    }

    void Part(float dt)
    {
        now += dt;
        since += dt;
        gust.Step(dt);
        float wind = gust.Here;
        Pulling(dt);
        Winds();
        Does(dt, wind);
        Rope(dt, wind);
        foreach (var h in holders) h.Slides(dt, wind);
        if (stage >= RopeStage.Hooked && !Lost) water += WaterRuns * dt;
    }

    void Pulling(float dt)
    {
        if (pulling == 0) return;
        nextPull -= dt;
        if (nextPull > 0f) return;
        pulling--;
        tugs++;
        nextPull = TugEvery;
    }

    void Winds()
    {
        var h = First;
        if (h == null)
        {
            wound = 0f;
            return;
        }
        if (backWas != 0f && !lies) wound = HeldRope.Wound(wound, backWas, asideWas, h.back, h.aside, outBy + lean);
        if (lies) wound = 0f;
        (backWas, asideWas) = (h.back, h.aside);
    }

    void Rope(float dt, float wind)
    {
        float path = Path;
        runs = 0f;
        load = inHands = 0f;
        foreach (var h in holders) h.pull = 0f;
        if (holders.Count == 0 && stage >= RopeStage.Goes && stage <= RopeStage.Rests) lies = true;
        if (holders.Count == 0 || !Out && stage != RopeStage.Looks && stage != RopeStage.Caught) return;
        int closed = Closed();
        if (closed == 0 && !lies)
        {
            still += dt;
            paid = Mathf.Min(HeldRope.Whole, Mathf.Max(paid, path) + HeldRope.Falls * dt);
            if (still > 0.5f)
            {
                lies = true;
                if (stage == RopeStage.Goes || stage == RopeStage.Leans) dropped++;
                shaken = Shaken;
            }
        }
        else if (closed > 0)
        {
            still = 0f;
            if (lies)
            {
                lies = false;
                paid = Mathf.Max(path, Mathf.Min(paid, path + 0.8f));
            }
        }
        if (lies)
        {
            paid = HeldRope.Whole;
            pathWas = path;
            return;
        }
        if (hauling > 0f)
        {
            float took = Mathf.Min(hauling, HeldRope.TakesIn * dt);
            hauling -= took;
            paid = Mathf.Max(0.7f, Mathf.Max(paid - took, Mathf.Min(paid, path - 0.03f)));
        }
        float stretch = path - paid;
        float grows = pathWas < 0f ? 0f : (path - pathWas) / dt;
        pathWas = path;
        if (stretch > 0f) load = Mathf.Max(0f, HeldRope.Stretches * stretch + HeldRope.Damps * Mathf.Clamp(grows, -6f, 9f));
        inHands = HeldRope.InHands(load, drop, wound);
        float grip = Grip();
        bool feeds = Easing();
        if (feeds && stretch < 0.02f && paid - path < 2.6f) paid += HeldRope.Feeds * dt;
        if (inHands > grip)
        {
            runs = (inHands - grip) / HeldRope.Runs;
            paid = Mathf.Min(HeldRope.Whole, paid + runs * dt);
            inHands = grip;
        }
        if (grip <= 0f) return;
        foreach (var h in holders)
        {
            float share = h.Grip / grip;
            h.pull = inHands * share;
            h.ran = runs;
            h.heat += h.pull * runs * HeldRope.HeatInHands / Mathf.Max(1, h.Closed) * dt;
        }
        burst = paid >= HeldRope.Whole;
    }

    bool Easing()
    {
        foreach (var h in holders) if (h.Closed == 1 && h.opened > HeldRope.Settles) return true;
        return false;
    }

    void Does(float dt, float wind)
    {
        if (blown > 0f) blown -= dt;
        if (Shakes(dt)) return;
        bool down = outer >= 0 ? crouches : gust.Coming;
        low = Mathf.MoveTowards(low, Out && (down || blown > 0f) ? 1f : 0f, dt * 2.6f);
        if (Out && drop <= 0f && wind > 0.75f && blown <= 0f && (outer >= 0 ? low < 0.5f : Slack > 1.7f && Slack < 9f || load > 240f)) blown = 3f;
        switch (stage)
        {
            case RopeStage.Ties:
                if (since > 8f) Turns(RopeStage.Offers);
                break;
            case RopeStage.Offers:
                if (Closed() > 0) Turns(RopeStage.Looks);
                break;
            case RopeStage.Looks:
                Looks(dt);
                break;
            case RopeStage.Goes:
                Goes(dt);
                break;
            case RopeStage.Leans:
                Leans(dt);
                break;
            case RopeStage.Slips:
                Slips(dt);
                break;
            case RopeStage.Hangs:
                Hangs(dt);
                break;
            case RopeStage.Climbs:
                Climbs(dt);
                break;
            case RopeStage.Rests:
                if (since > 6f)
                {
                    Pulls(1);
                    Turns(RopeStage.Leans);
                }
                break;
            case RopeStage.Hooked:
                lean = Mathf.MoveTowards(lean, 0f, dt * 0.6f);
                if (since > (outer >= 0 ? 1.5f : 6.5f)) Turns(RopeStage.Returns);
                break;
            case RopeStage.Returns:
                Returns(dt);
                break;
            case RopeStage.Thread:
                if (since > 9f) Turns(RopeStage.Done);
                break;
            case RopeStage.Caught:
                if (since > 4.5f) Turns(RopeStage.Alone);
                break;
            case RopeStage.Alone:
                drop = Mathf.MoveTowards(drop, 0f, 0.5f * dt);
                lean = Mathf.MoveTowards(lean, 0f, dt);
                if (drop <= 0f) outBy = Mathf.MoveTowards(outBy, Boards, 0.5f * dt);
                if (outBy <= Boards) Turns(RopeStage.Coils);
                break;
            case RopeStage.Coils:
                if (since > 7f) Turns(RopeStage.Stares);
                break;
            case RopeStage.Stares:
                if (since > 9f) Turns(RopeStage.Sits);
                break;
        }
    }

    bool Shakes(float dt)
    {
        if (outer >= 0 || stage != RopeStage.Goes && stage != RopeStage.Leans && stage != RopeStage.Rests) return false;
        if (lies)
        {
            shaken = Shaken;
            lean = Mathf.MoveTowards(lean, 0f, dt);
            Asked(dt);
            alone += dt;
        }
        else alone = 0f;
        if (shaken <= 0f) return false;
        shaken -= dt;
        if (dropped <= Forgiven && alone < GivesUp) return true;
        slips = Mathf.Max(1, slips);
        Turns(RopeStage.Alone);
        return true;
    }

    void Looks(float dt)
    {
        if (Closed() == 0 && since > 1f)
        {
            asks += dt;
            if (asks > 4f) Turns(RopeStage.Offers);
            return;
        }
        asks = 0f;
        if (since > 4.6f && tested == 0)
        {
            tested = 1;
            Pulls(1);
        }
        if (since > (friends > 0 && holders.Count < 2 ? WaitsForFriend : 6.4f)) Turns(RopeStage.Goes);
    }

    bool Waits(float dt, float needs)
    {
        if (Slack > needs)
        {
            asks = 0f;
            return false;
        }
        asks += dt;
        if (asks > 1.3f && outer < 0)
        {
            Pulls(2);
            asks = -4.2f;
        }
        return true;
    }

    void Goes(float dt)
    {
        lean = Mathf.MoveTowards(lean, 0f, dt);
        if (outBy > 1.3f && gust.many == 0) gust.Begin();
        if (outer >= 0)
        {
            if (gust.many == 0 && since < TiedOn) return;
            float by = blown > 0f ? 0f : go * (low > 0.5f ? 0.28f : 0.62f);
            if (by > 0f && Slack < 0.04f) by = 0f;
            outBy = Mathf.Clamp(outBy + by * dt, Boards, BeamEnd);
            if (outBy >= BeamEnd - AtTheEnd && handsOn && go >= 0f && low < 0.5f)
            {
                outBy = Mathf.MoveTowards(outBy, BeamEnd, dt);
                if (outBy >= BeamEnd) Turns(RopeStage.Leans);
            }
            return;
        }
        if (gust.Coming || blown > 0f)
        {
            if (gust.Coming && tries != gust.many)
            {
                tries = gust.many;
                Pulls(1);
            }
            return;
        }
        if (Waits(dt, Little)) return;
        float each = (outBy - Boards) % 1.45f;
        float pace = each < 0.12f ? 0.06f : 0.36f;
        outBy = Mathf.Min(Reached, outBy + pace * dt);
        if (outBy >= Reached && since > 2f) Turns(RopeStage.Leans);
    }

    void Asked(float dt)
    {
        asks += dt;
        if (asks < 2.5f) return;
        Pulls(1);
        asks = -3f;
    }

    void Leans(float dt)
    {
        if (lifts == 1 && gust.many == 1) gust.Begin();
        bool ready = outer >= 0 ? handsOn && go >= 0f && low < 0.5f : since > 1.6f;
        if (outer < 0 && (gust.Coming || blown > 0f))
        {
            if (gust.Coming && tries != gust.many)
            {
                tries = gust.many;
                Pulls(1);
            }
            lean = Mathf.MoveTowards(lean, 0f, dt * 0.8f);
            lift = Mathf.Max(0f, lift - 0.1f * dt);
            since = Mathf.Min(since, 1f);
            return;
        }
        if (outer >= 0 && !ready)
        {
            lean = Mathf.MoveTowards(lean, 0f, dt * 0.8f);
            if (go < 0f) Turns(RopeStage.Goes);
            return;
        }
        if (!ready) return;
        if (outer < 0 && lift <= 0f && load < 1f && !lies)
        {
            if (outBy < Reached)
            {
                if (!Waits(dt, Little)) outBy = Mathf.Min(Reached, outBy + 0.3f * dt);
                return;
            }
            if (Slack > 0.45f && lean <= 0f)
            {
                paid -= 0.7f * dt;
                return;
            }
        }
        float holds = HeldRope.Stretches * Mathf.Max(0f, Path - paid);
        lean += Mathf.Clamp((LeanLoad - holds) * 0.012f, -0.35f, 0.42f) * dt;
        if (lean >= LeanMost)
        {
            paid = Mathf.Max(Path - 0.1f, paid - 0.55f);
            lean = 0f;
            Pulls(1);
            Turns(RopeStage.Leans);
            return;
        }
        if (holds < LeanLoad * 0.55f) return;
        lift += dt / LiftTakes;
        hung = Mathf.Max(hung, Mathf.Min(0.92f, (lifts + lift) * 0.31f));
        if (slips == 0 && lifts == 2 && lift > 0.55f)
        {
            creaks++;
            Turns(RopeStage.Slips);
            return;
        }
        if (lift < 1f) return;
        lift = 0f;
        lifts++;
        if (slips > 0)
        {
            hung = 1f;
            Turns(RopeStage.Hooked);
            return;
        }
        lean = Mathf.Min(lean, 0.1f);
        Turns(RopeStage.Leans);
    }

    void Slips(float dt)
    {
        if (since < CreaksFor) return;
        if (slips == 0)
        {
            slips = 1;
            lift = 0f;
            lifts = 2;
            falling = 0.4f;
        }
        hung = Mathf.MoveTowards(hung, 0.2f, dt * 1.6f);
        lean = Mathf.MoveTowards(lean, 0f, dt * 2f);
        Drops(dt);
        if (Mathf.Abs(falling) < 0.16f && load > 200f) asks += dt;
        else asks = 0f;
        if (asks > 0.5f) Turns(RopeStage.Hangs);
    }

    void Drops(float dt)
    {
        falling += (HeldRope.Gravity - load / Her) * dt;
        drop = Mathf.Max(0.01f, drop + falling * dt);
        if (drop < Second) return;
        drop = Second;
        falling = 0f;
        Turns(RopeStage.Caught);
    }

    void Hangs(float dt)
    {
        Drops(dt);
        if (stage != RopeStage.Hangs) return;
        held = since > 1f;
        if (outer >= 0 ? (go > 0f || handsOn) && since > 1.4f : since > 3.4f) Turns(RopeStage.Climbs);
    }

    void Climbs(float dt)
    {
        float beat = 0.5f + 0.5f * Mathf.Sin(since * 2.4f), share = 0.6f * beat;
        if (Closed() == 0 && since > 0.4f && drop > 0.8f)
        {
            falling = 0f;
            Turns(RopeStage.Slips);
            since = CreaksFor;
            return;
        }
        float up = outer >= 0 ? Mathf.Max(go, handsOn ? 0.9f : 0f) : 1f;
        drop = Mathf.Max(0f, drop - up * (Slack < 0.35f ? 0.4f : 0.2f) * (1.3f - beat) * dt);
        paid = Mathf.Max(paid, Path - share * Her * HeldRope.Gravity / HeldRope.Stretches);
        if (Slack < 0.12f) paid = Path - share * Her * HeldRope.Gravity / HeldRope.Stretches;
        if (drop > 0f) return;
        falling = 0f;
        Turns(RopeStage.Rests);
    }

    void Returns(float dt)
    {
        if (outer >= 0) outBy = Mathf.Clamp(outBy + go * 0.62f * dt * (go > 0f && Slack < 0.04f ? 0f : 1f), Boards, BeamEnd);
        else if (gust.Here < 0.5f) outBy = Mathf.MoveTowards(outBy, Boards, 0.5f * dt);
        if (outBy <= (outer >= 0 ? Home : Boards + 0.02f)) Turns(RopeStage.Thread);
    }

    public float[] Told()
    {
        return new[] { (float)stage, since, outBy, drop, falling, lean, paid, load, inHands, runs, wound, lift, hung, water, low, blown, gust.front, lifts, slips, tugs, word, creaks, outer, lies ? 1f : 0f, held ? 1f : 0f, gust.many, now, shaken };
    }

    public void Hears(float[] t)
    {
        stage = (RopeStage)(int)t[0];
        (since, outBy, drop, falling, lean, paid) = (t[1], t[2], t[3], t[4], t[5], t[6]);
        (load, inHands, runs, wound, lift, hung) = (t[7], t[8], t[9], t[10], t[11], t[12]);
        (water, low, blown, gust.front) = (t[13], t[14], t[15], t[16]);
        (lifts, slips, tugs, word, creaks, outer) = ((int)t[17], (int)t[18], (int)t[19], (int)t[20], (int)t[21], (int)t[22]);
        lies = t[23] > 0.5f;
        held = t[24] > 0.5f;
        gust.many = (int)t[25];
        now = t[26];
        shaken = t[27];
    }
}
