// The rope between two people as plain sums: one has it round the body, the others have it in their hands. Two closed hands hold; with one opened the rope runs through the other and burns it; opened and closed again quickly, hand over hand, it is taken in. A body that hangs from it over an edge of wood weighs less in the hands, by the turn it makes there, and less again round a post. Feet slide on boards unless one leans back, sits, or has them against the kerb. The numbers and where they come from: docs/design/studies/hold-the-rope/what-is-real.md.
using UnityEngine;

public sealed class RopeHolder
{
    public int id;
    public float back = 1.4f, aside;
    public bool left, right, leans, sits;
    public float pull, slides, heat, ran, opened;
    public bool overHand;
    bool wasBoth, wasOne;

    public int Closed => (left ? 1 : 0) + (right ? 1 : 0);

    public float Burnt => Mathf.Clamp01(heat / HeldRope.SkinTakes);

    public float Grip => Closed == 2 ? HeldRope.TwoHold * (1f - HeldRope.BurnLoosens * Burnt) : Closed == 1 ? HeldRope.OneDrags : 0f;

    public float Footing(float wind)
    {
        bool kerb = back < HeldRope.KerbReach;
        float holds = sits ? (kerb ? HeldRope.SitsAtKerb : HeldRope.Sits) : leans ? (kerb ? HeldRope.LeansAtKerb : HeldRope.Leans) : HeldRope.Upright;
        return holds - HeldRope.WindTakes * wind;
    }

    public void Counts(float dt)
    {
        overHand = false;
        if (Closed == 1)
        {
            if (wasBoth) opened = 0f;
            opened += dt;
        }
        else if (Closed == 2 && wasOne && opened < HeldRope.Quick) overHand = true;
        wasBoth = Closed == 2;
        wasOne = Closed == 1;
        heat = Mathf.Max(0f, heat - HeldRope.Cools * dt);
    }

    public void Slides(float dt, float wind)
    {
        float over = pull - Footing(wind);
        slides = over > 0f ? Mathf.Min(HeldRope.SlidesMost, slides + over / HeldRope.You * dt) : Mathf.MoveTowards(slides, 0f, HeldRope.StopsBy * dt);
        if (back <= HeldRope.KerbAt)
        {
            if (slides > 0f && !leans) sits = true;
            slides = 0f;
        }
    }
}

public static class HeldRope
{
    public const float Gravity = 9.81f, You = 70f, WoodRubs = 0.4f, Stretches = 6000f, Damps = 420f, Runs = 150f;
    public const float TwoHold = 480f, OneDrags = 100f, SkinTakes = 200f, Cools = 6f, BurnLoosens = 0.3f, HeatInHands = 0.5f;
    public const float Upright = 160f, Leans = 355f, LeansAtKerb = 620f, Sits = 380f, SitsAtKerb = 900f, WindTakes = 50f, SlidesMost = 1.5f, StopsBy = 5f;
    public const float KerbReach = 0.62f, KerbAt = 0.42f, Quick = 0.6f, Settles = 0.24f, Arm = 0.42f, TakesIn = 1.5f, Feeds = 0.85f, Falls = 2.4f, Whole = 15f;
    public const float PostBack = 1.3f, PostAside = 1f, PostRound = 0.09f;

    public static float OverEdge(float turn) => Mathf.Exp(-WoodRubs * Mathf.Abs(turn));

    public static float TurnAt(float drop) => Mathf.PI * 0.5f * Mathf.Clamp01(drop / 0.8f);

    public static float InHands(float load, float drop, float wound) => load * OverEdge(TurnAt(drop)) * OverEdge(wound);

    public static float Away(float back, float aside, float outBy) => Mathf.Sqrt(aside * aside + (back + outBy) * (back + outBy));

    public static float Path(float back, float aside, float outBy, float drop, float wound)
    {
        float flat = Away(back, aside, outBy);
        if (wound != 0f) flat = Away(PostBack, PostAside, outBy) + Away(back - PostBack, aside - PostAside, 0f) + PostRound * Mathf.Abs(wound);
        return flat + Mathf.Max(0f, drop);
    }

    static float Angle(float back, float aside, float outBy)
    {
        float inX = PostAside, inY = PostBack + outBy, outX = aside - PostAside, outY = back - PostBack;
        return Mathf.Atan2(inX * outY - inY * outX, inX * outX + inY * outY);
    }

    public static float Wound(float was, float wasBack, float wasAside, float back, float aside, float outBy)
    {
        float angle = Angle(back, aside, outBy), before = Angle(wasBack, wasAside, outBy);
        if (was == 0f)
        {
            bool beyond = back - PostBack > 0.05f && wasBack - PostBack > 0.05f;
            return beyond && before * angle < 0f && Mathf.Abs(before - angle) < 1.5f ? angle : 0f;
        }
        float moved = angle - before;
        if (moved > Mathf.PI) moved -= Mathf.PI * 2f;
        if (moved < -Mathf.PI) moved += Mathf.PI * 2f;
        float now = was + moved;
        return now * was <= 0f ? 0f : Mathf.Clamp(now, -19f, 19f);
    }
}
