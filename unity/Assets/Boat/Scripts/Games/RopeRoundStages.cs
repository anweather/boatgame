// What the one tied on does at each stage of hold the rope, or a friend in her stead (RopeRound): how she stands and looks at you while the rope lies, looks, walks out, waits for rope, leans and fishes, slips, hangs, climbs, comes home, and what becomes of it after.
using UnityEngine;

public sealed partial class RopeRound
{
    void Ends(float dt)
    {
        switch (stage)
        {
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

    bool StepsUp(float dt)
    {
        if (outBy < Reached)
        {
            if (!Waits(dt, Little)) outBy = Mathf.Min(Reached, outBy + 0.3f * dt);
            return true;
        }
        if (Slack <= 0.45f || lean > 0f) return false;
        paid -= 0.7f * dt;
        return true;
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
        if (outer < 0 && lift <= 0f && load < 1f && !lies && StepsUp(dt)) return;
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
}
