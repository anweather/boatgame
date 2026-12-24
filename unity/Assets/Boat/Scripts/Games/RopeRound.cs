// Hold the rope, the one thing to do in the city above the clouds: somebody ties a rope round the body, gives its end into a hand and goes out along a beam to hang a slipped gutter back on its hook, and whoever has the end gives slack, holds, braces and takes in again. She pulls once for "wait" and twice for "more", and says nothing. Two gusts come and can be seen coming; she slips once, after the beam creaks. Held, she climbs back and hangs the gutter, and the street has its water. Let go, a second line catches her, and she coils the rope and looks at you. A friend may take a place on the rope, or go out in her stead. One machine steps it; the others are told.
using System.Collections.Generic;
using UnityEngine;

public enum RopeStage { Ties, Offers, Looks, Goes, Leans, Slips, Hangs, Climbs, Rests, Hooked, Returns, Thread, Done, Caught, Alone, Coils, Stares, Sits, Tomorrow }

public sealed partial class RopeRound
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
        Shares(grip, dt);
        burst = paid >= HeldRope.Whole;
    }

    void Shares(float grip, float dt)
    {
        foreach (var h in holders)
        {
            float share = h.Grip / grip;
            h.pull = inHands * share;
            h.ran = runs;
            h.heat += h.pull * runs * HeldRope.HeatInHands / Mathf.Max(1, h.Closed) * dt;
        }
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
            default:
                Ends(dt);
                break;
        }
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
