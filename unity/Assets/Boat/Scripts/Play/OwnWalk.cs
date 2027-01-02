using UnityEngine;

// One's own body walking, running and jumping, in the open and in a town: the pace over the ground (Strides), the step taken there or not (Goes: over a kerb or a stone no higher than the feet lift, stepsOver, LowThing, but not up a slope as steep, Level a foot's length further), leaving the ground, falling and landing (Falls), and the head's rise and fall (Bobs). What only the world knows is handed in: the ground's height, a wall ahead, how the going is, a push. By the game's numbers one is at full pace at once and stands at once, and a jump counts only in the frame one stands on the ground.
public static class OwnWalk
{
    public const float OnIt = 0.03f, TooDeep = 0.5f, Still = 0.01f, LandsAtMost = 9f;

    public struct Seen
    {
        public Vector3 heading, pushed;
        public bool runs, laden, strokesHard;
        public float hauls, going, crouches, depth, weary, wearySlows;
    }

    public static float RunsBy(BodyNumbers n, bool runs, bool laden) => runs ? n.runTimesAsFast * (laden ? n.runLadenShare : 1f) : 1f;

    public static Vector3 Strides(BodyNumbers n, BodyState s, in Seen seen, float dt)
    {
        float speed = SailorSums.AfootSpeed(s.swimming, seen.hauls, n.swimPace, seen.strokesHard, n.swimHardTimesAsFast, seen.wearySlows, seen.weary, n.walkPace, RunsBy(n, seen.runs, seen.laden), seen.going, seen.crouches, n.wadePace, seen.depth);
        var wanted = seen.heading * speed;
        if (!s.inAir)
        {
            s.pace = Quickened(n, s.pace, wanted, dt);
            s.fly = s.pace + seen.pushed;
        }
        else
        {
            if (n.steersInAir > 0f && seen.heading.sqrMagnitude > Still) s.fly = Vector3.MoveTowards(s.fly, wanted, n.steersInAir * dt);
            s.pace = s.fly;
        }
        return s.fly * dt;
    }

    public static Vector3 Quickened(BodyNumbers n, Vector3 pace, Vector3 wanted, float dt)
    {
        float now = pace.magnitude, then = wanted.magnitude;
        float takes = then < now * 0.5f ? n.stopsIn : now < Still ? n.startsIn : Mathf.Lerp(n.startsIn, n.turnsRoundIn, (1f - Vector3.Dot(pace, wanted) / Mathf.Max(now * then, 1e-6f)) * 0.5f);
        if (takes <= 0f) return wanted;
        return Vector3.MoveTowards(pace, wanted, n.walkPace * n.runTimesAsFast / takes * dt);
    }

    public const float FootLong = 0.25f;

    public static bool LowThing(BodyNumbers n, BodyState s, Vector3 step, float ground, float nextGround) =>
        !s.swimming && !s.inAir && nextGround > ground && nextGround - ground <= LiftsTo(n) && !SailorDeeds.Stepped(false, false, ground, nextGround, step, s.at.y, n.scrambleUp);

    public static bool Level(BodyNumbers n, float ground, float further) => further - ground <= LiftsTo(n);

    static float LiftsTo(BodyNumbers n) => Mathf.Max(n.stepUp, n.stepsOver);

    public static float Goes(BodyNumbers n, BodyState s, Vector3 step, Vector3 next, float ground, float nextGround, bool walled, Vector2 move, float dt, bool ontoIt = false)
    {
        if (!walled && (ontoIt || SailorDeeds.Stepped(s.swimming, s.inAir, ground, nextGround, step, s.at.y, n.scrambleUp))) s.at = next;
        else nextGround = ground;
        Moves(n, s, step, move, dt);
        return nextGround;
    }

    public static void Moves(BodyNumbers n, BodyState s, Vector3 step, Vector2 move, float dt)
    {
        if (n.stepLong > 0f && dt > 0f && !s.inAir) s.footfall = Mathf.Repeat(s.footfall + step.magnitude / (n.stepLong + n.stepLongerByPace * step.magnitude / dt), 1f);
        s.stroke = SailorDeeds.Stroked(s.stroke, step, s.swimming);
        s.moving = SailorSums.Moving(s.moving, move, dt);
    }

    public const float OverWhatOneLandsOn = 0.55f;
    public const int AskedInTheAir = 3;

    public static int WallsAsked(bool inAir) => inAir ? AskedInTheAir : 1;

    public static float WallAsked(int k, float eyes) => k == 0 ? eyes : Mathf.Lerp(OverWhatOneLandsOn, eyes, (k - 1f) / (AskedInTheAir - 1f));

    public static bool Leaps(BodyNumbers n, BodyState s, bool onGround, bool asked, float depth, float dt)
    {
        s.askedJump = asked ? 0f : s.askedJump + dt;
        s.offGround = onGround ? 0f : s.offGround + dt;
        if (onGround) s.leapt = false;
        bool stands = onGround || n.jumpLateBy > 0f && !s.leapt && s.offGround <= n.jumpLateBy, wants = asked || n.jumpEarlyBy > 0f && s.askedJump <= n.jumpEarlyBy;
        if (!stands || !wants || depth >= TooDeep) return false;
        s.leapt = true;
        s.askedJump = BodyState.Long;
        s.jumpedFrom = s.at;
        s.jumpTop = s.at.y;
        return true;
    }

    public static bool Falls(BodyNumbers n, BodyState s, float ground, bool jumps, float depth, float dt)
    {
        bool onGround = s.at.y <= ground + OnIt || !s.inAir && s.rise <= 0f && s.at.y <= ground + n.keepsToGround, leaps = Leaps(n, s, onGround, jumps, depth, dt);
        if (leaps) s.rise = n.jumpSpeed;
        else if (onGround && n.keepsToGround > 0f && s.at.y > ground) s.at.y = ground;
        if (!onGround || s.rise > 0f)
        {
            s.rise = SailorSums.FallenBy(s.rise, dt, n.fallsBy, n.fallsAtMost);
            s.at.y += s.rise * dt;
        }
        if (s.at.y <= ground)
        {
            if (s.inAir) Lands(n, s, -s.rise);
            s.at.y = ground;
            s.rise = 0f;
        }
        s.inAir = s.at.y > ground + OnIt;
        s.jumpTop = Mathf.Max(s.jumpTop, s.at.y);
        return leaps;
    }

    public static void Lands(BodyNumbers n, BodyState s, float falling) => s.dipSpeed -= Mathf.Clamp(falling, 0f, LandsAtMost) * n.landingDips;

    public static void Gives(BodyNumbers n, BodyState s, float dt)
    {
        if (n.landingDips > 0f) AboardSums.Spring(ref s.dip, ref s.dipSpeed, dt);
    }

    public static float Eyes(BodyNumbers n, BodyState s) => n.landingDips > 0f ? Bobs(n, s) + Mathf.Clamp(s.dip, AboardSums.DipLowest, AboardSums.DipHighest) : Bobs(n, s);

    public static float Bobs(BodyNumbers n, BodyState s)
    {
        if (n.stepLong > 0f) return n.headBobs * s.moving * 0.5f * (1f - Mathf.Cos(2f * Mathf.PI * s.footfall));
        float beat = s.stroke * 2.6f, sharp = n.headBobs * Mathf.Abs(Mathf.Sin(beat));
        return n.headBobsRound <= 0f ? sharp : Mathf.Lerp(sharp, n.headBobs * s.moving * 0.5f * (1f - Mathf.Cos(2f * beat)), n.headBobsRound);
    }
}
